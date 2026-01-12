using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;

namespace StudyLanguage.Core.Interfaces;

/// <summary>
/// 學習紀錄 Repository 介面
/// </summary>
public interface ILearningRecordRepository
{
    /// <summary>
    /// 取得所有學習紀錄
    /// </summary>
    Task<IEnumerable<LearningRecord>> GetAllAsync(DateTime? date = null, LanguageType? langType = null, EntryType? entryType = null);

    /// <summary>
    /// 根據 ID 取得單筆紀錄
    /// </summary>
    Task<LearningRecord?> GetByIdAsync(Guid id);

    /// <summary>
    /// 新增學習紀錄
    /// </summary>
    Task<LearningRecord> AddAsync(LearningRecord record);

    /// <summary>
    /// 更新學習紀錄
    /// </summary>
    Task UpdateAsync(LearningRecord record);

    /// <summary>
    /// 刪除學習紀錄
    /// </summary>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// 檢查內容是否重複（不區分大小寫）
    /// </summary>
    Task<LearningRecord?> CheckDuplicateAsync(string content, LanguageType langType, Guid? excludeId = null);

    /// <summary>
    /// 取得有紀錄的日期列表
    /// </summary>
    Task<IEnumerable<DateTime>> GetRecordDatesAsync(LanguageType? langType = null);
}
