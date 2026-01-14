using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using StudyLanguage.Api.DTOs;
using StudyLanguage.Core.Enums;
using Xunit;

namespace StudyLanguage.Tests.Contract;

/// <summary>
/// US4: 詞性標籤驗證合約測試
/// 當類別為「片語」時，詞性標籤必須為 null
/// 當類別為「單字」或「文法」時，詞性標籤可選
/// </summary>
public class PosTagValidationTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public PosTagValidationTests()
    {
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task POST_CreateRecord_ShouldReturn400_WhenPhraseHasPosTag()
    {
        // Arrange - Phrase 類別不應該有詞性標籤
        var dto = new CreateLearningRecordDto
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Phrase,
            Content = "How are you?",
            PosTag = PartOfSpeech.Noun, // 錯誤：Phrase 不應該有 PosTag
            Note = "常用問候語"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("PosTag");
    }

    [Fact]
    public async Task POST_CreateRecord_ShouldReturn201_WhenPhraseHasNullPosTag()
    {
        // Arrange - Phrase 類別的 PosTag 應該為 null
        var dto = new CreateLearningRecordDto
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Phrase,
            Content = "Good morning!",
            PosTag = null, // 正確：Phrase 的 PosTag 為 null
            Note = "早安問候語"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task POST_CreateRecord_ShouldReturn201_WhenWordHasPosTag()
    {
        // Arrange - Word 類別可以有詞性標籤
        var dto = new CreateLearningRecordDto
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "beautiful",
            PosTag = PartOfSpeech.Adjective,
            Note = "形容詞"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task POST_CreateRecord_ShouldReturn201_WhenGrammarHasPosTag()
    {
        // Arrange - Grammar 類別可以有詞性標籤
        var dto = new CreateLearningRecordDto
        {
            LangType = LanguageType.JP,
            EntryType = EntryType.Grammar,
            Content = "て形",
            PosTag = PartOfSpeech.Verb,
            Note = "動詞連接形"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/learningrecords", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task PUT_UpdateRecord_ShouldReturn400_WhenPhraseHasPosTag()
    {
        // Arrange - 先建立一筆 Phrase 記錄
        var createDto = new CreateLearningRecordDto
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Phrase,
            Content = "See you later",
            PosTag = null,
            Note = "再見"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/learningrecords", createDto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<LearningRecordDto>();

        // 嘗試更新時加入 PosTag（錯誤）
        var updateDto = new UpdateLearningRecordDto
        {
            LangType = LanguageType.EN,
            EntryType = EntryType.Phrase,
            Content = "See you later!",
            PosTag = PartOfSpeech.Noun, // 錯誤：Phrase 不應該有 PosTag
            Note = "再見！"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/learningrecords/{created!.Id}", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
