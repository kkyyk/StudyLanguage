using Microsoft.AspNetCore.Mvc;
using StudyLanguage.Api.DTOs;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Models;

namespace StudyLanguage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LearningRecordsController : ControllerBase
{
    private readonly ILearningRecordService _service;
    private readonly IBatchImportService _batchImportService;
    private readonly ILogger<LearningRecordsController> _logger;

    public LearningRecordsController(
        ILearningRecordService service,
        IBatchImportService batchImportService,
        ILogger<LearningRecordsController> logger)
    {
        _service = service;
        _batchImportService = batchImportService;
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

        // Create record（包含 PosTag 驗證）
        try
        {
            await _service.CreateAsync(record);
        }
        catch (InvalidOperationException ex)
        {
            // US4: PosTag 驗證失敗返回 400
            _logger.LogWarning("PosTag 驗證失敗: {Message}", ex.Message);
            return BadRequest(new
            {
                title = "驗證錯誤",
                detail = ex.Message,
                errors = new { PosTag = new[] { ex.Message } }
            });
        }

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
    /// 批次匯入學習紀錄
    /// </summary>
    [HttpPost("batch-import")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BatchImportResultDto>> BatchImport(
        [FromBody] BatchImportRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var request = new BatchImportRequest
        {
            Content = dto.Content,
            LangType = dto.LangType,
            DefaultEntryType = dto.DefaultEntryType
        };

        var result = await _batchImportService.ImportAsync(request);

        var response = new BatchImportResultDto
        {
            SuccessCount = result.SuccessCount,
            DuplicateCount = result.DuplicateCount,
            FailedCount = result.FailedCount,
            Duplicates = result.Duplicates.Select(d => new DuplicateItemDto
            {
                LineNumber = d.LineNumber,
                OriginalLine = d.OriginalLine,
                Reason = d.Reason,
                ParsedContent = d.ParsedContent,
                ParsedNote = d.ParsedNote
            }).ToList(),
            Failures = result.Failures.Select(f => new FailureItemDto
            {
                LineNumber = f.LineNumber,
                OriginalLine = f.OriginalLine,
                Reason = f.Reason,
                ParsedContent = f.ParsedContent,
                ParsedNote = f.ParsedNote
            }).ToList(),
            CreatedRecords = result.CreatedRecords.Select(r => new LearningRecordDto
            {
                Id = r.Id,
                LangType = r.LangType,
                EntryType = r.EntryType,
                Content = r.Content,
                PosTag = r.PosTag,
                Note = r.Note,
                CreatedDate = r.CreatedDate,
                ModifiedDate = r.ModifiedDate
            }).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// 取得學習紀錄列表
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LearningRecordDto>>> GetLearningRecords(
        [FromQuery] DateTime? date = null)
    {
        _logger.LogInformation("查詢學習紀錄列表: Date={Date}", date?.ToString("yyyy-MM-dd") ?? "All");

        var records = await _service.GetAllAsync(date);

        var recordDtos = records.Select(r => new LearningRecordDto
        {
            Id = r.Id,
            LangType = r.LangType,
            EntryType = r.EntryType,
            Content = r.Content,
            PosTag = r.PosTag,
            Note = r.Note,
            CreatedDate = r.CreatedDate,
            ModifiedDate = r.ModifiedDate
        });

        return Ok(recordDtos);
    }

    /// <summary>
    /// 取得單筆學習紀錄
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LearningRecordDto>> GetLearningRecord(Guid id)
    {
        _logger.LogInformation("查詢單筆學習紀錄: Id={Id}", id);

        var record = await _service.GetByIdAsync(id);

        if (record == null)
        {
            return NotFound();
        }

        var recordDto = new LearningRecordDto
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

        return Ok(recordDto);
    }

    /// <summary>
    /// 取得所有有紀錄的日期
    /// </summary>
    [HttpGet("dates")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DateTime>>> GetRecordDates()
    {
        _logger.LogInformation("查詢所有有紀錄的日期");

        var dates = await _service.GetRecordDatesAsync();
        return Ok(dates);
    }

    /// <summary>
    /// 更新學習紀錄
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LearningRecordDto>> UpdateLearningRecord(
        Guid id,
        [FromBody] UpdateLearningRecordDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // 檢查紀錄是否存在
        var existingRecord = await _service.GetByIdAsync(id);
        if (existingRecord == null)
        {
            return NotFound();
        }

        // 檢查內容是否與其他紀錄重複（排除自己）
        var isDuplicate = await _service.CheckDuplicateAsync(
            dto.Content,
            (int)dto.LangType,
            id); // excludeId = 當前紀錄ID

        if (isDuplicate)
        {
            _logger.LogWarning("嘗試更新為重複內容: Id={Id}, Content={Content}", id, dto.Content);
            return Conflict(new
            {
                title = "內容重複",
                detail = "此內容已存在於其他紀錄中"
            });
        }

        // 更新紀錄屬性
        existingRecord.LangType = dto.LangType;
        existingRecord.EntryType = dto.EntryType;
        existingRecord.Content = dto.Content;
        existingRecord.PosTag = dto.PosTag;
        existingRecord.Note = dto.Note ?? string.Empty;

        // 更新紀錄（包含 PosTag 驗證）
        try
        {
            await _service.UpdateAsync(existingRecord);
        }
        catch (InvalidOperationException ex)
        {
            // US4: PosTag 驗證失敗返回 400
            _logger.LogWarning("PosTag 驗證失敗: {Message}", ex.Message);
            return BadRequest(new
            {
                title = "驗證錯誤",
                detail = ex.Message,
                errors = new { PosTag = new[] { ex.Message } }
            });
        }

        // 返回更新後的紀錄
        var responseDto = new LearningRecordDto
        {
            Id = existingRecord.Id,
            LangType = existingRecord.LangType,
            EntryType = existingRecord.EntryType,
            Content = existingRecord.Content,
            PosTag = existingRecord.PosTag,
            Note = existingRecord.Note,
            CreatedDate = existingRecord.CreatedDate,
            ModifiedDate = existingRecord.ModifiedDate
        };

        return Ok(responseDto);
    }

    /// <summary>
    /// 刪除學習紀錄
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteLearningRecord(Guid id)
    {
        _logger.LogInformation("刪除學習紀錄請求: Id={Id}", id);

        // 檢查紀錄是否存在
        var existingRecord = await _service.GetByIdAsync(id);
        if (existingRecord == null)
        {
            return NotFound();
        }

        await _service.DeleteAsync(id);
        return NoContent();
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

    /// <summary>
    /// 分頁查詢學習紀錄
    /// </summary>
    /// <remarks>
    /// 支援多條件篩選與分頁，每次查詢皆從資料庫即時讀取確保資料一致性
    /// 
    /// 查詢參數說明：
    /// - langType: 語言類型篩選（EN, JP，省略表示全部）
    /// - posTag: 詞性篩選（0=名詞, 1=動詞, 2=形容詞, 3=副詞, -1=無詞性/片語，省略表示全部）
    /// - keyword: 關鍵字篩選（模糊比對 Content 或 Note 欄位）
    /// - date: 日期篩選（yyyy-MM-dd 格式）
    /// - page: 頁碼（1-based，預設 1）
    /// - pageSize: 每頁筆數（20-50，預設 20）
    /// </remarks>
    [HttpGet("paged")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<LearningRecordDto>>> GetPagedLearningRecords(
        [FromQuery] string? langType = null,
        [FromQuery] int? posTag = null,
        [FromQuery] string? keyword = null,
        [FromQuery] string? date = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        // 驗證查詢參數
        if (page < 1)
        {
            return BadRequest(new { error = "頁碼必須 >= 1" });
        }

        if (pageSize < 20 || pageSize > 50)
        {
            return BadRequest(new { error = "每頁筆數必須在 20-50 之間" });
        }

        // 解析日期參數
        DateTime? dateFilter = null;
        if (!string.IsNullOrEmpty(date))
        {
            if (!DateTime.TryParse(date, out var parsedDate))
            {
                return BadRequest(new { error = "日期格式錯誤，請使用 yyyy-MM-dd" });
            }
            dateFilter = parsedDate;
        }

        // 記錄查詢請求
        _logger.LogInformation(
            "分頁查詢請求 - LangType: {LangType}, PosTag: {PosTag}, Keyword: {Keyword}, Date: {Date}, Page: {Page}/{PageSize}",
            langType ?? "全部",
            posTag.HasValue ? (posTag == -1 ? "無詞性/片語" : posTag.ToString()) : "全部",
            string.IsNullOrEmpty(keyword) ? "無" : keyword,
            date ?? "無",
            page,
            pageSize);

        try
        {
            // 呼叫 Service 層進行分頁查詢
            var result = await _service.GetPagedAsync(
                langType,
                posTag,
                keyword,
                dateFilter,
                page,
                pageSize);

            // 映射 Entity 為 DTO
            var itemDtos = result.Items.Select(r => new LearningRecordDto
            {
                Id = r.Id,
                LangType = r.LangType,
                EntryType = r.EntryType,
                Content = r.Content,
                PosTag = r.PosTag,
                Note = r.Note,
                CreatedDate = r.CreatedDate,
                ModifiedDate = r.ModifiedDate
            }).ToList();

            // 組建分頁回應
            var response = new PagedResultDto<LearningRecordDto>(
                itemDtos,
                result.TotalCount,
                result.PageNumber,
                result.PageSize);

            _logger.LogInformation(
                "分頁查詢成功 - 總筆數: {TotalCount}, 當前頁: {Page}/{TotalPages}, 項目數: {ItemCount}",
                result.TotalCount,
                result.PageNumber,
                result.TotalPages,
                result.ItemCount);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "分頁查詢失敗 - LangType: {LangType}, PosTag: {PosTag}, Page: {Page}",
                langType ?? "全部",
                posTag.HasValue ? posTag.ToString() : "全部",
                page);

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { error = "查詢失敗，請稍後再試" });
        }
    }
}

