
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Anonymazer.Models;
using Anonymazer.Interfaces;

namespace Anonymazer.Services;

public class AnonymizationService
{
    private readonly IDataDetector[] _detectors;
    private readonly IRedisCacheService? _cacheService;
    private readonly ILogger<AnonymizationService>? _logger;

    public AnonymizationService(
        IEnumerable<IDataDetector> detectors,
        IRedisCacheService? cacheService,
        ILogger<AnonymizationService>? logger = null)
    {
        _detectors = detectors.ToArray();
        _cacheService = cacheService;
        _logger = logger;
    }

    public AnonymizationService(IEnumerable<IDataDetector> detectors)
    {
        _detectors = detectors.ToArray();
        _cacheService = null;
    }

    // Асинхронная анонимизация с учётом выбранных детекторов
    public async Task<AnonymizationResponse> AnonymizeWithStatisticsAsync(
        string text,
        IEnumerable<string>? enabledDetectors = null)
    {
        text ??= string.Empty;

        var enabledSet = NormalizeDetectors(enabledDetectors);

        var detectorKey = enabledSet == null
            ? "ALL"
            : string.Join(
                ",",
                enabledSet.OrderBy(
                    detector => detector,
                    StringComparer.Ordinal));

        var hash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(detectorKey + "\0" + text)));

        var cacheKey = $"anonymizer:result:{hash}";

        if (_cacheService == null)
            return AnonymizeWithStatisticsCore(text, enabledSet);

        try
        {
            var cachedResult =
                await _cacheService.GetAsync<AnonymizationResponse>(cacheKey);

            if (cachedResult != null)
                return cachedResult;

            var result = AnonymizeWithStatisticsCore(text, enabledSet);

            await _cacheService.SetAsync(
                cacheKey,
                result,
                TimeSpan.FromMinutes(10));

            return result;
        }
        catch (RedisException ex)
        {
            _logger?.LogWarning(
                ex,
                "Redis is unavailable. Anonymization will continue without cache.");

            return AnonymizeWithStatisticsCore(text, enabledSet);
        }
    }

    // Анонимизация без индивидуальных настроек (все детекторы)
    public AnonymizationResponse AnonymizeWithStatistics(string text)
    {
        return AnonymizeWithStatisticsCore(text, null);
    }

    // Анонимизация с выбранными детекторами
    public AnonymizationResponse AnonymizeWithStatistics(
        string text,
        IEnumerable<string>? enabledDetectors)
    {
        return AnonymizeWithStatisticsCore(
            text,
            NormalizeDetectors(enabledDetectors));
    }

    private AnonymizationResponse AnonymizeWithStatisticsCore(
        string text,
        HashSet<string>? enabledDetectors)
    {
        text ??= string.Empty;

        var candidates = _detectors
            .SelectMany(detector => detector.Detect(text))
            .Where(data =>
                (enabledDetectors == null ||
                 enabledDetectors.Contains(data.Type)) &&
                data.Start >= 0 &&
                data.Length > 0 &&
                data.Start <= text.Length &&
                data.Length <= text.Length - data.Start)
            .OrderBy(data => data.Priority)
            .ThenBy(data => data.Start)
            .ThenByDescending(data => data.Length)
            .ToList();

        var selected = new List<DetectedData>();

        foreach (var candidate in candidates)
        {
            var overlaps = selected.Any(existing =>
                candidate.Start < existing.Start + existing.Length &&
                existing.Start < candidate.Start + candidate.Length);

            if (!overlaps)
                selected.Add(candidate);
        }

        var response = new AnonymizationResponse
        {
            OriginalText = text,
            DetectedCounts = selected
                .GroupBy(data => data.Type)
                .ToDictionary(
                    group => group.Key,
                    group => group.Count())
        };

        foreach (var item in selected.OrderByDescending(data => data.Start))
        {
            var replacement = string.IsNullOrEmpty(item.Replacement)
                ? $"[{item.Type}]"
                : item.Replacement;

            text = text.Remove(item.Start, item.Length)
                       .Insert(item.Start, replacement);
        }

        response.AnonymizedText = text;

        return response;
    }

    private static HashSet<string>? NormalizeDetectors(
        IEnumerable<string>? enabledDetectors)
    {
        if (enabledDetectors == null)
            return null;

        return enabledDetectors
            .Where(detector => !string.IsNullOrWhiteSpace(detector))
            .Select(detector => detector.Trim().ToUpperInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public string Anonymize(string text)
    {
        return AnonymizeWithStatistics(text).AnonymizedText;
    }
}
