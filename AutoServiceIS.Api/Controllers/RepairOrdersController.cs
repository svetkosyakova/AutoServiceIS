using AutoServiceIS.Api.DTO.RepairOrders;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceIS.Api.Controllers;

/// <summary>Операции с записями заказов-нарядов.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class RepairOrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>Создаёт контроллер для работы с данными заказов-нарядов.</summary>
    /// <param name="context">Контекст базы данных автосервиса.</param>
    public RepairOrdersController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Возвращает список заказов-нарядов.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RepairOrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RepairOrderResponse>>> GetAll()
    {
        var orders = await _context.RepairOrders
            .Include(order => order.Car)
            .Include(order => order.ServiceStation)
            .Include(order => order.PerformedWorks)
            .Include(order => order.UsedParts)
            .ToListAsync();

        return Ok(orders.Select(MapOrder));
    }

    /// <summary>Возвращает заказ-наряд по идентификатору.</summary>
    /// <param name="id">Идентификатор заказа-наряда.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RepairOrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<RepairOrderResponse>> GetById(Guid id)
    {
        var order = await _context.RepairOrders
            .Include(order => order.Car)
            .Include(order => order.ServiceStation)
            .Include(order => order.PerformedWorks)
            .Include(order => order.UsedParts)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return NotFound();

        return Ok(MapOrder(order));
    }

    /// <summary>Создаёт заказ-наряд.</summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(RepairOrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<RepairOrderResponse>> Create(
        CreateRepairOrderRequest request)
    {
        var car = await _context.Cars.FindAsync(request.CarId);

        if (car is null)
        {
            ModelState.AddModelError(nameof(request.CarId), "Автомобиль не найден.");
            return ValidationProblem(ModelState);
        }

        var station = await _context.ServiceStations
            .FindAsync(request.ServiceStationId);

        if (station is null)
        {
            ModelState.AddModelError(nameof(request.ServiceStationId), "Станция технического обслуживания не найдена.");
            return ValidationProblem(ModelState);
        }

        var order = new RepairOrder(
            request.Name,
            car,
            station);

        _context.RepairOrders.Add(order);
        await _context.SaveChangesAsync();

        await _context.Entry(order)
            .Reference(o => o.Car)
            .LoadAsync();

        await _context.Entry(order)
            .Reference(o => o.ServiceStation)
            .LoadAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = order.Id },
            MapOrder(order));
    }

    /// <summary>Добавляет выполненную работу в заказ-наряд.</summary>
    /// <param name="id">Идентификатор заказа-наряда.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPost("{id:guid}/works")]
    [ProducesResponseType(typeof(PerformedWorkResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<PerformedWorkResponse>> AddWork(
        Guid id,
        AddPerformedWorkRequest request)
    {
        var order = await _context.RepairOrders
            .Include(order => order.PerformedWorks)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя добавлять работы в завершённый заказ.");

        var work = await _context.Works.FindAsync(request.WorkId);

        if (work is null)
        {
            ModelState.AddModelError(nameof(request.WorkId), "Работа не найдена.");
            return ValidationProblem(ModelState);
        }

        var performedWork = new PerformedWork(
            order,
            work,
            request.Cost);

        await _context.SaveChangesAsync();

        return Ok(new PerformedWorkResponse
        {
            Id = performedWork.Id,
            WorkId = work.Id,
            WorkName = work.Name,
            Cost = performedWork.Cost,
            Result = performedWork.Result,
            CompletionDate = performedWork.CompletionDate
        });
    }

    /// <summary>Добавляет использованную запчасть в заказ-наряд.</summary>
    /// <param name="id">Идентификатор заказа-наряда.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPost("{id:guid}/parts")]
    [ProducesResponseType(typeof(UsedPartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<UsedPartResponse>> AddPart(
        Guid id,
        AddUsedPartRequest request)
    {
        var order = await _context.RepairOrders
            .Include(order => order.UsedParts)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя добавлять запчасти в завершённый заказ.");

        var part = await _context.Parts.FindAsync(request.PartId);

        if (part is null)
        {
            ModelState.AddModelError(nameof(request.PartId), "Запчасть не найдена.");
            return ValidationProblem(ModelState);
        }

        var usedPart = new UsedPart(
            order,
            part,
            request.Quantity,
            request.PriceAtUsage);

        await _context.SaveChangesAsync();

        return Ok(MapUsedPart(usedPart));
    }

    /// <summary>Изменяет количество использованной запчасти.</summary>
    /// <param name="id">Идентификатор заказа-наряда.</param>
    /// <param name="usedPartId">Идентификатор позиции запчасти.</param>
    /// <param name="quantity">Новое количество запчастей.</param>
    [HttpPut("{id:guid}/parts/{usedPartId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> UpdatePartQuantity(
        Guid id,
        Guid usedPartId,
        [FromQuery] int quantity)
    {
        var order = await _context.RepairOrders
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя изменять завершённый заказ.");

        var usedPart = await _context.UsedParts
            .FirstOrDefaultAsync(part =>
                part.Id == usedPartId &&
                part.RepairOrder.Id == id);

        if (usedPart is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "Использованная запчасть не найдена.");

        if (quantity <= 0)
        {
            ModelState.AddModelError(nameof(quantity), "Количество должно быть больше нуля.");
            return ValidationProblem(ModelState);
        }

        usedPart.UpdateQuantity(quantity);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Записывает результат выполненной работы.</summary>
    /// <param name="id">Идентификатор заказа-наряда.</param>
    /// <param name="performedWorkId">Идентификатор выполненной работы.</param>
    /// <param name="result">Описание результата работы.</param>
    [HttpPut("{id:guid}/works/{performedWorkId:guid}/result")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> RecordWorkResult(
        Guid id,
        Guid performedWorkId,
        [FromBody] string result)
    {
        var order = await _context.RepairOrders
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя изменять завершённый заказ.");

        var performedWork = await _context.PerformedWorks
            .FirstOrDefaultAsync(work =>
                work.Id == performedWorkId &&
                work.RepairOrder.Id == id);

        if (performedWork is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "Выполненная работа не найдена.");

        if (string.IsNullOrWhiteSpace(result))
        {
            ModelState.AddModelError(nameof(result), "Необходимо указать результат работы.");
            return ValidationProblem(ModelState);
        }

        performedWork.RecordResult(result);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Закрывает заказ-наряд.</summary>
    /// <param name="id">Идентификатор заказа-наряда.</param>
    [HttpPost("{id:guid}/close")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> CloseOrder(Guid id)
    {
        var order = await _context.RepairOrders.FindAsync(id);

        if (order is null)
            return NotFound();

        order.CloseOrder();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удаляет заказ-наряд.</summary>
    /// <param name="id">Идентификатор заказа-наряда.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var order = await _context.RepairOrders
            .Include(order => order.PerformedWorks)
            .Include(order => order.UsedParts)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return NotFound();

        if (order.PerformedWorks.Count > 0 ||
            order.UsedParts.Count > 0)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Нельзя удалить заказ-наряд, содержащий работы или запчасти.");
        }

        _context.RepairOrders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static RepairOrderResponse MapOrder(RepairOrder order)
    {
        return new RepairOrderResponse
        {
            Id = order.Id,
            Name = order.Name,
            CarId = order.Car.Id,
            CarName = order.Car.Name,
            LicensePlate = order.Car.LicensePlate,
            ServiceStationId = order.ServiceStation.Id,
            ServiceStationName = order.ServiceStation.Name,
            CreationDate = order.CreationDate,
            CompletionDate = order.CompletionDate,
            Status = order.Status,
            TotalCost = order.CalculateCost(),
            PerformedWorksCount = order.PerformedWorks.Count,
            UsedPartsCount = order.UsedParts.Count
        };
    }

    private static UsedPartResponse MapUsedPart(UsedPart usedPart)
    {
        return new UsedPartResponse
        {
            Id = usedPart.Id,
            PartId = usedPart.Part.Id,
            PartName = usedPart.Part.Name,
            Article = usedPart.Part.Article,
            Quantity = usedPart.Quantity,
            PriceAtUsage = usedPart.PriceAtUsage,
            TotalCost = usedPart.CalculateCost()
        };
    }
}
