
namespace AutoServiceIS.Api.Controllers;

using AutoServiceIS.Api.DTO.Clients;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Контроллер для управления клиентами автосервиса.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class ClientsController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public ClientsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>
    /// Получает список всех клиентов.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClientResponse>>> GetAll()
    {
        var clients = await dbContext.Clients
            .AsNoTracking()
            .Select(client => new ClientResponse
            {
                Id = client.Id,
                FullName = client.Name,
                Phone = client.Phone,
                Email = client.Email
            })
            .ToListAsync();

        return Ok(clients);
    }

    /// <summary>
    /// Получает клиента по идентификатору.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClientResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientResponse>> GetById(Guid id)
    {
        var client = await dbContext.Clients
            .AsNoTracking()
            .Where(client => client.Id == id)
            .Select(client => new ClientResponse
            {
                Id = client.Id,
                FullName = client.Name,
                Phone = client.Phone,
                Email = client.Email
            })
            .FirstOrDefaultAsync();

        if (client is null)
        {
            return NotFound();
        }

        return Ok(client);
    }

    /// <summary>
    /// Создаёт нового клиента.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClientResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClientResponse>> Create(
        CreateClientRequest request)
    {
        var client = new Client(
            request.FullName,
            request.Phone,
            request.Email);

        dbContext.Clients.Add(client);
        await dbContext.SaveChangesAsync();

        var response = new ClientResponse
        {
            Id = client.Id,
            FullName = client.Name,
            Phone = client.Phone,
            Email = client.Email
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = client.Id },
            response);
    }

    /// <summary>
    /// Обновляет данные клиента.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateClientRequest request)
    {
        var client = await dbContext.Clients.FindAsync(id);

        if (client is null)
        {
            return NotFound();
        }

        client.UpdateDetails(
            request.FullName,
            request.Phone,
            request.Email);

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаляет клиента.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var client = await dbContext.Clients.FindAsync(id);

        if (client is null)
        {
            return NotFound();
        }

        dbContext.Clients.Remove(client);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
