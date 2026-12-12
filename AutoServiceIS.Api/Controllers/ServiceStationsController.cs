
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.ServiceStations;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public sealed class ServiceStationsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public ServiceStationsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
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

    [HttpGet("{id:guid}")]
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

    [HttpPost]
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

    [HttpPut("{id:guid}")]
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

    [HttpDelete("{id:guid}")]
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
