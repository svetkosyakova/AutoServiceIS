
namespace AutoServiceIS.Api.DTO.Cars;

using System.ComponentModel.DataAnnotations;

public sealed class UpdateCarRequest
{
    [Required]
    public Guid ClientId { get; init; }

    [Required]
    public Guid ModelId { get; init; }
}
