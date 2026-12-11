
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет заказ-наряд на обслуживание автомобиля.
/// </summary>
public sealed class RepairOrder : NamedEntity<RepairOrder>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private RepairOrder()
    {
        Car = null!;
        ServiceStation = null!;
    }

    public RepairOrder(
        string name,
        Car car,
        ServiceStation serviceStation)
        : base(name)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(serviceStation);

        Car = car;
        ServiceStation = serviceStation;

        car.AddRepairOrder(this);
    }

    /// <summary>
    /// Автомобиль, принятый на обслуживание.
    /// </summary>
    public Car Car { get; private set; }

    /// <summary>
    /// Станция технического обслуживания.
    /// </summary>
    public ServiceStation ServiceStation { get; private set; }

    /// <summary>
    /// Дата создания заказ-наряда.
    /// </summary>
    public DateTime CreationDate { get; private init; } = DateTime.UtcNow;

    /// <summary>
    /// Дата завершения заказ-наряда.
    /// </summary>
    public DateTime? CompletionDate { get; private set; }

    /// <summary>
    /// Статус заказ-наряда.
    /// </summary>
    public string Status { get; private set; } = "Новый";

    /// <summary>
    /// Выполненные работы.
    /// </summary>
    public ISet<PerformedWork> PerformedWorks { get; private set; }
        = new HashSet<PerformedWork>();

    /// <summary>
    /// Использованные запчасти.
    /// </summary>
    public ISet<UsedPart> UsedParts { get; private set; }
        = new HashSet<UsedPart>();

    /// <summary>
    /// Завершает заказ-наряд.
    /// </summary>
    public void CloseOrder()
    {
        if (CompletionDate.HasValue)
        {
            return;
        }

        Status = "Завершён";
        CompletionDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Рассчитывает итоговую стоимость заказ-наряда.
    /// </summary>
    public decimal CalculateCost()
    {
        return PerformedWorks.Sum(work => work.CalculateCost())
            + UsedParts.Sum(part => part.CalculateCost());
    }
}
