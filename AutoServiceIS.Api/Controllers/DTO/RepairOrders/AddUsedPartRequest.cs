using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.RepairOrders;

public sealed class AddUsedPartRequest
{
    public Guid PartId { get; init; }

    [Range(1, 100000)]
    public int Quantity { get; init; }

    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal PriceAtUsage { get; init; }
}