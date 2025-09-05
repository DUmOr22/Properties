using NUnit.Framework;
using Properties.Domain.Entities;
using System;

namespace Properties.Domain.Tests.Entities
{
    [TestFixture]
    public class PropertyTraceTests
    {
        [Test]
        public void PropertyTrace_DefaultConstructor_ShouldInitializeWithDefaultValues()
        {
            // Act
            var propertyTrace = new PropertyTrace();

            // Assert
            Assert.AreNotEqual(Guid.Empty, propertyTrace.Id, "Id should be auto-generated");
            Assert.AreEqual(DateTime.UtcNow.Date, propertyTrace.DateSale.Date, "DateSale should be set to current UTC date");
            Assert.AreEqual(string.Empty, propertyTrace.Name, "Name should be empty string by default");
            Assert.AreEqual(0, propertyTrace.Value, "Value should be 0 by default");
            Assert.AreEqual(0, propertyTrace.Tax, "Tax should be 0 by default");
            Assert.AreNotEqual(Guid.Empty, propertyTrace.IdProperty, "IdProperty should be auto-generated");
            Assert.AreEqual(DateTime.UtcNow.Date, propertyTrace.CreatedAt.Date, "CreatedAt should be set to current UTC date");
            Assert.AreEqual(DateTime.UtcNow.Date, propertyTrace.UpdatedAt.Date, "UpdatedAt should be set to current UTC date");
        }

        [Test]
        public void PropertyTrace_ShouldHaveUniqueIds()
        {
            // Act
            var propertyTrace1 = new PropertyTrace();
            var propertyTrace2 = new PropertyTrace();

            // Assert
            Assert.AreNotEqual(propertyTrace1.Id, propertyTrace2.Id, "Each property trace should have a unique ID");
            Assert.AreNotEqual(propertyTrace1.IdProperty, propertyTrace2.IdProperty, "Each property trace should have a unique IdProperty by default");
        }

        [Test]
        public void PropertyTrace_Properties_ShouldBeSettable()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var testId = Guid.NewGuid();
            var testDateSale = new DateTime(2023, 6, 15, 14, 30, 0, DateTimeKind.Utc);
            var testName = "Property Sale Transaction";
            var testValue = 750000.50m;
            var testTax = 37500.25m;
            var testIdProperty = Guid.NewGuid();
            var testCreatedAt = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var testUpdatedAt = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            propertyTrace.Id = testId;
            propertyTrace.DateSale = testDateSale;
            propertyTrace.Name = testName;
            propertyTrace.Value = testValue;
            propertyTrace.Tax = testTax;
            propertyTrace.IdProperty = testIdProperty;
            propertyTrace.CreatedAt = testCreatedAt;
            propertyTrace.UpdatedAt = testUpdatedAt;

            // Assert
            Assert.AreEqual(testId, propertyTrace.Id);
            Assert.AreEqual(testDateSale, propertyTrace.DateSale);
            Assert.AreEqual(testName, propertyTrace.Name);
            Assert.AreEqual(testValue, propertyTrace.Value);
            Assert.AreEqual(testTax, propertyTrace.Tax);
            Assert.AreEqual(testIdProperty, propertyTrace.IdProperty);
            Assert.AreEqual(testCreatedAt, propertyTrace.CreatedAt);
            Assert.AreEqual(testUpdatedAt, propertyTrace.UpdatedAt);
        }

        [Test]
        public void PropertyTrace_Name_ShouldHandleNullValue()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();

            // Act & Assert
            Assert.DoesNotThrow(() => propertyTrace.Name = null, "Name property should handle null values gracefully");
        }

        [Test]
        public void PropertyTrace_Name_ShouldHandleEmptyString()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();

            // Act
            propertyTrace.Name = "";

            // Assert
            Assert.AreEqual("", propertyTrace.Name);
        }

        [Test]
        public void PropertyTrace_Value_ShouldHandleZeroAndNegativeValues()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();

            // Act & Assert - Zero value
            Assert.DoesNotThrow(() => propertyTrace.Value = 0, "Should handle zero value");
            Assert.AreEqual(0, propertyTrace.Value);

            // Act & Assert - Negative value (for corrections/refunds)
            Assert.DoesNotThrow(() => propertyTrace.Value = -50000, "Should handle negative value for corrections");
            Assert.AreEqual(-50000, propertyTrace.Value);
        }

        [Test]
        public void PropertyTrace_Value_ShouldHandleLargeValues()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var largeValue = 999999999.99m;

            // Act
            propertyTrace.Value = largeValue;

            // Assert
            Assert.AreEqual(largeValue, propertyTrace.Value, "Should handle large decimal values");
        }

        [Test]
        public void PropertyTrace_Value_ShouldHandleDecimalPrecision()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var preciseValue = 1234567.89m;

            // Act
            propertyTrace.Value = preciseValue;

            // Assert
            Assert.AreEqual(preciseValue, propertyTrace.Value, "Should preserve decimal precision");
        }

        [Test]
        public void PropertyTrace_Tax_ShouldHandleZeroAndPositiveValues()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();

            // Act & Assert - Zero tax
            propertyTrace.Tax = 0;
            Assert.AreEqual(0, propertyTrace.Tax);

            // Act & Assert - Positive tax
            propertyTrace.Tax = 15000.75m;
            Assert.AreEqual(15000.75m, propertyTrace.Tax);
        }

        [Test]
        public void PropertyTrace_Tax_ShouldHandleNegativeValues()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();

            // Act & Assert - Negative tax (for tax refunds)
            Assert.DoesNotThrow(() => propertyTrace.Tax = -5000, "Should handle negative tax for refunds");
            Assert.AreEqual(-5000, propertyTrace.Tax);
        }

        [Test]
        public void PropertyTrace_DateSale_ShouldHandleDifferentDates()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var pastDate = new DateTime(2020, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            var futureDate = new DateTime(2025, 12, 31, 15, 30, 0, DateTimeKind.Utc);

            // Act & Assert - Past date
            propertyTrace.DateSale = pastDate;
            Assert.AreEqual(pastDate, propertyTrace.DateSale);

            // Act & Assert - Future date
            propertyTrace.DateSale = futureDate;
            Assert.AreEqual(futureDate, propertyTrace.DateSale);
        }

        [Test]
        public void PropertyTrace_IdProperty_ShouldLinkToProperty()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var propertyId1 = Guid.NewGuid();
            var propertyId2 = Guid.NewGuid();

            // Act & Assert - Set property relationship
            propertyTrace.IdProperty = propertyId1;
            Assert.AreEqual(propertyId1, propertyTrace.IdProperty);

            // Act & Assert - Change property relationship
            propertyTrace.IdProperty = propertyId2;
            Assert.AreEqual(propertyId2, propertyTrace.IdProperty);
            Assert.AreNotEqual(propertyId1, propertyTrace.IdProperty);
        }

        [Test]
        public void PropertyTrace_CreatedAt_And_UpdatedAt_ShouldBeIndependent()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var createdDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var updatedDate = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            propertyTrace.CreatedAt = createdDate;
            propertyTrace.UpdatedAt = updatedDate;

            // Assert
            Assert.AreEqual(createdDate, propertyTrace.CreatedAt);
            Assert.AreEqual(updatedDate, propertyTrace.UpdatedAt);
            Assert.AreNotEqual(propertyTrace.CreatedAt, propertyTrace.UpdatedAt, "CreatedAt and UpdatedAt should be independent");
        }

        [Test]
        public void PropertyTrace_DateTimeKind_ShouldBePreserved()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var utcDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Utc);
            var localDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Local);

            // Act & Assert
            propertyTrace.DateSale = utcDate;
            Assert.AreEqual(DateTimeKind.Utc, propertyTrace.DateSale.Kind);

            propertyTrace.CreatedAt = localDate;
            Assert.AreEqual(DateTimeKind.Local, propertyTrace.CreatedAt.Kind);
        }

        [Test]
        public void PropertyTrace_WithCompleteTransactionData_ShouldBeValid()
        {
            // Arrange & Act
            var propertyTrace = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                DateSale = new DateTime(2023, 6, 15, 14, 30, 0, DateTimeKind.Utc),
                Name = "Property Sale to John Doe",
                Value = 850000.00m,
                Tax = 42500.00m, // 5% tax
                IdProperty = Guid.NewGuid(),
                CreatedAt = new DateTime(2023, 6, 15, 14, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2023, 6, 15, 14, 30, 0, DateTimeKind.Utc)
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, propertyTrace.Id);
            Assert.IsTrue(propertyTrace.DateSale > DateTime.MinValue, "DateSale should be set");
            Assert.IsNotEmpty(propertyTrace.Name);
            Assert.Greater(propertyTrace.Value, 0, "Value should be positive for a sale");
            Assert.GreaterOrEqual(propertyTrace.Tax, 0, "Tax should be non-negative");
            Assert.AreNotEqual(Guid.Empty, propertyTrace.IdProperty);
            Assert.IsTrue(propertyTrace.CreatedAt <= propertyTrace.UpdatedAt, "CreatedAt should be before or equal to UpdatedAt");
        }

        [Test]
        public void PropertyTrace_WithMinimalData_ShouldBeValid()
        {
            // Arrange & Act
            var propertyTrace = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                Name = "Basic Transaction",
                Value = 1.00m,
                IdProperty = Guid.NewGuid()
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, propertyTrace.Id);
            Assert.IsNotEmpty(propertyTrace.Name);
            Assert.Greater(propertyTrace.Value, 0);
            Assert.AreNotEqual(Guid.Empty, propertyTrace.IdProperty);
        }

        [Test]
        public void PropertyTrace_Name_ShouldSupportDifferentDescriptions()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var descriptions = new[]
            {
                "Initial Sale",
                "Property Transfer",
                "Inheritance Transfer",
                "Bank Foreclosure Sale",
                "Auction Sale",
                "Private Sale to Family Member",
                "Corporate Acquisition",
                "Price Adjustment - Correction"
            };

            // Act & Assert
            foreach (var description in descriptions)
            {
                Assert.DoesNotThrow(() => propertyTrace.Name = description, 
                    $"Should handle transaction description: {description}");
                Assert.AreEqual(description, propertyTrace.Name);
            }
        }

        [Test]
        public void PropertyTrace_Name_ShouldHandleSpecialCharacters()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var nameWithSpecialChars = "Vente à Jean-Pierre O'Connor & Associés (50% participation)";

            // Act
            propertyTrace.Name = nameWithSpecialChars;

            // Assert
            Assert.AreEqual(nameWithSpecialChars, propertyTrace.Name);
        }

        [Test]
        public void PropertyTrace_TaxCalculation_ShouldBeConsistent()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var saleValue = 1000000m;
            var expectedTax = saleValue * 0.05m; // 5% tax rate

            // Act
            propertyTrace.Value = saleValue;
            propertyTrace.Tax = expectedTax;

            // Assert
            Assert.AreEqual(saleValue, propertyTrace.Value);
            Assert.AreEqual(expectedTax, propertyTrace.Tax);
            Assert.AreEqual(0.05m, propertyTrace.Tax / propertyTrace.Value, "Tax should be 5% of value");
        }

        [Test]
        public void PropertyTrace_MultipleTracesForSameProperty_ShouldBeAllowed()
        {
            // Arrange
            var propertyId = Guid.NewGuid();

            // Act
            var trace1 = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                Name = "Initial Purchase",
                Value = 500000m,
                DateSale = DateTime.UtcNow.AddYears(-2)
            };

            var trace2 = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                Name = "Resale",
                Value = 650000m,
                DateSale = DateTime.UtcNow
            };

            // Assert
            Assert.AreNotEqual(trace1.Id, trace2.Id, "Traces should have different IDs");
            Assert.AreEqual(trace1.IdProperty, trace2.IdProperty, "Traces should belong to the same property");
            Assert.AreNotEqual(trace1.Value, trace2.Value, "Traces should have different values");
            Assert.IsTrue(trace1.DateSale < trace2.DateSale, "Earlier trace should have earlier date");
        }

        [Test]
        public void PropertyTrace_ChronologicalOrder_ShouldBeSupported()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var baseDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var traces = new[]
            {
                new PropertyTrace { IdProperty = propertyId, DateSale = baseDate, Name = "First Sale", Value = 400000m },
                new PropertyTrace { IdProperty = propertyId, DateSale = baseDate.AddYears(1), Name = "Second Sale", Value = 450000m },
                new PropertyTrace { IdProperty = propertyId, DateSale = baseDate.AddYears(2), Name = "Third Sale", Value = 500000m }
            };

            // Act & Assert
            for (int i = 0; i < traces.Length - 1; i++)
            {
                Assert.IsTrue(traces[i].DateSale < traces[i + 1].DateSale, 
                    $"Trace {i} should be chronologically before trace {i + 1}");
                Assert.IsTrue(traces[i].Value <= traces[i + 1].Value, 
                    "Property value should generally increase over time");
            }
        }

        [Test]
        public void PropertyTrace_LongDescription_ShouldBeHandled()
        {
            // Arrange
            var propertyTrace = new PropertyTrace();
            var longDescription = "This is a very detailed transaction description that includes multiple parties, " +
                                 "complex legal arrangements, special conditions, and extensive documentation " +
                                 "requirements for the property transfer that occurred between the buyer and seller " +
                                 "with various contingencies and specific terms agreed upon during negotiations.";

            // Act & Assert
            Assert.DoesNotThrow(() => propertyTrace.Name = longDescription, "Should handle long descriptions");
            Assert.AreEqual(longDescription, propertyTrace.Name);
        }
    }
}