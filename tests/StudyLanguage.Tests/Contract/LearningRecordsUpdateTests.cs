using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Entities;
using Xunit;

namespace StudyLanguage.Tests.Contract;

/// <summary>
/// T054: User Story 3 - 更新學習紀錄測試
/// </summary>
public class LearningRecordsUpdateTests : IDisposable
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public LearningRecordsUpdateTests()
    {
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [Fact]
    public async Task PUT_LearningRecord_Returns200_WhenUpdateSuccessful()
    {
        // Arrange - 建立初始紀錄
        var record = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "old_content",
            PosTag = PartOfSpeech.Noun,
            Note = "Old note",
            CreatedDate = DateTime.UtcNow
        };

        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            context.LearningRecords.Add(record);
            await context.SaveChangesAsync();
        }

        // Act - 更新紀錄
        var updateDto = new
        {
            langType = (int)LanguageType.EN,
            entryType = (int)EntryType.Phrase,
            content = "updated_content",
            posTag = (int?)null, // Phrase 不需要詞性
            note = "Updated note"
        };

        var response = await _client.PutAsJsonAsync($"/api/learningrecords/{record.Id}", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // 驗證資料庫
        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            var updatedRecord = await context.LearningRecords.FindAsync(record.Id);
            updatedRecord.Should().NotBeNull();
            updatedRecord!.Content.Should().Be("updated_content");
            updatedRecord.EntryType.Should().Be(EntryType.Phrase);
            updatedRecord.PosTag.Should().BeNull();
            updatedRecord.Note.Should().Be("Updated note");
            updatedRecord.ModifiedDate.Should().BeAfter(record.CreatedDate);
        }
    }

    [Fact]
    public async Task PUT_LearningRecord_ReturnsNotFound_WhenRecordDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var updateDto = new
        {
            langType = (int)LanguageType.JP,
            entryType = (int)EntryType.Word,
            content = "test",
            posTag = (int?)PartOfSpeech.Verb,
            note = ""
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/learningrecords/{nonExistentId}", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PUT_LearningRecord_ReturnsBadRequest_WhenContentEmpty()
    {
        // Arrange
        var record = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "test",
            CreatedDate = DateTime.UtcNow
        };

        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            context.LearningRecords.Add(record);
            await context.SaveChangesAsync();
        }

        // Act - 空白內容
        var updateDto = new
        {
            langType = (int)LanguageType.EN,
            entryType = (int)EntryType.Word,
            content = "",
            posTag = (int?)PartOfSpeech.Noun,
            note = "test"
        };

        var response = await _client.PutAsJsonAsync($"/api/learningrecords/{record.Id}", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PUT_LearningRecord_ReturnsConflict_WhenDuplicateContent()
    {
        // Arrange - 建立兩筆紀錄
        var record1 = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "existing_content",
            CreatedDate = DateTime.UtcNow
        };

        var record2 = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "original_content",
            CreatedDate = DateTime.UtcNow
        };

        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            context.LearningRecords.AddRange(record1, record2);
            await context.SaveChangesAsync();
        }

        // Act - 嘗試將 record2 更新為與 record1 相同的內容
        var updateDto = new
        {
            langType = (int)LanguageType.EN,
            entryType = (int)EntryType.Word,
            content = "existing_content", // 與 record1 重複
            posTag = (int?)PartOfSpeech.Noun,
            note = ""
        };

        var response = await _client.PutAsJsonAsync($"/api/learningrecords/{record2.Id}", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}
