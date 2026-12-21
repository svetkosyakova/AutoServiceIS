using System.ComponentModel.DataAnnotations;

namespace AutoServiceIS.Api.DTO.RepairOrders;

/// <summary>Данные для добавления выполненной работы.</summary>
public sealed class AddPerformedWorkRequest
{
    /// <summary>Идентификатор вида работ.</summary>
    public Guid WorkId { get; init; }

    /// <summary>Стоимость выполненной работы.</summary>
    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Cost { get; init; }
}
