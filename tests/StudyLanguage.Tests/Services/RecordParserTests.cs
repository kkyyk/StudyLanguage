using FluentAssertions;
using System.Linq;
using StudyLanguage.Core.Enums;
using StudyLanguage.Infrastructure.Services;
using Xunit;

namespace StudyLanguage.Tests.Services;

public class RecordParserTests
{
    [Fact]
    public void Parse_ShouldHandleWordLine_WithPosTag()
    {
        // Arrange
        var parser = new RecordParser();
        var content = "belly n. 肚子";

        // Act
        var parsed = parser.Parse(content, LanguageType.EN, EntryType.Word).ToList();

        // Assert
        parsed.Should().HaveCount(1);
        parsed[0].Content.Should().Be("belly");
        parsed[0].PosTag.Should().Be(PartOfSpeech.Noun);
        parsed[0].Note.Should().Be("肚子");
    }

    [Fact]
    public void Parse_ShouldHandlePhraseLine_WithoutPosTag()
    {
        // Arrange
        var parser = new RecordParser();
        var content = "break the habit of ~ 戒掉~的習慣";

        // Act
        var parsed = parser.Parse(content, LanguageType.EN, EntryType.Phrase).ToList();

        // Assert
        parsed.Should().HaveCount(1);
        parsed[0].Content.Should().Be("break the habit of ~");
        parsed[0].PosTag.Should().BeNull();
        parsed[0].Note.Should().Be("戒掉~的習慣");
    }

    [Fact]
    public void Parse_ShouldHandleGrammarLine()
    {
        // Arrange
        var parser = new RecordParser();
        var content = "used to + V. 以前(常常、習慣)做某事";

        // Act
        var parsed = parser.Parse(content, LanguageType.EN, EntryType.Grammar).ToList();

        // Assert
        parsed.Should().HaveCount(1);
        parsed[0].Content.Should().Be("used to + V.");
        parsed[0].PosTag.Should().BeNull();
        parsed[0].Note.Should().Be("以前(常常、習慣)做某事");
    }

    [Fact]
    public void Parse_ShouldHandleFullWidthSpaces()
    {
        // Arrange
        var parser = new RecordParser();
        var content = "たべる／食べる　V. 吃";

        // Act
        var parsed = parser.Parse(content, LanguageType.JP, EntryType.Word).ToList();

        // Assert
        parsed.Should().HaveCount(1);
        parsed[0].Content.Should().Be("たべる／食べる");
        parsed[0].PosTag.Should().Be(PartOfSpeech.Verb);
        parsed[0].Note.Should().Be("吃");
    }

    [Fact]
    public void Parse_ShouldDetectPhraseHeading_AndSetEntryType()
    {
        // Arrange
        var parser = new RecordParser();
        var content = "## 片語\nbreak the habit of ~ 戒掉~的習慣";

        // Act
        var parsed = parser.Parse(content, LanguageType.EN, EntryType.Word).ToList();

        // Assert
        parsed.Should().HaveCount(1);
        parsed[0].EntryType.Should().Be(EntryType.Phrase);
        parsed[0].PosTag.Should().BeNull();
        parsed[0].Content.Should().Be("break the habit of ~");
    }

    [Fact]
    public void Parse_ShouldDetectGrammarHeading_AndSetEntryType()
    {
        // Arrange
        var parser = new RecordParser();
        var content = "## 文法\nused to + V. 以前做某事";

        // Act
        var parsed = parser.Parse(content, LanguageType.EN, EntryType.Word).ToList();

        // Assert
        parsed.Should().HaveCount(1);
        parsed[0].EntryType.Should().Be(EntryType.Grammar);
        parsed[0].Content.Should().Be("used to + V.");
        parsed[0].Note.Should().Be("以前做某事");
    }

    [Fact]
    public void Parse_ShouldHandlePosTagDirectlyBeforeChinese()
    {
        // Arrange - 詞性標記 "n." 直接接中文字元，無空格
        var parser = new RecordParser();
        var content = "basketball n. 籃球";

        // Act
        var parsed = parser.Parse(content, LanguageType.EN, EntryType.Word).ToList();

        // Assert
        parsed.Should().HaveCount(1);
        parsed[0].Content.Should().Be("basketball");
        parsed[0].PosTag.Should().Be(PartOfSpeech.Noun);
        parsed[0].Note.Should().Be("籃球");
    }
}
