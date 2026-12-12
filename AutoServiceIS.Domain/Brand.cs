
namespace AutoServiceIS.Domain;

using AutoServiceIS.Domain.Abstract;

/// <summary>
/// Представляет марку автомобиля.
/// </summary>
public sealed class Brand : NamedEntity<Brand>
{
    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    private Brand()
    {
    }

    /// <summary>
    /// Инициализирует новую марку автомобиля.
    /// </summary>
    /// <param name="name">Название марки.</param>
    public Brand(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Модели автомобилей этой марки.
    /// </summary>
    public ISet<Model> Models { get; private set; } = new HashSet<Model>();

    /// <summary>
    /// Изменяет название марки.
    /// </summary>
    /// <param name="name">Новое название марки.</param>
    public void Rename(string name)
    {
        Name = name;
    }
}
