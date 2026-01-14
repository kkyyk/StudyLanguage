using System.ComponentModel.DataAnnotations;
using StudyLanguage.Core.Enums;

namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 建立學習紀錄請求 DTO
/// </summary>
public class CreateLearningRecordDto
{
    /// <summary>
    /// 語言類型 (0=EN, 1=JP)
    /// </summary>
    [Required(ErrorMessage = "語言類型為必填")]
    public LanguageType LangType { get; set; }

    /// <summary>
    /// 條目類型 (0=Word, 1=Phrase, 2=Grammar)
    /// </summary>
    [Required(ErrorMessage = "條目類型為必填")]
    public EntryType EntryType { get; set; }

    /// <summary>
    /// 學習內容（最多 500 字元）
    /// </summary>
    [Required(ErrorMessage = "內容為必填")]
    [StringLength(500, ErrorMessage = "內容不得超過 500 個字元")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 詞性標籤（僅 Word/Grammar 需要）
    /// </summary>
    public PartOfSpeech? PosTag { get; set; }

    /// <summary>
    /// 備註（最多 2000 字元）
    /// </summary>
    [StringLength(2000, ErrorMessage = "備註不得超過 2000 個字元")]
    public string? Note { get; set; }
}
