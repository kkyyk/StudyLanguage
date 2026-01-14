using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Infrastructure.Services;
using Xunit;

namespace StudyLanguage.Tests.Services;

public class LearningRecordServiceTests
{
    private readonly Mock<ILearningRecordRepository> _repositoryMock;
    private readonly Mock<ILogger<LearningRecordService>> _loggerMock;
    private readonly LearningRecordService _service;

    public LearningRecordServiceTests()
    {
        _repositoryMock = new Mock<ILearningRecordRepository>();
        _loggerMock = new Mock<ILogger<LearningRecordService>>();
        _service = new LearningRecordService(_repositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldSaveRecordCorrectly()
    {
        // Arrange
        var record = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "apple",
            PosTag = PartOfSpeech.Noun,
            Note = "A red fruit",
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync(record)
            .Verifiable();

        // Act
        await _service.CreateAsync(record);

        // Assert
        _repositoryMock.Verify(r => r.AddAsync(It.Is<LearningRecord>(lr =>
            lr.Content == "apple" &&
            lr.LangType == LanguageType.EN &&
            lr.EntryType == EntryType.Word &&
            lr.PosTag == PartOfSpeech.Noun
        )), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldSetCreatedDateAndModifiedDate()
    {
        // Arrange
        var record = new LearningRecord
        {
            LangType = LanguageType.JP,
            EntryType = EntryType.Phrase,
            Content = "こんにちは",
            Note = ""
        };

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync(record);

        // Act
        var beforeCreate = DateTime.UtcNow;
        await _service.CreateAsync(record);
        var afterCreate = DateTime.UtcNow;

        // Assert
        record.CreatedDate.Should().BeOnOrAfter(beforeCreate).And.BeOnOrBefore(afterCreate);
        record.ModifiedDate.Should().BeOnOrAfter(beforeCreate).And.BeOnOrBefore(afterCreate);
        record.CreatedDate.Should().Be(record.ModifiedDate);
    }

    [Fact]
    public async Task CreateAsync_ShouldGenerateNewGuid()
    {
        // Arrange
        var record = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Grammar,
            Content = "past simple",
            PosTag = PartOfSpeech.Verb,
            Note = ""
        };

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync(record);

        // Act
        await _service.CreateAsync(record);

        // Assert
        record.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CheckDuplicateAsync_ShouldReturnFalse_WhenContentIsUnique()
    {
        // Arrange
        var content = "unique_content";
        var langType = LanguageType.EN;

        _repositoryMock.Setup(r => r.CheckDuplicateAsync(content, langType, null))
            .ReturnsAsync((LearningRecord?)null);

        // Act
        var result = await _service.CheckDuplicateAsync(content, (int)langType, null);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task CheckDuplicateAsync_ShouldReturnTrue_WhenContentExists()
    {
        // Arrange
        var content = "existing_content";
        var langType = LanguageType.JP;
        var existingRecord = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = langType,
            EntryType = EntryType.Word,
            Content = content,
            CreatedDate = DateTime.UtcNow
        };

        _repositoryMock.Setup(r => r.CheckDuplicateAsync(content, langType, null))
            .ReturnsAsync(existingRecord);

        // Act
        var result = await _service.CheckDuplicateAsync(content, (int)langType, null);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CheckDuplicateAsync_ShouldBeCaseInsensitive()
    {
        // Arrange - Repository 應該處理不區分大小寫
        var content = "Apple";
        var langType = LanguageType.EN;
        var existingRecord = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = langType,
            EntryType = EntryType.Word,
            Content = "apple", // 小寫
            CreatedDate = DateTime.UtcNow
        };

        // Repository 的 CheckDuplicateAsync 應該不區分大小寫比對
        _repositoryMock.Setup(r => r.CheckDuplicateAsync(content, langType, null))
            .ReturnsAsync(existingRecord);

        // Act
        var result = await _service.CheckDuplicateAsync(content, (int)langType, null);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CheckDuplicateAsync_ShouldExcludeSelfWhenExcludeIdProvided()
    {
        // Arrange
        var content = "test_content";
        var langType = LanguageType.EN;
        var excludeId = Guid.NewGuid();

        // 當提供 excludeId 時，repository 不應該返回該筆記錄
        _repositoryMock.Setup(r => r.CheckDuplicateAsync(content, langType, excludeId))
            .ReturnsAsync((LearningRecord?)null);

        // Act
        var result = await _service.CheckDuplicateAsync(content, (int)langType, excludeId);

        // Assert
        result.Should().BeFalse();
    }

    #region US4 - PosTag Validation Tests

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenPhraseHasPosTag()
    {
        // Arrange - Phrase 類別不應該有詞性標籤
        var record = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Phrase,
            Content = "How are you?",
            PosTag = PartOfSpeech.Noun, // 錯誤：Phrase 不應該有 PosTag
            Note = "常用問候語"
        };

        // Act & Assert
        var act = () => _service.CreateAsync(record);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Phrase*PosTag*null*");
    }

    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenPhraseHasNullPosTag()
    {
        // Arrange - Phrase 類別的 PosTag 應該為 null
        var record = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Phrase,
            Content = "How are you?",
            PosTag = null, // 正確：Phrase 的 PosTag 為 null
            Note = "常用問候語"
        };

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync(record);

        // Act
        await _service.CreateAsync(record);

        // Assert
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<LearningRecord>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenWordHasPosTag()
    {
        // Arrange - Word 類別應該可以有詞性標籤
        var record = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "apple",
            PosTag = PartOfSpeech.Noun, // 正確：Word 可以有 PosTag
            Note = "水果"
        };

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync(record);

        // Act & Assert - 不應該拋出異常
        var act = () => _service.CreateAsync(record);
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenGrammarHasPosTag()
    {
        // Arrange - Grammar 類別應該可以有詞性標籤
        var record = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Grammar,
            Content = "past tense",
            PosTag = PartOfSpeech.Verb, // 正確：Grammar 可以有 PosTag
            Note = "過去式"
        };

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync(record);

        // Act & Assert - 不應該拋出異常
        var act = () => _service.CreateAsync(record);
        await act.Should().NotThrowAsync();
    }

    #endregion
}
