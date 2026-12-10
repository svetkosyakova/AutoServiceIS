
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет станцию технического обслуживания автомобилей.
/// </summary>
public class ServiceStation
{
    /// <summary>
    /// Уникальный идентификатор СТО.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Название станции технического обслуживания.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Адрес СТО.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Контактный телефон СТО.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Изменяет данные станции технического обслуживания.
    /// </summary>
    public void UpdateData(string name, string address, string phone)
    {
        Name = name;
        Address = address;
        Phone = phone;
    }
}
