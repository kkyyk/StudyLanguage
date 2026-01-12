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
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LearningRecordDto>> CreateLearningRecord(
        [FromBody] CreateLearningRecordDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // T050: 新增前檢查重複
        var isDuplicate = await _service.CheckDuplicateAsync(
            dto.Content,
            (int)dto.LangType,
            null);

        if (isDuplicate)
        {
            _logger.LogWarning("嘗試新增重複內容: Content={Content}, LangType={LangType}",
                dto.Content, dto.LangType);

            return Conflict(new
            {
                title = "內容重複",
                detail = "此內容已存在，請確認後再試"
            });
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

    /// <summary>
    /// 檢查內容是否重複
    /// </summary>
    [HttpPost("check-duplicate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DuplicateCheckResultDto>> CheckDuplicate(
        [FromBody] DuplicateCheckRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _logger.LogInformation("檢查重複請求: Content={Content}, LangType={LangType}, ExcludeId={ExcludeId}",
            dto.Content, dto.LangType, dto.ExcludeId);

        // 呼叫 Service 檢查重複
        var isDuplicate = await _service.CheckDuplicateAsync(
            dto.Content,
            dto.LangType,
            dto.ExcludeId);

        // 如果重複，取得現有記錄的日期
        DateTime? existingRecordDate = null;
        if (isDuplicate)
        {
            // 透過 Repository 取得現有記錄
            var repository = HttpContext.RequestServices.GetRequiredService<ILearningRecordRepository>();
            var existingRecord = await repository.CheckDuplicateAsync(
                dto.Content,
                (Core.Enums.LanguageType)dto.LangType,
                dto.ExcludeId);

            existingRecordDate = existingRecord?.CreatedDate;
        }

        var result = new DuplicateCheckResultDto
        {
            IsDuplicate = isDuplicate,
            ExistingRecordDate = existingRecordDate
        };

        _logger.LogInformation("重複檢查結果: IsDuplicate={IsDuplicate}, ExistingRecordDate={ExistingRecordDate}",
            result.IsDuplicate, result.ExistingRecordDate);

        return Ok(result);
    }

    // TODO: T062 - Implement GET endpoint with filtering
    // TODO: T064 - Implement PUT /{id} endpoint
    // TODO: T065 - Implement DELETE /{id} endpoint
    // TODO: T066 - Implement GET /dates endpoint
}
