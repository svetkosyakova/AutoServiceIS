
namespace AutoServiceIS.Api.DTO.Brands;

/// <summary>Данные марки.</summary>
public sealed class BrandResponse
{
    /// <summary>Идентификатор марки.</summary>
    public Guid Id { get; init; }

    /// <summary>Название марки.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Количество моделей.</summary>
    public int ModelsCount { get; init; }
}
