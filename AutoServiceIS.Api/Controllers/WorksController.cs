
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Works;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>Операции со справочником видов работ.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class WorksController : ControllerBase
{
    private readonly AppDbContext dbContext;

    /// <summary>Создаёт контроллер для работы с данными видов работ.</summary>
    /// <param name="dbContext">Контекст базы данных автосервиса.</param>
    public WorksController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>Возвращает список видов работ.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<WorkResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<WorkResponse>>> GetAll()
    {
        var works = await dbContext.Works
            .AsNoTracking()
            .Select(work => new WorkResponse
            {
                Id = work.Id,
                Name = work.Name,
                Description = work.Description,
                BaseCost = work.BaseCost
            })
            .ToListAsync();

        return Ok(works);
    }

    /// <summary>Возвращает вид работ по идентификатору.</summary>
    /// <param name="id">Идентификатор вида работ.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WorkResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<WorkResponse>> GetById(Guid id)
    {
        var work = await dbContext.Works
            .AsNoTracking()
            .Where(work => work.Id == id)
            .Select(work => new WorkResponse
            {
                Id = work.Id,
                Name = work.Name,
                Description = work.Description,
                BaseCost = work.BaseCost
            })
            .FirstOrDefaultAsync();

        if (work is null)
        {
            return NotFound();
        }

        return Ok(work);
    }

    /// <summary>Создаёт вид работ.</summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(WorkResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<WorkResponse>> Create(
        CreateWorkRequest request)
    {
        var work = new Work(
            request.Name,
            request.Description,
            request.BaseCost);

        dbContext.Works.Add(work);

        await dbContext.SaveChangesAsync();

        var response = new WorkResponse
        {
            Id = work.Id,
            Name = work.Name,
            Description = work.Description,
            BaseCost = work.BaseCost
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = work.Id },
            response);
    }

    /// <summary>Обновляет данные вида работ.</summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateWorkRequest request)
    {
        var work = await dbContext.Works.FindAsync(id);

        if (work is null)
        {
            return NotFound();
        }

        work.Rename(request.Name);
        work.ChangeBaseCost(request.BaseCost);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удаляет вид работ.</summary>
    /// <param name="id">Идентификатор вида работ.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var work = await dbContext.Works.FindAsync(id);

        if (work is null)
        {
            return NotFound();
        }

        dbContext.Works.Remove(work);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
