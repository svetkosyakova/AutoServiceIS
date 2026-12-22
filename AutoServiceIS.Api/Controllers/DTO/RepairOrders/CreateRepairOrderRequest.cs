using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.RepairOrders;

/// <summary>Данные для создания заказа-наряда.</summary>
public sealed class CreateRepairOrderRequest
{
    /// <summary>Название заказа-наряда.</summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Идентификатор автомобиля.</summary>
    public Guid CarId { get; init; }

    /// <summary>Идентификатор станции обслуживания.</summary>
    public Guid ServiceStationId { get; init; }
}
