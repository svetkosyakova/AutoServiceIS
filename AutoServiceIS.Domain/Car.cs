
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет автомобиль клиента автосервиса.
/// </summary>
public class Car
{
    /// <summary>
    /// Уникальный идентификатор автомобиля.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Идентификатор владельца автомобиля.
    /// </summary>
    public Guid ClientId { get; set; }

    /// <summary>
    /// Идентификатор модели автомобиля.
    /// </summary>
    public Guid ModelId { get; set; }

    /// <summary>
    /// VIN автомобиля.
    /// </summary>
    public string VIN { get; set; } = string.Empty;

    /// <summary>
    /// Государственный регистрационный номер.
    /// </summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>
    /// Год выпуска автомобиля.
    /// </summary>
    public int ProductionYear { get; set; }

    /// <summary>
    /// Изменяет основные данные автомобиля.
    /// </summary>
    public void UpdateData(
        string vin,
        string licensePlate,
        int productionYear)
    {
        VIN = vin;
        LicensePlate = licensePlate;
        ProductionYear = productionYear;
    }

    /// <summary>
    /// Возвращает историю заказ-нарядов автомобиля.
    /// </summary>
    public IEnumerable<RepairOrder> GetOrderHistory(
        IEnumerable<RepairOrder> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        return orders
            .Where(order => order.CarId == Id)
            .ToList();
    }
}
