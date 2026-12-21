
namespace AutoServiceIS.Api.DTO.Works;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для создания вида работ.</summary>
public sealed class CreateWorkRequest
{
    /// <summary>Название вида работ.</summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Описание работы.</summary>
    [Required]
    [MaxLength(500)]
    public string Description { get; init; } = string.Empty;

    /// <summary>Базовая стоимость работы.</summary>
    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal BaseCost { get; init; }
}
