using StudyLanguage.Core.Entities;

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
}
