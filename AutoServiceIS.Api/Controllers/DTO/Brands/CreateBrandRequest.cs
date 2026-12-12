
namespace AutoServiceIS.Api.DTO.Brands;

using System.ComponentModel.DataAnnotations;

public sealed class CreateBrandRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
