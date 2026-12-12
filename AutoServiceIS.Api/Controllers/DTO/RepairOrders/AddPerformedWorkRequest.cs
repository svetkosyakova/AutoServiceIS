using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.RepairOrders;

public sealed class AddPerformedWorkRequest
{
    public Guid WorkId { get; init; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal Cost { get; init; }
}