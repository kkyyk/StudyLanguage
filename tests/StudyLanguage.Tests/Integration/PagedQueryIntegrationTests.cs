using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Infrastructure.Data;
using StudyLanguage.Infrastructure.Repositories;
using Xunit;

namespace StudyLanguage.Tests.Integration;

/// <summary>
/// 分頁查詢 Integration 測試 - 驗證即時資料一致性
/// US5: 驗證新增/更新/刪除後查詢結果立即反映變更 (無快取)
/// </summary>
public class PagedQueryIntegrationTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly LearningRecordRepository _repository;

    public PagedQueryIntegrationTests()
    {
        // 使用 In-Memory 資料庫模擬真實環境
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging()
            .Options;

        _context = new AppDbContext(options);
        _repository = new LearningRecordRepository(_context);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task GetPagedAsync_AfterAddNewRecord_ShouldReturnUpdatedResult()
    {
        // Arrange: 建立初始資料 (2 筆)
        var existingRecords = new[]
        {
            new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.EN,
                EntryType = EntryType.Word,
                Content = "apple",
                PosTag = PartOfSpeech.Noun,
                Note = "fruit",
                CreatedDate = DateTime.Now.AddDays(-1),
                ModifiedDate = DateTime.Now.AddDays(-1)
            },
            new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.EN,
                EntryType = EntryType.Word,
                Content = "run",
                PosTag = PartOfSpeech.Verb,
                Note = "action",
                CreatedDate = DateTime.Now.AddDays(-2),
                ModifiedDate = DateTime.Now.AddDays(-2)
            }
        };

        await _context.LearningRecords.AddRangeAsync(existingRecords);
        await _context.SaveChangesAsync();

        // Act 1: 查詢初始結果 (預期 2 筆)
        var resultBefore = await _repository.GetPagedAsync(langType: "EN", pageNumber: 1, pageSize: 20);

        // 新增一筆記錄
        var newRecord = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "banana",
            PosTag = PartOfSpeech.Noun,
            Note = "yellow fruit",
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now
        };

        await _context.LearningRecords.AddAsync(newRecord);
        await _context.SaveChangesAsync();

        // Act 2: 再次查詢 (預期 3 筆)
        var resultAfter = await _repository.GetPagedAsync(langType: "EN", pageNumber: 1, pageSize: 20);

        // Assert: 驗證即時資料一致性
        Assert.Equal(2, resultBefore.TotalCount); // 新增前 2 筆
        Assert.Equal(3, resultAfter.TotalCount);  // 新增後 3 筆
        Assert.Contains(resultAfter.Items, r => r.Content == "banana"); // 新記錄可查詢
    }

    [Fact]
    public async Task GetPagedAsync_AfterUpdateRecord_ShouldReturnUpdatedResult()
    {
        // Arrange: 建立初始資料
        var record = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "cat",
            PosTag = PartOfSpeech.Noun,
            Note = "animal",
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now
        };

        await _context.LearningRecords.AddAsync(record);
        await _context.SaveChangesAsync();

        // Act 1: 查詢初始結果
        var resultBefore = await _repository.GetPagedAsync(keyword: "animal", pageNumber: 1, pageSize: 20);

        // 更新 Note 欄位
        record.Note = "pet animal";
        record.ModifiedDate = DateTime.Now;
        _context.LearningRecords.Update(record);
        await _context.SaveChangesAsync();

        // Act 2: 使用新關鍵字查詢
        var resultAfterWithNewKeyword = await _repository.GetPagedAsync(keyword: "pet", pageNumber: 1, pageSize: 20);
        var resultAfterWithOldKeyword = await _repository.GetPagedAsync(keyword: "animal", pageNumber: 1, pageSize: 20);

        // Assert: 驗證更新後的資料可被新關鍵字查詢到
        Assert.Single(resultBefore.Items);
        Assert.Equal("animal", resultBefore.Items.First().Note);

        Assert.Single(resultAfterWithNewKeyword.Items); // 新關鍵字 "pet" 可查到
        Assert.Equal("pet animal", resultAfterWithNewKeyword.Items.First().Note);

        Assert.Single(resultAfterWithOldKeyword.Items); // 舊關鍵字 "animal" 仍可查到 (因為包含在 "pet animal")
    }

    [Fact]
    public async Task GetPagedAsync_AfterDeleteRecord_ShouldReturnUpdatedResult()
    {
        // Arrange: 建立初始資料 (3 筆)
        var records = new[]
        {
            new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.JP,
                EntryType = EntryType.Word,
                Content = "桜",
                PosTag = PartOfSpeech.Noun,
                Note = "cherry blossom",
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            },
            new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.JP,
                EntryType = EntryType.Word,
                Content = "花",
                PosTag = PartOfSpeech.Noun,
                Note = "flower",
                CreatedDate = DateTime.Now.AddHours(-1),
                ModifiedDate = DateTime.Now.AddHours(-1)
            },
            new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.JP,
                EntryType = EntryType.Word,
                Content = "木",
                PosTag = PartOfSpeech.Noun,
                Note = "tree",
                CreatedDate = DateTime.Now.AddHours(-2),
                ModifiedDate = DateTime.Now.AddHours(-2)
            }
        };

        await _context.LearningRecords.AddRangeAsync(records);
        await _context.SaveChangesAsync();

        // Act 1: 查詢初始結果 (預期 3 筆)
        var resultBefore = await _repository.GetPagedAsync(langType: "JP", pageNumber: 1, pageSize: 20);

        // 刪除一筆記錄
        var recordToDelete = records[1];
        _context.LearningRecords.Remove(recordToDelete);
        await _context.SaveChangesAsync();

        // Act 2: 再次查詢 (預期 2 筆)
        var resultAfter = await _repository.GetPagedAsync(langType: "JP", pageNumber: 1, pageSize: 20);

        // Assert: 驗證刪除後資料立即更新
        Assert.Equal(3, resultBefore.TotalCount); // 刪除前 3 筆
        Assert.Equal(2, resultAfter.TotalCount);  // 刪除後 2 筆
        Assert.DoesNotContain(resultAfter.Items, r => r.Content == "花"); // 已刪除的記錄不存在
        Assert.Contains(resultAfter.Items, r => r.Content == "桜"); // 其他記錄仍存在
        Assert.Contains(resultAfter.Items, r => r.Content == "木");
    }

    [Fact]
    public async Task GetPagedAsync_WithConcurrentOperations_ShouldReturnConsistentResult()
    {
        // Arrange: 建立初始資料
        var records = Enumerable.Range(1, 5).Select(i => new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = $"word{i}",
            PosTag = PartOfSpeech.Noun,
            Note = $"note{i}",
            CreatedDate = DateTime.Now.AddMinutes(-i),
            ModifiedDate = DateTime.Now.AddMinutes(-i)
        }).ToArray();

        await _context.LearningRecords.AddRangeAsync(records);
        await _context.SaveChangesAsync();

        // Act: 模擬並發操作 (查詢 + 新增 + 查詢)
        var result1 = await _repository.GetPagedAsync(langType: "EN", pageNumber: 1, pageSize: 20);

        // 並發新增 2 筆
        var newRecords = new[]
        {
            new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.EN,
                EntryType = EntryType.Word,
                Content = "concurrent1",
                PosTag = PartOfSpeech.Verb,
                Note = "test",
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            },
            new LearningRecord
            {
                Id = Guid.NewGuid(),
                LangType = LanguageType.EN,
                EntryType = EntryType.Word,
                Content = "concurrent2",
                PosTag = PartOfSpeech.Verb,
                Note = "test",
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            }
        };

        await _context.LearningRecords.AddRangeAsync(newRecords);
        await _context.SaveChangesAsync();

        var result2 = await _repository.GetPagedAsync(langType: "EN", pageNumber: 1, pageSize: 20);

        // Assert: 驗證並發操作後資料一致性
        Assert.Equal(5, result1.TotalCount); // 第一次查詢 5 筆
        Assert.Equal(7, result2.TotalCount); // 新增後 7 筆
        Assert.Contains(result2.Items, r => r.Content == "concurrent1");
        Assert.Contains(result2.Items, r => r.Content == "concurrent2");
    }

    [Fact]
    public async Task GetPagedAsync_AfterUpdatePosTag_FilterResultShouldChange()
    {
        // Arrange: 建立詞性為 Noun 的記錄
        var record = new LearningRecord
        {
            Id = Guid.NewGuid(),
            LangType = LanguageType.EN,
            EntryType = EntryType.Word,
            Content = "fast",
            PosTag = PartOfSpeech.Noun,
            Note = "speed",
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now
        };

        await _context.LearningRecords.AddAsync(record);
        await _context.SaveChangesAsync();

        // Act 1: 使用 PosTag=Noun 篩選 (預期 1 筆)
        var resultAsNoun = await _repository.GetPagedAsync(posTag: (int)PartOfSpeech.Noun, pageNumber: 1, pageSize: 20);

        // 更新 PosTag 為 Adjective
        record.PosTag = PartOfSpeech.Adjective;
        record.ModifiedDate = DateTime.Now;
        _context.LearningRecords.Update(record);
        await _context.SaveChangesAsync();

        // Act 2: 再次使用不同 PosTag 篩選
        var resultAsNounAfterUpdate = await _repository.GetPagedAsync(posTag: (int)PartOfSpeech.Noun, pageNumber: 1, pageSize: 20);
        var resultAsAdjective = await _repository.GetPagedAsync(posTag: (int)PartOfSpeech.Adjective, pageNumber: 1, pageSize: 20);

        // Assert: 驗證 PosTag 更新後篩選結果改變
        Assert.Single(resultAsNoun.Items); // 更新前作為 Noun 可查到

        Assert.Empty(resultAsNounAfterUpdate.Items); // 更新後作為 Noun 查不到
        Assert.Single(resultAsAdjective.Items);      // 更新後作為 Adjective 可查到
        Assert.Equal("fast", resultAsAdjective.Items.First().Content);
    }
}
