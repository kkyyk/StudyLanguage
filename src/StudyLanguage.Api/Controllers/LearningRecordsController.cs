using Microsoft.AspNetCore.Mvc;
using StudyLanguage.Core.Interfaces;

namespace StudyLanguage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LearningRecordsController : ControllerBase
{
    private readonly ILearningRecordService _service;
    private readonly ILogger<LearningRecordsController> _logger;

    public LearningRecordsController(
        ILearningRecordService service,
        ILogger<LearningRecordsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // TODO: T035 - Implement POST endpoint
    // TODO: T047 - Implement POST /check-duplicate endpoint
    // TODO: T062 - Implement GET endpoint with filtering
    // TODO: T063 - Implement GET /{id} endpoint
    // TODO: T064 - Implement PUT /{id} endpoint
    // TODO: T065 - Implement DELETE /{id} endpoint
    // TODO: T066 - Implement GET /dates endpoint
}
