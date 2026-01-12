using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Interfaces;

namespace StudyLanguage.Infrastructure.Services;

public class LearningRecordService : ILearningRecordService
{
    private readonly ILearningRecordRepository _repository;

    public LearningRecordService(ILearningRecordRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(LearningRecord record)
    {
        // Generate ID if empty
        if (record.Id == Guid.Empty)
        {
            record.Id = Guid.NewGuid();
        }

        // Set timestamps
        var now = DateTime.UtcNow;
        record.CreatedDate = now;
        record.ModifiedDate = now;

        // Save to repository
        await _repository.AddAsync(record);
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
        throw new NotImplementedException("T046: CheckDuplicateAsync not implemented yet");
    }

    public async Task<IEnumerable<DateTime>> GetRecordDatesAsync()
    {
        throw new NotImplementedException("T061: GetRecordDatesAsync not implemented yet");
    }
}
