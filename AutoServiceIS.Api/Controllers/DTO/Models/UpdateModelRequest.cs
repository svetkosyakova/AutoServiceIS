
namespace AutoServiceIS.Api.DTO.Models;

using System.ComponentModel.DataAnnotations;

public sealed class UpdateModelRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public Guid BrandId { get; init; }
}
