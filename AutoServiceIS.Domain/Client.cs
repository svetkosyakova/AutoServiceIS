
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет клиента автосервиса.
/// </summary>
public sealed class Client : NamedEntity<Client>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Client()
    {
        Phone = null!;
    }

    /// <summary>
    /// Инициализирует нового клиента.
    /// </summary>
    /// <param name="fullName">ФИО клиента.</param>
    /// <param name="phone">Номер телефона.</param>
    /// <param name="email">Электронная почта.</param>
    public Client(string fullName, string phone, string email)
        : base(fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        Phone = phone.Trim();
        Email = email?.Trim();
    }

    /// <summary>
    /// Номер телефона клиента.
    /// </summary>
    public string Phone { get; private set; }

    /// <summary>
    /// Адрес электронной почты клиента.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Автомобили клиента.
    /// </summary>
    public ISet<Car> Cars { get; private set; } = new HashSet<Car>();
}
