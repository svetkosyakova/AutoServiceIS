
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет марку автомобиля.
/// </summary>
public class Brand
{
    /// <summary>
    /// Уникальный идентификатор марки.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Название марки автомобиля.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Изменяет название марки.
    /// </summary>
    public void UpdateData(string name)
    {
        Name = name;
    }
}
