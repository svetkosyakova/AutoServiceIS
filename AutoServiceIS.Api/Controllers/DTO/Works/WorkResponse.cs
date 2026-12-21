
namespace AutoServiceIS.Api.DTO.Works;

/// <summary>Данные вида работ.</summary>
public sealed class WorkResponse
{
    /// <summary>Идентификатор вида работ.</summary>
    public Guid Id { get; init; }

    /// <summary>Название вида работ.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Описание работы.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Базовая стоимость работы.</summary>
    public decimal BaseCost { get; init; }
}
