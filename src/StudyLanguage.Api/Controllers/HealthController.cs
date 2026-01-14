using Microsoft.AspNetCore.Mvc;

namespace StudyLanguage.Api.Controllers;

/// <summary>
/// T082: 健康檢查控制器
/// 提供 /health 端點供 Docker 和負載平衡器使用
/// </summary>
[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 基本健康檢查端點
    /// </summary>
    /// <returns>200 OK 表示服務正常運作</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        _logger.LogDebug("健康檢查請求");
        
        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }

    /// <summary>
    /// 詳細健康檢查端點
    /// 包含資料庫連線狀態等資訊
    /// </summary>
    [HttpGet("detailed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetDetailed()
    {
        _logger.LogDebug("詳細健康檢查請求");

        // 簡單的健康檢查回應
        // 未來可以加入資料庫連線檢查等
        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0",
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
            checks = new
            {
                api = "Healthy"
            }
        });
    }
}
