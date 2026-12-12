using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.RepairOrders;

public sealed class CreateRepairOrderRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    public Guid CarId { get; init; }

    public Guid ServiceStationId { get; init; }
}