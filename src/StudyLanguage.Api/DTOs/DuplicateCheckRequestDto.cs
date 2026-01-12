using System.ComponentModel.DataAnnotations;

namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 去重檢查請求 DTO
/// </summary>
public class DuplicateCheckRequestDto
{
    /// <summary>
    /// 要檢查的內容
    /// </summary>
    [Required(ErrorMessage = "內容為必填")]
    [StringLength(500, ErrorMessage = "內容長度不可超過 500 字元")]
    public required string Content { get; set; }

    /// <summary>
    /// 語言類型 (0=EN, 1=JP)
    /// </summary>
    [Required(ErrorMessage = "語言類型為必填")]
    public int LangType { get; set; }

    /// <summary>
    /// 編輯模式時排除的記錄 ID（避免檢查自己）
    /// </summary>
    public Guid? ExcludeId { get; set; }
}
