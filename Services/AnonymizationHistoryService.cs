
using Anonymazer.Data;
using Anonymazer.Models;
using Microsoft.EntityFrameworkCore;

namespace Anonymazer.Services;

public class AnonymizationHistoryService
{
    private readonly AppDbContext _dbContext;

    public AnonymizationHistoryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveAsync(AnonymizationResponse result, int userId)
    {
        var history = new AnonymizationHistory
        {
            OriginalText = result.OriginalText,
            AnonymizedText = result.AnonymizedText,
            CreatedAt = DateTime.UtcNow,
            DetectedCounts = new Dictionary<string, int>(result.DetectedCounts),
            UserId = userId
        };

        _dbContext.AnonymizationHistory.Add(history);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<AnonymizationHistoryPage> GetPageAsync(
        int userId,
        int page,
        int pageSize)
    {
        var query = _dbContext.AnonymizationHistory
            .AsNoTracking()
            .Where(history => history.UserId == userId)
            .OrderByDescending(history => history.CreatedAt)
            .ThenByDescending(history => history.Id);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new AnonymizationHistoryPage
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    public async Task<UserStatisticsResponse> GetUserStatisticsAsync(int userId)
    {
        var history = await _dbContext.AnonymizationHistory
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .ToListAsync();

        var detectedCounts = new Dictionary<string, int>();

        foreach (var item in history)
        {
            foreach (var detection in item.DetectedCounts)
            {
                if (!detectedCounts.ContainsKey(detection.Key))
                    detectedCounts[detection.Key] = 0;

                detectedCounts[detection.Key] += detection.Value;
            }
        }

        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

        return new UserStatisticsResponse
        {
            TotalRequests = history.Count,
            RequestsLast30Days = history.Count(
                item => item.CreatedAt >= thirtyDaysAgo),
            LastAnonymization = history
                .Select(item => (DateTime?)item.CreatedAt)
                .Max(),
            DetectedDataCounts = detectedCounts
        };
    }

}
