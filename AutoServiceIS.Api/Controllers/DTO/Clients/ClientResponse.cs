
namespace AutoServiceIS.Api.DTO.Clients;

/// <summary>
/// Ответ с информацией о клиенте.
/// </summary>
public sealed class ClientResponse
{
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// ФИО клиента.
    /// </summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Номер телефона клиента.
    /// </summary>
    public string Phone { get; init; } = string.Empty;

    /// <summary>
    /// Электронная почта клиента.
    /// </summary>
    public string? Email { get; init; }
}
