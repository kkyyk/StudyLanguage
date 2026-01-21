using StudyLanguage.Core.Enums;

namespace StudyLanguage.Core.Models;

/// <summary>
/// 解析後的單筆紀錄
/// </summary>
public class ParsedRecord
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
    /// 解析後的主體內容
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 解析後的詞性
    /// </summary>
    public PartOfSpeech? PosTag { get; set; }

    /// <summary>
    /// 解析後的備註
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// 條目類型
    /// </summary>
    public EntryType EntryType { get; set; }
}
