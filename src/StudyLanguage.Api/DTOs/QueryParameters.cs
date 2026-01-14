namespace StudyLanguage.Api.DTOs
{
    /// <summary>
    /// 分頁查詢參數 DTO
    /// 用於接收前端的篩選與分頁參數
    /// </summary>
    public class QueryParameters
    {
        /// <summary>
        /// 語言類型篩選（EN/JP/null 表示全部）
        /// </summary>
        public string? LangType { get; set; }

        /// <summary>
        /// 詞性篩選（-1 表示無詞性/片語，null 表示全部）
        /// </summary>
        public int? PosTag { get; set; }

        /// <summary>
        /// 關鍵字篩選（模糊比對 Content 或 Note）
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// 日期篩選（yyyy-MM-dd 格式）
        /// </summary>
        public string? Date { get; set; }

        /// <summary>
        /// 當前頁碼（1-based，預設 1）
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每頁筆數（20-50，預設 20）
        /// </summary>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// 驗證查詢參數合法性
        /// </summary>
        public bool IsValid()
        {
            if (Page < 1)
                return false;

            if (PageSize < 20 || PageSize > 50)
                return false;

            return true;
        }

        /// <summary>
        /// 正規化參數（調整超範圍的值）
        /// </summary>
        public void Normalize()
        {
            if (Page < 1)
                Page = 1;

            if (PageSize < 20)
                PageSize = 20;
            else if (PageSize > 50)
                PageSize = 50;
        }
    }
}
