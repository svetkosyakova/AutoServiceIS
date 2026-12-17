// <copyright file="StringExtensions.cs" company="AutoServiceIS">
// Copyright (c) AutoServiceIS. All rights reserved.
// </copyright>

namespace AutoServiceIS.Domain.Abstractions;

/// <summary>
/// Методы расширения для строк.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Удаляет пробелы в начале и конце строки.
    /// Возвращает null, если строка пустая или состоит из пробелов.
    /// </summary>
    /// <param name="value">Исходная строка.</param>
    /// <returns>Очищенная строка или null.</returns>
    public static string? TrimOrNull(this string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
