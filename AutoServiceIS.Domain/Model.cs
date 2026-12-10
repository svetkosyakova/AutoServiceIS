
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет модель автомобиля определённой марки.
/// </summary>
public class Model
{
    /// <summary>
    /// Уникальный идентификатор модели.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Идентификатор марки автомобиля.
    /// </summary>
    public Guid BrandId { get; set; }

    /// <summary>
    /// Название модели автомобиля.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Возвращает информацию о модели автомобиля.
    /// </summary>
    public string GetInformation()
    {
        return Name;
    }

    /// <summary>
    /// Изменяет название модели.
    /// </summary>
    public void UpdateData(string name)
    {
        Name = name;
    }
}
