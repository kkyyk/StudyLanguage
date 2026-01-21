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
    private static readonly Regex PosTagPattern = new(
        @"\b(n\.|v\.|adj\.|adv\.|名詞|動詞|形容詞|副詞)\b",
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

            if (entryType == EntryType.Word)
            {
                posTag = ExtractPosTag(ref workingLine);
            }

            var splitIndex = IndexOfFirstChinese(workingLine);
            var contentPart = splitIndex >= 0 ? workingLine[..splitIndex] : workingLine;
            var notePart = splitIndex >= 0 ? workingLine[splitIndex..] : string.Empty;

            results.Add(new ParsedRecord
            {
                LineNumber = i + 1,
                OriginalLine = originalLine,
                Content = contentPart.Trim(),
                Note = string.IsNullOrWhiteSpace(notePart) ? null : notePart.Trim(),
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

    private static PartOfSpeech? ExtractPosTag(ref string line)
    {
        var match = PosTagPattern.Match(line);
        if (!match.Success)
        {
            return null;
        }

        var token = match.Value;
        if (!PosTagMap.TryGetValue(token, out var posTag))
        {
            return null;
        }

        line = line.Remove(match.Index, match.Length);
        line = NormalizeSpaces(line);
        return posTag;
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
