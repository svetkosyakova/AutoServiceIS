
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Cars;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>Операции с записями автомобилей.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class CarsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    /// <summary>Создаёт контроллер для работы с данными автомобилей.</summary>
    /// <param name="dbContext">Контекст базы данных автосервиса.</param>
    public CarsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>Возвращает список автомобилей.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CarResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CarResponse>>> GetAll()
    {
        var cars = await dbContext.Cars
            .AsNoTracking()
            .Select(car => new CarResponse
            {
                Id = car.Id,
                Vin = car.Name,
                LicensePlate = car.LicensePlate,
                ProductionYear = car.ProductionYear,
                ClientId = car.Client.Id,
                ClientName = car.Client.Name,
                ModelId = car.Model.Id,
                ModelName = car.Model.Name,
                BrandName = car.Model.Brand.Name
            })
            .ToListAsync();

        return Ok(cars);
    }

    /// <summary>Возвращает автомобиль по идентификатору.</summary>
    /// <param name="id">Идентификатор автомобиля.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CarResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CarResponse>> GetById(Guid id)
    {
        var car = await dbContext.Cars
            .AsNoTracking()
            .Where(car => car.Id == id)
            .Select(car => new CarResponse
            {
                Id = car.Id,
                Vin = car.Name,
                LicensePlate = car.LicensePlate,
                ProductionYear = car.ProductionYear,
                ClientId = car.Client.Id,
                ClientName = car.Client.Name,
                ModelId = car.Model.Id,
                ModelName = car.Model.Name,
                BrandName = car.Model.Brand.Name
            })
            .FirstOrDefaultAsync();

        if (car is null)
        {
            return NotFound();
        }

        return Ok(car);
    }

    /// <summary>Создаёт автомобиль.</summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(CarResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<CarResponse>> Create(CreateCarRequest request)
    {
        var client = await dbContext.Clients.FindAsync(request.ClientId);

        if (client is null)
        {
            ModelState.AddModelError(nameof(request.ClientId), "Клиент не найден.");
            return ValidationProblem(ModelState);
        }

        var model = await dbContext.Models
            .Include(model => model.Brand)
            .FirstOrDefaultAsync(model => model.Id == request.ModelId);

        if (model is null)
        {
            ModelState.AddModelError(nameof(request.ModelId), "Модель автомобиля не найдена.");
            return ValidationProblem(ModelState);
        }

        var car = new Car(
            request.Vin,
            request.LicensePlate,
            request.ProductionYear,
            client,
            model);

        dbContext.Cars.Add(car);

        await dbContext.SaveChangesAsync();

        var response = new CarResponse
        {
            Id = car.Id,
            Vin = car.Name,
            LicensePlate = car.LicensePlate,
            ProductionYear = car.ProductionYear,
            ClientId = client.Id,
            ClientName = client.Name,
            ModelId = model.Id,
            ModelName = model.Name,
            BrandName = model.Brand.Name
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = car.Id },
            response);
    }

    /// <summary>Обновляет данные автомобиля.</summary>
    /// <param name="id">Идентификатор автомобиля.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateCarRequest request)
    {
        var car = await dbContext.Cars.FindAsync(id);

        if (car is null)
        {
            return NotFound();
        }

        var client = await dbContext.Clients.FindAsync(request.ClientId);

        if (client is null)
        {
            ModelState.AddModelError(nameof(request.ClientId), "Клиент не найден.");
            return ValidationProblem(ModelState);
        }

        var model = await dbContext.Models
            .Include(model => model.Brand)
            .FirstOrDefaultAsync(model => model.Id == request.ModelId);

        if (model is null)
        {
            ModelState.AddModelError(nameof(request.ModelId), "Модель автомобиля не найдена.");
            return ValidationProblem(ModelState);
        }

        car.ChangeClient(client);
        car.ChangeModel(model);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удаляет автомобиль.</summary>
    /// <param name="id">Идентификатор автомобиля.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var car = await dbContext.Cars.FindAsync(id);

        if (car is null)
        {
            return NotFound();
        }

        dbContext.Cars.Remove(car);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
