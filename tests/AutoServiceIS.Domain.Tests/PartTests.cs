namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class PartTests
{
    [Test]
    public void Constructor_ZeroCost_AcceptsLowerBoundary()
    {
        // act
        var part = new Part(" Item ", " Detail ", 0m);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(part.Name, Is.EqualTo("Item"));
            Assert.That(part.Article, Is.EqualTo("Detail"));
            Assert.That(part.Price, Is.Zero);
            Assert.That(part.UsedParts, Is.Empty);
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidName_Throws(string? value)
    {
        // act & assert
        Assert.Throws<ArgumentException>(() => new Part(value!, "Detail", 1m));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void Constructor_InvalidArticle_Throws(string? value, Type expectedException)
    {
        // act & assert
        Assert.Throws(expectedException, () => new Part("Item", value!, 1m));
    }

    [Test]
    public void Constructor_NegativePrice_Throws()
    {
        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Part("Item", "Detail", -0.01m));
    }

    [Test]
    public void ChangePrice_ValidAmount_UpdatesPrice()
    {
        // arrange
        var part = new Part("Item", "Detail", 5m);

        // act
        part.ChangePrice(12.75m);

        // assert
        Assert.That(part.Price, Is.EqualTo(12.75m));
    }

    [Test]
    public void ChangePrice_NegativeAmount_Throws()
    {
        // arrange
        var part = new Part("Item", "Detail", 5m);

        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => part.ChangePrice(-0.01m));
    }

    [Test]
    public void Rename_ValidName_UpdatesName()
    {
        // arrange
        var part = new Part("Item", "Detail", 5m);

        // act
        part.Rename(" Updated ");

        // assert
        Assert.That(part.Name, Is.EqualTo("Updated"));
    }
}
