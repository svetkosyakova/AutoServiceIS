
namespace AutoServiceIS.Api.DTO.Models;

public sealed class ModelResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public Guid BrandId { get; init; }

    public string BrandName { get; init; } = string.Empty;

    public int CarsCount { get; init; }
}
