
namespace AutoServiceIS.Api.DTO.Clients;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Запрос на обновление данных клиента.
/// </summary>
public sealed class UpdateClientRequest
{
    /// <summary>
    /// ФИО клиента.
    /// </summary>
    [Required(ErrorMessage = "Укажите ФИО клиента.")]
    [MaxLength(200, ErrorMessage = "ФИО не должно превышать 200 символов.")]
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Номер телефона клиента.
    /// </summary>
    [Required(ErrorMessage = "Укажите номер телефона.")]
    [Phone(ErrorMessage = "Некорректный номер телефона.")]
    public string Phone { get; init; } = string.Empty;

    /// <summary>
    /// Электронная почта клиента.
    /// </summary>
    [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты.")]
    public string? Email { get; init; }
}

