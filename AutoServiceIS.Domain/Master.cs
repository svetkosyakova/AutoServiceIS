
namespace AutoServiceIS.Domain;

/// <summary>
/// Представляет мастера автосервиса.
/// </summary>
public class Master : Employee
{
    /// <summary>
    /// Специализация мастера.
    /// </summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Принимает заказ в работу.
    /// </summary>
    public void TakeOrder()
    {
    }

    /// <summary>
    /// Отмечает выполненную работу.
    /// </summary>
    public void MarkWorkAsCompleted()
    {
    }

    /// <summary>
    /// Завершает работу.
    /// </summary>
    public void CompleteWork()
    {
    }
}
