
namespace AutoServiceIS.Domain.Abstract;

/// <summary>
/// Методы расширения для строк.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Удаляет пробелы в начале и конце строки.
    /// Возвращает null, если строка пустая или состоит из пробелов.
    /// </summary>
    public static string? TrimOrNull(this string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
