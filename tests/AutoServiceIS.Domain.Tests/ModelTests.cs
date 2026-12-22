namespace AutoServiceIS.Domain.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class ModelTests
{
    [Test]
    public void Constructor_ValidBrand_RegistersModel()
    {
        // arrange
        var brand = new Brand("North");

        // act
        var model = new Model(" City ", brand);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(model.Name, Is.EqualTo("City"));
            Assert.That(model.Brand, Is.SameAs(brand));
            Assert.That(brand.Models, Does.Contain(model));
            Assert.That(model.Cars, Is.Empty);
        }
    }

    [TestCaseSource(typeof(DomainCases), nameof(DomainCases.InvalidNames))]
    public void Constructor_InvalidName_Throws(string? value)
    {
        // act & assert
        Assert.Throws<ArgumentException>(() => new Model(value!, new Brand("North")));
    }

    [Test]
    public void Constructor_NullBrand_Throws()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => new Model("City", null!));
    }

    [Test]
    public void AddBrand_NewBrand_MovesModelBetweenCollections()
    {
        // arrange
        var oldBrand = new Brand("North");
        var newBrand = new Brand("South");
        var model = new Model("City", oldBrand);

        // act
        var changed = model.AddBrand(newBrand);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.True);
            Assert.That(model.Brand, Is.SameAs(newBrand));
            Assert.That(oldBrand.Models, Does.Not.Contain(model));
            Assert.That(newBrand.Models, Does.Contain(model));
        }
    }

    [Test]
    public void AddBrand_SameBrand_ReturnsFalse()
    {
        // arrange
        var brand = new Brand("North");
        var model = new Model("City", brand);

        // act
        var changed = model.AddBrand(brand);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.False);
            Assert.That(brand.Models, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void AddBrand_NullBrand_Throws()
    {
        // arrange
        var model = new Model("City", new Brand("North"));

        // act & assert
        Assert.Throws<ArgumentNullException>(() => model.AddBrand(null!));
    }

    [Test]
    public void Rename_ValidName_UpdatesModel()
    {
        // arrange
        var model = new Model("City", new Brand("North"));

        // act
        model.Rename(" Road ");

        // assert
        Assert.That(model.Name, Is.EqualTo("Road"));
    }
}
