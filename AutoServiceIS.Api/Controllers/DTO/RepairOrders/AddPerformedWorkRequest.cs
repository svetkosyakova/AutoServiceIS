using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.RepairOrders;

public sealed class AddPerformedWorkRequest
{
    public Guid WorkId { get; init; }

    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Cost { get; init; }
}