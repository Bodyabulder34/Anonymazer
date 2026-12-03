
using System.Security.Claims;
using Anonymazer.Models;
using Anonymazer.Services;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Anonymazer.Data;
using Microsoft.EntityFrameworkCore;
namespace Anonymazer.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[EnableRateLimiting("ApiPolicy")]
public class AnonymizationController : ControllerBase
{
    private readonly AnonymizationService _anonymizationService;
    private readonly AnonymizationHistoryService _historyService;
    private readonly AnonymizationJobService _jobService;
    private readonly RabbitMqProducer _rabbitMqProducer;
    private readonly DocxAnonymizationService _docxAnonymizationService;
    private readonly AppDbContext _dbContext;

    public AnonymizationController(
    AnonymizationService anonymizationService,
    AnonymizationHistoryService historyService,
    AnonymizationJobService jobService,
    RabbitMqProducer rabbitMqProducer,
    DocxAnonymizationService docxAnonymizationService,
    AppDbContext dbContext)
    {
        _anonymizationService = anonymizationService;
        _historyService = historyService;
        _jobService = jobService;
        _rabbitMqProducer = rabbitMqProducer;
        _docxAnonymizationService = docxAnonymizationService;
        _dbContext = dbContext;
    }

    // Синхронная анонимизация текста
    [HttpPost]
    public async Task<ActionResult<AnonymizationResponse>> Anonymize(
        [FromBody] AnonymizationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new
            {
                error = "Текст не должен быть пустым."
            });
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var user = await _dbContext.Users
    .AsNoTracking()
    .FirstOrDefaultAsync(user => user.Id == userId);

        if (user == null)
        {
            return NotFound(new
            {
                error = "Пользователь не найден."
            });
        }

        var result = await _anonymizationService
            .AnonymizeWithStatisticsAsync(
                request.Text,
                user.EnabledDetectors);

        await _historyService.SaveAsync(result, userId);

        return Ok(result);
    }

    // Анонимизация Word-документа
    [HttpPost("docx")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<IActionResult> AnonymizeDocx(
    IFormFile? file)
    {
        const long maxFileSize = 10 * 1024 * 1024;

        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                error = "Выберите файл Word."
            });
        }

        if (file.Length > maxFileSize)
        {
            return BadRequest(new
            {
                error = "Размер файла не должен превышать 10 МБ."
            });
        }

        if (!Path.GetExtension(file.FileName)
            .Equals(".docx", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                error = "Поддерживаются только файлы DOCX."
            });
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var user = await _dbContext.Users
    .AsNoTracking()
    .FirstOrDefaultAsync(user => user.Id == userId);

        if (user == null)
        {
            return NotFound(new
            {
                error = "Пользователь не найден."
            });
        }

        await using var memoryStream = new MemoryStream();

        await file.CopyToAsync(memoryStream);

        try
        {
            var processed = await _docxAnonymizationService
    .AnonymizeAsync(
        memoryStream.ToArray(),
        user.EnabledDetectors);

            await _historyService.SaveAsync(
                processed.Result,
                userId);

            return File(
                processed.File,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "anonymized.docx");
        }
        catch (OpenXmlPackageException)
        {
            return BadRequest(new
            {
                error = "Файл повреждён или не является корректным документом Word."
            });
        }
        catch (InvalidDataException)
        {
            return BadRequest(new
            {
                error = "Не удалось прочитать содержимое DOCX-файла."
            });
        }
    }

    // Асинхронная анонимизация через RabbitMQ
    [HttpPost("async")]
    public async Task<IActionResult> AnonymizeAsync(
        [FromBody] AnonymizationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new
            {
                error = "Текст не должен быть пустым."
            });
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var user = await _dbContext.Users
    .AsNoTracking()
    .FirstOrDefaultAsync(user => user.Id == userId);

        if (user == null)
        {
            return NotFound(new
            {
                error = "Пользователь не найден."
            });
        }

        var job = await _jobService.CreateAsync(userId, request.Text);

        var message = new AnonymizationMessage
        {
            JobId = job.Id,
            UserId = userId,
            Text = request.Text,
            EnabledDetectors = user.EnabledDetectors.ToList()
        };

        await _rabbitMqProducer.PublishAsync(message);

        return Accepted(new
        {
            jobId = job.Id,
            status = job.Status,
            message = "Задание принято в обработку."
        });
    }

    // Получение статуса асинхронного задания
    [HttpGet("jobs/{jobId:guid}")]
    public async Task<IActionResult> GetJobStatus(Guid jobId)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var job = await _jobService.GetByIdAsync(jobId, userId);

        if (job == null)
        {
            return NotFound(new
            {
                error = "Задание не найдено."
            });
        }

        return Ok(new
        {
            job.Id,
            job.Status,
            job.CreatedAt,
            job.CompletedAt,
            job.AnonymizedText,
            job.ErrorMessage
        });
    }

    // История анонимизации пользователя
    [HttpGet("history")]
    public async Task<ActionResult<AnonymizationHistoryPage>> GetHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                error = "Некорректные параметры пагинации."
            });
        }

        var history = await _historyService.GetPageAsync(
            userId,
            page,
            pageSize);

        return Ok(history);
    }

    // Статистика анонимизации пользователя
    [HttpGet("statistics")]
    public async Task<ActionResult<UserStatisticsResponse>> GetUserStatistics()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var statistics = await _historyService
            .GetUserStatisticsAsync(userId);

        return Ok(statistics);
    }
}
