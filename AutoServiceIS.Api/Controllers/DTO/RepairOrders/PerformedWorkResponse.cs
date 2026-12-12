namespace AutoServiceIS.Api.DTO.RepairOrders;

public sealed class PerformedWorkResponse
{
    public Guid Id { get; init; }

    public Guid WorkId { get; init; }

    public string WorkName { get; init; } = string.Empty;

    public decimal Cost { get; init; }

    public string? Result { get; init; }

    public DateTime? CompletionDate { get; init; }
}