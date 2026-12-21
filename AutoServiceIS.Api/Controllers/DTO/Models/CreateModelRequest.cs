
namespace AutoServiceIS.Api.DTO.Models;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для создания модели автомобиля.</summary>
public sealed class CreateModelRequest
{
    /// <summary>Название модели автомобиля.</summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Идентификатор марки.</summary>
    [Required]
    public Guid BrandId { get; init; }
}
