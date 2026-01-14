using Moq;
using Xunit;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Models;
using StudyLanguage.Infrastructure.Services;
using Microsoft.Extensions.Logging;

namespace StudyLanguage.Tests.Unit
{
    /// <summary>
    /// LearningRecordService 分頁查詢邏輯單元測試
    /// 驗證 Service 層的篩選與分頁委派邏輯
    /// </summary>
    public class LearningRecordServicePagedTests
    {
        private readonly Mock<ILearningRecordRepository> _mockRepository;
        private readonly Mock<ILogger<LearningRecordService>> _mockLogger;
        private readonly LearningRecordService _service;

        public LearningRecordServicePagedTests()
        {
            _mockRepository = new Mock<ILearningRecordRepository>();
            _mockLogger = new Mock<ILogger<LearningRecordService>>();
            _service = new LearningRecordService(_mockRepository.Object, _mockLogger.Object);
        }

        #region US1: 語言篩選

        [Fact]
        [Trait("Story", "US1")]
        [Trait("Feature", "Language Filter")]
        public async Task GetPagedAsync_WithLanguageFilter_ShouldDelegateToRepository()
        {
            // Arrange
            var testRecords = new List<LearningRecord>
            {
                new() { Id = Guid.NewGuid(), LangType = LanguageType.EN, Content = "apple", CreatedDate = DateTime.UtcNow }
            };
            var pagedResult = new PagedResult<LearningRecord>(testRecords, 1, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync("EN", null, null, null, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync(langType: "EN");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Items);
            Assert.Equal("apple", result.Items[0].Content);
            _mockRepository.Verify(
                r => r.GetPagedAsync("EN", null, null, null, 1, 20),
                Times.Once);
        }

        [Fact]
        [Trait("Story", "US1")]
        [Trait("Feature", "Language Filter")]
        public async Task GetPagedAsync_WithoutLanguageFilter_ShouldPassNullToRepository()
        {
            // Arrange
            var pagedResult = new PagedResult<LearningRecord>(new List<LearningRecord>(), 0, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, null, null, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync();

            // Assert
            Assert.NotNull(result);
            _mockRepository.Verify(
                r => r.GetPagedAsync(null, null, null, null, 1, 20),
                Times.Once);
        }

        #endregion

        #region US2: 分頁功能

        [Theory]
        [InlineData(1, 20)]
        [InlineData(2, 30)]
        [InlineData(3, 50)]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public async Task GetPagedAsync_WithPaginationParams_ShouldDelegateCorrectly(
            int pageNumber, int pageSize)
        {
            // Arrange
            var pagedResult = new PagedResult<LearningRecord>(new List<LearningRecord>(), 100, pageNumber, pageSize);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, null, null, pageNumber, pageSize))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync(pageNumber: pageNumber, pageSize: pageSize);

            // Assert
            Assert.Equal(pageNumber, result.PageNumber);
            Assert.Equal(pageSize, result.PageSize);
            _mockRepository.Verify(
                r => r.GetPagedAsync(null, null, null, null, pageNumber, pageSize),
                Times.Once);
        }

        [Fact]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public async Task GetPagedAsync_MultiplePages_ShouldCalculateCorrectMetadata()
        {
            // Arrange: 100 items, 20 per page, page 2
            var pageItems = Enumerable.Range(21, 20)
                .Select(i => new LearningRecord { Id = Guid.NewGuid(), Content = $"Record {i}" })
                .ToList();

            var pagedResult = new PagedResult<LearningRecord>(pageItems, 100, 2, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, null, null, 2, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync(pageNumber: 2, pageSize: 20);

            // Assert
            Assert.Equal(100, result.TotalCount);
            Assert.Equal(5, result.TotalPages);
            Assert.Equal(2, result.PageNumber);
            Assert.True(result.HasPreviousPage);
            Assert.True(result.HasNextPage);
            Assert.Equal(21, result.StartIndex);
            Assert.Equal(40, result.EndIndex);
        }

        #endregion

        #region US3: 關鍵字搜尋

        [Fact]
        [Trait("Story", "US3")]
        [Trait("Feature", "Keyword Search")]
        public async Task GetPagedAsync_WithKeyword_ShouldDelegateToRepository()
        {
            // Arrange
            var testRecords = new List<LearningRecord>
            {
                new() { Id = Guid.NewGuid(), Content = "apple is red", Note = "fruit" }
            };
            var pagedResult = new PagedResult<LearningRecord>(testRecords, 1, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, "apple", null, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync(keyword: "apple");

            // Assert
            Assert.Single(result.Items);
            Assert.Contains("apple", result.Items[0].Content);
            _mockRepository.Verify(
                r => r.GetPagedAsync(null, null, "apple", null, 1, 20),
                Times.Once);
        }

        [Fact]
        [Trait("Story", "US3")]
        [Trait("Feature", "Keyword Search")]
        public async Task GetPagedAsync_WithoutKeyword_ShouldPassNullToRepository()
        {
            // Arrange
            var pagedResult = new PagedResult<LearningRecord>(new List<LearningRecord>(), 0, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, null, null, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync();

            // Assert
            _mockRepository.Verify(
                r => r.GetPagedAsync(null, null, null, null, 1, 20),
                Times.Once);
        }

        #endregion

        #region US4: 詞性篩選

        [Theory]
        [InlineData(0)]   // Noun
        [InlineData(1)]   // Verb
        [InlineData(2)]   // Adjective
        [InlineData(3)]   // Adverb
        [InlineData(-1)]  // No PosTag (Phrase)
        [Trait("Story", "US4")]
        [Trait("Feature", "PosTag Filter")]
        public async Task GetPagedAsync_WithPosTag_ShouldDelegateToRepository(int posTag)
        {
            // Arrange
            var testRecords = new List<LearningRecord>();
            var pagedResult = new PagedResult<LearningRecord>(testRecords, 0, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, posTag, null, null, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync(posTag: posTag);

            // Assert
            _mockRepository.Verify(
                r => r.GetPagedAsync(null, posTag, null, null, 1, 20),
                Times.Once);
        }

        [Fact]
        [Trait("Story", "US4")]
        [Trait("Feature", "PosTag Filter")]
        public async Task GetPagedAsync_WithoutPosTag_ShouldPassNullToRepository()
        {
            // Arrange
            var pagedResult = new PagedResult<LearningRecord>(new List<LearningRecord>(), 0, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, null, null, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync();

            // Assert
            _mockRepository.Verify(
                r => r.GetPagedAsync(null, null, null, null, 1, 20),
                Times.Once);
        }

        #endregion

        #region US5: 即時資料無快取

        [Fact]
        [Trait("Story", "US5")]
        [Trait("Feature", "Real-time Data")]
        public async Task GetPagedAsync_WithDateFilter_ShouldDelegateToRepository()
        {
            // Arrange
            var testDate = new DateTime(2026, 1, 14);
            var testRecords = new List<LearningRecord>
            {
                new() { Id = Guid.NewGuid(), Content = "Today's record", CreatedDate = testDate }
            };
            var pagedResult = new PagedResult<LearningRecord>(testRecords, 1, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, null, testDate, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync(date: testDate);

            // Assert
            Assert.Single(result.Items);
            _mockRepository.Verify(
                r => r.GetPagedAsync(null, null, null, testDate, 1, 20),
                Times.Once);
        }

        [Fact]
        [Trait("Story", "US5")]
        [Trait("Feature", "Real-time Data")]
        public async Task GetPagedAsync_MultipleCallsSameQuery_ShouldAlwaysCallRepository()
        {
            // Arrange
            var pagedResult1 = new PagedResult<LearningRecord>(
                new List<LearningRecord> { new() { Id = Guid.NewGuid(), Content = "Record 1" } },
                1, 1, 20);
            
            var pagedResult2 = new PagedResult<LearningRecord>(
                new List<LearningRecord> 
                { 
                    new() { Id = Guid.NewGuid(), Content = "Record 1" },
                    new() { Id = Guid.NewGuid(), Content = "Record 2" }
                },
                2, 1, 20);

            var callCount = 0;
            _mockRepository
                .Setup(r => r.GetPagedAsync(null, null, null, null, 1, 20))
                .Returns(() =>
                {
                    callCount++;
                    return callCount == 1 ? Task.FromResult(pagedResult1) : Task.FromResult(pagedResult2);
                });

            // Act
            var result1 = await _service.GetPagedAsync();
            var result2 = await _service.GetPagedAsync();

            // Assert
            Assert.Equal(1, result1.TotalCount);
            Assert.Equal(2, result2.TotalCount);
            Assert.Equal(2, callCount);
        }

        #endregion

        #region 組合篩選

        [Fact]
        [Trait("Feature", "Combined Filters")]
        public async Task GetPagedAsync_WithMultipleFilters_ShouldDelegateAllParameters()
        {
            // Arrange
            var testDate = new DateTime(2026, 1, 14);
            var pagedResult = new PagedResult<LearningRecord>(new List<LearningRecord>(), 0, 1, 20);

            _mockRepository
                .Setup(r => r.GetPagedAsync("EN", 0, "apple", testDate, 1, 20))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync(
                langType: "EN",
                posTag: 0,
                keyword: "apple",
                date: testDate,
                pageNumber: 1,
                pageSize: 20);

            // Assert
            _mockRepository.Verify(
                r => r.GetPagedAsync("EN", 0, "apple", testDate, 1, 20),
                Times.Once);
        }

        #endregion

        #region 日誌驗證

        [Fact]
        public async Task GetPagedAsync_ShouldLogRequest()
        {
            // Arrange
            var pagedResult = new PagedResult<LearningRecord>(new List<LearningRecord>(), 0, 1, 20);
            _mockRepository
                .Setup(r => r.GetPagedAsync(It.IsAny<string>(), It.IsAny<int?>(), 
                    It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(pagedResult);

            // Act
            await _service.GetPagedAsync();

            // Assert
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("分頁查詢學習紀錄")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task GetPagedAsync_ShouldLogSuccess()
        {
            // Arrange
            var testRecords = Enumerable.Range(1, 5)
                .Select(i => new LearningRecord { Id = Guid.NewGuid(), Content = $"Record {i}" })
                .ToList();
            
            var pagedResult = new PagedResult<LearningRecord>(testRecords, 100, 1, 20);
            _mockRepository
                .Setup(r => r.GetPagedAsync(It.IsAny<string>(), It.IsAny<int?>(), 
                    It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _service.GetPagedAsync();

            // Assert
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("分頁查詢成功")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task GetPagedAsync_OnException_ShouldLogError()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetPagedAsync(It.IsAny<string>(), It.IsAny<int?>(), 
                    It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new InvalidOperationException("Test error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GetPagedAsync());

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("分頁查詢失敗")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        #endregion
    }
}
