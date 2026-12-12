
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Works;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public sealed class WorksController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public WorksController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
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

    [HttpGet("{id:guid}")]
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

    [HttpPost]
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

    [HttpPut("{id:guid}")]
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

    [HttpDelete("{id:guid}")]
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
