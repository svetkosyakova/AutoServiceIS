using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.Parts;

public sealed class CreatePartRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Article { get; init; } = string.Empty;

    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; init; }
}