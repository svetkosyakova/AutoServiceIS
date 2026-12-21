using AutoServiceIS.Api.DTO.Parts;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceIS.Api.Controllers;

/// <summary>Операции со справочником запчастей.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class PartsController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>Создаёт контроллер для работы с данными запчастей.</summary>
    /// <param name="context">Контекст базы данных автосервиса.</param>
    public PartsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Возвращает список запчастей.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PartResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PartResponse>>> GetAll()
    {
        var parts = await _context.Parts
            .AsNoTracking()
            .Select(part => new PartResponse
            {
                Id = part.Id,
                Name = part.Name,
                Article = part.Article,
                Price = part.Price
            })
            .ToListAsync();

        return Ok(parts);
    }

    /// <summary>Возвращает запчасть по идентификатору.</summary>
    /// <param name="id">Идентификатор запчасти.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<PartResponse>> GetById(Guid id)
    {
        var part = await _context.Parts
            .AsNoTracking()
            .Where(part => part.Id == id)
            .Select(part => new PartResponse
            {
                Id = part.Id,
                Name = part.Name,
                Article = part.Article,
                Price = part.Price
            })
            .FirstOrDefaultAsync();

        if (part is null)
            return NotFound();

        return Ok(part);
    }

    /// <summary>Создаёт запчасть.</summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(PartResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PartResponse>> Create(
        CreatePartRequest request)
    {
        var part = new Part(
            request.Name,
            request.Article,
            request.Price);

        _context.Parts.Add(part);
        await _context.SaveChangesAsync();

        var response = new PartResponse
        {
            Id = part.Id,
            Name = part.Name,
            Article = part.Article,
            Price = part.Price
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = part.Id },
            response);
    }

    /// <summary>Обновляет данные запчасти.</summary>
    /// <param name="id">Идентификатор запчасти.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdatePartRequest request)
    {
        var part = await _context.Parts.FindAsync(id);

        if (part is null)
            return NotFound();

        part.Rename(request.Name);
        part.ChangePrice(request.Price);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удаляет запчасть.</summary>
    /// <param name="id">Идентификатор запчасти.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var part = await _context.Parts
            .Include(part => part.UsedParts)
            .FirstOrDefaultAsync(part => part.Id == id);

        if (part is null)
            return NotFound();

        if (part.UsedParts.Count > 0)
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя удалить запчасть, которая используется в заказах на ремонт.");

        _context.Parts.Remove(part);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
