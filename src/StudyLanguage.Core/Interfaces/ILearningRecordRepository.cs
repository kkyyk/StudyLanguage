using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Models;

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
    /// 分頁查詢學習紀錄
    /// </summary>
    /// <param name="langType">語言類型篩選（null 表示全部）</param>
    /// <param name="posTag">詞性篩選（null 表示全部，-1 表示無詞性/片語）</param>
    /// <param name="keyword">關鍵字（模糊比對 Content 或 Note）</param>
    /// <param name="date">日期篩選</param>
    /// <param name="pageNumber">頁碼（1-based）</param>
    /// <param name="pageSize">每頁筆數</param>
    /// <returns>分頁結果包含匹配的紀錄與元數據</returns>
    Task<PagedResult<LearningRecord>> GetPagedAsync(
        string? langType = null,
        int? posTag = null,
        string? keyword = null,
        DateTime? date = null,
        int pageNumber = 1,
        int pageSize = 20);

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
