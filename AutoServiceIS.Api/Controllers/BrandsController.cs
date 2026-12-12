
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Brands;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public sealed class BrandsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public BrandsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BrandResponse>>> GetAll()
    {
        var brands = await dbContext.Brands
            .AsNoTracking()
            .Select(brand => new BrandResponse
            {
                Id = brand.Id,
                Name = brand.Name,
                ModelsCount = brand.Models.Count
            })
            .ToListAsync();

        return Ok(brands);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BrandResponse>> GetById(Guid id)
    {
        var brand = await dbContext.Brands
            .AsNoTracking()
            .Where(brand => brand.Id == id)
            .Select(brand => new BrandResponse
            {
                Id = brand.Id,
                Name = brand.Name,
                ModelsCount = brand.Models.Count
            })
            .FirstOrDefaultAsync();

        if (brand is null)
        {
            return NotFound();
        }

        return Ok(brand);
    }

    [HttpPost]
    public async Task<ActionResult<BrandResponse>> Create(
        CreateBrandRequest request)
    {
        var brand = new Brand(request.Name);

        dbContext.Brands.Add(brand);

        await dbContext.SaveChangesAsync();

        var response = new BrandResponse
        {
            Id = brand.Id,
            Name = brand.Name,
            ModelsCount = 0
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = brand.Id },
            response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateBrandRequest request)
    {
        var brand = await dbContext.Brands.FindAsync(id);

        if (brand is null)
        {
            return NotFound();
        }

        brand.Rename(request.Name);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var brand = await dbContext.Brands
            .Include(brand => brand.Models)
            .FirstOrDefaultAsync(brand => brand.Id == id);

        if (brand is null)
        {
            return NotFound();
        }

        if (brand.Models.Count > 0)
        {
            return Conflict("Нельзя удалить марку, пока у неё есть модели автомобилей.");
        }

        dbContext.Brands.Remove(brand);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
