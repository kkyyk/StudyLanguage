using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Models;
using StudyLanguage.Infrastructure.Services;
using Xunit;

namespace StudyLanguage.Tests.Services;

public class BatchImportServiceTests
{
    private readonly Mock<IRecordParser> _parserMock;
    private readonly Mock<ILearningRecordRepository> _repositoryMock;
    private readonly Mock<ILogger<BatchImportService>> _loggerMock;
    private readonly BatchImportService _service;

    public BatchImportServiceTests()
    {
        _parserMock = new Mock<IRecordParser>();
        _repositoryMock = new Mock<ILearningRecordRepository>();
        _loggerMock = new Mock<ILogger<BatchImportService>>();
        _service = new BatchImportService(_parserMock.Object, _repositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Import_ShouldReturnSummary_WithSuccessDuplicateAndFailureCounts()
    {
        // Arrange
        var request = new BatchImportRequest
        {
            Content = "belly n. 肚子\napple n. 蘋果",
            LangType = LanguageType.EN
        };

        var parsed = new List<ParsedRecord>
        {
            new()
            {
                LineNumber = 1,
                OriginalLine = "belly n. 肚子",
                Content = "belly",
                PosTag = PartOfSpeech.Noun,
                Note = "肚子",
                EntryType = EntryType.Word
            },
            new()
            {
                LineNumber = 2,
                OriginalLine = "apple n. 蘋果",
                Content = "apple",
                PosTag = PartOfSpeech.Noun,
                Note = "蘋果",
                EntryType = EntryType.Word
            }
        };

        _parserMock.Setup(p => p.Parse(request.Content, request.LangType, request.DefaultEntryType))
            .Returns(parsed);

        _repositoryMock.Setup(r => r.GetAllAsync(null, request.LangType, null))
            .ReturnsAsync(new List<LearningRecord>());

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync((LearningRecord record) => record);

        // Act
        var result = await _service.ImportAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.SuccessCount.Should().Be(2);
        result.DuplicateCount.Should().Be(0);
        result.FailedCount.Should().Be(0);
    }

    [Fact]
    public async Task Import_ShouldDetectBatchDuplicates_FirstOccurrenceWins()
    {
        // Arrange
        var request = new BatchImportRequest
        {
            Content = "apple n. 蘋果\napple n. 蘋果",
            LangType = LanguageType.EN
        };

        var parsed = new List<ParsedRecord>
        {
            new()
            {
                LineNumber = 1,
                OriginalLine = "apple n. 蘋果",
                Content = "apple",
                PosTag = PartOfSpeech.Noun,
                Note = "蘋果",
                EntryType = EntryType.Word
            },
            new()
            {
                LineNumber = 2,
                OriginalLine = "apple n. 蘋果",
                Content = "apple",
                PosTag = PartOfSpeech.Noun,
                Note = "蘋果",
                EntryType = EntryType.Word
            }
        };

        _parserMock.Setup(p => p.Parse(request.Content, request.LangType, request.DefaultEntryType))
            .Returns(parsed);

        _repositoryMock.Setup(r => r.GetAllAsync(null, request.LangType, null))
            .ReturnsAsync(new List<LearningRecord>());

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<LearningRecord>()))
            .ReturnsAsync((LearningRecord record) => record);

        // Act
        var result = await _service.ImportAsync(request);

        // Assert
        result.SuccessCount.Should().Be(1);
        result.DuplicateCount.Should().Be(1);
        result.Duplicates.Should().ContainSingle(d => d.Reason == "批次內重複");
    }

    [Fact]
    public async Task Import_ShouldDetectDatabaseDuplicates_CaseInsensitive()
    {
        // Arrange
        var request = new BatchImportRequest
        {
            Content = "apple n. 蘋果",
            LangType = LanguageType.EN
        };

        var parsed = new List<ParsedRecord>
        {
            new()
            {
                LineNumber = 1,
                OriginalLine = "apple n. 蘋果",
                Content = "apple",
                PosTag = PartOfSpeech.Noun,
                Note = "蘋果",
                EntryType = EntryType.Word
            }
        };

        _parserMock.Setup(p => p.Parse(request.Content, request.LangType, request.DefaultEntryType))
            .Returns(parsed);

        _repositoryMock.Setup(r => r.GetAllAsync(null, request.LangType, null))
            .ReturnsAsync(new List<LearningRecord>
            {
                new()
                {
                    LangType = LanguageType.EN,
                    Content = "Apple"
                }
            });

        // Act
        var result = await _service.ImportAsync(request);

        // Assert
        result.SuccessCount.Should().Be(0);
        result.DuplicateCount.Should().Be(1);
        result.Duplicates.Should().ContainSingle(d => d.Reason == "資料庫已存在");
    }

    [Fact]
    public async Task Import_ShouldIncludeFailureDetails_WhenParsingInvalid()
    {
        // Arrange
        var request = new BatchImportRequest
        {
            Content = "invalid line",
            LangType = LanguageType.EN
        };

        var parsed = new List<ParsedRecord>
        {
            new()
            {
                LineNumber = 1,
                OriginalLine = "invalid line",
                Content = string.Empty,
                Note = null,
                EntryType = EntryType.Word
            }
        };

        _parserMock.Setup(p => p.Parse(request.Content, request.LangType, request.DefaultEntryType))
            .Returns(parsed);

        _repositoryMock.Setup(r => r.GetAllAsync(null, request.LangType, null))
            .ReturnsAsync(new List<LearningRecord>());

        // Act
        var result = await _service.ImportAsync(request);

        // Assert
        result.FailedCount.Should().Be(1);
        result.Failures.Should().ContainSingle(f =>
            f.LineNumber == 1 &&
            f.OriginalLine == "invalid line" &&
            f.Reason == "解析結果為空");
    }
}
