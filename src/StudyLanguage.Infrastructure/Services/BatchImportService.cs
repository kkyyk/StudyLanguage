using Microsoft.Extensions.Logging;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Models;

namespace StudyLanguage.Infrastructure.Services;

/// <summary>
/// 批次匯入服務
/// </summary>
public class BatchImportService : IBatchImportService
{
    private readonly IRecordParser _parser;
    private readonly ILearningRecordRepository _repository;
    private readonly ILogger<BatchImportService> _logger;

    public BatchImportService(
        IRecordParser parser,
        ILearningRecordRepository repository,
        ILogger<BatchImportService> logger)
    {
        _parser = parser;
        _repository = repository;
        _logger = logger;
    }

    public async Task<BatchImportResult> ImportAsync(BatchImportRequest request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        _logger.LogInformation(
            "開始批次匯入 - LangType: {LangType}, ContentLength: {ContentLength}",
            request.LangType,
            request.Content?.Length ?? 0);

        var result = new BatchImportResult();
        var parsedRecords = _parser.Parse(request.Content, request.LangType, request.DefaultEntryType).ToList();

        if (!parsedRecords.Any())
        {
            _logger.LogInformation("批次匯入內容為空或無可解析行");
            return result;
        }

        var existingRecords = await _repository.GetAllAsync(langType: request.LangType);
        var existingContents = new HashSet<string>(
            existingRecords.Select(r => r.Content),
            StringComparer.OrdinalIgnoreCase);

        var uniqueRecords = new List<ParsedRecord>();
        var seenContents = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var record in parsedRecords)
        {
            if (string.IsNullOrWhiteSpace(record.Content))
            {
                result.Failures.Add(BuildFailure(record, "解析結果為空"));
                continue;
            }

            if (string.IsNullOrWhiteSpace(record.Note))
            {
                result.Failures.Add(BuildFailure(record, "格式無法解析"));
                continue;
            }

            if (record.Content.Length > 500)
            {
                result.Failures.Add(BuildFailure(record, "Content 超過 500 字元"));
                continue;
            }

            if (record.Note.Length > 2000)
            {
                result.Failures.Add(BuildFailure(record, "Note 超過 2000 字元"));
                continue;
            }

            if (record.EntryType == EntryType.Phrase && record.PosTag.HasValue)
            {
                result.Failures.Add(BuildFailure(record, "Phrase 類型不允許詞性標記"));
                continue;
            }

            if (!seenContents.Add(record.Content))
            {
                result.Duplicates.Add(BuildDuplicate(record, "批次內重複"));
                continue;
            }

            uniqueRecords.Add(record);
        }

        foreach (var record in uniqueRecords)
        {
            if (existingContents.Contains(record.Content))
            {
                result.Duplicates.Add(BuildDuplicate(record, "資料庫已存在"));
                continue;
            }

            var now = DateTime.Now;
            var learningRecord = new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = request.LangType,
                EntryType = record.EntryType,
                Content = record.Content,
                PosTag = record.EntryType == EntryType.Phrase ? null : record.PosTag,
                Note = record.Note ?? string.Empty,
                CreatedDate = now,
                ModifiedDate = now
            };

            await _repository.AddAsync(learningRecord);
            result.CreatedRecords.Add(learningRecord);
        }

        result.SuccessCount = result.CreatedRecords.Count;
        result.DuplicateCount = result.Duplicates.Count;
        result.FailedCount = result.Failures.Count;

        _logger.LogInformation(
            "批次匯入完成 - Success: {Success}, Duplicate: {Duplicate}, Failed: {Failed}",
            result.SuccessCount,
            result.DuplicateCount,
            result.FailedCount);

        return result;
    }

    private static DuplicateItem BuildDuplicate(ParsedRecord record, string reason)
    {
        return new DuplicateItem
        {
            LineNumber = record.LineNumber,
            OriginalLine = record.OriginalLine,
            Reason = reason,
            ParsedContent = record.Content,
            ParsedNote = record.Note
        };
    }

    private static FailureItem BuildFailure(ParsedRecord record, string reason)
    {
        return new FailureItem
        {
            LineNumber = record.LineNumber,
            OriginalLine = record.OriginalLine,
            Reason = reason,
            ParsedContent = string.IsNullOrWhiteSpace(record.Content) ? null : record.Content,
            ParsedNote = record.Note
        };
    }
}
