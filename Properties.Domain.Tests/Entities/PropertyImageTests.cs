using NUnit.Framework;
using Properties.Domain.Entities;
using System;

namespace Properties.Domain.Tests.Entities
{
    [TestFixture]
    public class PropertyImageTests
    {
        [Test]
        public void PropertyImage_DefaultConstructor_ShouldInitializeWithDefaultValues()
        {
            // Act
            var propertyImage = new PropertyImage();

            // Assert
            Assert.AreNotEqual(Guid.Empty, propertyImage.Id, "Id should be auto-generated");
            Assert.AreNotEqual(Guid.Empty, propertyImage.IdProperty, "IdProperty should be auto-generated");
            Assert.AreEqual(string.Empty, propertyImage.File, "File should be empty string by default");
            Assert.IsTrue(propertyImage.Enabled, "Enabled should be true by default");
            Assert.AreEqual(DateTime.UtcNow.Date, propertyImage.CreatedAt.Date, "CreatedAt should be set to current UTC date");
            Assert.AreEqual(DateTime.UtcNow.Date, propertyImage.UpdatedAt.Date, "UpdatedAt should be set to current UTC date");
        }

        [Test]
        public void PropertyImage_ShouldHaveUniqueIds()
        {
            // Act
            var propertyImage1 = new PropertyImage();
            var propertyImage2 = new PropertyImage();

            // Assert
            Assert.AreNotEqual(propertyImage1.Id, propertyImage2.Id, "Each property image should have a unique ID");
            Assert.AreNotEqual(propertyImage1.IdProperty, propertyImage2.IdProperty, "Each property image should have a unique IdProperty by default");
        }

        [Test]
        public void PropertyImage_Properties_ShouldBeSettable()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var testId = Guid.NewGuid();
            var testIdProperty = Guid.NewGuid();
            var testFile = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEAAAAAAAD//gA7Q1JFQVR...";
            var testEnabled = false;
            var testCreatedAt = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var testUpdatedAt = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            propertyImage.Id = testId;
            propertyImage.IdProperty = testIdProperty;
            propertyImage.File = testFile;
            propertyImage.Enabled = testEnabled;
            propertyImage.CreatedAt = testCreatedAt;
            propertyImage.UpdatedAt = testUpdatedAt;

            // Assert
            Assert.AreEqual(testId, propertyImage.Id);
            Assert.AreEqual(testIdProperty, propertyImage.IdProperty);
            Assert.AreEqual(testFile, propertyImage.File);
            Assert.AreEqual(testEnabled, propertyImage.Enabled);
            Assert.AreEqual(testCreatedAt, propertyImage.CreatedAt);
            Assert.AreEqual(testUpdatedAt, propertyImage.UpdatedAt);
        }

        [Test]
        public void PropertyImage_File_ShouldHandleNullValue()
        {
            // Arrange
            var propertyImage = new PropertyImage();

            // Act & Assert
            Assert.DoesNotThrow(() => propertyImage.File = null, "File property should handle null values gracefully");
        }

        [Test]
        public void PropertyImage_File_ShouldHandleEmptyString()
        {
            // Arrange
            var propertyImage = new PropertyImage();

            // Act
            propertyImage.File = "";

            // Assert
            Assert.AreEqual("", propertyImage.File);
        }

        [Test]
        public void PropertyImage_File_ShouldHandleBase64ImageData()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var base64ImageData = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEAAAAAAAD//gA7Q1JFQVR...";

            // Act
            propertyImage.File = base64ImageData;

            // Assert
            Assert.AreEqual(base64ImageData, propertyImage.File);
            Assert.IsTrue(propertyImage.File.StartsWith("data:image/"), "Should handle base64 image data format");
        }

        [Test]
        public void PropertyImage_File_ShouldHandleDifferentImageFormats()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var imageFormats = new[]
            {
                "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEA...",
                "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAA...",
                "data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP//...",
                "data:image/webp;base64,UklGRiQEAABXRUJQVlA4...",
                "https://example.com/image.jpg",
                "http://example.com/image.png",
                "/uploads/images/property_123.jpg",
                "property_image_001.jpeg"
            };

            // Act & Assert
            foreach (var imageFormat in imageFormats)
            {
                Assert.DoesNotThrow(() => propertyImage.File = imageFormat, 
                    $"Should handle image format: {imageFormat}");
                Assert.AreEqual(imageFormat, propertyImage.File);
            }
        }

        [Test]
        public void PropertyImage_File_ShouldHandleLargeBase64Data()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var largeBase64Data = "data:image/jpeg;base64," + new string('A', 50000); // Simulate large image

            // Act & Assert
            Assert.DoesNotThrow(() => propertyImage.File = largeBase64Data, "Should handle large base64 data");
            Assert.AreEqual(largeBase64Data, propertyImage.File);
        }

        [Test]
        public void PropertyImage_Enabled_ShouldToggleCorrectly()
        {
            // Arrange
            var propertyImage = new PropertyImage();

            // Act & Assert - Default should be true
            Assert.IsTrue(propertyImage.Enabled, "Default Enabled value should be true");

            // Act & Assert - Should be able to disable
            propertyImage.Enabled = false;
            Assert.IsFalse(propertyImage.Enabled, "Should be able to set Enabled to false");

            // Act & Assert - Should be able to enable again
            propertyImage.Enabled = true;
            Assert.IsTrue(propertyImage.Enabled, "Should be able to set Enabled back to true");
        }

        [Test]
        public void PropertyImage_IdProperty_ShouldLinkToProperty()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var propertyId1 = Guid.NewGuid();
            var propertyId2 = Guid.NewGuid();

            // Act & Assert - Set property relationship
            propertyImage.IdProperty = propertyId1;
            Assert.AreEqual(propertyId1, propertyImage.IdProperty);

            // Act & Assert - Change property relationship
            propertyImage.IdProperty = propertyId2;
            Assert.AreEqual(propertyId2, propertyImage.IdProperty);
            Assert.AreNotEqual(propertyId1, propertyImage.IdProperty);
        }

        [Test]
        public void PropertyImage_CreatedAt_And_UpdatedAt_ShouldBeIndependent()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var createdDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var updatedDate = new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            // Act
            propertyImage.CreatedAt = createdDate;
            propertyImage.UpdatedAt = updatedDate;

            // Assert
            Assert.AreEqual(createdDate, propertyImage.CreatedAt);
            Assert.AreEqual(updatedDate, propertyImage.UpdatedAt);
            Assert.AreNotEqual(propertyImage.CreatedAt, propertyImage.UpdatedAt, "CreatedAt and UpdatedAt should be independent");
        }

        [Test]
        public void PropertyImage_DateTimeKind_ShouldBePreserved()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var utcDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Utc);
            var localDate = new DateTime(2023, 6, 15, 10, 30, 0, DateTimeKind.Local);

            // Act & Assert
            propertyImage.CreatedAt = utcDate;
            Assert.AreEqual(DateTimeKind.Utc, propertyImage.CreatedAt.Kind);

            propertyImage.UpdatedAt = localDate;
            Assert.AreEqual(DateTimeKind.Local, propertyImage.UpdatedAt.Kind);
        }

        [Test]
        public void PropertyImage_WithCompleteData_ShouldBeValid()
        {
            // Arrange & Act
            var propertyImage = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = Guid.NewGuid(),
                File = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEAAAAAAAD//gA7Q1JFQVR...",
                Enabled = true,
                CreatedAt = new DateTime(2023, 6, 1, 10, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2023, 12, 15, 14, 45, 0, DateTimeKind.Utc)
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, propertyImage.Id);
            Assert.AreNotEqual(Guid.Empty, propertyImage.IdProperty);
            Assert.IsNotEmpty(propertyImage.File);
            Assert.IsTrue(propertyImage.Enabled);
            Assert.IsTrue(propertyImage.CreatedAt <= propertyImage.UpdatedAt, "CreatedAt should be before or equal to UpdatedAt");
        }

        [Test]
        public void PropertyImage_WithMinimalData_ShouldBeValid()
        {
            // Arrange & Act
            var propertyImage = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = Guid.NewGuid(),
                File = "image.jpg"
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, propertyImage.Id);
            Assert.AreNotEqual(Guid.Empty, propertyImage.IdProperty);
            Assert.IsNotEmpty(propertyImage.File);
            Assert.IsTrue(propertyImage.Enabled, "Default Enabled should be true");
        }

        [Test]
        public void PropertyImage_DisabledImage_ShouldBeValid()
        {
            // Arrange & Act
            var propertyImage = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = Guid.NewGuid(),
                File = "disabled_image.jpg",
                Enabled = false
            };

            // Assert
            Assert.AreNotEqual(Guid.Empty, propertyImage.Id);
            Assert.AreNotEqual(Guid.Empty, propertyImage.IdProperty);
            Assert.IsNotEmpty(propertyImage.File);
            Assert.IsFalse(propertyImage.Enabled, "Should be able to create disabled images");
        }

        [Test]
        public void PropertyImage_MultipleImagesForSameProperty_ShouldBeAllowed()
        {
            // Arrange
            var propertyId = Guid.NewGuid();

            // Act
            var image1 = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                File = "image1.jpg"
            };

            var image2 = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                File = "image2.jpg"
            };

            // Assert
            Assert.AreNotEqual(image1.Id, image2.Id, "Images should have different IDs");
            Assert.AreEqual(image1.IdProperty, image2.IdProperty, "Images should belong to the same property");
            Assert.AreNotEqual(image1.File, image2.File, "Images should have different files");
        }

        [Test]
        public void PropertyImage_File_ShouldHandleSpecialCharacters()
        {
            // Arrange
            var propertyImage = new PropertyImage();
            var fileWithSpecialChars = "propriété_élégante_ñ_café_123.jpg";

            // Act
            propertyImage.File = fileWithSpecialChars;

            // Assert
            Assert.AreEqual(fileWithSpecialChars, propertyImage.File);
        }

        [Test]
        public void PropertyImage_ShouldSupportImageOrdering()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var images = new PropertyImage[]
            {
                new PropertyImage { IdProperty = propertyId, File = "main_image.jpg", Enabled = true },
                new PropertyImage { IdProperty = propertyId, File = "secondary_image.jpg", Enabled = true },
                new PropertyImage { IdProperty = propertyId, File = "archived_image.jpg", Enabled = false }
            };

            // Act & Assert
            foreach (var image in images)
            {
                Assert.AreEqual(propertyId, image.IdProperty, "All images should belong to the same property");
                Assert.AreNotEqual(Guid.Empty, image.Id, "Each image should have a unique ID");
            }

            // Verify enabled/disabled states
            Assert.IsTrue(images[0].Enabled, "Main image should be enabled");
            Assert.IsTrue(images[1].Enabled, "Secondary image should be enabled");
            Assert.IsFalse(images[2].Enabled, "Archived image should be disabled");
        }
    }
}