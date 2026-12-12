using AutoServiceIS.Api.DTO.Parts;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceIS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PartsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PartsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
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

    [HttpGet("{id:guid}")]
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

    [HttpPost]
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

    [HttpPut("{id:guid}")]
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var part = await _context.Parts
            .Include(part => part.UsedParts)
            .FirstOrDefaultAsync(part => part.Id == id);

        if (part is null)
            return NotFound();

        if (part.UsedParts.Count > 0)
            return Conflict(
                "Нельзя удалить запчасть, которая используется в заказах на ремонт.");

        _context.Parts.Remove(part);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}