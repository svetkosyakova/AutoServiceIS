namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class CarTests
{
    [TestCaseSource(nameof(AllowedYears))]
    public void Constructor_AllowedYear_InitializesCarAndBackReferences(int year)
    {
        // arrange
        var client = new Client("Alex", "123", null);
        var model = new Model("City", new Brand("North"));

        // act
        var car = new Car(" VIN ", " A1 ", year, client, model);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(car.Name, Is.EqualTo("VIN"));
            Assert.That(car.LicensePlate, Is.EqualTo("A1"));
            Assert.That(car.ProductionYear, Is.EqualTo(year));
            Assert.That(car.Client, Is.SameAs(client));
            Assert.That(car.Model, Is.SameAs(model));
            Assert.That(client.Cars, Does.Contain(car));
            Assert.That(model.Cars, Does.Contain(car));
            Assert.That(car.RepairOrders, Is.Empty);
        }
    }

    [TestCaseSource(nameof(InvalidYears))]
    public void Constructor_InvalidYear_Throws(int year)
    {
        // arrange
        var client = new Client("Alex", "123", null);
        var model = new Model("City", new Brand("North"));

        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Car("VIN", "A1", year, client, model));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidVin_Throws(string? value)
    {
        // arrange
        var client = new Client("Alex", "123", null);
        var model = new Model("City", new Brand("North"));

        // act & assert
        Assert.Throws<ArgumentException>(() => new Car(value!, "A1", 2020, client, model));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void Constructor_InvalidPlate_Throws(string? value, Type expectedException)
    {
        // arrange
        var client = new Client("Alex", "123", null);
        var model = new Model("City", new Brand("North"));

        // act & assert
        Assert.Throws(expectedException, () => new Car("VIN", value!, 2020, client, model));
    }

    [Test]
    public void Constructor_NullClient_Throws()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => new Car("VIN", "A1", 2020, null!, new Model("City", new Brand("North"))));
    }

    [Test]
    public void Constructor_NullModel_Throws()
    {
        // arrange
        var client = new Client("Alex", "123", null);

        // act & assert
        Assert.Throws<ArgumentNullException>(() => new Car("VIN", "A1", 2020, client, null!));
    }

    [Test]
    public void ChangeClient_NewValue_MovesCarBetweenCollections()
    {
        // arrange
        var car = DomainCases.CreateCar();
        var previous = car.Client;
        var next = new Client("Robin", "456", null);

        // act
        var changed = car.ChangeClient(next);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.True);
            Assert.That(car.Client, Is.SameAs(next));
            Assert.That(previous.Cars, Does.Not.Contain(car));
            Assert.That(next.Cars, Does.Contain(car));
        }
    }

    [Test]
    public void ChangeClient_SameValue_ReturnsFalse()
    {
        // arrange
        var car = DomainCases.CreateCar();

        // act
        var changed = car.ChangeClient(car.Client);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.False);
            Assert.That(car.Client.Cars, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void ChangeClient_Null_Throws()
    {
        // arrange
        var car = DomainCases.CreateCar();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => car.ChangeClient(null!));
    }

    [Test]
    public void ChangeModel_NewValue_MovesCarBetweenCollections()
    {
        // arrange
        var car = DomainCases.CreateCar();
        var previous = car.Model;
        var next = new Model("Road", new Brand("South"));

        // act
        var changed = car.ChangeModel(next);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.True);
            Assert.That(car.Model, Is.SameAs(next));
            Assert.That(previous.Cars, Does.Not.Contain(car));
            Assert.That(next.Cars, Does.Contain(car));
        }
    }

    [Test]
    public void ChangeModel_SameValue_ReturnsFalse()
    {
        // arrange
        var car = DomainCases.CreateCar();

        // act
        var changed = car.ChangeModel(car.Model);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.False);
            Assert.That(car.Model.Cars, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void ChangeModel_Null_Throws()
    {
        // arrange
        var car = DomainCases.CreateCar();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => car.ChangeModel(null!));
    }

    [Test]
    public void AddRepairOrder_OtherCar_Throws()
    {
        // arrange
        var car = DomainCases.CreateCar();
        var order = DomainCases.CreateOrder();

        // act & assert
        Assert.Throws<ArgumentException>(() => car.AddRepairOrder(order));
    }

    [Test]
    public void AddRepairOrder_ExistingOrder_ReturnsFalse()
    {
        // arrange
        var order = DomainCases.CreateOrder();

        // act
        var added = order.Car.AddRepairOrder(order);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(added, Is.False);
            Assert.That(order.Car.RepairOrders, Has.Count.EqualTo(1));
        }
    }

    private static IEnumerable<int> AllowedYears() => [1, DateTime.Now.Year];

    private static IEnumerable<int> InvalidYears() => [-1, 0, DateTime.Now.Year + 1];
}
