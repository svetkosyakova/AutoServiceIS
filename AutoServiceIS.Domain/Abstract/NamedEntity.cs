
namespace AutoServiceIS.Domain.Abstract;

/// <summary>
/// Базовый класс для именованных сущностей.
/// </summary>
public abstract class NamedEntity<T>
    where T : NamedEntity<T>
{
    private string name = string.Empty;

    /// <summary>
    /// Уникальный идентификатор сущности.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Конструктор для Entity Framework Core.
    /// </summary>
    protected NamedEntity()
    {
    }

    /// <summary>
    /// Инициализирует новую именованную сущность.
    /// </summary>
    /// <param name="name">Название сущности.</param>
    protected NamedEntity(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Название сущности.
    /// </summary>
    public string Name
    {
        get => name;
        protected set => name = value.TrimOrNull()
            ?? throw new ArgumentException("Неправильное имя", nameof(value));
    }
}
