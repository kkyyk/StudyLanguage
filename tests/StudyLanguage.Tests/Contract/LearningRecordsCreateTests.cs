using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using StudyLanguage.Api;
using StudyLanguage.Core.Enums;
using Xunit;

namespace StudyLanguage.Tests.Contract;

public class LearningRecordsCreateTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public LearningRecordsCreateTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_LearningRecords_ReturnsCreated_WithValidData()
    {
        // Arrange
        var newRecord = new
        {
            LangType = (int)LanguageType.EN,
            EntryType = (int)EntryType.Word,
            Content = "apple",
            PosTag = (int)PartOfSpeech.Noun,
            Note = "A red fruit"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", newRecord);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var createdRecord = await response.Content.ReadFromJsonAsync<dynamic>();
        createdRecord.Should().NotBeNull();
    }

    [Theory]
    [InlineData("", (int)LanguageType.EN, (int)EntryType.Word)]
    [InlineData("a", -1, (int)EntryType.Word)]
    [InlineData("a", (int)LanguageType.EN, 999)]
    public async Task POST_LearningRecords_ReturnsBadRequest_WithInvalidData(
        string content, int langType, int entryType)
    {
        // Arrange
        var invalidRecord = new
        {
            LangType = langType,
            EntryType = entryType,
            Content = content,
            PosTag = (int?)null,
            Note = ""
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", invalidRecord);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var errorContent = await response.Content.ReadAsStringAsync();
        errorContent.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task POST_LearningRecords_ReturnsBadRequest_WhenContentExceeds500Characters()
    {
        // Arrange
        var newRecord = new
        {
            LangType = (int)LanguageType.EN,
            EntryType = (int)EntryType.Word,
            Content = new string('a', 501), // 501 characters
            PosTag = (int?)null,
            Note = ""
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", newRecord);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_LearningRecords_ReturnsBadRequest_WhenNoteExceeds2000Characters()
    {
        // Arrange
        var newRecord = new
        {
            LangType = (int)LanguageType.EN,
            EntryType = (int)EntryType.Word,
            Content = "test",
            PosTag = (int?)null,
            Note = new string('a', 2001) // 2001 characters
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", newRecord);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
