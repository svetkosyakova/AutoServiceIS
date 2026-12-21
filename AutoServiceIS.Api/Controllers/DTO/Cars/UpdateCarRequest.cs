
namespace AutoServiceIS.Api.DTO.Cars;

using System.ComponentModel.DataAnnotations;

/// <summary>Данные для обновления автомобиля.</summary>
public sealed class UpdateCarRequest
{
    /// <summary>Идентификатор клиента.</summary>
    [Required]
    public Guid ClientId { get; init; }

    /// <summary>Идентификатор модели автомобиля.</summary>
    [Required]
    public Guid ModelId { get; init; }
}
