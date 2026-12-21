
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Models;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>Операции со справочником моделей автомобилей.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class ModelsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    /// <summary>Создаёт контроллер для работы с данными моделей автомобилей.</summary>
    /// <param name="dbContext">Контекст базы данных автосервиса.</param>
    public ModelsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>Возвращает список моделей автомобилей.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ModelResponse>), StatusCodes.Status200OK)]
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

    /// <summary>Возвращает модель автомобиля по идентификатору.</summary>
    /// <param name="id">Идентификатор модели автомобиля.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ModelResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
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

    /// <summary>Создаёт модель автомобиля.</summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(ModelResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<ModelResponse>> Create(
        CreateModelRequest request)
    {
        var brand = await dbContext.Brands
            .FindAsync(request.BrandId);

        if (brand is null)
        {
            ModelState.AddModelError(nameof(request.BrandId), "Марка автомобиля не найдена.");
            return ValidationProblem(ModelState);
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

    /// <summary>Обновляет данные модели автомобиля.</summary>
    /// <param name="id">Идентификатор модели автомобиля.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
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
            ModelState.AddModelError(nameof(request.BrandId), "Марка автомобиля не найдена.");
            return ValidationProblem(ModelState);
        }

        model.Rename(request.Name);
        model.AddBrand(brand);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удаляет модель автомобиля.</summary>
    /// <param name="id">Идентификатор модели автомобиля.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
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
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя удалить модель, пока к ней привязаны автомобили.");
        }

        dbContext.Models.Remove(model);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
