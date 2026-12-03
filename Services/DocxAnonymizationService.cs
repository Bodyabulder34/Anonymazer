
using System.Text;
using Anonymazer.Models;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Anonymazer.Services;

public class DocxAnonymizationService
{
    private readonly AnonymizationService _anonymizationService;

    public DocxAnonymizationService(
        AnonymizationService anonymizationService)
    {
        _anonymizationService = anonymizationService;
    }

    public async Task<(byte[] File, AnonymizationResponse Result)>
        AnonymizeAsync(
            byte[] fileBytes,
            IEnumerable<string>? enabledDetectors = null)
    {
        using var stream = new MemoryStream();
        stream.Write(fileBytes, 0, fileBytes.Length);
        stream.Position = 0;

        var originalText = new StringBuilder();
        var anonymizedText = new StringBuilder();
        var detectedCounts = new Dictionary<string, int>();

        using (var document = WordprocessingDocument.Open(stream, true))
        {
            var mainPart = document.MainDocumentPart
                ?? throw new InvalidOperationException(
                    "Документ Word не содержит основной части.");

            var mainDocument = mainPart.Document
                ?? throw new InvalidOperationException(
                    "Основной документ Word пуст.");

            await ProcessRootAsync(
                mainDocument,
                originalText,
                anonymizedText,
                detectedCounts,
                enabledDetectors);

            foreach (var header in mainPart.HeaderParts)
            {
                if (header.Header is { } headerRoot)
                {
                    await ProcessRootAsync(
                        headerRoot,
                        originalText,
                        anonymizedText,
                        detectedCounts,
                        enabledDetectors);

                    headerRoot.Save();
                }
            }

            foreach (var footer in mainPart.FooterParts)
            {
                if (footer.Footer is { } footerRoot)
                {
                    await ProcessRootAsync(
                        footerRoot,
                        originalText,
                        anonymizedText,
                        detectedCounts,
                        enabledDetectors);

                    footerRoot.Save();
                }
            }

            if (mainPart.FootnotesPart?.Footnotes is { } footnotes)
            {
                await ProcessRootAsync(
                    footnotes,
                    originalText,
                    anonymizedText,
                    detectedCounts,
                    enabledDetectors);

                footnotes.Save();
            }

            if (mainPart.EndnotesPart?.Endnotes is { } endnotes)
            {
                await ProcessRootAsync(
                    endnotes,
                    originalText,
                    anonymizedText,
                    detectedCounts,
                    enabledDetectors);

                endnotes.Save();
            }

            mainDocument.Save();
        }

        var result = new AnonymizationResponse
        {
            OriginalText = originalText.ToString(),
            AnonymizedText = anonymizedText.ToString(),
            DetectedCounts = detectedCounts
        };

        return (stream.ToArray(), result);
    }

    private async Task ProcessRootAsync(
        OpenXmlElement root,
        StringBuilder originalText,
        StringBuilder anonymizedText,
        Dictionary<string, int> detectedCounts,
        IEnumerable<string>? enabledDetectors)
    {
        foreach (var paragraph in root.Descendants<Paragraph>())
        {
            var paragraphOriginal = new StringBuilder();
            var paragraphAnonymized = new StringBuilder();

            var segmentTexts = new List<Text>();

            async Task FlushSegmentAsync()
            {
                if (segmentTexts.Count == 0)
                    return;

                var segmentText = string.Concat(
                    segmentTexts.Select(element => element.Text));

                var result = await _anonymizationService
                    .AnonymizeWithStatisticsAsync(
                        segmentText,
                        enabledDetectors);

                segmentTexts[0].Text = result.AnonymizedText;
                segmentTexts[0].Space =
                    SpaceProcessingModeValues.Preserve;

                for (var i = 1; i < segmentTexts.Count; i++)
                {
                    segmentTexts[i].Text = string.Empty;
                }

                paragraphOriginal.Append(segmentText);
                paragraphAnonymized.Append(result.AnonymizedText);

                foreach (var detection in result.DetectedCounts)
                {
                    if (!detectedCounts.ContainsKey(detection.Key))
                        detectedCounts[detection.Key] = 0;

                    detectedCounts[detection.Key] += detection.Value;
                }

                segmentTexts.Clear();
            }

            foreach (var element in paragraph.Descendants())
            {
                if (element is Text text)
                {
                    segmentTexts.Add(text);
                }
                else if (element is Break)
                {
                    await FlushSegmentAsync();

                    paragraphOriginal.Append('\n');
                    paragraphAnonymized.Append('\n');
                }
                else if (element is TabChar)
                {
                    await FlushSegmentAsync();

                    paragraphOriginal.Append('\t');
                    paragraphAnonymized.Append('\t');
                }
            }

            await FlushSegmentAsync();

            if (originalText.Length > 0)
            {
                originalText.AppendLine();
                anonymizedText.AppendLine();
            }

            originalText.Append(paragraphOriginal);
            anonymizedText.Append(paragraphAnonymized);
        }
    }
}
