
namespace AutoServiceIS.Api.DTO.ServiceStations;

public sealed class ServiceStationResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Address { get; init; } = string.Empty;

    public string Phone { get; init; } = string.Empty;
}
