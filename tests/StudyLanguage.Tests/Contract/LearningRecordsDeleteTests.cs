using System.Net;
using FluentAssertions;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Entities;
using Xunit;

namespace StudyLanguage.Tests.Contract;

/// <summary>
/// T055: User Story 3 - 刪除學習紀錄測試
/// </summary>
public class LearningRecordsDeleteTests : IDisposable
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public LearningRecordsDeleteTests()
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
    public async Task DELETE_LearningRecord_Returns204_WhenDeleteSuccessful()
    {
        // Arrange
        var record = new LearningRecord
        {
            LangType = LanguageType.JP,
            EntryType = EntryType.Word,
            Content = "削除テスト",
            CreatedDate = DateTime.UtcNow
        };

        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            context.LearningRecords.Add(record);
            await context.SaveChangesAsync();
        }

        // Act
        var response = await _client.DeleteAsync($"/api/learningrecords/{record.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // 驗證資料庫中紀錄已刪除
        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            var deletedRecord = await context.LearningRecords.FindAsync(record.Id);
            deletedRecord.Should().BeNull();
        }
    }

    [Fact]
    public async Task DELETE_LearningRecord_ReturnsNotFound_WhenRecordDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.DeleteAsync($"/api/learningrecords/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_LearningRecord_RemovesOnlySpecifiedRecord()
    {
        // Arrange - 建立多筆紀錄
        var record1 = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "keep_this",
            CreatedDate = DateTime.UtcNow
        };

        var record2 = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "delete_this",
            CreatedDate = DateTime.UtcNow
        };

        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            context.LearningRecords.AddRange(record1, record2);
            await context.SaveChangesAsync();
        }

        // Act - 只刪除 record2
        var response = await _client.DeleteAsync($"/api/learningrecords/{record2.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            
            // record1 應該仍存在
            var remainingRecord = await context.LearningRecords.FindAsync(record1.Id);
            remainingRecord.Should().NotBeNull();
            remainingRecord!.Content.Should().Be("keep_this");

            // record2 應該已刪除
            var deletedRecord = await context.LearningRecords.FindAsync(record2.Id);
            deletedRecord.Should().BeNull();
        }
    }
}
