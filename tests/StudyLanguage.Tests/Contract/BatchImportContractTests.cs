using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace StudyLanguage.Tests.Contract;

public class BatchImportContractTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public BatchImportContractTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_BatchImport_ReturnsOk_WithValidContent()
    {
        // Arrange
        var request = new
        {
            Content = "belly n. 肚子\napple n. 蘋果",
            LangType = 0,
            DefaultEntryType = 0
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords/batch-import", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK, "TODO: 實作批次匯入端點後應回 200");
    }

    [Fact]
    public async Task POST_BatchImport_ReturnsBadRequest_WhenContentIsEmpty()
    {
        // Arrange
        var request = new
        {
            Content = "",
            LangType = 0,
            DefaultEntryType = 0
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords/batch-import", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest, "TODO: 實作批次匯入端點後應回 400");
    }
}
