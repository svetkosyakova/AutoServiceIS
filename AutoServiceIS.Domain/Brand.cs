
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

    /// <summary>
    /// Добавляет модель к этой марке.
    /// </summary>
    public void AddModel(Model model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.BrandId = Id;
    }

    /// <summary>
    /// Возвращает модели, относящиеся к этой марке.
    /// </summary>
    public IEnumerable<Model> GetModels(IEnumerable<Model> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        return models
            .Where(model => model.BrandId == Id)
            .ToList();
    }
}
