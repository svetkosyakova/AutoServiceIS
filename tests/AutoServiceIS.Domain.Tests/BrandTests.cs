namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class BrandTests
{
    [Test]
    public void Constructor_ValidName_TrimsNameAndStartsWithoutModels()
    {
        // act
        var brand = new Brand("  North  ");

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(brand.Name, Is.EqualTo("North"));
            Assert.That(brand.Models, Is.Empty);
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidName_Throws(string? value)
    {
        // act & assert
        Assert.Throws<ArgumentException>(() => new Brand(value!));
    }

    [Test]
    public void Rename_ValidName_ReplacesName()
    {
        // arrange
        var brand = new Brand("Old");

        // act
        brand.Rename(" New ");

        // assert
        Assert.That(brand.Name, Is.EqualTo("New"));
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Rename_InvalidName_Throws(string? value)
    {
        // arrange
        var brand = new Brand("Old");

        // act & assert
        Assert.Throws<ArgumentException>(() => brand.Rename(value!));
    }

    [Test]
    public void Equals_TransientBrands_UsesOrdinalName()
    {
        // arrange
        var brand = new Brand("North");
        var equal = new Brand(" North ");

        // act
        var equivalent = brand.Equals(equal);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(equivalent, Is.True);
            Assert.That(brand.GetHashCode(), Is.EqualTo(equal.GetHashCode()));
            Assert.That(brand.Equals(new Brand("north")), Is.False);
            Assert.That(brand.Equals((Brand?)null), Is.False);
        }
    }
}
