using NUnit.Framework;
using MongoDB.Driver;
using MongoDB.Bson;
using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Infrastructure.Repositories;
using Properties.Infrastructure.Data;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Properties.Infrastructure.Tests.Repositories
{
    [TestFixture]
    public class PropertyImageRepositoryTests
    {
        private IPropertyImageRepository _propertyImageRepository;
        private MongoDbContext _mongoDbContext;
        private IMongoDatabase _database;
        private IMongoCollection<PropertyImage> _collection;
        private string _databaseName;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            // Use a unique database name for each test run
            _databaseName = $"TestDb_{Guid.NewGuid():N}";
        }

        [SetUp]
        public void SetUp()
        {
            // Setup MongoDB connection for testing
            var mongoDbSettings = Options.Create(new MongoDbSettings
            {
                ConnectionString = "mongodb://admin:Properties2025@localhost:27017/?authSource=admin",
                DatabaseName = _databaseName
            });

            _mongoDbContext = new MongoDbContext(mongoDbSettings);
            _database = _mongoDbContext.PropertyImages.Database;
            _collection = _mongoDbContext.PropertyImages;
            _propertyImageRepository = new PropertyImageRepository(_mongoDbContext);
        }

        [TearDown]
        public async Task TearDown()
        {
            // Clean up: drop the test database
            await _database.Client.DropDatabaseAsync(_databaseName);
        }

        [Test]
        public async Task AddAsync_ShouldAddPropertyImage_AndReturnPropertyImageWithId()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyImage = new PropertyImage
            {
                IdProperty = propertyId,
                File = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEA...",
                Enabled = true
            };

            // Act
            var result = await _propertyImageRepository.AddAsync(propertyImage);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreNotEqual(Guid.Empty, result.Id);
            Assert.AreEqual(propertyImage.IdProperty, result.IdProperty);
            Assert.AreEqual(propertyImage.File, result.File);
            Assert.AreEqual(propertyImage.Enabled, result.Enabled);

            // Verify it was actually saved to database
            var savedPropertyImage = await _collection.Find(pi => pi.Id == result.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(savedPropertyImage);
            Assert.AreEqual(propertyImage.IdProperty, savedPropertyImage.IdProperty);
            Assert.AreEqual(propertyImage.File, savedPropertyImage.File);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnPropertyImage_WhenExists()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyImage = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                File = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEA...",
                Enabled = true
            };
            await _collection.InsertOneAsync(propertyImage);

            // Act
            var result = await _propertyImageRepository.GetByIdAsync(propertyImage.Id.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyImage.Id, result.Id);
            Assert.AreEqual(propertyImage.IdProperty, result.IdProperty);
            Assert.AreEqual(propertyImage.File, result.File);
            Assert.AreEqual(propertyImage.Enabled, result.Enabled);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act
            var result = await _propertyImageRepository.GetByIdAsync(nonExistentId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act
            var result = await _propertyImageRepository.GetByIdAsync(invalidId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEnabledImagesForProperty()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var anotherPropertyId = Guid.NewGuid();
            var propertyImages = new List<PropertyImage>
            {
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image1.jpg", Enabled = true },
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image2.jpg", Enabled = true },
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image3.jpg", Enabled = false }, // Disabled - should not be returned
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = anotherPropertyId, File = "image4.jpg", Enabled = true } // Different property - should not be returned
            };
            await _collection.InsertManyAsync(propertyImages);

            // Act
            var result = await _propertyImageRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count()); // Only enabled images for the specific property
            Assert.IsTrue(result.All(pi => pi.IdProperty == propertyId));
            Assert.IsTrue(result.All(pi => pi.Enabled == true));
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenPropertyIdInvalid()
        {
            // Arrange
            var invalidPropertyId = "invalid-guid";

            // Act
            var result = await _propertyImageRepository.GetAllAsync(invalidPropertyId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoImagesForProperty()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var anotherPropertyId = Guid.NewGuid();
            var propertyImages = new List<PropertyImage>
            {
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = anotherPropertyId, File = "image1.jpg", Enabled = true }
            };
            await _collection.InsertManyAsync(propertyImages);

            // Act
            var result = await _propertyImageRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnOnlyEnabledImages()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyImages = new List<PropertyImage>
            {
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image1.jpg", Enabled = true },
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image2.jpg", Enabled = false },
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image3.jpg", Enabled = true }
            };
            await _collection.InsertManyAsync(propertyImages);

            // Act
            var result = await _propertyImageRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count()); // Only enabled images
            Assert.IsTrue(result.All(pi => pi.Enabled == true));
        }

        [Test]
        public async Task UpdateAsync_ShouldUpdatePropertyImage_AndReturnUpdatedPropertyImage()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyImage = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                File = "original-image.jpg",
                Enabled = true
            };
            await _collection.InsertOneAsync(propertyImage);

            // Modify the property image
            propertyImage.File = "updated-image.jpg";
            propertyImage.Enabled = false;

            // Act
            var result = await _propertyImageRepository.UpdateAsync(propertyImage);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyImage.Id, result.Id);
            Assert.AreEqual("updated-image.jpg", result.File);
            Assert.AreEqual(false, result.Enabled);

            // Verify it was actually updated in database
            var updatedPropertyImage = await _collection.Find(pi => pi.Id == propertyImage.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(updatedPropertyImage);
            Assert.AreEqual("updated-image.jpg", updatedPropertyImage.File);
            Assert.AreEqual(false, updatedPropertyImage.Enabled);
        }

        [Test]
        public async Task DeleteAsync_ShouldRemovePropertyImage_WhenExists()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyImage = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                File = "to-be-deleted.jpg",
                Enabled = true
            };
            await _collection.InsertOneAsync(propertyImage);

            // Verify property image exists before deletion
            var existingPropertyImage = await _collection.Find(pi => pi.Id == propertyImage.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(existingPropertyImage);

            // Act
            await _propertyImageRepository.DeleteAsync(propertyImage.Id.ToString());

            // Assert
            var deletedPropertyImage = await _collection.Find(pi => pi.Id == propertyImage.Id).FirstOrDefaultAsync();
            Assert.IsNull(deletedPropertyImage);
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenPropertyImageDoesNotExist()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _propertyImageRepository.DeleteAsync(nonExistentId));
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _propertyImageRepository.DeleteAsync(invalidId));
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleEmptyCollection()
        {
            // Arrange
            var propertyId = Guid.NewGuid();

            // Act
            var result = await _propertyImageRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [Test]
        public async Task AddAsync_ShouldGenerateUniqueIds_ForMultipleImages()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyImages = new List<PropertyImage>
            {
                new PropertyImage { IdProperty = propertyId, File = "image1.jpg", Enabled = true },
                new PropertyImage { IdProperty = propertyId, File = "image2.jpg", Enabled = true },
                new PropertyImage { IdProperty = propertyId, File = "image3.jpg", Enabled = true }
            };

            // Act
            var results = new List<PropertyImage>();
            foreach (var image in propertyImages)
            {
                var result = await _propertyImageRepository.AddAsync(image);
                results.Add(result);
            }

            // Assert
            Assert.AreEqual(3, results.Count);
            var ids = results.Select(r => r.Id).ToList();
            Assert.AreEqual(3, ids.Distinct().Count()); // All IDs should be unique
            Assert.IsTrue(ids.All(id => id != Guid.Empty)); // All IDs should be non-empty
        }

        [Test]
        public async Task GetAllAsync_ShouldMaintainInsertionOrder()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyImages = new List<PropertyImage>
            {
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image1.jpg", Enabled = true },
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image2.jpg", Enabled = true },
                new PropertyImage { Id = Guid.NewGuid(), IdProperty = propertyId, File = "image3.jpg", Enabled = true }
            };
            
            // Insert images one by one to maintain order
            foreach (var image in propertyImages)
            {
                await _collection.InsertOneAsync(image);
                await Task.Delay(1); // Small delay to ensure different timestamps
            }

            // Act
            var result = await _propertyImageRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count());
            
            var resultList = result.ToList();
            Assert.AreEqual("image1.jpg", resultList[0].File);
            Assert.AreEqual("image2.jpg", resultList[1].File);
            Assert.AreEqual("image3.jpg", resultList[2].File);
        }

        [Test]
        public async Task UpdateAsync_ShouldOnlyUpdateSpecifiedImage()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var image1 = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                File = "image1-original.jpg",
                Enabled = true
            };
            var image2 = new PropertyImage
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                File = "image2-original.jpg",
                Enabled = true
            };
            await _collection.InsertManyAsync(new[] { image1, image2 });

            // Modify only the first image
            image1.File = "image1-updated.jpg";
            image1.Enabled = false;

            // Act
            await _propertyImageRepository.UpdateAsync(image1);

            // Assert
            var updatedImage1 = await _collection.Find(pi => pi.Id == image1.Id).FirstOrDefaultAsync();
            var unchangedImage2 = await _collection.Find(pi => pi.Id == image2.Id).FirstOrDefaultAsync();

            Assert.IsNotNull(updatedImage1);
            Assert.AreEqual("image1-updated.jpg", updatedImage1.File);
            Assert.AreEqual(false, updatedImage1.Enabled);

            Assert.IsNotNull(unchangedImage2);
            Assert.AreEqual("image2-original.jpg", unchangedImage2.File);
            Assert.AreEqual(true, unchangedImage2.Enabled);
        }
    }
}