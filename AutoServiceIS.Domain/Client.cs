
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет клиента автосервиса.
/// </summary>
public class Client
{
    /// <summary>
    /// Уникальный идентификатор клиента.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Фамилия, имя и отчество клиента.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефона клиента.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Адрес электронной почты клиента.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Изменяет контактные данные клиента.
    /// </summary>
    public void UpdateContacts(string phone, string email)
    {
        Phone = phone;
        Email = email;
    }
}
