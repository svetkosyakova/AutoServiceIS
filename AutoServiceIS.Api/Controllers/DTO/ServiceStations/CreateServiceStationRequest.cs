
namespace AutoServiceIS.Api.DTO.ServiceStations;

using System.ComponentModel.DataAnnotations;

public sealed class CreateServiceStationRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Address { get; init; } = string.Empty;

    [Required]
    [Phone]
    [MaxLength(20)]
    public string Phone { get; init; } = string.Empty;
}
