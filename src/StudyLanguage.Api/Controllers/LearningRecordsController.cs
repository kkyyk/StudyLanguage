using Microsoft.AspNetCore.Mvc;
using StudyLanguage.Api.DTOs;
using StudyLanguage.Core.Entities;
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

    /// <summary>
    /// 新增學習紀錄
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LearningRecordDto>> CreateLearningRecord(
        [FromBody] CreateLearningRecordDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Map DTO to Entity
        var record = new LearningRecord
        {
            LangType = dto.LangType,
            EntryType = dto.EntryType,
            Content = dto.Content,
            PosTag = dto.PosTag,
            Note = dto.Note ?? string.Empty
        };

        // Create record
        await _service.CreateAsync(record);

        // Map Entity to Response DTO
        var responseDto = new LearningRecordDto
        {
            Id = record.Id,
            LangType = record.LangType,
            EntryType = record.EntryType,
            Content = record.Content,
            PosTag = record.PosTag,
            Note = record.Note,
            CreatedDate = record.CreatedDate,
            ModifiedDate = record.ModifiedDate
        };

        return CreatedAtAction(
            nameof(GetLearningRecord),
            new { id = record.Id },
            responseDto);
    }

    /// <summary>
    /// 取得單筆學習紀錄（暫時未實作，供 CreatedAtAction 使用）
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<LearningRecordDto>> GetLearningRecord(Guid id)
    {
        // TODO: T063 implementation
        return NotFound();
    }

    // TODO: T047 - Implement POST /check-duplicate endpoint
    // TODO: T062 - Implement GET endpoint with filtering
    // TODO: T064 - Implement PUT /{id} endpoint
    // TODO: T065 - Implement DELETE /{id} endpoint
    // TODO: T066 - Implement GET /dates endpoint
}
