
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет станцию технического обслуживания автомобилей.
/// </summary>
public sealed class ServiceStation : NamedEntity<ServiceStation>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private ServiceStation()
    {
        Address = null!;
        Phone = null!;
    }

    /// <summary>
    /// Инициализирует новую станцию технического обслуживания.
    /// </summary>
    /// <param name="name">Название станции.</param>
    /// <param name="address">Адрес станции.</param>
    /// <param name="phone">Контактный телефон.</param>
    public ServiceStation(string name, string address, string phone)
        : base(name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        Address = address.Trim();
        Phone = phone.Trim();
    }

    /// <summary>
    /// Адрес станции технического обслуживания.
    /// </summary>
    public string Address { get; private init; }

    /// <summary>
    /// Контактный телефон станции.
    /// </summary>
    public string Phone { get; private init; }
}
