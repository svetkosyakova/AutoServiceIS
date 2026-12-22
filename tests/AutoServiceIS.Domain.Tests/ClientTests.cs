namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class ClientTests
{
    [Test]
    public void Constructor_ValidDetails_TrimsValuesAndStartsWithoutCars()
    {
        // act
        var client = new Client(" Alex ", " 123 ", " a@example.test ");

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(client.Name, Is.EqualTo("Alex"));
            Assert.That(client.Phone, Is.EqualTo("123"));
            Assert.That(client.Email, Is.EqualTo("a@example.test"));
            Assert.That(client.Cars, Is.Empty);
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidName_Throws(string? value)
    {
        // act & assert
        Assert.Throws<ArgumentException>(() => new Client(value!, "123", null));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void Constructor_InvalidPhone_Throws(string? value, Type expectedException)
    {
        // act & assert
        Assert.Throws(expectedException, () => new Client("Alex", value!, null));
    }

    [Test]
    public void UpdateDetails_ValidDetails_ChangesNamePhoneAndClearsEmail()
    {
        // arrange
        var client = new Client("Alex", "123", "old@example.test");

        // act
        client.UpdateDetails(" Robin ", " 456 ", null);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(client.Name, Is.EqualTo("Robin"));
            Assert.That(client.Phone, Is.EqualTo("456"));
            Assert.That(client.Email, Is.Null);
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void UpdateDetails_InvalidPhone_Throws(string? value, Type expectedException)
    {
        // arrange
        var client = new Client("Alex", "123", null);

        // act & assert
        Assert.Throws(expectedException, () => client.UpdateDetails("Robin", value!, null));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void UpdateDetails_InvalidName_Throws(string? value)
    {
        // arrange
        var client = new Client("Alex", "123", null);

        // act & assert
        Assert.Throws<ArgumentException>(() => client.UpdateDetails(value!, "456", null));
    }
}
