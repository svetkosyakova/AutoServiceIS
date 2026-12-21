
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.ServiceStations;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>Операции с записями станций обслуживания.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class ServiceStationsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    /// <summary>Создаёт контроллер для работы с данными станций обслуживания.</summary>
    /// <param name="dbContext">Контекст базы данных автосервиса.</param>
    public ServiceStationsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>Возвращает список станций обслуживания.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ServiceStationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ServiceStationResponse>>> GetAll()
    {
        var stations = await dbContext.ServiceStations
            .AsNoTracking()
            .Select(station => new ServiceStationResponse
            {
                Id = station.Id,
                Name = station.Name,
                Address = station.Address,
                Phone = station.Phone
            })
            .ToListAsync();

        return Ok(stations);
    }

    /// <summary>Возвращает станцию обслуживания по идентификатору.</summary>
    /// <param name="id">Идентификатор станции обслуживания.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ServiceStationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<ServiceStationResponse>> GetById(Guid id)
    {
        var station = await dbContext.ServiceStations
            .AsNoTracking()
            .Where(station => station.Id == id)
            .Select(station => new ServiceStationResponse
            {
                Id = station.Id,
                Name = station.Name,
                Address = station.Address,
                Phone = station.Phone
            })
            .FirstOrDefaultAsync();

        if (station is null)
        {
            return NotFound();
        }

        return Ok(station);
    }

    /// <summary>Создаёт станцию обслуживания.</summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(ServiceStationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<ServiceStationResponse>> Create(
        CreateServiceStationRequest request)
    {
        var station = new ServiceStation(
            request.Name,
            request.Address,
            request.Phone);

        dbContext.ServiceStations.Add(station);

        await dbContext.SaveChangesAsync();

        var response = new ServiceStationResponse
        {
            Id = station.Id,
            Name = station.Name,
            Address = station.Address,
            Phone = station.Phone
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = station.Id },
            response);
    }

    /// <summary>Обновляет данные станции обслуживания.</summary>
    /// <param name="id">Идентификатор станции обслуживания.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateServiceStationRequest request)
    {
        var station = await dbContext.ServiceStations.FindAsync(id);

        if (station is null)
        {
            return NotFound();
        }

        station.UpdateDetails(
            request.Name,
            request.Address,
            request.Phone);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удаляет станцию обслуживания.</summary>
    /// <param name="id">Идентификатор станции обслуживания.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var station = await dbContext.ServiceStations.FindAsync(id);

        if (station is null)
        {
            return NotFound();
        }

        dbContext.ServiceStations.Remove(station);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
