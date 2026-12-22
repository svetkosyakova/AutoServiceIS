namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class UsedPartTests
{
    [Test]
    public void Constructor_OneItemAtZeroPrice_LinksOrderAndPart()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var part = new Part("Bolt", "B1", 10m);

        // act
        var line = new UsedPart(order, part, 1, 0m);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(line.RepairOrder, Is.SameAs(order));
            Assert.That(line.Part, Is.SameAs(part));
            Assert.That(line.Quantity, Is.EqualTo(1));
            Assert.That(line.PriceAtUsage, Is.Zero);
            Assert.That(order.UsedParts, Does.Contain(line));
            Assert.That(part.UsedParts, Does.Contain(line));
        }
    }

    [Test]
    public void Constructor_NullOrder_Throws()
    {
        // arrange
        var part = new Part("Bolt", "B1", 10m);

        // act & assert
        Assert.Throws<ArgumentNullException>(() => new UsedPart(null!, part, 1, 0m));
    }

    [Test]
    public void Constructor_NullPart_Throws()
    {
        // arrange
        var order = DomainCases.CreateOrder();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => new UsedPart(order, null!, 1, 0m));
    }

    [Test]
    public void Constructor_NegativeUnitPrice_Throws()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var part = new Part("Bolt", "B1", 10m);

        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new UsedPart(order, part, 1, -0.01m));
    }

    [TestCaseSource(nameof(InvalidQuantities))]
    public void Constructor_NonPositiveQuantity_Throws(int quantity)
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var part = new Part("Bolt", "B1", 10m);

        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new UsedPart(order, part, quantity, 1m));
    }

    [Test]
    public void UpdateQuantity_RecalculatesCostAtOriginalPrice()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var part = new Part("Bolt", "B1", 10m);
        var line = new UsedPart(order, part, 1, 3.25m);
        part.ChangePrice(20m);

        // act
        line.UpdateQuantity(3);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(line.Quantity, Is.EqualTo(3));
            Assert.That(line.PriceAtUsage, Is.EqualTo(3.25m));
            Assert.That(line.CalculateCost(), Is.EqualTo(9.75m));
        }
    }

    [TestCaseSource(nameof(InvalidQuantities))]
    public void UpdateQuantity_NonPositiveValue_Throws(int quantity)
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var part = new Part("Bolt", "B1", 10m);
        var line = new UsedPart(order, part, 1, 3.25m);

        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => line.UpdateQuantity(quantity));
    }

    private static IEnumerable<int> InvalidQuantities() => [0, -1];
}
