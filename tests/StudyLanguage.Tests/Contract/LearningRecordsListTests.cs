using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Entities;
using Xunit;

namespace StudyLanguage.Tests.Contract;

/// <summary>
/// T051-T053: User Story 3 - 歷史紀錄檢視 GET 端點測試
/// </summary>
public class LearningRecordsListTests : IDisposable
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public LearningRecordsListTests()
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
    public async Task GET_LearningRecords_ReturnsAllRecords_WhenNoDateFilter()
    {
        // Arrange - 建立測試資料
        var today = DateTime.UtcNow.Date;
        var yesterday = today.AddDays(-1);

        var record1 = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "apple",
            CreatedDate = today
        };

        var record2 = new LearningRecord
        {
            LangType = LanguageType.JP,
            EntryType = EntryType.Phrase,
            Content = "こんにちは",
            CreatedDate = yesterday
        };

        using var scope = _factory.CreateScope();
        var context = _factory.GetDbContext(scope);
        context.LearningRecords.AddRange(record1, record2);
        await context.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/learningrecords");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var records = await response.Content.ReadFromJsonAsync<List<LearningRecordDto>>();
        records.Should().NotBeNull();
        records.Should().HaveCount(2);
    }

    [Fact]
    public async Task GET_LearningRecords_ReturnsFilteredRecords_WhenDateProvided()
    {
        // Arrange
        var targetDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc);
        var otherDate = new DateTime(2024, 1, 16, 0, 0, 0, DateTimeKind.Utc);

        var record1 = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "banana",
            CreatedDate = targetDate
        };

        var record2 = new LearningRecord
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "cherry",
            CreatedDate = otherDate
        };

        using var scope = _factory.CreateScope();
        var context = _factory.GetDbContext(scope);
        context.LearningRecords.AddRange(record1, record2);
        await context.SaveChangesAsync();

        // Act
        var dateParam = targetDate.ToString("yyyy-MM-dd");
        var response = await _client.GetAsync($"/api/learningrecords?date={dateParam}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var records = await response.Content.ReadFromJsonAsync<List<LearningRecordDto>>();
        records.Should().NotBeNull();
        records.Should().HaveCount(1);
        records![0].Content.Should().Be("banana");
    }

    [Fact]
    public async Task GET_RecordDates_ReturnsDistinctDatesWithRecords()
    {
        // Arrange
        var date1 = new DateTime(2024, 2, 10, 8, 30, 0, DateTimeKind.Utc);
        var date2 = new DateTime(2024, 2, 10, 14, 20, 0, DateTimeKind.Utc); // 同一天
        var date3 = new DateTime(2024, 2, 11, 9, 0, 0, DateTimeKind.Utc);

        var records = new[]
        {
            new LearningRecord
            {
                LangType = LanguageType.EN,
                EntryType = EntryType.Word,
                Content = "test1",
                CreatedDate = date1
            },
            new LearningRecord
            {
                LangType = LanguageType.EN,
                EntryType = EntryType.Word,
                Content = "test2",
                CreatedDate = date2
            },
            new LearningRecord
            {
                LangType = LanguageType.JP,
                EntryType = EntryType.Phrase,
                Content = "テスト",
                CreatedDate = date3
            }
        };

        using var scope = _factory.CreateScope();
        var context = _factory.GetDbContext(scope);
        context.LearningRecords.AddRange(records);
        await context.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/learningrecords/dates");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dates = await response.Content.ReadFromJsonAsync<List<DateTime>>();
        dates.Should().NotBeNull();
        dates.Should().HaveCount(2); // 2024-02-10 與 2024-02-11
        dates.Should().Contain(d => d.Date == new DateTime(2024, 2, 10));
        dates.Should().Contain(d => d.Date == new DateTime(2024, 2, 11));
    }

    [Fact]
    public async Task GET_LearningRecordById_ReturnsRecord_WhenExists()
    {
        // Arrange
        var record = new LearningRecord
        {
            LangType = LanguageType.JP,
            EntryType = EntryType.Grammar,
            Content = "〜ている",
            PosTag = null,
            Note = "現在進行式",
            CreatedDate = DateTime.UtcNow
        };

        using (var scope = _factory.CreateScope())
        {
            var context = _factory.GetDbContext(scope);
            context.LearningRecords.Add(record);
            await context.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync($"/api/learningrecords/{record.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var returnedRecord = await response.Content.ReadFromJsonAsync<LearningRecordDto>();
        returnedRecord.Should().NotBeNull();
        returnedRecord!.Id.Should().Be(record.Id);
        returnedRecord.Content.Should().Be("〜ている");
        returnedRecord.Note.Should().Be("現在進行式");
    }

    [Fact]
    public async Task GET_LearningRecordById_ReturnsNotFound_WhenDoesNotExist()
    {
        // Act
        var nonExistentId = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/learningrecords/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

// 輔助 DTO 類別（與 API 回應對應）
public class LearningRecordDto
{
    public Guid Id { get; set; }
    public LanguageType LangType { get; set; }
    public EntryType EntryType { get; set; }
    public string Content { get; set; } = string.Empty;
    public PartOfSpeech? PosTag { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}
