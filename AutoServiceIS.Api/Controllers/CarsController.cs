
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Cars;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public sealed class CarsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public CarsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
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

    [HttpGet("{id:guid}")]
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

    [HttpPost]
    public async Task<ActionResult<CarResponse>> Create(CreateCarRequest request)
    {
        var client = await dbContext.Clients.FindAsync(request.ClientId);

        if (client is null)
        {
            return BadRequest("Клиент не найден.");
        }

        var model = await dbContext.Models
            .Include(model => model.Brand)
            .FirstOrDefaultAsync(model => model.Id == request.ModelId);

        if (model is null)
        {
            return BadRequest("Модель автомобиля не найдена.");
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

    [HttpPut("{id:guid}")]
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
            return BadRequest("Клиент не найден.");
        }

        var model = await dbContext.Models
            .Include(model => model.Brand)
            .FirstOrDefaultAsync(model => model.Id == request.ModelId);

        if (model is null)
        {
            return BadRequest("Модель автомобиля не найдена.");
        }

        car.ChangeClient(client);
        car.ChangeModel(model);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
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
