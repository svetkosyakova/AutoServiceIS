
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет модель автомобиля.
/// </summary>
public sealed class Model : NamedEntity<Model>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Model()
    {
        Brand = null!;
    }

    /// <summary>
    /// Инициализирует новую модель автомобиля.
    /// </summary>
    public Model(string name, Brand brand)
        : base(name)
    {
        ArgumentNullException.ThrowIfNull(brand);

        Brand = brand;
        brand.Models.Add(this);
    }

    /// <summary>
    /// Марка автомобиля.
    /// </summary>
    public Brand Brand { get; private set; }

    /// <summary>
    /// Автомобили этой модели.
    /// </summary>
    public ISet<Car> Cars { get; private set; } = new HashSet<Car>();

    /// <summary>
    /// Изменяет название модели.
    /// </summary>
    public void Rename(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Изменяет марку автомобиля.
    /// </summary>
    public bool AddBrand(Brand brand)
    {
        ArgumentNullException.ThrowIfNull(brand);

        if (ReferenceEquals(Brand, brand))
        {
            return false;
        }

        Brand.Models.Remove(this);
        Brand = brand;
        brand.Models.Add(this);

        return true;
    }
}
