namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class PerformedWorkTests
{
    [Test]
    public void Constructor_ValidCost_LinksOrderAndWork()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var work = new Work("Inspection", "Check brakes", 100m);

        // act
        var line = new PerformedWork(order, work, 0m);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(line.RepairOrder, Is.SameAs(order));
            Assert.That(line.Work, Is.SameAs(work));
            Assert.That(line.Cost, Is.Zero);
            Assert.That(order.PerformedWorks, Does.Contain(line));
            Assert.That(work.PerformedWorks, Does.Contain(line));
            Assert.That(line.Result, Is.Null);
            Assert.That(line.CompletionDate, Is.Null);
        }
    }

    [Test]
    public void Constructor_NullOrder_Throws()
    {
        // arrange
        var work = new Work("Inspection", "Check brakes", 100m);

        // act & assert
        Assert.Throws<ArgumentNullException>(() => new PerformedWork(null!, work, 1m));
    }

    [Test]
    public void Constructor_NullWork_Throws()
    {
        // arrange
        var order = DomainCases.CreateOrder();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => new PerformedWork(order, null!, 1m));
    }

    [Test]
    public void Constructor_NegativeCost_Throws()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var work = new Work("Inspection", "Check brakes", 100m);

        // act & assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new PerformedWork(order, work, -0.01m));
    }

    [Test]
    public void CalculateCost_ReturnsAgreedCost()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var work = new Work("Inspection", "Check brakes", 100m);
        var line = new PerformedWork(order, work, 7.25m);

        // act
        var total = line.CalculateCost();

        // assert
        Assert.That(total, Is.EqualTo(7.25m));
    }

    [Test]
    public void RecordResult_ValidText_TrimsResultAndSetsCompletionTime()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var work = new Work("Inspection", "Check brakes", 100m);
        var line = new PerformedWork(order, work, 1m);
        var before = DateTime.UtcNow;

        // act
        line.RecordResult(" Completed ");

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(line.Result, Is.EqualTo("Completed"));
            Assert.That(line.CompletionDate, Is.InRange(before, DateTime.UtcNow));
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidRequiredText))]
    public void RecordResult_InvalidText_Throws(string? value, Type expectedException)
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var work = new Work("Inspection", "Check brakes", 100m);
        var line = new PerformedWork(order, work, 1m);

        // act & assert
        Assert.Throws(expectedException, () => line.RecordResult(value!));
    }

    [Test]
    public void Equals_UnsavedWorkLines_UseReferenceIdentity()
    {
        // arrange
        var order = DomainCases.CreateOrder();
        var work = new Work("Inspection", "Check brakes", 100m);
        var first = new PerformedWork(order, work, 5m);
        var second = new PerformedWork(order, work, 5m);

        // act
        var equal = first.Equals(second);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(equal, Is.False);
            Assert.That(order.PerformedWorks, Has.Count.EqualTo(2));
        }
    }
}
