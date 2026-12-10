
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет сотрудника автосервиса.
/// </summary>
public class Employee
{
    /// <summary>
    /// Уникальный идентификатор сотрудника.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Фамилия, имя и отчество сотрудника.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Контактный телефон сотрудника.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Должность сотрудника.
    /// </summary>
    public string Position { get; set; } = string.Empty;

    /// <summary>
    /// Изменяет контактные данные сотрудника.
    /// </summary>
    public void UpdateContacts(string phone)
    {
        Phone = phone;
    }

    /// <summary>
    /// Возвращает информацию о сотруднике.
    /// </summary>
    public string GetInformation()
    {
        return $"{FullName}, {Position}, {Phone}";
    }
}
