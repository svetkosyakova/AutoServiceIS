namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class WorkTests
{
    [Test]
    public void Constructor_ZeroCost_AcceptsLowerBoundary()
    {
        // act
        var work = new Work(" Item ", " Detail ", 0m);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(work.Name, Is.EqualTo("Item"));
            Assert.That(work.Description, Is.EqualTo("Detail"));
            Assert.That(work.BaseCost, Is.Zero);
            Assert.That(work.PerformedWorks, Is.Empty);
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidName_Throws(string? value)
    {
        // act & assert
        Assert.Throws<ArgumentException>(() => new Work(value!, "Detail", 1m));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void Constructor_InvalidDescription_Throws(string? value, Type expectedException)
    {
        // act & assert
        Assert.Throws(expectedException, () => new Work("Item", value!, 1m));
    }

    [Test]
    public void Constructor_NegativeBaseCost_Throws()
    {
        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Work("Item", "Detail", -0.01m));
    }

    [Test]
    public void ChangeBaseCost_ValidAmount_UpdatesBaseCost()
    {
        // arrange
        var work = new Work("Item", "Detail", 5m);

        // act
        work.ChangeBaseCost(12.75m);

        // assert
        Assert.That(work.BaseCost, Is.EqualTo(12.75m));
    }

    [Test]
    public void ChangeBaseCost_NegativeAmount_Throws()
    {
        // arrange
        var work = new Work("Item", "Detail", 5m);

        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => work.ChangeBaseCost(-0.01m));
    }

    [Test]
    public void Rename_ValidName_UpdatesName()
    {
        // arrange
        var work = new Work("Item", "Detail", 5m);

        // act
        work.Rename(" Updated ");

        // assert
        Assert.That(work.Name, Is.EqualTo("Updated"));
    }
}
