
namespace AutoServiceIS.Api.DTO.Brands;

public sealed class BrandResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int ModelsCount { get; init; }
}
