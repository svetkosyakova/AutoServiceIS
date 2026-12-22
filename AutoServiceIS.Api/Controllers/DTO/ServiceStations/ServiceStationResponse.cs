
namespace AutoServiceIS.Api.DTO.ServiceStations;

/// <summary>Данные станции обслуживания.</summary>
public sealed class ServiceStationResponse
{
    /// <summary>Идентификатор станции обслуживания.</summary>
    public Guid Id { get; init; }

    /// <summary>Название станции обслуживания.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Адрес станции обслуживания.</summary>
    public string Address { get; init; } = string.Empty;

    /// <summary>Контактный телефон.</summary>
    public string Phone { get; init; } = string.Empty;
}
