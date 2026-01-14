using Xunit;
using StudyLanguage.Api.DTOs;
using StudyLanguage.Core.Enums;

namespace StudyLanguage.Tests.Contract
{
    /// <summary>
    /// 歷史紀錄分頁查詢 Contract 測試
    /// 驗證 API 行為與數據契約
    /// </summary>
    public class LearningRecordsPagedQueryTests
    {
        #region US1: 語言篩選查詢

        [Fact]
        [Trait("Story", "US1")]
        [Trait("Feature", "Language Filter")]
        public void QueryParameters_LanguageFilter_ShouldOnlyIncludeLangType()
        {
            // Arrange
            var parameters = new QueryParameters
            {
                LangType = "EN",
                Page = 1,
                PageSize = 20
            };

            // Act & Assert
            Assert.Equal("EN", parameters.LangType);
            Assert.True(parameters.IsValid());
        }

        [Fact]
        [Trait("Story", "US1")]
        [Trait("Feature", "Language Filter")]
        public void QueryParameters_AllLanguages_ShouldAllowNullLangType()
        {
            // Arrange
            var parameters = new QueryParameters
            {
                LangType = null,
                Page = 1,
                PageSize = 20
            };

            // Act & Assert
            Assert.Null(parameters.LangType);
            Assert.True(parameters.IsValid());
        }

        [Theory]
        [InlineData("EN")]
        [InlineData("JP")]
        [InlineData(null)]
        [Trait("Story", "US1")]
        [Trait("Feature", "Language Filter")]
        public void QueryParameters_ValidLanguageTypes_ShouldBeAccepted(string langType)
        {
            // Arrange & Act
            var parameters = new QueryParameters { LangType = langType };

            // Assert
            Assert.True(parameters.IsValid());
        }

        #endregion

        #region US2: 分頁功能

        [Fact]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void QueryParameters_DefaultPageSize_ShouldBe20()
        {
            // Arrange & Act
            var parameters = new QueryParameters();

            // Assert
            Assert.Equal(20, parameters.PageSize);
            Assert.Equal(1, parameters.Page);
        }

        [Theory]
        [InlineData(20)]
        [InlineData(30)]
        [InlineData(40)]
        [InlineData(50)]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void QueryParameters_ValidPageSizes_ShouldBeAccepted(int pageSize)
        {
            // Arrange & Act
            var parameters = new QueryParameters { PageSize = pageSize };

            // Assert
            Assert.True(parameters.IsValid());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(19)]
        [InlineData(51)]
        [InlineData(100)]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void QueryParameters_InvalidPageSizes_ShouldFail(int pageSize)
        {
            // Arrange & Act
            var parameters = new QueryParameters { PageSize = pageSize };

            // Assert
            Assert.False(parameters.IsValid());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void QueryParameters_InvalidPageNumber_ShouldFail(int pageNumber)
        {
            // Arrange & Act
            var parameters = new QueryParameters { Page = pageNumber };

            // Assert
            Assert.False(parameters.IsValid());
        }

        [Fact]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void QueryParameters_Normalize_ShouldAdjustOutOfRangeValues()
        {
            // Arrange
            var parameters = new QueryParameters
            {
                Page = 0,
                PageSize = 15
            };

            // Act
            parameters.Normalize();

            // Assert
            Assert.Equal(1, parameters.Page);
            Assert.Equal(20, parameters.PageSize);
        }

        [Fact]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void QueryParameters_Normalize_ShouldCapMaxPageSize()
        {
            // Arrange
            var parameters = new QueryParameters { PageSize = 100 };

            // Act
            parameters.Normalize();

            // Assert
            Assert.Equal(50, parameters.PageSize);
        }

        [Fact]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void PagedResultDto_HasNextPage_ShouldCalculateCorrectly()
        {
            // Arrange: 10 total items, 5 per page, on page 1
            var items = new List<string> { "1", "2", "3", "4", "5" };
            var result = new PagedResultDto<string>(items, 10, 1, 5);

            // Act & Assert
            Assert.True(result.HasNextPage);
            Assert.Equal(2, result.TotalPages);
        }

        [Fact]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void PagedResultDto_HasPreviousPage_ShouldCalculateCorrectly()
        {
            // Arrange: on page 2
            var items = new List<string> { "6", "7", "8", "9", "10" };
            var result = new PagedResultDto<string>(items, 10, 2, 5);

            // Act & Assert
            Assert.True(result.HasPreviousPage);
            Assert.False(result.HasNextPage);
        }

        [Fact]
        [Trait("Story", "US2")]
        [Trait("Feature", "Pagination")]
        public void PagedResultDto_StartEndIndex_ShouldCalculateCorrectly()
        {
            // Arrange: 10 items, 5 per page, page 2
            var items = new List<string> { "6", "7", "8", "9", "10" };
            var result = new PagedResultDto<string>(items, 10, 2, 5);

            // Act & Assert
            Assert.Equal(6, result.StartIndex);
            Assert.Equal(10, result.EndIndex);
        }

        #endregion

        #region US3: 關鍵字搜尋

        [Fact]
        [Trait("Story", "US3")]
        [Trait("Feature", "Keyword Search")]
        public void QueryParameters_KeywordFilter_ShouldBeNullable()
        {
            // Arrange & Act
            var parameters = new QueryParameters { Keyword = null };

            // Assert
            Assert.Null(parameters.Keyword);
            Assert.True(parameters.IsValid());
        }

        [Fact]
        [Trait("Story", "US3")]
        [Trait("Feature", "Keyword Search")]
        public void QueryParameters_KeywordFilter_ShouldAcceptString()
        {
            // Arrange & Act
            var parameters = new QueryParameters { Keyword = "test" };

            // Assert
            Assert.Equal("test", parameters.Keyword);
            Assert.True(parameters.IsValid());
        }

        #endregion

        #region US4: 詞性篩選

        [Theory]
        [InlineData(0)]   // 名詞
        [InlineData(1)]   // 動詞
        [InlineData(2)]   // 形容詞
        [InlineData(3)]   // 副詞
        [InlineData(-1)]  // 無詞性/片語
        [InlineData(null)]// 全部
        [Trait("Story", "US4")]
        [Trait("Feature", "PosTag Filter")]
        public void QueryParameters_PosTagFilter_ShouldAcceptValidValues(int? posTag)
        {
            // Arrange & Act
            var parameters = new QueryParameters { PosTag = posTag };

            // Assert
            Assert.Equal(posTag, parameters.PosTag);
            Assert.True(parameters.IsValid());
        }

        [Fact]
        [Trait("Story", "US4")]
        [Trait("Feature", "PosTag Filter")]
        public void QueryParameters_NoPosTagFilter_ShouldDefault()
        {
            // Arrange & Act
            var parameters = new QueryParameters();

            // Assert
            Assert.Null(parameters.PosTag);
        }

        #endregion

        #region US5: 即時資料無快取

        [Fact]
        [Trait("Story", "US5")]
        [Trait("Feature", "Real-time Data")]
        public void QueryParameters_DateFilter_ShouldBeNullable()
        {
            // Arrange & Act
            var parameters = new QueryParameters { Date = null };

            // Assert
            Assert.Null(parameters.Date);
            Assert.True(parameters.IsValid());
        }

        [Fact]
        [Trait("Story", "US5")]
        [Trait("Feature", "Real-time Data")]
        public void QueryParameters_DateFilter_ShouldAcceptDateString()
        {
            // Arrange & Act
            var parameters = new QueryParameters { Date = "2026-01-14" };

            // Assert
            Assert.Equal("2026-01-14", parameters.Date);
            Assert.True(parameters.IsValid());
        }

        [Fact]
        [Trait("Story", "US5")]
        [Trait("Feature", "Real-time Data")]
        public void PagedResultDto_EmptyResults_ShouldHandleCorrectly()
        {
            // Arrange: No results for query
            var items = new List<string>();
            var result = new PagedResultDto<string>(items, 0, 1, 20);

            // Act & Assert
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
            Assert.Equal(0, result.TotalPages);
            Assert.False(result.HasNextPage);
            Assert.False(result.HasPreviousPage);
        }

        #endregion
    }
}
