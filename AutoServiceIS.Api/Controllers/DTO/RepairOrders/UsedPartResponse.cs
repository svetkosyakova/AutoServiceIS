namespace AutoServiceIS.Api.DTO.RepairOrders;

/// <summary>Данные использованной запчасти.</summary>
public sealed class UsedPartResponse
{
    /// <summary>Идентификатор использованной запчасти.</summary>
    public Guid Id { get; init; }

    /// <summary>Идентификатор запчасти.</summary>
    public Guid PartId { get; init; }

    /// <summary>Название запчасти.</summary>
    public string PartName { get; init; } = string.Empty;

    /// <summary>Артикул запчасти.</summary>
    public string Article { get; init; } = string.Empty;

    /// <summary>Количество единиц запчасти.</summary>
    public int Quantity { get; init; }

    /// <summary>Цена единицы на момент использования.</summary>
    public decimal PriceAtUsage { get; init; }

    /// <summary>Итоговая стоимость.</summary>
    public decimal TotalCost { get; init; }
}
