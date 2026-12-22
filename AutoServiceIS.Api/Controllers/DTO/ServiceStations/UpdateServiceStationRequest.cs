
namespace AutoServiceIS.Api.DTO.ServiceStations;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для обновления станции обслуживания.</summary>
public sealed class UpdateServiceStationRequest
{
    /// <summary>Название станции обслуживания.</summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Адрес станции обслуживания.</summary>
    [Required]
    [MaxLength(250)]
    public string Address { get; init; } = string.Empty;

    /// <summary>Контактный телефон.</summary>
    [Required]
    [Phone]
    [MaxLength(20)]
    public string Phone { get; init; } = string.Empty;
}
