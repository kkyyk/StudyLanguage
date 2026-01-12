using StudyLanguage.Core.Enums;

namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 學習紀錄回應 DTO
/// </summary>
public class LearningRecordDto
{
    public Guid Id { get; set; }
    public LanguageType LangType { get; set; }
    public EntryType EntryType { get; set; }
    public string Content { get; set; } = string.Empty;
    public PartOfSpeech? PosTag { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}
