namespace AutoServiceIS.Api.DTO.RepairOrders;

public sealed class UsedPartResponse
{
    public Guid Id { get; init; }

    public Guid PartId { get; init; }

    public string PartName { get; init; } = string.Empty;

    public string Article { get; init; } = string.Empty;

    public int Quantity { get; init; }

    public decimal PriceAtUsage { get; init; }

    public decimal TotalCost { get; init; }
}