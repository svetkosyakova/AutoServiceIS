
namespace AutoServiceIS.Api.DTO.Works;

using System.ComponentModel.DataAnnotations;

public sealed class UpdateWorkRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal BaseCost { get; init; }
}
