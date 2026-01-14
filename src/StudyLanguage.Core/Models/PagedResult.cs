using System;
using System.Collections.Generic;
using System.Linq;

namespace StudyLanguage.Core.Models
{
    /// <summary>
    /// 分頁查詢結果泛型類別
    /// 提供分頁所需的元數據和數據集合
    /// </summary>
    /// <typeparam name="T">結果項目類型</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// 初始化 PagedResult 實例
        /// </summary>
        /// <param name="items">結果項目集合</param>
        /// <param name="totalCount">總記錄數</param>
        /// <param name="pageNumber">當前頁碼（1-based）</param>
        /// <param name="pageSize">每頁顯示筆數</param>
        public PagedResult(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                throw new ArgumentException("Page number must be greater than or equal to 1", nameof(pageNumber));
            if (pageSize < 1)
                throw new ArgumentException("Page size must be greater than or equal to 1", nameof(pageSize));

            Items = items?.ToList() ?? new List<T>();
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        /// <summary>
        /// 取得結果項目集合
        /// </summary>
        public List<T> Items { get; }

        /// <summary>
        /// 取得總記錄數
        /// </summary>
        public int TotalCount { get; }

        /// <summary>
        /// 取得當前頁碼（1-based）
        /// </summary>
        public int PageNumber { get; }

        /// <summary>
        /// 取得每頁顯示筆數
        /// </summary>
        public int PageSize { get; }

        /// <summary>
        /// 取得總頁數
        /// </summary>
        public int TotalPages => (TotalCount + PageSize - 1) / PageSize;

        /// <summary>
        /// 取得是否有下一頁
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;

        /// <summary>
        /// 取得是否有上一頁
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;

        /// <summary>
        /// 取得當前頁面開始的項目索引（1-based）
        /// </summary>
        public int StartIndex => (PageNumber - 1) * PageSize + 1;

        /// <summary>
        /// 取得當前頁面結束的項目索引（1-based）
        /// </summary>
        public int EndIndex => Math.Min(PageNumber * PageSize, TotalCount);

        /// <summary>
        /// 取得當前頁是否為空
        /// </summary>
        public bool IsEmpty => Items.Count == 0;

        /// <summary>
        /// 取得當前頁的項目數
        /// </summary>
        public int ItemCount => Items.Count;
    }
}
