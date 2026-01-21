using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Models;

namespace StudyLanguage.Core.Interfaces;

/// <summary>
/// 批次匯入內容解析器
/// </summary>
public interface IRecordParser
{
    /// <summary>
    /// 解析批次匯入內容為結構化紀錄
    /// </summary>
    /// <param name="content">Markdown 純文字內容</param>
    /// <param name="langType">語言類型</param>
    /// <param name="defaultEntryType">預設條目類型（無標題時使用）</param>
    /// <returns>解析後的紀錄集合</returns>
    IEnumerable<ParsedRecord> Parse(string content, LanguageType langType, EntryType? defaultEntryType = null);
}
