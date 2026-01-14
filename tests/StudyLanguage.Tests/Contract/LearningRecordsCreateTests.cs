using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using StudyLanguage.Core.Enums;
using Xunit;

namespace StudyLanguage.Tests.Contract;

public class LearningRecordsCreateTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public LearningRecordsCreateTests(CustomWebApplicationFactory factory)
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

        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task POST_LearningRecords_ReturnsBadRequest_WithEmptyContent()
    {
        // Arrange
        var invalidRecord = new
        {
            LangType = (int)LanguageType.EN,
            EntryType = (int)EntryType.Word,
            Content = "",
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

    // TODO: Future enhancement - Add enum boundary validation tests
    // Currently ASP.NET Core accepts out-of-range enum values and treats them as default (0)
    // Consider adding custom validation attributes for stricter enum validation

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
