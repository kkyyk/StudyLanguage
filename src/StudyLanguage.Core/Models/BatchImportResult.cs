using StudyLanguage.Core.Entities;

namespace StudyLanguage.Core.Models;

/// <summary>
/// 批次匯入結果摘要
/// </summary>
public class BatchImportResult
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
    public List<DuplicateItem> Duplicates { get; set; } = new();

    /// <summary>
    /// 失敗明細
    /// </summary>
    public List<FailureItem> Failures { get; set; } = new();

    /// <summary>
    /// 成功建立的紀錄
    /// </summary>
    public List<LearningRecord> CreatedRecords { get; set; } = new();
}

/// <summary>
/// 重複紀錄明細
/// </summary>
public class DuplicateItem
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
/// 失敗紀錄明細
/// </summary>
public class FailureItem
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
