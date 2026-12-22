namespace AutoServiceIS.Domain.Tests;

using AutoServiceIS.Domain.Abstractions;
using NUnit.Framework;

[TestFixture]
public sealed class EntityEqualityTests
{
    [Test]
    public void Equals_AssignedIds_CompareByKey()
    {
        // arrange
        var id = Guid.NewGuid();
        var first = new IdentifiedEntity(id);
        var sameKey = new IdentifiedEntity(id);
        var differentKey = new IdentifiedEntity(Guid.NewGuid());
        var unsaved = new IdentifiedEntity(Guid.Empty);

        // act
        var equalByKey = first.Equals((object)sameKey);

        // assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(equalByKey, Is.True);
            Assert.That(sameKey.Equals(first), Is.True);
            Assert.That(first.GetHashCode(), Is.EqualTo(sameKey.GetHashCode()));
            Assert.That(first.Equals(differentKey), Is.False);
            Assert.That(first.Equals(unsaved), Is.False);
            Assert.That(unsaved.Equals(first), Is.False);
        }
    }

    // Доступ к защищённому ключу для проверки контракта без ORM.
    private sealed class IdentifiedEntity : Entity<IdentifiedEntity>
    {
        public IdentifiedEntity(Guid id)
        {
            this.Id = id;
        }
    }
}
