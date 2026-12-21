using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.Parts;

/// <summary>Данные для создания запчасти.</summary>
public sealed class CreatePartRequest
{
    /// <summary>Название запчасти.</summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Артикул запчасти.</summary>
    [Required]
    [MaxLength(50)]
    public string Article { get; init; } = string.Empty;

    /// <summary>Цена запчасти.</summary>
    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; init; }
}
