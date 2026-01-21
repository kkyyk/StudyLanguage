using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using StudyLanguage.Api.DTOs;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using Xunit;

namespace StudyLanguage.Tests.Integration;

public class BatchImportIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public BatchImportIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _factory.ClearDatabase();
    }

    [Fact]
    public async Task BatchImport_ShouldImportEnglishWords()
    {
        // Arrange
        var request = new BatchImportRequestDto
        {
            Content = "belly n. 肚子\napple n. 蘋果",
            LangType = LanguageType.EN,
            DefaultEntryType = EntryType.Word
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords/batch-import", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<BatchImportResultDto>();
        result.Should().NotBeNull();
        result!.SuccessCount.Should().Be(2);
        result.DuplicateCount.Should().Be(0);
        result.FailedCount.Should().Be(0);
    }

    [Fact]
    public async Task BatchImport_ShouldHandleJapaneseFullWidthSpaces()
    {
        // Arrange
        var request = new BatchImportRequestDto
        {
            Content = "たべる／食べる　V. 吃\nのむ　v. 喝",
            LangType = LanguageType.JP,
            DefaultEntryType = EntryType.Word
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords/batch-import", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<BatchImportResultDto>();
        result.Should().NotBeNull();
        result!.SuccessCount.Should().Be(2);
    }

    [Fact]
    public async Task BatchImport_ShouldHandleMixedContent_WithHeadings()
    {
        // Arrange
        var request = new BatchImportRequestDto
        {
            Content = "## 單字\nbelly n. 肚子\n## 片語\nbreak the habit of ~ 戒掉~的習慣\n## 文法\nused to + V. 以前做某事",
            LangType = LanguageType.EN
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords/batch-import", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<BatchImportResultDto>();
        result.Should().NotBeNull();
        result!.SuccessCount.Should().Be(3);
        result.CreatedRecords.Should().Contain(r => r.EntryType == EntryType.Phrase);
        result.CreatedRecords.Should().Contain(r => r.EntryType == EntryType.Grammar);
    }

    [Fact]
    public async Task BatchImport_ShouldDetectBatchAndDatabaseDuplicates()
    {
        // Arrange
        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            context.LearningRecords.Add(new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.EN,
                EntryType = EntryType.Word,
                Content = "apple",
                PosTag = PartOfSpeech.Noun,
                Note = "蘋果",
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            });
            context.SaveChanges();
        }

        var request = new BatchImportRequestDto
        {
            Content = "apple n. 蘋果\napple n. 蘋果",
            LangType = LanguageType.EN,
            DefaultEntryType = EntryType.Word
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords/batch-import", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<BatchImportResultDto>();
        result.Should().NotBeNull();
        result!.SuccessCount.Should().Be(0);
        result.DuplicateCount.Should().Be(2);
        result.Duplicates.Should().Contain(d => d.Reason == "資料庫已存在");
        result.Duplicates.Should().Contain(d => d.Reason == "批次內重複");
    }
}
