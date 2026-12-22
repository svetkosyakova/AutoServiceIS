namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

internal static class DomainCases
{
    public static IEnumerable<TestCaseData> InvalidNames()
    {
        yield return new TestCaseData((string?)null);
        yield return new TestCaseData(string.Empty);
        yield return new TestCaseData("   ");
    }

    public static IEnumerable<TestCaseData> InvalidRequiredText()
    {
        yield return new TestCaseData(null, typeof(ArgumentNullException));
        yield return new TestCaseData(string.Empty, typeof(ArgumentException));
        yield return new TestCaseData("   ", typeof(ArgumentException));
    }

    public static Car CreateCar() =>
        new("VIN123", "A123", 2020, new Client("Alex", "123", null), new Model("City", new Brand("North")));

    public static ServiceStation CreateStation() => new("Central", "Main Street", "123");

    public static RepairOrder CreateOrder() => new("Order 1", CreateCar(), CreateStation());
}
