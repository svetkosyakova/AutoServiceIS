namespace AutoServiceIS.Api.DTO.RepairOrders;

/// <summary>Данные заказа-наряда.</summary>
public sealed class RepairOrderResponse
{
    /// <summary>Идентификатор заказа-наряда.</summary>
    public Guid Id { get; init; }

    /// <summary>Название заказа-наряда.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Идентификатор автомобиля.</summary>
    public Guid CarId { get; init; }

    /// <summary>VIN автомобиля.</summary>
    public string CarName { get; init; } = string.Empty;

    /// <summary>Регистрационный номер автомобиля.</summary>
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Идентификатор станции обслуживания.</summary>
    public Guid ServiceStationId { get; init; }

    /// <summary>Название станции обслуживания.</summary>
    public string ServiceStationName { get; init; } = string.Empty;

    /// <summary>Дата открытия заказа.</summary>
    public DateTime CreationDate { get; init; }

    /// <summary>Дата завершения.</summary>
    public DateTime? CompletionDate { get; init; }

    /// <summary>Текущий статус заказа.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Итоговая стоимость.</summary>
    public decimal TotalCost { get; init; }

    /// <summary>Количество выполненных работ.</summary>
    public int PerformedWorksCount { get; init; }

    /// <summary>Количество позиций использованных запчастей.</summary>
    public int UsedPartsCount { get; init; }
}
