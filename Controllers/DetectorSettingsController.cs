
using System.Security.Claims;
using Anonymazer.Data;
using Anonymazer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anonymazer.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DetectorSettingsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    private static readonly string[] AllowedDetectors =
    {
        "EMAIL",
        "PHONE",
        "PASSPORT",
        "SNILS",
        "INN",
        "FULL_NAME",
        "BANK_CARD"
    };

    public DetectorSettingsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == userId);

        if (user == null)
            return NotFound();

        return Ok(new
        {
            enabledDetectors = user.EnabledDetectors
        });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateSettings(
        [FromBody] DetectorSettingsRequest request)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        if (request.EnabledDetectors == null)
        {
            return BadRequest(new
            {
                error = "Список детекторов не должен быть пустым."
            });
        }

        var invalidDetectors = request.EnabledDetectors
            .Where(detector => !AllowedDetectors.Contains(detector))
            .Distinct()
            .ToList();

        if (invalidDetectors.Count > 0)
        {
            return BadRequest(new
            {
                error = "Переданы неизвестные типы детекторов.",
                invalidDetectors
            });
        }

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(user => user.Id == userId);

        if (user == null)
            return NotFound();

        user.EnabledDetectors = request.EnabledDetectors
            .Distinct()
            .ToList();

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Настройки детекторов сохранены.",
            enabledDetectors = user.EnabledDetectors
        });
    }
}
