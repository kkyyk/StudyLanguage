using Xunit;
using StudyLanguage.Core.Models;

namespace StudyLanguage.Tests.Unit
{
    /// <summary>
    /// PagedResult<T> 核心邏輯單元測試
    /// 驗證分頁計算與元數據正確性
    /// </summary>
    public class PagedResultTests
    {
        #region 初始化與驗證

        [Fact]
        public void Constructor_WithValidParameters_ShouldInitialize()
        {
            // Arrange
            var items = new List<int> { 1, 2, 3 };
            var totalCount = 10;
            var pageNumber = 1;
            var pageSize = 3;

            // Act
            var result = new PagedResult<int>(items, totalCount, pageNumber, pageSize);

            // Assert
            Assert.Equal(items, result.Items);
            Assert.Equal(totalCount, result.TotalCount);
            Assert.Equal(pageNumber, result.PageNumber);
            Assert.Equal(pageSize, result.PageSize);
        }

        [Fact]
        public void Constructor_WithNullItems_ShouldCreateEmptyList()
        {
            // Arrange
            var result = new PagedResult<string>(null, 0, 1, 20);

            // Assert
            Assert.NotNull(result.Items);
            Assert.Empty(result.Items);
        }

        [Fact]
        public void Constructor_InvalidPageNumber_ShouldThrow()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new PagedResult<int>(new List<int>(), 10, 0, 20));
        }

        [Fact]
        public void Constructor_InvalidPageSize_ShouldThrow()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new PagedResult<int>(new List<int>(), 10, 1, 0));
        }

        #endregion

        #region TotalPages 計算

        [Theory]
        [InlineData(10, 10, 1)]   // 10 items, 10 per page = 1 page
        [InlineData(10, 5, 2)]    // 10 items, 5 per page = 2 pages
        [InlineData(10, 3, 4)]    // 10 items, 3 per page = 4 pages (ceil 10/3=3.33→4)
        [InlineData(0, 20, 0)]    // 0 items = 0 pages
        [InlineData(1, 20, 1)]    // 1 item = 1 page
        public void TotalPages_ShouldCalculateCorrectly(int totalCount, int pageSize, int expectedPages)
        {
            // Arrange
            var result = new PagedResult<int>(new List<int>(), totalCount, 1, pageSize);

            // Assert
            Assert.Equal(expectedPages, result.TotalPages);
        }

        #endregion

        #region HasNextPage / HasPreviousPage

        [Fact]
        public void HasNextPage_OnFirstPage_WithMorePages_ShouldBeTrue()
        {
            // Arrange: 10 items, 5 per page, page 1
            var result = new PagedResult<int>(new List<int> { 1, 2, 3, 4, 5 }, 10, 1, 5);

            // Assert
            Assert.True(result.HasNextPage);
            Assert.False(result.HasPreviousPage);
        }

        [Fact]
        public void HasNextPage_OnLastPage_ShouldBeFalse()
        {
            // Arrange: 10 items, 5 per page, page 2 (last)
            var result = new PagedResult<int>(new List<int> { 6, 7, 8, 9, 10 }, 10, 2, 5);

            // Assert
            Assert.False(result.HasNextPage);
            Assert.True(result.HasPreviousPage);
        }

        [Fact]
        public void HasPreviousPage_OnFirstPage_ShouldBeFalse()
        {
            // Arrange: page 1
            var result = new PagedResult<int>(new List<int>(), 100, 1, 20);

            // Assert
            Assert.False(result.HasPreviousPage);
        }

        [Fact]
        public void HasPreviousPage_OnMiddlePage_ShouldBeTrue()
        {
            // Arrange: page 2 (with pages 1,2,3 existing)
            var result = new PagedResult<int>(new List<int>(), 60, 2, 20);

            // Assert
            Assert.True(result.HasPreviousPage);
            Assert.True(result.HasNextPage);
        }

        #endregion

        #region StartIndex / EndIndex

        [Theory]
        [InlineData(1, 20, 1, 20)]      // Page 1: 1-20
        [InlineData(2, 20, 21, 40)]     // Page 2: 21-40
        [InlineData(3, 20, 41, 60)]     // Page 3: 41-60
        [InlineData(1, 5, 1, 5)]        // Page 1 (size 5): 1-5
        [InlineData(2, 5, 6, 10)]       // Page 2 (size 5): 6-10
        public void StartEndIndex_ShouldCalculateCorrectly(
            int pageNumber, int pageSize, int expectedStart, int expectedEnd)
        {
            // Arrange: sufficient total count
            var result = new PagedResult<int>(new List<int>(), 1000, pageNumber, pageSize);

            // Assert
            Assert.Equal(expectedStart, result.StartIndex);
            Assert.Equal(expectedEnd, result.EndIndex);
        }

        [Fact]
        public void EndIndex_OnLastPagePartial_ShouldBeLastItem()
        {
            // Arrange: 25 items, 20 per page, page 2 (should show items 21-25, not 21-40)
            var result = new PagedResult<int>(new List<int>(), 25, 2, 20);

            // Assert
            Assert.Equal(21, result.StartIndex);
            Assert.Equal(25, result.EndIndex);  // Last item count
        }

        [Fact]
        public void EndIndex_OnLastPageExact_ShouldBeLastItem()
        {
            // Arrange: 40 items, 20 per page, page 2 (exact last page)
            var result = new PagedResult<int>(new List<int>(), 40, 2, 20);

            // Assert
            Assert.Equal(21, result.StartIndex);
            Assert.Equal(40, result.EndIndex);
        }

        #endregion

        #region IsEmpty / ItemCount

        [Fact]
        public void IsEmpty_WithNoItems_ShouldBeTrue()
        {
            // Arrange
            var result = new PagedResult<int>(new List<int>(), 0, 1, 20);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.ItemCount);
        }

        [Fact]
        public void IsEmpty_WithItems_ShouldBeFalse()
        {
            // Arrange
            var items = new List<int> { 1, 2, 3 };
            var result = new PagedResult<int>(items, 100, 1, 20);

            // Assert
            Assert.False(result.IsEmpty);
            Assert.Equal(3, result.ItemCount);
        }

        [Fact]
        public void ItemCount_ShouldMatchItemsList()
        {
            // Arrange
            var items = new List<string> { "a", "b", "c", "d", "e" };
            var result = new PagedResult<string>(items, 50, 1, 20);

            // Assert
            Assert.Equal(5, result.ItemCount);
            Assert.Equal(items.Count, result.ItemCount);
        }

        #endregion

        #region Edge Cases

        [Fact]
        public void SinglePageResult_ShouldCalculateCorrectly()
        {
            // Arrange: All items fit on one page
            var items = Enumerable.Range(1, 15).ToList();
            var result = new PagedResult<int>(items, 15, 1, 20);

            // Assert
            Assert.Equal(1, result.TotalPages);
            Assert.False(result.HasNextPage);
            Assert.False(result.HasPreviousPage);
            Assert.Equal(1, result.StartIndex);
            Assert.Equal(15, result.EndIndex);
        }

        [Fact]
        public void LargeDataSet_ShouldHandleCorrectly()
        {
            // Arrange: 10,000 items, page 500
            var result = new PagedResult<int>(new List<int>(), 10000, 500, 20);

            // Assert
            Assert.Equal(500, result.TotalPages);
            Assert.Equal(9981, result.StartIndex);
            Assert.Equal(10000, result.EndIndex);
            Assert.False(result.HasNextPage);
            Assert.True(result.HasPreviousPage);
        }

        [Fact]
        public void MaxPageNumber_ShouldStayWithinBounds()
        {
            // Arrange: Request page 1000 but only 5 pages exist
            var result = new PagedResult<int>(new List<int>(), 100, 1000, 20);

            // Assert
            Assert.Equal(5, result.TotalPages);
            // Note: StartIndex will be beyond total count (9981+)
            // This is by design - validation should happen at API layer
            Assert.True(result.HasPreviousPage);
            Assert.False(result.HasNextPage);
        }

        [Fact]
        public void ZeroTotalCount_ShouldIndicateNoPages()
        {
            // Arrange
            var result = new PagedResult<int>(new List<int>(), 0, 1, 20);

            // Assert
            Assert.Equal(0, result.TotalPages);
            Assert.Equal(0, result.ItemCount);
            Assert.False(result.HasNextPage);
            Assert.False(result.HasPreviousPage);
        }

        #endregion

        #region Generic Type Support

        [Fact]
        public void GenericType_WithCustomClass_ShouldWork()
        {
            // Arrange
            var items = new List<TestEntity>
            {
                new TestEntity { Id = 1, Name = "Item 1" },
                new TestEntity { Id = 2, Name = "Item 2" }
            };
            var result = new PagedResult<TestEntity>(items, 100, 1, 20);

            // Assert
            Assert.Equal(2, result.ItemCount);
            Assert.Equal("Item 1", result.Items[0].Name);
        }

        [Fact]
        public void GenericType_WithNullableTypes_ShouldWork()
        {
            // Arrange
            var items = new List<int?> { 1, null, 3 };
            var result = new PagedResult<int?>(items, 10, 1, 20);

            // Assert
            Assert.Equal(3, result.ItemCount);
            Assert.Null(result.Items[1]);
        }

        #endregion

        #region Helper Classes

        private class TestEntity
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        #endregion
    }
}
