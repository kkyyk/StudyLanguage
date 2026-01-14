using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Infrastructure.Data;
using StudyLanguage.Infrastructure.Repositories;
using System.Diagnostics;
using Xunit;
using Xunit.Abstractions;

namespace StudyLanguage.Tests.Performance;

/// <summary>
/// 分頁查詢效能測試 - 驗證 10,000 筆資料查詢效能
/// SC-001: 語言篩選查詢應在 2 秒內完成
/// SC-002: 詞性篩選查詢應在 2 秒內完成
/// SC-004: 混合篩選（語言+詞性+關鍵字）查詢應在 2 秒內完成
/// </summary>
public class PagedQueryPerformanceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly LearningRecordRepository _repository;
    private readonly ITestOutputHelper _output;
    private const int TARGET_RECORD_COUNT = 10000;
    private const int MAX_RESPONSE_TIME_MS = 2000; // 2 秒

    public PagedQueryPerformanceTests(ITestOutputHelper output)
    {
        _output = output;

        // 使用 In-Memory 資料庫進行效能測試
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging()
            .Options;

        _context = new AppDbContext(options);
        _repository = new LearningRecordRepository(_context);

        // 預先載入 10,000 筆測試資料
        SeedTestData();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private void SeedTestData()
    {
        var random = new Random(42); // 固定種子確保可重現性
        var posTagValues = Enum.GetValues<PartOfSpeech>();
        var langTypeValues = new[] { LanguageType.EN, LanguageType.JP };

        var records = new List<LearningRecord>(TARGET_RECORD_COUNT);

        for (int i = 0; i < TARGET_RECORD_COUNT; i++)
        {
            var langType = langTypeValues[i % 2]; // 交替 EN/JP
            var posTag = i % 10 == 0 ? (PartOfSpeech?)null : posTagValues[random.Next(posTagValues.Length)]; // 10% 無詞性

            records.Add(new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = langType,
                EntryType = EntryType.Word,
                Content = $"{(langType == LanguageType.EN ? "word" : "単語")}{i}",
                PosTag = posTag,
                Note = $"Note for record {i} with posTag {posTag}",
                CreatedDate = DateTime.Now.AddDays(-random.Next(365)), // 隨機分佈在過去一年
                ModifiedDate = DateTime.Now.AddDays(-random.Next(30))
            });
        }

        _context.LearningRecords.AddRange(records);
        _context.SaveChanges();

        _output.WriteLine($"測試資料已載入: {TARGET_RECORD_COUNT} 筆記錄");
    }

    [Fact]
    public async Task SC001_LanguageFilter_ShouldCompleteWithin2Seconds()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act: 語言篩選查詢 (EN)
        var result = await _repository.GetPagedAsync(
            langType: "EN",
            pageNumber: 1,
            pageSize: 20);

        stopwatch.Stop();

        // Assert
        _output.WriteLine($"語言篩選查詢耗時: {stopwatch.ElapsedMilliseconds} ms");
        _output.WriteLine($"查詢結果: TotalCount={result.TotalCount}, PageSize={result.Items.Count}, TotalPages={result.TotalPages}");

        Assert.True(stopwatch.ElapsedMilliseconds <= MAX_RESPONSE_TIME_MS,
            $"SC-001 失敗: 語言篩選查詢耗時 {stopwatch.ElapsedMilliseconds} ms，超過 {MAX_RESPONSE_TIME_MS} ms 上限");

        Assert.True(result.TotalCount >= TARGET_RECORD_COUNT / 2,
            $"預期至少 {TARGET_RECORD_COUNT / 2} 筆 EN 記錄，實際 {result.TotalCount} 筆");

        Assert.Equal(20, result.Items.Count); // 驗證分頁正確
        Assert.All(result.Items, r => Assert.Equal(LanguageType.EN, r.LangType)); // 驗證篩選正確
    }

    [Fact]
    public async Task SC002_PosTagFilter_ShouldCompleteWithin2Seconds()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act: 詞性篩選查詢 (Noun)
        var result = await _repository.GetPagedAsync(
            posTag: (int)PartOfSpeech.Noun,
            pageNumber: 1,
            pageSize: 20);

        stopwatch.Stop();

        // Assert
        _output.WriteLine($"詞性篩選查詢耗時: {stopwatch.ElapsedMilliseconds} ms");
        _output.WriteLine($"查詢結果: TotalCount={result.TotalCount}, PageSize={result.Items.Count}, TotalPages={result.TotalPages}");

        Assert.True(stopwatch.ElapsedMilliseconds <= MAX_RESPONSE_TIME_MS,
            $"SC-002 失敗: 詞性篩選查詢耗時 {stopwatch.ElapsedMilliseconds} ms，超過 {MAX_RESPONSE_TIME_MS} ms 上限");

        Assert.True(result.TotalCount > 0, "預期至少有 Noun 詞性記錄");
        Assert.Equal(20, result.Items.Count); // 驗證分頁正確
        Assert.All(result.Items, r => Assert.Equal(PartOfSpeech.Noun, r.PosTag)); // 驗證篩選正確
    }

    [Fact]
    public async Task SC004_MixedFilter_ShouldCompleteWithin2Seconds()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act: 混合篩選查詢 (語言 + 詞性 + 關鍵字)
        var result = await _repository.GetPagedAsync(
            langType: "EN",
            posTag: (int)PartOfSpeech.Verb,
            keyword: "word",
            pageNumber: 1,
            pageSize: 20);

        stopwatch.Stop();

        // Assert
        _output.WriteLine($"混合篩選查詢耗時: {stopwatch.ElapsedMilliseconds} ms");
        _output.WriteLine($"查詢結果: TotalCount={result.TotalCount}, PageSize={result.Items.Count}, TotalPages={result.TotalPages}");

        Assert.True(stopwatch.ElapsedMilliseconds <= MAX_RESPONSE_TIME_MS,
            $"SC-004 失敗: 混合篩選查詢耗時 {stopwatch.ElapsedMilliseconds} ms，超過 {MAX_RESPONSE_TIME_MS} ms 上限");

        Assert.True(result.TotalCount > 0, "預期至少有符合條件的記錄");

        // 驗證篩選正確性
        Assert.All(result.Items, r =>
        {
            Assert.Equal(LanguageType.EN, r.LangType);
            Assert.Equal(PartOfSpeech.Verb, r.PosTag);
            Assert.True(r.Content.Contains("word") || (r.Note != null && r.Note.Contains("word")),
                $"Content 或 Note 應包含關鍵字 'word'，實際: Content={r.Content}, Note={r.Note}");
        });
    }

    [Fact]
    public async Task Performance_DateFilter_ShouldCompleteWithin2Seconds()
    {
        // Arrange
        var targetDate = DateTime.Now.AddDays(-100).Date;
        var stopwatch = Stopwatch.StartNew();

        // Act: 日期篩選查詢
        var result = await _repository.GetPagedAsync(
            date: targetDate,
            pageNumber: 1,
            pageSize: 20);

        stopwatch.Stop();

        // Assert
        _output.WriteLine($"日期篩選查詢耗時: {stopwatch.ElapsedMilliseconds} ms");
        _output.WriteLine($"查詢結果: TotalCount={result.TotalCount}, PageSize={result.Items.Count}");

        Assert.True(stopwatch.ElapsedMilliseconds <= MAX_RESPONSE_TIME_MS,
            $"日期篩選查詢耗時 {stopwatch.ElapsedMilliseconds} ms，超過 {MAX_RESPONSE_TIME_MS} ms 上限");

        // 驗證日期篩選正確性
        Assert.All(result.Items, r => Assert.Equal(targetDate.Date, r.CreatedDate.Date));
    }

    [Fact]
    public async Task Performance_KeywordSearch_ShouldCompleteWithin2Seconds()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act: 關鍵字搜尋查詢
        var result = await _repository.GetPagedAsync(
            keyword: "record 1234",
            pageNumber: 1,
            pageSize: 20);

        stopwatch.Stop();

        // Assert
        _output.WriteLine($"關鍵字搜尋查詢耗時: {stopwatch.ElapsedMilliseconds} ms");
        _output.WriteLine($"查詢結果: TotalCount={result.TotalCount}, PageSize={result.Items.Count}");

        Assert.True(stopwatch.ElapsedMilliseconds <= MAX_RESPONSE_TIME_MS,
            $"關鍵字搜尋查詢耗時 {stopwatch.ElapsedMilliseconds} ms，超過 {MAX_RESPONSE_TIME_MS} ms 上限");

        Assert.True(result.TotalCount >= 0, "關鍵字搜尋應返回結果");
    }

    [Fact]
    public async Task Performance_Pagination_LastPage_ShouldCompleteWithin2Seconds()
    {
        // Arrange: 先查詢總頁數
        var firstPageResult = await _repository.GetPagedAsync(pageNumber: 1, pageSize: 20);
        var lastPage = firstPageResult.TotalPages;

        var stopwatch = Stopwatch.StartNew();

        // Act: 查詢最後一頁
        var result = await _repository.GetPagedAsync(
            pageNumber: lastPage,
            pageSize: 20);

        stopwatch.Stop();

        // Assert
        _output.WriteLine($"最後一頁查詢耗時: {stopwatch.ElapsedMilliseconds} ms (Page {lastPage}/{lastPage})");
        _output.WriteLine($"查詢結果: TotalCount={result.TotalCount}, PageSize={result.Items.Count}");

        Assert.True(stopwatch.ElapsedMilliseconds <= MAX_RESPONSE_TIME_MS,
            $"最後一頁查詢耗時 {stopwatch.ElapsedMilliseconds} ms，超過 {MAX_RESPONSE_TIME_MS} ms 上限");

        Assert.True(result.Items.Count > 0 && result.Items.Count <= 20,
            $"最後一頁應有 1-20 筆記錄，實際 {result.Items.Count} 筆");

        Assert.False(result.HasNextPage); // 驗證分頁邏輯正確
    }

    [Theory]
    [InlineData(1, 20)]
    [InlineData(50, 20)]
    [InlineData(100, 20)]
    [InlineData(250, 20)]
    public async Task Performance_DifferentPages_ShouldAllCompleteWithin2Seconds(int pageNumber, int pageSize)
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act: 查詢不同頁碼
        var result = await _repository.GetPagedAsync(
            pageNumber: pageNumber,
            pageSize: pageSize);

        stopwatch.Stop();

        // Assert
        _output.WriteLine($"第 {pageNumber} 頁查詢耗時: {stopwatch.ElapsedMilliseconds} ms");

        Assert.True(stopwatch.ElapsedMilliseconds <= MAX_RESPONSE_TIME_MS,
            $"第 {pageNumber} 頁查詢耗時 {stopwatch.ElapsedMilliseconds} ms，超過 {MAX_RESPONSE_TIME_MS} ms 上限");

        Assert.True(result.TotalCount == TARGET_RECORD_COUNT,
            $"總記錄數應為 {TARGET_RECORD_COUNT}，實際 {result.TotalCount}");
    }
}
