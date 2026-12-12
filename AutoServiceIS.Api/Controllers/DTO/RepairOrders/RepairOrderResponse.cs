namespace AutoServiceIS.Api.DTO.RepairOrders;

public sealed class RepairOrderResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public Guid CarId { get; init; }

    public string CarName { get; init; } = string.Empty;

    public string LicensePlate { get; init; } = string.Empty;

    public Guid ServiceStationId { get; init; }

    public string ServiceStationName { get; init; } = string.Empty;

    public DateTime CreationDate { get; init; }

    public DateTime? CompletionDate { get; init; }

    public string Status { get; init; } = string.Empty;

    public decimal TotalCost { get; init; }

    public int PerformedWorksCount { get; init; }

    public int UsedPartsCount { get; init; }
}