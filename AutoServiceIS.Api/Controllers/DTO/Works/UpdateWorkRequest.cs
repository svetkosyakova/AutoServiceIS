
namespace AutoServiceIS.Api.DTO.Works;

using System.ComponentModel.DataAnnotations;

public sealed class UpdateWorkRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal BaseCost { get; init; }
}
