namespace AutoServiceIS.Api.DTO.Parts;

public sealed class PartResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Article { get; init; } = string.Empty;
    public decimal Price { get; init; }
}