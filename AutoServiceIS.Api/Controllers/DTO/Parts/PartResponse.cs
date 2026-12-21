namespace AutoServiceIS.Api.DTO.Parts;

/// <summary>Данные запчасти.</summary>
public sealed class PartResponse
{
    /// <summary>Идентификатор запчасти.</summary>
    public Guid Id { get; init; }
    /// <summary>Название запчасти.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Артикул запчасти.</summary>
    public string Article { get; init; } = string.Empty;
    /// <summary>Цена запчасти.</summary>
    public decimal Price { get; init; }
}
