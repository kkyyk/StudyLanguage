using StudyLanguage.Core.Enums;

namespace StudyLanguage.Core.Entities;

/// <summary>
/// 學習紀錄實體
/// </summary>
public class LearningRecord
{
    /// <summary>
    /// 唯一識別碼
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 語言類型
    /// </summary>
    public LanguageType LangType { get; set; }

    /// <summary>
    /// 紀錄類別
    /// </summary>
    public EntryType EntryType { get; set; }

    /// <summary>
    /// 主體內容（最大 500 字元）
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 詞性標籤（僅適用於 Word 和 Grammar）
    /// </summary>
    public PartOfSpeech? PosTag { get; set; }

    /// <summary>
    /// 備註說明（最大 2000 字元）
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// 建立日期（不可變）
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// 最後編輯時間
    /// </summary>
    public DateTime ModifiedDate { get; set; }
}
