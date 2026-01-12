using Microsoft.Extensions.Logging;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Enums;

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
        throw new NotImplementedException("T058: GetByIdAsync not implemented yet");
    }

    public async Task<IEnumerable<LearningRecord>> GetAllAsync(DateTime? date = null)
    {
        throw new NotImplementedException("T057: GetAllAsync not implemented yet");
    }

    public async Task UpdateAsync(LearningRecord record)
    {
        throw new NotImplementedException("T059: UpdateAsync not implemented yet");
    }

    public async Task DeleteAsync(Guid id)
    {
        throw new NotImplementedException("T060: DeleteAsync not implemented yet");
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
        throw new NotImplementedException("T061: GetRecordDatesAsync not implemented yet");
    }
}
