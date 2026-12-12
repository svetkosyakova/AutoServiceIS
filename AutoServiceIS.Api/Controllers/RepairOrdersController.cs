using AutoServiceIS.Api.DTO.RepairOrders;
using AutoServiceIS.Domain;
using AutoServiceIS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceIS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RepairOrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public RepairOrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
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

    [HttpGet("{id:guid}")]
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

    [HttpPost]
    public async Task<ActionResult<RepairOrderResponse>> Create(
        CreateRepairOrderRequest request)
    {
        var car = await _context.Cars.FindAsync(request.CarId);

        if (car is null)
            return BadRequest("Автомобиль не найден.");

        var station = await _context.ServiceStations
            .FindAsync(request.ServiceStationId);

        if (station is null)
            return BadRequest("Станция технического обслуживания не найдена.");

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

    [HttpPost("{id:guid}/works")]
    public async Task<ActionResult<PerformedWorkResponse>> AddWork(
        Guid id,
        AddPerformedWorkRequest request)
    {
        var order = await _context.RepairOrders
            .Include(order => order.PerformedWorks)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return NotFound("Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Conflict("Нельзя добавлять работы в завершённый заказ.");

        var work = await _context.Works.FindAsync(request.WorkId);

        if (work is null)
            return BadRequest("Работа не найдена.");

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

    [HttpPost("{id:guid}/parts")]
    public async Task<ActionResult<UsedPartResponse>> AddPart(
        Guid id,
        AddUsedPartRequest request)
    {
        var order = await _context.RepairOrders
            .Include(order => order.UsedParts)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return NotFound("Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Conflict("Нельзя добавлять запчасти в завершённый заказ.");

        var part = await _context.Parts.FindAsync(request.PartId);

        if (part is null)
            return BadRequest("Запчасть не найдена.");

        var usedPart = new UsedPart(
            order,
            part,
            request.Quantity,
            request.PriceAtUsage);

        await _context.SaveChangesAsync();

        return Ok(MapUsedPart(usedPart));
    }

    [HttpPut("{id:guid}/parts/{usedPartId:guid}")]
    public async Task<IActionResult> UpdatePartQuantity(
        Guid id,
        Guid usedPartId,
        [FromQuery] int quantity)
    {
        var order = await _context.RepairOrders
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return NotFound("Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Conflict("Нельзя изменять завершённый заказ.");

        var usedPart = await _context.UsedParts
            .FirstOrDefaultAsync(part =>
                part.Id == usedPartId &&
                part.RepairOrder.Id == id);

        if (usedPart is null)
            return NotFound("Использованная запчасть не найдена.");

        if (quantity <= 0)
            return BadRequest("Количество должно быть больше нуля.");

        usedPart.UpdateQuantity(quantity);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id:guid}/works/{performedWorkId:guid}/result")]
    public async Task<IActionResult> RecordWorkResult(
        Guid id,
        Guid performedWorkId,
        [FromBody] string result)
    {
        var order = await _context.RepairOrders
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
            return NotFound("Заказ-наряд не найден.");

        if (order.CompletionDate.HasValue)
            return Conflict("Нельзя изменять завершённый заказ.");

        var performedWork = await _context.PerformedWorks
            .FirstOrDefaultAsync(work =>
                work.Id == performedWorkId &&
                work.RepairOrder.Id == id);

        if (performedWork is null)
            return NotFound("Выполненная работа не найдена.");

        if (string.IsNullOrWhiteSpace(result))
            return BadRequest("Необходимо указать результат работы.");

        performedWork.RecordResult(result);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> CloseOrder(Guid id)
    {
        var order = await _context.RepairOrders.FindAsync(id);

        if (order is null)
            return NotFound();

        order.CloseOrder();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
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
            return Conflict(
                "Нельзя удалить заказ-наряд, содержащий работы или запчасти.");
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