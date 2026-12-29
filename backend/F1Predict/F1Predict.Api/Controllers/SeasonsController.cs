using System.ComponentModel.DataAnnotations;
using F1Predict.Api.Authentication;
using F1Predict.Contracts.Dto;
using F1Predict.Contracts.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace F1Predict.Api.Controllers;

/// <summary>
/// Сезоны: готовность календаря, титулы чемпионов и пересчёт очков (административные операции)
/// </summary>
[ApiController]
[Route("api/seasons")]
[Authorize(Roles = Roles.Admin)]
public class SeasonsController(ISeasonService seasonService) : ControllerBase
{
    /// <summary>
    /// Все сезоны с признаками: календарь внесён, сезон завершён, титулы выданы.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<SeasonDto>>> GetAll()
        => Ok(await seasonService.GetAllAsync());

    /// <summary>
    /// Сезон по году.
    /// </summary>
    [HttpGet("{year:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<SeasonDto>> GetByYear([Range(1950, 2100)] int year)
    {
        var season = await seasonService.GetByYearAsync(year);
        return season is null ? NotFound() : Ok(season);
    }

    /// <summary>
    /// Отметить, что календарь сезона внесён полностью (или снять отметку).
    /// </summary>
    [HttpPut("{year:int}")]
    public async Task<ActionResult<SeasonDto>> SetCalendarComplete(
        [Range(1950, 2100)] int year,
        [FromBody] SeasonEditDto dto)
        => Ok(await seasonService.SetCalendarCompleteAsync(year, dto));

    /// <summary>
    /// Выдать титулы победителям локальных чемпионатов за завершённый сезон (один раз).
    /// </summary>
    [HttpPost("{year:int}/titles")]
    public async Task<ActionResult<List<TitleDto>>> AwardTitles([Range(1950, 2100)] int year)
        => Ok(await seasonService.AwardTitlesAsync(year));

    /// <summary>
    /// Пересчитать очки пользователей и участников чемпионатов за текущий сезон.
    /// </summary>
    [HttpPost("reset-points")]
    public async Task<ActionResult<SeasonResetSummaryDto>> ResetPoints()
        => Ok(await seasonService.ResetPointsAsync());
}