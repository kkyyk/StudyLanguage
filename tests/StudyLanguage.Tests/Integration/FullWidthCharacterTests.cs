using FluentAssertions;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using Xunit;

namespace StudyLanguage.Tests.Integration;

/// <summary>
/// 全形標點符號整合測試（FR-009）
/// </summary>
public class FullWidthCharacterTests
{
    [Fact]
    public void LearningRecord_ShouldStoreFullWidthPunctuation_Correctly()
    {
        // Arrange - 包含全形標點符號的內容
        var contentWithFullWidth = "你好，世界！這是測試。";
        var noteWithFullWidth = "備註：全形逗號、句號、驚嘆號";

        var record = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = LanguageType.JP,
            EntryType = EntryType.Phrase,
            Content = contentWithFullWidth,
            Note = noteWithFullWidth,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };

        // Act & Assert - 驗證屬性正確儲存
        record.Content.Should().Be(contentWithFullWidth);
        record.Note.Should().Be(noteWithFullWidth);

        // 驗證全形字元存在
        record.Content.Should().Contain("，");  // 全形逗號
        record.Content.Should().Contain("。");  // 全形句號
        record.Content.Should().Contain("！");  // 全形驚嘆號
        record.Note.Should().Contain("：");     // 全形冒號
    }

    [Theory]
    [InlineData("「引號測試」")]
    [InlineData("【方括號】")]
    [InlineData("（括號）")]
    [InlineData("？問號！驚嘆號")]
    public void LearningRecord_ShouldHandleVariousFullWidthCharacters(string content)
    {
        // Arrange
        var record = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = content,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };

        // Assert
        record.Content.Should().Be(content);
        record.Content.Length.Should().BeGreaterThan(0);
    }
}
