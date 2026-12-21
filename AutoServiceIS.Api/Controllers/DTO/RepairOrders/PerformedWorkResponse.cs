namespace AutoServiceIS.Api.DTO.RepairOrders;

/// <summary>Данные выполненной работы.</summary>
public sealed class PerformedWorkResponse
{
    /// <summary>Идентификатор выполненной работы.</summary>
    public Guid Id { get; init; }

    /// <summary>Идентификатор вида работ.</summary>
    public Guid WorkId { get; init; }

    /// <summary>Название работы.</summary>
    public string WorkName { get; init; } = string.Empty;

    /// <summary>Стоимость выполненной работы.</summary>
    public decimal Cost { get; init; }

    /// <summary>Результат выполнения работы.</summary>
    public string? Result { get; init; }

    /// <summary>Дата завершения.</summary>
    public DateTime? CompletionDate { get; init; }
}
