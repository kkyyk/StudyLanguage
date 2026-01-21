using StudyLanguage.Api.DTOs;

namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 批次匯入結果 DTO
/// </summary>
public class BatchImportResultDto
{
    /// <summary>
    /// 成功匯入筆數
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 重複筆數
    /// </summary>
    public int DuplicateCount { get; set; }

    /// <summary>
    /// 失敗筆數
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// 重複明細
    /// </summary>
    public List<DuplicateItemDto> Duplicates { get; set; } = new();

    /// <summary>
    /// 失敗明細
    /// </summary>
    public List<FailureItemDto> Failures { get; set; } = new();

    /// <summary>
    /// 成功建立的紀錄
    /// </summary>
    public List<LearningRecordDto> CreatedRecords { get; set; } = new();
}

/// <summary>
/// 重複明細 DTO
/// </summary>
public class DuplicateItemDto
{
    /// <summary>
    /// 原始行號（1-based）
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// 原始行文字
    /// </summary>
    public string OriginalLine { get; set; } = string.Empty;

    /// <summary>
    /// 重複原因
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// 解析後的 Content
    /// </summary>
    public string? ParsedContent { get; set; }

    /// <summary>
    /// 解析後的 Note
    /// </summary>
    public string? ParsedNote { get; set; }
}

/// <summary>
/// 失敗明細 DTO
/// </summary>
public class FailureItemDto
{
    /// <summary>
    /// 原始行號（1-based）
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// 原始行文字
    /// </summary>
    public string OriginalLine { get; set; } = string.Empty;

    /// <summary>
    /// 失敗原因
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// 解析後的 Content
    /// </summary>
    public string? ParsedContent { get; set; }

    /// <summary>
    /// 解析後的 Note
    /// </summary>
    public string? ParsedNote { get; set; }
}
