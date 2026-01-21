using System.Text.RegularExpressions;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Models;

namespace StudyLanguage.Infrastructure.Services;

/// <summary>
/// 批次匯入內容解析器
/// </summary>
public class RecordParser : IRecordParser
{
    // 詞性標記正規表達式：匹配 n./v./adj./adv. 或中文詞性
    // 前方需要是空格或字串開頭，後方可以是空格、字串結尾、或中文字元
    private static readonly Regex PosTagPattern = new(
        @"(?<=^|\s)(n\.|v\.|adj\.|adv\.|名詞|動詞|形容詞|副詞)(?=\s|$|[\u4E00-\u9FFF\u3400-\u4DBF])",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex MultiSpacePattern = new(@"\s+", RegexOptions.Compiled);

    private static readonly Dictionary<string, PartOfSpeech> PosTagMap = new(StringComparer.OrdinalIgnoreCase)
    {
        { "n.", PartOfSpeech.Noun },
        { "名詞", PartOfSpeech.Noun },
        { "v.", PartOfSpeech.Verb },
        { "動詞", PartOfSpeech.Verb },
        { "adj.", PartOfSpeech.Adjective },
        { "形容詞", PartOfSpeech.Adjective },
        { "adv.", PartOfSpeech.Adverb },
        { "副詞", PartOfSpeech.Adverb }
    };

    public IEnumerable<ParsedRecord> Parse(string content, LanguageType langType, EntryType? defaultEntryType = null)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Enumerable.Empty<ParsedRecord>();
        }

        var results = new List<ParsedRecord>();
        var normalizedContent = content.Replace("\r\n", "\n").Replace("\r", "\n");
        var lines = normalizedContent.Split('\n');
        var currentEntryType = defaultEntryType ?? EntryType.Word;

        for (var i = 0; i < lines.Length; i++)
        {
            var originalLine = lines[i];
            var line = NormalizeSpaces(originalLine);

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.TrimStart().StartsWith("##", StringComparison.Ordinal))
            {
                var headingType = TryParseEntryType(line);
                if (headingType.HasValue)
                {
                    currentEntryType = headingType.Value;
                }
                continue;
            }

            var entryType = currentEntryType;
            var workingLine = line;
            PartOfSpeech? posTag = null;
            string contentPart;
            string notePart;

            if (entryType == EntryType.Word)
            {
                // 嘗試提取詞性標記，同時取得分割位置
                var (extractedPosTag, beforePosTag, afterPosTag) = ExtractPosTagWithParts(workingLine);
                posTag = extractedPosTag;
                
                if (posTag.HasValue)
                {
                    // 有詞性標記：詞性前為 Content，詞性後為 Note
                    contentPart = beforePosTag.Trim();
                    notePart = afterPosTag.Trim();
                }
                else
                {
                    // 無詞性標記：用第一個中文字元分割
                    var splitIndex = IndexOfFirstChinese(workingLine);
                    contentPart = splitIndex >= 0 ? workingLine[..splitIndex].Trim() : workingLine.Trim();
                    notePart = splitIndex >= 0 ? workingLine[splitIndex..].Trim() : string.Empty;
                }
            }
            else
            {
                // 非 Word 類型：用第一個中文字元分割
                var splitIndex = IndexOfFirstChinese(workingLine);
                contentPart = splitIndex >= 0 ? workingLine[..splitIndex].Trim() : workingLine.Trim();
                notePart = splitIndex >= 0 ? workingLine[splitIndex..].Trim() : string.Empty;
            }

            results.Add(new ParsedRecord
            {
                LineNumber = i + 1,
                OriginalLine = originalLine,
                Content = contentPart,
                Note = string.IsNullOrWhiteSpace(notePart) ? null : notePart,
                PosTag = posTag,
                EntryType = entryType
            });
        }

        return results;
    }

    private static string NormalizeSpaces(string input)
    {
        var normalized = input.Replace('　', ' ');
        normalized = MultiSpacePattern.Replace(normalized, " ");
        return normalized.Trim();
    }

    private static EntryType? TryParseEntryType(string line)
    {
        var title = line.TrimStart('#').Trim();
        var normalized = title.ToLowerInvariant();

        return normalized switch
        {
            "單字" or "word" or "words" => EntryType.Word,
            "片語" or "phrase" or "phrases" => EntryType.Phrase,
            "文法" or "grammar" or "句型" => EntryType.Grammar,
            _ => null
        };
    }

    /// <summary>
    /// 提取詞性標記，並回傳詞性前後的字串部分
    /// </summary>
    private static (PartOfSpeech? posTag, string beforePosTag, string afterPosTag) ExtractPosTagWithParts(string line)
    {
        var match = PosTagPattern.Match(line);
        if (!match.Success)
        {
            return (null, line, string.Empty);
        }

        var token = match.Value;
        if (!PosTagMap.TryGetValue(token, out var posTag))
        {
            return (null, line, string.Empty);
        }

        var beforePosTag = line[..match.Index];
        var afterPosTag = line[(match.Index + match.Length)..];
        
        return (posTag, beforePosTag, afterPosTag);
    }

    private static int IndexOfFirstChinese(string input)
    {
        for (var i = 0; i < input.Length; i++)
        {
            if (IsChinese(input[i]))
            {
                return i;
            }
        }
        return -1;
    }

    private static bool IsChinese(char c)
    {
        return (c >= '\u4E00' && c <= '\u9FFF') || (c >= '\u3400' && c <= '\u4DBF');
    }
}
