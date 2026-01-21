using StudyLanguage.Core.Models;

namespace StudyLanguage.Core.Interfaces;

/// <summary>
/// 批次匯入服務介面
/// </summary>
public interface IBatchImportService
{
    /// <summary>
    /// 執行批次匯入
    /// </summary>
    /// <param name="request">批次匯入請求</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>匯入結果摘要</returns>
    Task<BatchImportResult> ImportAsync(BatchImportRequest request, CancellationToken cancellationToken = default);
}
