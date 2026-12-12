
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
    public ServiceStation(string name, string address, string phone)
        : base(name)
    {
        ValidateDetails(address, phone);

        Address = address.Trim();
        Phone = phone.Trim();
    }

    /// <summary>
    /// Адрес станции технического обслуживания.
    /// </summary>
    public string Address { get; private set; }

    /// <summary>
    /// Контактный телефон станции.
    /// </summary>
    public string Phone { get; private set; }

    /// <summary>
    /// Изменяет название, адрес и телефон станции.
    /// </summary>
    public void UpdateDetails(string name, string address, string phone)
    {
        ValidateDetails(address, phone);

        Name = name;
        Address = address.Trim();
        Phone = phone.Trim();
    }

    private static void ValidateDetails(string address, string phone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);
    }
}
