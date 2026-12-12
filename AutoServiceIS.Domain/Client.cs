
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
    public Client(string fullName, string phone, string? email)
        : base(fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        Phone = phone.Trim();
        Email = email?.Trim();
    }

    public string Phone { get; private set; }

    public string? Email { get; private set; }

    public ISet<Car> Cars { get; private set; } = new HashSet<Car>();

    /// <summary>
    /// Обновляет данные клиента.
    /// </summary>
    public void UpdateDetails(string fullName, string phone, string? email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        Name = fullName;
        Phone = phone.Trim();
        Email = email?.Trim();
    }
}
