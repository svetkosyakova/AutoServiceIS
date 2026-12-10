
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

    /// <summary>
    /// Возвращает заказ-наряды, оформленные на этой СТО.
    /// </summary>
    public IEnumerable<RepairOrder> GetOrders(IEnumerable<RepairOrder> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        return orders
            .Where(order => order.ServiceStationId == Id)
            .ToList();
    }

    /// <summary>
    /// Возвращает переданный список сотрудников.
    /// </summary>
    public IEnumerable<Employee> GetEmployees(IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);
        return employees.ToList();
    }
}
