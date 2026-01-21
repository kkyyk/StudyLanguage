using StudyLanguage.Core.Enums;

namespace StudyLanguage.Core.Models;

/// <summary>
/// 批次匯入請求模型
/// </summary>
public class BatchImportRequest
{
    /// <summary>
    /// Markdown 格式的純文字內容
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 語言類型
    /// </summary>
    public LanguageType LangType { get; set; }

    /// <summary>
    /// 預設條目類型（無標題時使用）
    /// </summary>
    public EntryType? DefaultEntryType { get; set; }
}
