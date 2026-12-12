
namespace AutoServiceIS.Api.DTO.Works;

public sealed class WorkResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public decimal BaseCost { get; init; }
}
