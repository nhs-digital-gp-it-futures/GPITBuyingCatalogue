using System;
using FluentAssertions;
using NHSD.GPIT.BuyingCatalogue.EntityFramework.Ordering.Models;
using NHSD.GPIT.BuyingCatalogue.Framework.Comparers.Ordering;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.Framework.UnitTests.Comparers.Ordering
{
    public sealed class ContactEqualityComparerTests
    {
        private readonly ContactEqualityComparer comparer = new();

        [Fact]
        public void Equals_SameReference_ReturnsTrue()
        {
            var contact = CreateContact();

            comparer.Equals(contact, contact).Should().BeTrue();
        }

        [Fact]
        public void Equals_BothContactsNull_ReturnsTrue()
        {
            comparer.Equals(null, null).Should().BeTrue();
        }

        [Fact]
        public void Equals_OneContactNull_ReturnsFalse()
        {
            comparer.Equals(CreateContact(), null).Should().BeFalse();
            comparer.Equals(null, CreateContact()).Should().BeFalse();
        }

        [Fact]
        public void Equals_ContactsWithSameComparedProperties_ReturnsTrue()
        {
            comparer.Equals(CreateContact(), CreateContact()).Should().BeTrue();
        }

        [Fact]
        public void Equals_ContactsWithDifferentFirstNames_ReturnsFalse()
        {
            var first = CreateContact();
            var second = CreateContact();
            second.FirstName = "Different";

            comparer.Equals(first, second).Should().BeFalse();
        }

        [Fact]
        public void Equals_ContactsWithDifferentLastNames_ReturnsFalse()
        {
            var first = CreateContact();
            var second = CreateContact();
            second.LastName = "Different";

            comparer.Equals(first, second).Should().BeFalse();
        }

        [Fact]
        public void Equals_ContactsWithDifferentEmails_ReturnsFalse()
        {
            var first = CreateContact();
            var second = CreateContact();
            second.Email = "different@example.com";

            comparer.Equals(first, second).Should().BeFalse();
        }

        [Fact]
        public void Equals_ContactsWithDifferentPhoneNumbers_ReturnsFalse()
        {
            var first = CreateContact();
            var second = CreateContact();
            second.Phone = "0987654321";

            comparer.Equals(first, second).Should().BeFalse();
        }

        [Fact]
        public void Equals_ContactsWithDifferentUncomparedProperties_ReturnsTrue()
        {
            var first = CreateContact();
            var second = CreateContact();
            second.Id = 42;
            second.Department = "Different department";

            comparer.Equals(first, second).Should().BeTrue();
        }

        [Fact]
        public void GetHashCode_EqualContacts_ReturnsSameHashCode()
        {
            comparer.GetHashCode(CreateContact()).Should().Be(comparer.GetHashCode(CreateContact()));
        }

        [Fact]
        public void GetHashCode_NullContact_ThrowsArgumentNullException()
        {
            var act = () => comparer.GetHashCode(null);

            act.Should().Throw<ArgumentNullException>()
                .WithParameterName("obj");
        }

        private static Contact CreateContact()
        {
            return new Contact
            {
                FirstName = "Alex",
                LastName = "Smith",
                Email = "alex.smith@example.com",
                Phone = "0123456789",
            };
        }
    }
}
