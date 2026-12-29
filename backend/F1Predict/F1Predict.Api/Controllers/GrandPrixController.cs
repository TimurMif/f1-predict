using System.ComponentModel.DataAnnotations;
using F1Predict.Api.Authentication;
using F1Predict.Contracts.Dto;
using F1Predict.Contracts.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace F1Predict.Api.Controllers;

/// <summary>
/// Этапы чемпионата Формулы 1
/// </summary>
[ApiController]
[Route("api/grand-prix")]
[Authorize(Roles = Roles.Admin)]
public class GrandPrixController(IGrandPrixService grandPrixService) : ControllerBase
{
    /// <summary>
    /// Список всех этапов с сессиями.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<GrandPrixDto>>> GetAll([FromQuery] int? year)
        => Ok(await grandPrixService.GetAllAsync(year));

    /// <summary>
    /// Этап по Id.
    /// </summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<GrandPrixDto>> GetById(int id)
    {
        var grandPrix = await grandPrixService.GetByIdAsync(id);
        return grandPrix is null ? NotFound() : Ok(grandPrix);
    }

    /// <summary>
    /// Создать этап.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<GrandPrixDto>> Create([FromBody] GrandPrixEditDto dto)
    {
        var created = await grandPrixService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменить этап.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GrandPrixEditDto dto)
        => await grandPrixService.UpdateAsync(id, dto) ? NoContent() : NotFound();
    
    /// <summary>
    /// Отменить этап целиком (все ещё не прошедшие сессии).
    /// </summary>
    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<GrandPrixDto>> Cancel(int id)
    {
        var grandPrix = await grandPrixService.CancelAsync(id);
        return grandPrix is null ? NotFound() : Ok(grandPrix);
    }
    
    /// <summary>
    /// Расставить номера этапов сезона по дате первой сессии (отменённые получают номер 0).
    /// </summary>
    [HttpPost("renumber")]
    public async Task<ActionResult<List<GrandPrixDto>>> Renumber([FromQuery, Range(1950, 2100)] int year)
        => Ok(await grandPrixService.RenumberAsync(year));

    /// <summary>
    /// Удалить этап (только если в нём нет сессий).
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await grandPrixService.DeleteAsync(id) ? NoContent() : NotFound();
}