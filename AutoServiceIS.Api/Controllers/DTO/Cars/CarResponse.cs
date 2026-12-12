
namespace AutoServiceIS.Api.DTO.Cars;

/// <summary>
/// Ответ с информацией об автомобиле.
/// </summary>
public sealed class CarResponse
{
    public Guid Id { get; init; }

    public string Vin { get; init; } = string.Empty;

    public string LicensePlate { get; init; } = string.Empty;

    public int ProductionYear { get; init; }

    public Guid ClientId { get; init; }

    public string ClientName { get; init; } = string.Empty;

    public Guid ModelId { get; init; }

    public string ModelName { get; init; } = string.Empty;

    public string BrandName { get; init; } = string.Empty;
}
