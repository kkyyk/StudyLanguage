using System;
using System.Collections.Generic;

namespace StudyLanguage.Api.DTOs
{
    /// <summary>
    /// 分頁查詢結果 DTO
    /// 用於向前端返回分頁資料與元數據
    /// </summary>
    /// <typeparam name="T">結果項目型別</typeparam>
    public class PagedResultDto<T>
    {
        /// <summary>
        /// 初始化 PagedResultDto 實例
        /// </summary>
        /// <param name="items">結果項目集合</param>
        /// <param name="totalCount">總記錄數</param>
        /// <param name="pageNumber">當前頁碼</param>
        /// <param name="pageSize">每頁筆數</param>
        public PagedResultDto(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
        {
            Items = items ?? new List<T>();
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalPages = (totalCount + pageSize - 1) / pageSize;
        }

        /// <summary>
        /// 結果項目集合
        /// </summary>
        public IEnumerable<T> Items { get; set; }

        /// <summary>
        /// 總記錄數
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 當前頁碼（1-based）
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// 每頁筆數
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 總頁數
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// 是否有下一頁
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;

        /// <summary>
        /// 是否有上一頁
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;

        /// <summary>
        /// 當前頁開始項目索引（1-based）
        /// </summary>
        public int StartIndex => (PageNumber - 1) * PageSize + 1;

        /// <summary>
        /// 當前頁結束項目索引（1-based）
        /// </summary>
        public int EndIndex => Math.Min(PageNumber * PageSize, TotalCount);
    }
}
