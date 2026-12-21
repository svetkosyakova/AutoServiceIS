
namespace AutoServiceIS.Api.DTO.Models;

/// <summary>Данные модели автомобиля.</summary>
public sealed class ModelResponse
{
    /// <summary>Идентификатор модели автомобиля.</summary>
    public Guid Id { get; init; }

    /// <summary>Название модели автомобиля.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Идентификатор марки.</summary>
    public Guid BrandId { get; init; }

    /// <summary>Название марки.</summary>
    public string BrandName { get; init; } = string.Empty;

    /// <summary>Количество автомобилей.</summary>
    public int CarsCount { get; init; }
}
