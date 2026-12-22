
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Brands;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>Операции со справочником марок.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class BrandsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    /// <summary>Создаёт контроллер для работы с данными марок.</summary>
    /// <param name="dbContext">Контекст базы данных автосервиса.</param>
    public BrandsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>Возвращает список марок.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BrandResponse>), StatusCodes.Status200OK)]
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

    /// <summary>Возвращает марку по идентификатору.</summary>
    /// <param name="id">Идентификатор марки.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BrandResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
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

    /// <summary>Создаёт марку.</summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(BrandResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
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

    /// <summary>Обновляет данные марки.</summary>
    /// <param name="id">Идентификатор марки.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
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

    /// <summary>Удаляет марку.</summary>
    /// <param name="id">Идентификатор марки.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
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
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя удалить марку, пока у неё есть модели автомобилей.");
        }

        dbContext.Brands.Remove(brand);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
