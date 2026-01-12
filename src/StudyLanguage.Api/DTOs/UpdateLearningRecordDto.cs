using System.ComponentModel.DataAnnotations;
using StudyLanguage.Core.Enums;

namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 更新學習紀錄請求 DTO
/// </summary>
public class UpdateLearningRecordDto
{
    /// <summary>
    /// 語言類型
    /// </summary>
    [Required(ErrorMessage = "語言類型為必填")]
    public LanguageType LangType { get; set; }

    /// <summary>
    /// 條目類型
    /// </summary>
    [Required(ErrorMessage = "條目類型為必填")]
    public EntryType EntryType { get; set; }

    /// <summary>
    /// 學習內容
    /// </summary>
    [Required(ErrorMessage = "內容為必填")]
    [StringLength(500, ErrorMessage = "內容長度不可超過 500 字元")]
    public required string Content { get; set; }

    /// <summary>
    /// 詞性標籤（選填）
    /// </summary>
    public PartOfSpeech? PosTag { get; set; }

    /// <summary>
    /// 備註（選填）
    /// </summary>
    [StringLength(2000, ErrorMessage = "備註長度不可超過 2000 字元")]
    public string? Note { get; set; }
}
