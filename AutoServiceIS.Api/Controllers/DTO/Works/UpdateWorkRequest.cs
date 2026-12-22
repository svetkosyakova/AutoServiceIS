
namespace AutoServiceIS.Api.DTO.Works;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для обновления вида работ.</summary>
public sealed class UpdateWorkRequest
{
    /// <summary>Название вида работ.</summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Базовая стоимость работы.</summary>
    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal BaseCost { get; init; }
}
