
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет автомобиль клиента автосервиса.
/// </summary>
public sealed class Car : NamedEntity<Car>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Car()
    {
        LicensePlate = null!;
        Client = null!;
        Model = null!;
    }

    public Car(
        string vin,
        string licensePlate,
        int productionYear,
        Client client,
        Model model)
        : base(vin)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(licensePlate);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(model);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productionYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            productionYear,
            DateTime.Now.Year);

        LicensePlate = licensePlate.Trim();
        ProductionYear = productionYear;

        Client = client;
        Model = model;

        client.Cars.Add(this);
        model.Cars.Add(this);
    }

    /// <summary>
    /// Государственный регистрационный номер.
    /// </summary>
    public string LicensePlate { get; init; }

    /// <summary>
    /// Год выпуска автомобиля.
    /// </summary>
    public int ProductionYear { get; init; }

    /// <summary>
    /// Владелец автомобиля.
    /// </summary>
    public Client Client { get; set; }

    /// <summary>
    /// Модель автомобиля.
    /// </summary>
    public Model Model { get; set; }

    /// <summary>
    /// Заказы на обслуживание автомобиля.
    /// </summary>
    public ISet<RepairOrder> RepairOrders { get; private set; }
        = new HashSet<RepairOrder>();

    /// <summary>
    /// Добавляет заказ на обслуживание автомобиля.
    /// </summary>
    public bool AddRepairOrder(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (!ReferenceEquals(order.Car, this))
        {
            throw new ArgumentException(
                "Заказ относится к другому автомобилю.",
                nameof(order));
        }

        return RepairOrders.Add(order);
    }

    /// <summary>
    /// Изменяет владельца автомобиля.
    /// </summary>
    public bool ChangeClient(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        if (ReferenceEquals(Client, client))
        {
            return false;
        }

        Client.Cars.Remove(this);
        Client = client;
        client.Cars.Add(this);

        return true;
    }

    /// <summary>
    /// Изменяет модель автомобиля.
    /// </summary>
    public bool ChangeModel(Model model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (ReferenceEquals(Model, model))
        {
            return false;
        }

        Model.Cars.Remove(this);
        Model = model;
        model.Cars.Add(this);

        return true;
    }
}
