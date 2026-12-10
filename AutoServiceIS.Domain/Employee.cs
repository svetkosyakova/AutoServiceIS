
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
    /// Изменяет контактный телефон сотрудника.
    /// </summary>
    public void UpdateContacts(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException(
                "Номер телефона не может быть пустым.",
                nameof(phone));
        }

        Phone = phone;
    }

    /// <summary>
    /// Возвращает информацию о сотруднике.
    /// </summary>
    public string GetInformation()
    {
        return $"Сотрудник: {FullName}, должность: {Position}, телефон: {Phone}";
    }
}
