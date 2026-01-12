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
}
