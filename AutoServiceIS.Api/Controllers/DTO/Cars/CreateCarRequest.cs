
namespace AutoServiceIS.Api.DTO.Cars;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для создания автомобиля.</summary>
public sealed class CreateCarRequest
{
    /// <summary>Идентификационный номер автомобиля (VIN).</summary>
    [Required]
    [StringLength(17, MinimumLength = 17)]
    public string Vin { get; init; } = string.Empty;

    /// <summary>Регистрационный номер автомобиля.</summary>
    [Required]
    [MaxLength(20)]
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Год выпуска автомобиля.</summary>
    [Range(1886, 2100)]
    public int ProductionYear { get; init; }

    /// <summary>Идентификатор клиента.</summary>
    [Required]
    public Guid ClientId { get; init; }

    /// <summary>Идентификатор модели автомобиля.</summary>
    [Required]
    public Guid ModelId { get; init; }
}
