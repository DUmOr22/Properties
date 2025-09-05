using NUnit.Framework;
using Properties.Domain.Entities;
using System;

namespace Properties.Domain.Tests.Entities
{
    [TestFixture]
    public class OwnerTests
    {
        [Test]
        public void Owner_DefaultConstructor_ShouldInitializeWithDefaultValues()
        {
            // Act
            var owner = new Owner();

            // Assert
            Assert.AreNotEqual(Guid.Empty, owner.Id, "Id should be auto-generated");
            Assert.AreEqual(string.Empty, owner.Name, "Name should be empty string by default");
            Assert.AreEqual(string.Empty, owner.Address, "Address should be empty string by default");
            Assert.AreEqual(string.Empty, owner.Photo, "Photo should be empty string by default");
            Assert.AreEqual(DateTime.UtcNow.Date, owner.BirthDate.Date, "BirthDate should be set to current UTC date");
            Assert.AreEqual(DateTime.UtcNow.Date, owner.CreatedAt.Date, "CreatedAt should be set to current UTC date");
            Assert.AreEqual(DateTime.UtcNow.Date, owner.UpdatedAt.Date, "UpdatedAt should be set to current UTC date");
        }

        [Test]
        public void Owner_ShouldHaveUniqueIds()
        {
            // Act
            var owner1 = new Owner();
            var owner2 = new Owner();

            // Assert
            Assert.AreNotEqual(owner1.Id, owner2.Id, "Each owner should have a unique ID");
        }

        [Test]
        public void Owner_Properties_ShouldBeSettable()
        {
            // Arrange
            var owner = new Owner();
            var testId = Guid.NewGuid();
            var testName = "John Doe";
            var testAddress = "123 Main Street, City";
            var testPhoto = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEA...";
            var testBirthDate = new DateTime(1985, 5, 15, 0, 0, 0, DateTimeKind.Utc);
            var testCreatedAt = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var testUpdatedAt = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            owner.Id = testId;
            owner.Name = testName;
            owner.Address = testAddress;
            owner.Photo = testPhoto;
            owner.BirthDate = testBirthDate;
            owner.CreatedAt = testCreatedAt;
            owner.UpdatedAt = testUpdatedAt;

            // Assert
            Assert.AreEqual(testId, owner.Id);
            Assert.AreEqual(testName, owner.Name);
            Assert.AreEqual(testAddress, owner.Address);
            Assert.AreEqual(testPhoto, owner.Photo);
            Assert.AreEqual(testBirthDate, owner.BirthDate);
            Assert.AreEqual(testCreatedAt, owner.CreatedAt);
            Assert.AreEqual(testUpdatedAt, owner.UpdatedAt);
        }

        [Test]
        public void Owner_Name_ShouldHandleNullValue()
        {
            // Arrange
            var owner = new Owner();

            // Act & Assert
            Assert.DoesNotThrow(() => owner.Name = null, "Name property should handle null values gracefully");
        }

        [Test]
        public void Owner_Address_ShouldHandleNullValue()
        {
            // Arrange
            var owner = new Owner();

            // Act & Assert
            Assert.DoesNotThrow(() => owner.Address = null, "Address property should handle null values gracefully");
        }

        [Test]
        public void Owner_Photo_ShouldHandleNullValue()
        {
            // Arrange
            var owner = new Owner();

            // Act & Assert
            Assert.DoesNotThrow(() => owner.Photo = null, "Photo property should handle null values gracefully");
        }

        [Test]
        public void Owner_ShouldHandleLongStrings()
        {
            // Arrange
            var owner = new Owner();
            var longName = new string('A', 1000);
            var longAddress = new string('B', 1000);
            var longPhoto = "data:image/jpeg;base64," + new string('C', 10000);

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                owner.Name = longName;
                owner.Address = longAddress;
                owner.Photo = longPhoto;
            }, "Owner should handle long string values");

            Assert.AreEqual(longName, owner.Name);
            Assert.AreEqual(longAddress, owner.Address);
            Assert.AreEqual(longPhoto, owner.Photo);
        }

        [Test]
        public void Owner_BirthDate_ShouldHandleDifferentDateTimes()
        {
            // Arrange
            var owner = new Owner();
            var pastDate = new DateTime(1950, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var futureDate = new DateTime(2050, 12, 31, 23, 59, 59, DateTimeKind.Utc);

            // Act & Assert - Past date
            Assert.DoesNotThrow(() => owner.BirthDate = pastDate, "Should handle past birth dates");
            Assert.AreEqual(pastDate, owner.BirthDate);

            // Act & Assert - Future date (edge case)
            Assert.DoesNotThrow(() => owner.BirthDate = futureDate, "Should handle future dates even if not realistic");
            Assert.AreEqual(futureDate, owner.BirthDate);
        }

        [Test]
        public void Owner_CreatedAt_And_UpdatedAt_ShouldBeIndependent()
        {
            // Arrange
            var owner = new Owner();
            var createdDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var updatedDate = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            owner.CreatedAt = createdDate;
            owner.UpdatedAt = updatedDate;

            // Assert
            Assert.AreEqual(createdDate, owner.CreatedAt);
            Assert.AreEqual(updatedDate, owner.UpdatedAt);
            Assert.AreNotEqual(owner.CreatedAt, owner.UpdatedAt, "CreatedAt and UpdatedAt should be independent");
        }

        [Test]
        public void Owner_WithCompleteData_ShouldBeValid()
        {
            // Arrange & Act
            var owner = new Owner
            {
                Id = Guid.NewGuid(),
                Name = "Jane Smith",
                Address = "456 Oak Avenue, Springfield, IL 62701",
                Photo = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEAAAAAAAD//gA7Q1JFQVR...",
                BirthDate = new DateTime(1990, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2023, 6, 1, 10, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2023, 12, 15, 14, 45, 0, DateTimeKind.Utc)
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, owner.Id);
            Assert.IsNotEmpty(owner.Name);
            Assert.IsNotEmpty(owner.Address);
            Assert.IsNotEmpty(owner.Photo);
            Assert.IsTrue(owner.BirthDate < DateTime.UtcNow, "Birth date should be in the past");
            Assert.IsTrue(owner.CreatedAt <= owner.UpdatedAt, "CreatedAt should be before or equal to UpdatedAt");
        }

        [Test]
        public void Owner_EmptyStrings_ShouldBeAllowed()
        {
            // Arrange
            var owner = new Owner();

            // Act
            owner.Name = "";
            owner.Address = "";
            owner.Photo = "";

            // Assert
            Assert.AreEqual("", owner.Name);
            Assert.AreEqual("", owner.Address);
            Assert.AreEqual("", owner.Photo);
        }

        [Test]
        public void Owner_SpecialCharacters_ShouldBeHandled()
        {
            // Arrange
            var owner = new Owner();
            var nameWithSpecialChars = "José María O'Connor-Smith";
            var addressWithSpecialChars = "123 Main St. Apt #4B, São Paulo, SP 01234-567";

            // Act
            owner.Name = nameWithSpecialChars;
            owner.Address = addressWithSpecialChars;

            // Assert
            Assert.AreEqual(nameWithSpecialChars, owner.Name);
            Assert.AreEqual(addressWithSpecialChars, owner.Address);
        }

        [Test]
        public void Owner_DateTimeKind_ShouldBePreserved()
        {
            // Arrange
            var owner = new Owner();
            var utcDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Utc);
            var localDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Local);
            var unspecifiedDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Unspecified);

            // Act & Assert
            owner.BirthDate = utcDate;
            Assert.AreEqual(DateTimeKind.Utc, owner.BirthDate.Kind);

            owner.CreatedAt = localDate;
            Assert.AreEqual(DateTimeKind.Local, owner.CreatedAt.Kind);

            owner.UpdatedAt = unspecifiedDate;
            Assert.AreEqual(DateTimeKind.Unspecified, owner.UpdatedAt.Kind);
        }
    }
}