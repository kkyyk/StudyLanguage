using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Models;

namespace StudyLanguage.Core.Interfaces;

public interface ILearningRecordService
{
    Task CreateAsync(LearningRecord record);
    Task<LearningRecord?> GetByIdAsync(Guid id);
    Task<IEnumerable<LearningRecord>> GetAllAsync(DateTime? date = null);
    Task UpdateAsync(LearningRecord record);
    Task DeleteAsync(Guid id);
    Task<bool> CheckDuplicateAsync(string content, int langType, Guid? excludeId = null);
    Task<IEnumerable<DateTime>> GetRecordDatesAsync();

    /// <summary>
    /// 分頁查詢學習紀錄
    /// </summary>
    /// <param name="langType">語言類型篩選（null 表示全部）</param>
    /// <param name="posTag">詞性篩選（null 表示全部，-1 表示無詞性/片語）</param>
    /// <param name="keyword">關鍵字（模糊比對）</param>
    /// <param name="date">日期篩選</param>
    /// <param name="pageNumber">頁碼（1-based）</param>
    /// <param name="pageSize">每頁筆數</param>
    /// <returns>分頁結果</returns>
    Task<PagedResult<LearningRecord>> GetPagedAsync(
        string? langType = null,
        int? posTag = null,
        string? keyword = null,
        DateTime? date = null,
        int pageNumber = 1,
        int pageSize = 20);
}

