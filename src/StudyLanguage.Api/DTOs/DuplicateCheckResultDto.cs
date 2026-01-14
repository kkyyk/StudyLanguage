namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 去重檢查結果 DTO
/// </summary>
public class DuplicateCheckResultDto
{
    /// <summary>
    /// 是否為重複內容
    /// </summary>
    public bool IsDuplicate { get; set; }

    /// <summary>
    /// 若重複，返回現有記錄的建立日期
    /// </summary>
    public DateTime? ExistingRecordDate { get; set; }
}
