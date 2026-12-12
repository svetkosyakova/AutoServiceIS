
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Models;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public sealed class ModelsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public ModelsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ModelResponse>>> GetAll()
    {
        var models = await dbContext.Models
            .AsNoTracking()
            .Select(model => new ModelResponse
            {
                Id = model.Id,
                Name = model.Name,
                BrandId = model.Brand.Id,
                BrandName = model.Brand.Name,
                CarsCount = model.Cars.Count
            })
            .ToListAsync();

        return Ok(models);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ModelResponse>> GetById(Guid id)
    {
        var model = await dbContext.Models
            .AsNoTracking()
            .Where(model => model.Id == id)
            .Select(model => new ModelResponse
            {
                Id = model.Id,
                Name = model.Name,
                BrandId = model.Brand.Id,
                BrandName = model.Brand.Name,
                CarsCount = model.Cars.Count
            })
            .FirstOrDefaultAsync();

        if (model is null)
        {
            return NotFound();
        }

        return Ok(model);
    }

    [HttpPost]
    public async Task<ActionResult<ModelResponse>> Create(
        CreateModelRequest request)
    {
        var brand = await dbContext.Brands
            .FindAsync(request.BrandId);

        if (brand is null)
        {
            return BadRequest("Марка автомобиля не найдена.");
        }

        var model = new Model(request.Name, brand);

        dbContext.Models.Add(model);

        await dbContext.SaveChangesAsync();

        var response = new ModelResponse
        {
            Id = model.Id,
            Name = model.Name,
            BrandId = brand.Id,
            BrandName = brand.Name,
            CarsCount = 0
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = model.Id },
            response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateModelRequest request)
    {
        var model = await dbContext.Models
            .FirstOrDefaultAsync(model => model.Id == id);

        if (model is null)
        {
            return NotFound();
        }

        var brand = await dbContext.Brands
            .FindAsync(request.BrandId);

        if (brand is null)
        {
            return BadRequest("Марка автомобиля не найдена.");
        }

        model.Rename(request.Name);
        model.AddBrand(brand);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await dbContext.Models
            .Include(model => model.Cars)
            .FirstOrDefaultAsync(model => model.Id == id);

        if (model is null)
        {
            return NotFound();
        }

        if (model.Cars.Count > 0)
        {
            return Conflict(
                "Нельзя удалить модель, пока к ней привязаны автомобили.");
        }

        dbContext.Models.Remove(model);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
