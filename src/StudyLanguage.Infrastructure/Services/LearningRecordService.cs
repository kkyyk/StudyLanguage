using Microsoft.Extensions.Logging;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Models;

namespace StudyLanguage.Infrastructure.Services;

public class LearningRecordService : ILearningRecordService
{
    private readonly ILearningRecordRepository _repository;
    private readonly ILogger<LearningRecordService> _logger;

    public LearningRecordService(
        ILearningRecordRepository repository,
        ILogger<LearningRecordService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task CreateAsync(LearningRecord record)
    {
        // T075: US4 詞性驗證 - Phrase 類別不應該有詞性標籤
        ValidatePosTag(record);

        // T040: 記錄操作日誌
        _logger.LogInformation(
            "開始建立學習紀錄 - 語言: {LangType}, 類型: {EntryType}, 內容長度: {ContentLength}",
            record.LangType,
            record.EntryType,
            record.Content.Length);

        try
        {
            // 若 ID 為空，自動生成 GUID
            if (record.Id == Guid.Empty)
            {
                record.Id = Guid.NewGuid();
            }

            // 設定時間戳記
            var now = DateTime.UtcNow;
            record.CreatedDate = now;
            record.ModifiedDate = now;

            // 儲存至資料庫
            await _repository.AddAsync(record);

            _logger.LogInformation(
                "學習紀錄建立成功 - ID: {RecordId}, 內容: {Content}",
                record.Id,
                record.Content.Length > 50 ? record.Content.Substring(0, 50) + "..." : record.Content);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "學習紀錄建立失敗 - 語言: {LangType}, 類型: {EntryType}",
                record.LangType,
                record.EntryType);
            throw;
        }
    }

    public async Task<LearningRecord?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("查詢學習紀錄: Id={Id}", id);
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<LearningRecord>> GetAllAsync(DateTime? date = null)
    {
        if (date.HasValue)
        {
            _logger.LogInformation("查詢指定日期的學習紀錄: Date={Date}", date.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            _logger.LogInformation("查詢所有學習紀錄");
        }
        
        return await _repository.GetAllAsync(date);
    }

    public async Task UpdateAsync(LearningRecord record)
    {
        // T076: US4 詞性驗證 - Phrase 類別不應該有詞性標籤
        ValidatePosTag(record);

        _logger.LogInformation("開始更新學習紀錄: Id={Id}, Content={Content}",
            record.Id, record.Content);

        try
        {
            // 更新時間戳
            record.ModifiedDate = DateTime.UtcNow;
            
            await _repository.UpdateAsync(record);
            
            _logger.LogInformation("學習紀錄更新成功: Id={Id}", record.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "學習紀錄更新失敗: Id={Id}", record.Id);
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        _logger.LogInformation("開始刪除學習紀錄: Id={Id}", id);

        try
        {
            await _repository.DeleteAsync(id);
            _logger.LogInformation("學習紀錄刪除成功: Id={Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "學習紀錄刪除失敗: Id={Id}", id);
            throw;
        }
    }

    public async Task<bool> CheckDuplicateAsync(string content, int langType, Guid? excludeId = null)
    {
        _logger.LogInformation("檢查內容重複: Content={Content}, LangType={LangType}, ExcludeId={ExcludeId}",
            content, langType, excludeId);

        var existingRecord = await _repository.CheckDuplicateAsync(
            content,
            (LanguageType)langType,
            excludeId);

        var isDuplicate = existingRecord != null;

        _logger.LogInformation("重複檢查結果: IsDuplicate={IsDuplicate}, ExistingRecordId={ExistingRecordId}",
            isDuplicate, existingRecord?.Id);

        return isDuplicate;
    }

    public async Task<IEnumerable<DateTime>> GetRecordDatesAsync()
    {
        _logger.LogInformation("查詢所有有紀錄的日期");
        return await _repository.GetRecordDatesAsync();
    }

    public async Task<PagedResult<LearningRecord>> GetPagedAsync(
        string? langType = null,
        int? posTag = null,
        string? keyword = null,
        DateTime? date = null,
        int pageNumber = 1,
        int pageSize = 20)
    {
        _logger.LogInformation(
            "分頁查詢學習紀錄 - LangType: {LangType}, PosTag: {PosTag}, Keyword: {Keyword}, Date: {Date}, Page: {Page}/{PageSize}",
            langType ?? "全部",
            posTag.HasValue ? (posTag == -1 ? "無詞性/片語" : posTag.ToString()) : "全部",
            string.IsNullOrEmpty(keyword) ? "無" : keyword,
            date?.ToString("yyyy-MM-dd") ?? "無",
            pageNumber,
            pageSize);

        try
        {
            var result = await _repository.GetPagedAsync(
                langType,
                posTag,
                keyword,
                date,
                pageNumber,
                pageSize);

            _logger.LogInformation(
                "分頁查詢成功 - 總筆數: {TotalCount}, 當前頁: {PageNumber}/{TotalPages}, 項目數: {ItemCount}",
                result.TotalCount,
                result.PageNumber,
                result.TotalPages,
                result.ItemCount);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "分頁查詢失敗 - LangType: {LangType}, PosTag: {PosTag}, Page: {Page}",
                langType ?? "全部",
                posTag.HasValue ? posTag.ToString() : "全部",
                pageNumber);
            throw;
        }
    }

    /// <summary>
    /// T075/T076: US4 詞性驗證
    /// Phrase 類別不應該有詞性標籤（PosTag 必須為 null）
    /// Word 和 Grammar 類別可以選擇性設定詞性標籤
    /// </summary>
    private void ValidatePosTag(LearningRecord record)
    {
        if (record.EntryType == EntryType.Phrase && record.PosTag.HasValue)
        {
            _logger.LogWarning(
                "詞性驗證失敗 - Phrase 類別不應該有詞性標籤: EntryType={EntryType}, PosTag={PosTag}",
                record.EntryType, record.PosTag);

            throw new InvalidOperationException(
                "當類別為 Phrase（片語）時，PosTag 必須為 null。片語不需要指定詞性。");
        }
    }
}
