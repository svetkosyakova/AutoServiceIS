
namespace AutoServiceIS.Api.DTO.Cars;

using System.ComponentModel.DataAnnotations;

public sealed class CreateCarRequest
{
    [Required]
    [StringLength(17, MinimumLength = 17)]
    public string Vin { get; init; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string LicensePlate { get; init; } = string.Empty;

    [Range(1886, 2100)]
    public int ProductionYear { get; init; }

    [Required]
    public Guid ClientId { get; init; }

    [Required]
    public Guid ModelId { get; init; }
}
