using NUnit.Framework;
using Properties.Domain.Entities;
using System;

namespace Properties.Domain.Tests.Entities
{
    [TestFixture]
    public class PropertyTests
    {
        [Test]
        public void Property_DefaultConstructor_ShouldInitializeWithDefaultValues()
        {
            // Act
            var property = new Property();

            // Assert
            Assert.AreEqual(Guid.Empty, property.Id, "Id should be empty Guid by default");
            Assert.AreEqual(string.Empty, property.Name, "Name should be empty string by default");
            Assert.AreEqual(string.Empty, property.Address, "Address should be empty string by default");
            Assert.AreEqual(0, property.Price, "Price should be 0 by default");
            Assert.AreEqual(string.Empty, property.CodeInternal, "CodeInternal should be empty string by default");
            Assert.AreEqual(0, property.Year, "Year should be 0 by default");
            Assert.AreEqual(Guid.Empty, property.OwnerId, "OwnerId should be empty Guid by default");

            if (property.CreatedAt == DateTime.MinValue)
            {
                Assert.AreEqual(DateTime.MinValue, property.CreatedAt, "CreatedAt should be MinValue by default");
                Assert.AreEqual(DateTime.MinValue, property.UpdatedAt, "UpdatedAt should be MinValue by default");
            }
            else
            {
                Assert.AreEqual(DateTime.UtcNow.Date, property.CreatedAt.Date, "CreatedAt should be set to current UTC date");
                Assert.AreEqual(DateTime.UtcNow.Date, property.UpdatedAt.Date, "UpdatedAt should be set to current UTC date");
            }
        }

        [Test]
        public void Property_ShouldHaveUniqueIds_WhenManuallySet()
        {
            // Act
            var property1 = new Property { Id = Guid.NewGuid() };
            var property2 = new Property { Id = Guid.NewGuid() };

            // Assert
            Assert.AreNotEqual(property1.Id, property2.Id, "Each property should have a unique ID when manually set");
            Assert.AreNotEqual(Guid.Empty, property1.Id, "Property1 ID should not be empty");
            Assert.AreNotEqual(Guid.Empty, property2.Id, "Property2 ID should not be empty");
        }

        [Test]
        public void Property_Id_ShouldBeSettableToUniqueValues()
        {
            // Arrange
            var property = new Property();
            var testId = Guid.NewGuid();

            // Act
            property.Id = testId;

            // Assert
            Assert.AreEqual(testId, property.Id, "Should be able to set a unique ID");
            Assert.AreNotEqual(Guid.Empty, property.Id, "ID should not be empty after setting");
        }

        [Test]
        public void Property_Properties_ShouldBeSettable()
        {
            // Arrange
            var property = new Property();
            var testId = Guid.NewGuid();
            var testName = "Luxury Villa";
            var testAddress = "123 Beverly Hills Drive, CA 90210";
            var testPrice = 2500000.50m;
            var testCodeInternal = "LUX-VIL-001";
            var testYear = 2023;
            var testOwnerId = Guid.NewGuid();
            var testCreatedAt = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var testUpdatedAt = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            property.Id = testId;
            property.Name = testName;
            property.Address = testAddress;
            property.Price = testPrice;
            property.CodeInternal = testCodeInternal;
            property.Year = testYear;
            property.OwnerId = testOwnerId;
            property.CreatedAt = testCreatedAt;
            property.UpdatedAt = testUpdatedAt;

            // Assert
            Assert.AreEqual(testId, property.Id);
            Assert.AreEqual(testName, property.Name);
            Assert.AreEqual(testAddress, property.Address);
            Assert.AreEqual(testPrice, property.Price);
            Assert.AreEqual(testCodeInternal, property.CodeInternal);
            Assert.AreEqual(testYear, property.Year);
            Assert.AreEqual(testOwnerId, property.OwnerId);
            Assert.AreEqual(testCreatedAt, property.CreatedAt);
            Assert.AreEqual(testUpdatedAt, property.UpdatedAt);
        }

        [Test]
        public void Property_Name_ShouldHandleNullValue()
        {
            // Arrange
            var property = new Property();

            // Act & Assert
            Assert.DoesNotThrow(() => property.Name = null, "Name property should handle null values gracefully");
        }

        [Test]
        public void Property_Address_ShouldHandleNullValue()
        {
            // Arrange
            var property = new Property();

            // Act & Assert
            Assert.DoesNotThrow(() => property.Address = null, "Address property should handle null values gracefully");
        }

        [Test]
        public void Property_CodeInternal_ShouldHandleNullValue()
        {
            // Arrange
            var property = new Property();

            // Act & Assert
            Assert.DoesNotThrow(() => property.CodeInternal = null, "CodeInternal property should handle null values gracefully");
        }

        [Test]
        public void Property_Price_ShouldHandleZeroAndNegativeValues()
        {
            // Arrange
            var property = new Property();

            // Act & Assert - Zero price
            Assert.DoesNotThrow(() => property.Price = 0, "Should handle zero price");
            Assert.AreEqual(0, property.Price);

            // Act & Assert - Negative price (edge case)
            Assert.DoesNotThrow(() => property.Price = -100000, "Should handle negative price even if not realistic");
            Assert.AreEqual(-100000, property.Price);
        }

        [Test]
        public void Property_Price_ShouldHandleLargeValues()
        {
            // Arrange
            var property = new Property();
            var largePrice = decimal.MaxValue;

            // Act
            property.Price = largePrice;

            // Assert
            Assert.AreEqual(largePrice, property.Price, "Should handle large decimal values");
        }

        [Test]
        public void Property_Price_ShouldHandleDecimalPrecision()
        {
            // Arrange
            var property = new Property();
            var precisePrice = 1234567.89m;

            // Act
            property.Price = precisePrice;

            // Assert
            Assert.AreEqual(precisePrice, property.Price, "Should preserve decimal precision");
        }

        [Test]
        public void Property_Year_ShouldHandleDifferentValues()
        {
            // Arrange
            var property = new Property();

            // Act & Assert - Current year
            var currentYear = DateTime.Now.Year;
            property.Year = currentYear;
            Assert.AreEqual(currentYear, property.Year);

            // Act & Assert - Past year
            property.Year = 1900;
            Assert.AreEqual(1900, property.Year);

            // Act & Assert - Future year
            property.Year = 2100;
            Assert.AreEqual(2100, property.Year);

            // Act & Assert - Negative year (edge case)
            property.Year = -1;
            Assert.AreEqual(-1, property.Year);
        }

        [Test]
        public void Property_ShouldHandleLongStrings()
        {
            // Arrange
            var property = new Property();
            var longName = new string('A', 1000);
            var longAddress = new string('B', 2000);
            var longCodeInternal = new string('C', 500);

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                property.Name = longName;
                property.Address = longAddress;
                property.CodeInternal = longCodeInternal;
            }, "Property should handle long string values");

            Assert.AreEqual(longName, property.Name);
            Assert.AreEqual(longAddress, property.Address);
            Assert.AreEqual(longCodeInternal, property.CodeInternal);
        }

        [Test]
        public void Property_SpecialCharacters_ShouldBeHandled()
        {
            // Arrange
            var property = new Property();
            var nameWithSpecialChars = "Château de Versailles & Résidence Élégante";
            var addressWithSpecialChars = "123 Main St. Apt #4B, São Paulo, SP 01234-567 (Near Café)";
            var codeWithSpecialChars = "PROP-2023/001_VIP#";

            // Act
            property.Name = nameWithSpecialChars;
            property.Address = addressWithSpecialChars;
            property.CodeInternal = codeWithSpecialChars;

            // Assert
            Assert.AreEqual(nameWithSpecialChars, property.Name);
            Assert.AreEqual(addressWithSpecialChars, property.Address);
            Assert.AreEqual(codeWithSpecialChars, property.CodeInternal);
        }

        [Test]
        public void Property_EmptyStrings_ShouldBeAllowed()
        {
            // Arrange
            var property = new Property();

            // Act
            property.Name = "";
            property.Address = "";
            property.CodeInternal = "";

            // Assert
            Assert.AreEqual("", property.Name);
            Assert.AreEqual("", property.Address);
            Assert.AreEqual("", property.CodeInternal);
        }

        [Test]
        public void Property_CreatedAt_And_UpdatedAt_ShouldBeIndependent()
        {
            // Arrange
            var property = new Property();
            var createdDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var updatedDate = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            property.CreatedAt = createdDate;
            property.UpdatedAt = updatedDate;

            // Assert
            Assert.AreEqual(createdDate, property.CreatedAt);
            Assert.AreEqual(updatedDate, property.UpdatedAt);
            Assert.AreNotEqual(property.CreatedAt, property.UpdatedAt, "CreatedAt and UpdatedAt should be independent");
        }

        [Test]
        public void Property_DateTimeKind_ShouldBePreserved()
        {
            // Arrange
            var property = new Property();
            var utcDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Utc);
            var localDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Local);

            // Act & Assert
            property.CreatedAt = utcDate;
            Assert.AreEqual(DateTimeKind.Utc, property.CreatedAt.Kind);

            property.UpdatedAt = localDate;
            Assert.AreEqual(DateTimeKind.Local, property.UpdatedAt.Kind);
        }

        [Test]
        public void Property_WithCompleteData_ShouldBeValid()
        {
            // Arrange & Act
            var property = new Property
            {
                Id = Guid.NewGuid(),
                Name = "Modern Downtown Apartment",
                Address = "456 Oak Avenue, Springfield, IL 62701",
                Price = 450000.00m,
                CodeInternal = "APT-DT-2023-001",
                Year = 2020,
                OwnerId = Guid.NewGuid(),
                CreatedAt = new DateTime(2023, 6, 1, 10, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2023, 12, 15, 14, 45, 0, DateTimeKind.Utc)
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, property.Id);
            Assert.IsNotEmpty(property.Name);
            Assert.IsNotEmpty(property.Address);
            Assert.Greater(property.Price, 0, "Price should be positive for a valid property");
            Assert.IsNotEmpty(property.CodeInternal);
            Assert.Greater(property.Year, 0, "Year should be positive");
            Assert.AreNotEqual(Guid.Empty, property.OwnerId);
            Assert.IsTrue(property.CreatedAt <= property.UpdatedAt, "CreatedAt should be before or equal to UpdatedAt");
        }

        [Test]
        public void Property_WithMinimalData_ShouldBeValid()
        {
            // Arrange & Act
            var property = new Property
            {
                Id = Guid.NewGuid(),
                Name = "Basic Property",
                Price = 1.00m,
                Year = 1,
                OwnerId = Guid.NewGuid()
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, property.Id);
            Assert.IsNotEmpty(property.Name);
            Assert.Greater(property.Price, 0);
            Assert.Greater(property.Year, 0);
            Assert.AreNotEqual(Guid.Empty, property.OwnerId);
        }

        [Test]
        public void Property_OwnerIdRelationship_ShouldBeValid()
        {
            // Arrange
            var property = new Property();
            var ownerId1 = Guid.NewGuid();
            var ownerId2 = Guid.NewGuid();

            // Act & Assert - Set owner
            property.OwnerId = ownerId1;
            Assert.AreEqual(ownerId1, property.OwnerId);

            // Act & Assert - Change owner
            property.OwnerId = ownerId2;
            Assert.AreEqual(ownerId2, property.OwnerId);
            Assert.AreNotEqual(ownerId1, property.OwnerId);
        }

        [Test]
        public void Property_CodeInternal_ShouldSupportDifferentFormats()
        {
            // Arrange
            var property = new Property();
            var formats = new[]
            {
                "PROP001",
                "PROP-2023-001",
                "VIL_LUX_001",
                "APT.DT.001",
                "123456",
                "ABCD-EFGH-1234"
            };

            // Act & Assert
            foreach (var format in formats)
            {
                Assert.DoesNotThrow(() => property.CodeInternal = format, 
                    $"Should handle CodeInternal format: {format}");
                Assert.AreEqual(format, property.CodeInternal);
            }
        }
    }
}