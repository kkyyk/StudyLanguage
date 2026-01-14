using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using StudyLanguage.Core.Enums;
using Xunit;

namespace StudyLanguage.Tests.Contract;

/// <summary>
/// 去重檢查合約測試
/// T041-T042: 測試 POST /api/learningrecords/check-duplicate 端點
/// </summary>
public class DuplicateCheckTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public DuplicateCheckTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_CheckDuplicate_ReturnsNotDuplicate_WhenContentIsUnique()
    {
        // Arrange
        var checkRequest = new
        {
            Content = "unique_content_123",
            LangType = (int)LanguageType.EN
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords/check-duplicate", checkRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<DuplicateCheckResult>();
        result.Should().NotBeNull();
        result!.IsDuplicate.Should().BeFalse();
        result.ExistingRecordDate.Should().BeNull();
    }

    [Fact]
    public async Task POST_CheckDuplicate_ReturnsDuplicate_WhenContentExists()
    {
        // Arrange - 先新增一筆紀錄
        var newRecord = new
        {
            LangType = (int)LanguageType.EN,
            EntryType = (int)EntryType.Word,
            Content = "duplicate_test",
            PosTag = (int?)null,
            Note = ""
        };
        await _client.PostAsJsonAsync("/api/learningrecords", newRecord);

        // Act - 檢查重複
        var checkRequest = new
        {
            Content = "duplicate_test",
            LangType = (int)LanguageType.EN
        };
        var response = await _client.PostAsJsonAsync("/api/learningrecords/check-duplicate", checkRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<DuplicateCheckResult>();
        result.Should().NotBeNull();
        result!.IsDuplicate.Should().BeTrue();
        result.ExistingRecordDate.Should().NotBeNull();
    }

    [Fact]
    public async Task POST_CheckDuplicate_IsCaseInsensitive()
    {
        // Arrange - 新增小寫紀錄
        var newRecord = new
        {
            LangType = (int)LanguageType.EN,
            EntryType = (int)EntryType.Word,
            Content = "apple",
            PosTag = (int?)null,
            Note = ""
        };
        await _client.PostAsJsonAsync("/api/learningrecords", newRecord);

        // Act - 檢查大寫版本
        var checkRequest = new
        {
            Content = "APPLE",
            LangType = (int)LanguageType.EN
        };
        var response = await _client.PostAsJsonAsync("/api/learningrecords/check-duplicate", checkRequest);

        // Assert - 應該檢測到重複（不區分大小寫）
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<DuplicateCheckResult>();
        result.Should().NotBeNull();
        result!.IsDuplicate.Should().BeTrue();
    }

    [Fact]
    public async Task POST_CheckDuplicate_ExcludesSelfWhenEditingWithExcludeId()
    {
        // Arrange - 新增一筆紀錄並取得 ID
        var newRecord = new
        {
            LangType = (int)LanguageType.JP,
            EntryType = (int)EntryType.Phrase,
            Content = "こんにちは",
            PosTag = (int?)null,
            Note = ""
        };
        var createResponse = await _client.PostAsJsonAsync("/api/learningrecords", newRecord);
        var createdRecord = await createResponse.Content.ReadFromJsonAsync<CreatedRecordResult>();

        // Act - 檢查重複，但排除自己（編輯模式）
        var checkRequest = new
        {
            Content = "こんにちは",
            LangType = (int)LanguageType.JP,
            ExcludeId = createdRecord!.Id
        };
        var response = await _client.PostAsJsonAsync("/api/learningrecords/check-duplicate", checkRequest);

        // Assert - 不應該檢測到重複（因為排除了自己）
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<DuplicateCheckResult>();
        result.Should().NotBeNull();
        result!.IsDuplicate.Should().BeFalse();
    }

    [Fact]
    public async Task POST_CheckDuplicate_DifferentLanguageNotDuplicate()
    {
        // Arrange - 新增英文紀錄
        var newRecord = new
        {
            LangType = (int)LanguageType.EN,
            EntryType = (int)EntryType.Word,
            Content = "test",
            PosTag = (int?)null,
            Note = ""
        };
        await _client.PostAsJsonAsync("/api/learningrecords", newRecord);

        // Act - 檢查相同內容但不同語言
        var checkRequest = new
        {
            Content = "test",
            LangType = (int)LanguageType.JP
        };
        var response = await _client.PostAsJsonAsync("/api/learningrecords/check-duplicate", checkRequest);

        // Assert - 不應該檢測到重複（不同語言）
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<DuplicateCheckResult>();
        result.Should().NotBeNull();
        result!.IsDuplicate.Should().BeFalse();
    }

    // 輔助類別用於反序列化
    private class DuplicateCheckResult
    {
        public bool IsDuplicate { get; set; }
        public DateTime? ExistingRecordDate { get; set; }
    }

    private class CreatedRecordResult
    {
        public Guid Id { get; set; }
    }
}
