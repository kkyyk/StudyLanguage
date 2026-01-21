using FluentAssertions;
using Xunit;

namespace StudyLanguage.Tests.Services;

public class BatchImportServiceTests
{
    [Fact]
    public void Import_ShouldReturnSummary_WithSuccessDuplicateAndFailureCounts()
    {
        // Arrange
        // TODO: 建立 BatchImportService 後補齊測試資料

        // Act
        var result = default(object);

        // Assert
        result.Should().NotBeNull("TODO: 實作 BatchImportService 後，應回傳結果摘要");
        Assert.True(false, "TODO: 應回傳 success/duplicate/failed 數量與明細");
    }

    [Fact]
    public void Import_ShouldDetectBatchDuplicates_FirstOccurrenceWins()
    {
        // Arrange
        // TODO: 建立 BatchImportService 後補齊測試資料

        // Act
        var result = default(object);

        // Assert
        result.Should().NotBeNull("TODO: 實作 BatchImportService 後，應支援批次內重複檢測");
        Assert.True(false, "TODO: 批次內重複應標記為 duplicates");
    }

    [Fact]
    public void Import_ShouldDetectDatabaseDuplicates_CaseInsensitive()
    {
        // Arrange
        // TODO: 建立 BatchImportService 後補齊測試資料

        // Act
        var result = default(object);

        // Assert
        result.Should().NotBeNull("TODO: 實作 BatchImportService 後，應支援資料庫重複檢測");
        Assert.True(false, "TODO: 資料庫重複應標記為 duplicates");
    }
}
