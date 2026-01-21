using FluentAssertions;
using StudyLanguage.Core.Enums;
using Xunit;

namespace StudyLanguage.Tests.Services;

public class RecordParserTests
{
    [Fact]
    public void Parse_ShouldHandleWordLine_WithPosTag()
    {
        // Arrange
        var content = "belly n. 肚子";

        // Act
        // TODO: 使用 RecordParser 實作後替換
        var parsed = default(object);

        // Assert
        parsed.Should().NotBeNull("TODO: 實作 RecordParser 後，應解析出內容與詞性");
        Assert.True(false, "TODO: 實作 RecordParser 後，應解析出 content='belly', posTag=Noun, note='肚子'");
    }

    [Fact]
    public void Parse_ShouldHandlePhraseLine_WithoutPosTag()
    {
        // Arrange
        var content = "break the habit of ~ 戒掉~的習慣";

        // Act
        // TODO: 使用 RecordParser 實作後替換
        var parsed = default(object);

        // Assert
        parsed.Should().NotBeNull("TODO: 實作 RecordParser 後，應解析片語內容");
        Assert.True(false, "TODO: 實作 RecordParser 後，應解析出 content='break the habit of ~', posTag=null");
    }

    [Fact]
    public void Parse_ShouldHandleGrammarLine()
    {
        // Arrange
        var content = "used to + V. 以前(常常、習慣)做某事";

        // Act
        // TODO: 使用 RecordParser 實作後替換
        var parsed = default(object);

        // Assert
        parsed.Should().NotBeNull("TODO: 實作 RecordParser 後，應解析文法內容");
        Assert.True(false, "TODO: 實作 RecordParser 後，應解析出 content='used to + V.'");
    }

    [Fact]
    public void Parse_ShouldHandleFullWidthSpaces()
    {
        // Arrange
        var content = "たべる／食べる　V. 吃";

        // Act
        // TODO: 使用 RecordParser 實作後替換
        var parsed = default(object);

        // Assert
        parsed.Should().NotBeNull("TODO: 實作 RecordParser 後，應支援全形空格");
        Assert.True(false, "TODO: 實作 RecordParser 後，應正常解析日文內容");
    }
}
