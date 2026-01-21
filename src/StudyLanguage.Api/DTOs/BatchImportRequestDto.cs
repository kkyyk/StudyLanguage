using System.ComponentModel.DataAnnotations;
using StudyLanguage.Core.Enums;

namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 批次匯入請求 DTO
/// </summary>
public class BatchImportRequestDto
{
    /// <summary>
    /// Markdown 格式的純文字內容
    /// </summary>
    [Required(ErrorMessage = "Content 不可為空")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 語言類型 (0=EN, 1=JP)
    /// </summary>
    [Required(ErrorMessage = "語言類型為必填")]
    public LanguageType LangType { get; set; }

    /// <summary>
    /// 預設條目類型（無標題時使用）
    /// </summary>
    public EntryType? DefaultEntryType { get; set; }
}
