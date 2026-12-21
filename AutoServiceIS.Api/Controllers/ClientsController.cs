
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

    /// <summary>Создаёт контроллер для работы с данными клиентов.</summary>
    /// <param name="dbContext">Контекст базы данных автосервиса.</param>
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
    /// <param name="id">Идентификатор клиента.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClientResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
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
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(ClientResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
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
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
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
    /// <param name="id">Идентификатор клиента.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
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
