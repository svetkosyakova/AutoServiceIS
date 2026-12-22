
namespace AutoServiceIS.Api.DTO.Brands;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для создания марки.</summary>
public sealed class CreateBrandRequest
{
    /// <summary>Название марки.</summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
