namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class RepairOrderTests
{
    [Test]
    public void Constructor_ValidReferences_CreatesOpenOrderAndLinksCar()
    {
        // arrange
        var car = DomainCases.CreateCar();
        var station = DomainCases.CreateStation();

        // act
        var order = new RepairOrder(" Order 1 ", car, station);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(order.Name, Is.EqualTo("Order 1"));
            Assert.That(order.Car, Is.SameAs(car));
            Assert.That(order.ServiceStation, Is.SameAs(station));
            Assert.That(car.RepairOrders, Does.Contain(order));
            Assert.That(order.Status, Is.EqualTo("Новый"));
            Assert.That(order.CompletionDate, Is.Null);
            Assert.That(order.PerformedWorks, Is.Empty);
            Assert.That(order.UsedParts, Is.Empty);
            Assert.That(order.CalculateCost(), Is.Zero);
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidName_Throws(string? value)
    {
        // act & assert
        Assert.Throws<ArgumentException>(() => new RepairOrder(value!, DomainCases.CreateCar(), DomainCases.CreateStation()));
    }

    [Test]
    public void Constructor_NullCar_Throws()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => new RepairOrder("Order", null!, DomainCases.CreateStation()));
    }

    [Test]
    public void Constructor_NullStation_Throws()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => new RepairOrder("Order", DomainCases.CreateCar(), null!));
    }

    [Test]
    public void CalculateCost_MultipleWorksAndParts_SumsAllLineTotals()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var work = new Work("Inspection", "Check brakes", 100m);
        var part = new Part("Bolt", "B1", 10m);
        _ = new PerformedWork(order, work, 17.50m);
        _ = new PerformedWork(order, work, 8m);
        _ = new UsedPart(order, part, 2, 3.25m);
        _ = new UsedPart(order, part, 3, 1.10m);

        // act
        var total = order.CalculateCost();

        // assert
        Assert.That(total, Is.EqualTo(35.30m));
    }

    [Test]
    public void CloseOrder_OpenOrder_SetsStatusAndCompletionTime()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var before = DateTime.UtcNow;

        // act
        order.CloseOrder();

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(order.Status, Is.EqualTo("Завершён"));
            Assert.That(order.CompletionDate, Is.InRange(before, DateTime.UtcNow));
        }
    }

    [Test]
    public void CloseOrder_AlreadyClosed_PreservesCompletion()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        order.CloseOrder();
        var closedAt = order.CompletionDate;

        // act
        order.CloseOrder();

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(order.CompletionDate, Is.EqualTo(closedAt));
            Assert.That(order.Status, Is.EqualTo("Завершён"));
        }
    }
}
