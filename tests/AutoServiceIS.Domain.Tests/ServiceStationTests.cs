namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class ServiceStationTests
{
    [Test]
    public void Constructor_ValidDetails_TrimsValues()
    {
        // act
        var station = new ServiceStation(" Central ", " Main ", " 123 ");

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(station.Name, Is.EqualTo("Central"));
            Assert.That(station.Address, Is.EqualTo("Main"));
            Assert.That(station.Phone, Is.EqualTo("123"));
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidName_Throws(string? value)
    {
        // act & assert
        Assert.Throws<ArgumentException>(() => new ServiceStation(value!, "Main", "123"));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void Constructor_InvalidAddress_Throws(string? value, Type expectedException)
    {
        // act & assert
        Assert.Throws(expectedException, () => new ServiceStation("Central", value!, "123"));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void Constructor_InvalidPhone_Throws(string? value, Type expectedException)
    {
        // act & assert
        Assert.Throws(expectedException, () => new ServiceStation("Central", "Main", value!));
    }

    [Test]
    public void UpdateDetails_ValidDetails_ReplacesAllValues()
    {
        // arrange
        var station = DomainCases.CreateStation();

        // act
        station.UpdateDetails(" West ", " Park ", " 456 ");

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(station.Name, Is.EqualTo("West"));
            Assert.That(station.Address, Is.EqualTo("Park"));
            Assert.That(station.Phone, Is.EqualTo("456"));
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void UpdateDetails_InvalidAddress_Throws(string? value, Type expectedException)
    {
        // arrange
        var station = DomainCases.CreateStation();

        // act & assert
        Assert.Throws(expectedException, () => station.UpdateDetails("West", value!, "456"));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void UpdateDetails_InvalidPhone_Throws(string? value, Type expectedException)
    {
        // arrange
        var station = DomainCases.CreateStation();

        // act & assert
        Assert.Throws(expectedException, () => station.UpdateDetails("West", "Park", value!));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void UpdateDetails_InvalidName_Throws(string? value)
    {
        // arrange
        var station = DomainCases.CreateStation();

        // act & assert
        Assert.Throws<ArgumentException>(() => station.UpdateDetails(value!, "Park", "456"));
    }
}
