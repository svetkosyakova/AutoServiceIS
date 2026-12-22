using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.RepairOrders;

/// <summary>Данные для добавления использованной запчасти.</summary>
public sealed class AddUsedPartRequest
{
    /// <summary>Идентификатор запчасти.</summary>
    public Guid PartId { get; init; }

    /// <summary>Количество единиц запчасти.</summary>
    [Range(1, 100000)]
    public int Quantity { get; init; }

    /// <summary>Цена единицы на момент использования.</summary>
    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal PriceAtUsage { get; init; }
}
