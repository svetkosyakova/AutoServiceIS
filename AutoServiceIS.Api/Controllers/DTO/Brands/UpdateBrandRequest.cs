
namespace AutoServiceIS.Api.DTO.Brands;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для обновления марки.</summary>
public sealed class UpdateBrandRequest
{
    /// <summary>Название марки.</summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
