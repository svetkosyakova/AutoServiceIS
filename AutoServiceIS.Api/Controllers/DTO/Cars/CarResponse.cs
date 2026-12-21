
namespace AutoServiceIS.Api.DTO.Cars;

/// <summary>
/// Ответ с информацией об автомобиле.
/// </summary>
public sealed class CarResponse
{
    /// <summary>Идентификатор автомобиля.</summary>
    public Guid Id { get; init; }

    /// <summary>Идентификационный номер автомобиля (VIN).</summary>
    public string Vin { get; init; } = string.Empty;

    /// <summary>Регистрационный номер автомобиля.</summary>
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Год выпуска автомобиля.</summary>
    public int ProductionYear { get; init; }

    /// <summary>Идентификатор клиента.</summary>
    public Guid ClientId { get; init; }

    /// <summary>ФИО владельца.</summary>
    public string ClientName { get; init; } = string.Empty;

    /// <summary>Идентификатор модели автомобиля.</summary>
    public Guid ModelId { get; init; }

    /// <summary>Название модели.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Название марки.</summary>
    public string BrandName { get; init; } = string.Empty;
}
