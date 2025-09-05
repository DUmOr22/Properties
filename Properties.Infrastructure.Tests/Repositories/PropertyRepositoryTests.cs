using NUnit.Framework;
using MongoDB.Driver;
using MongoDB.Bson;
using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Domain.ValueObjects;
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
    public class PropertyRepositoryTests
    {
        private IPropertyRepository _propertyRepository;
        private MongoDbContext _mongoDbContext;
        private IMongoDatabase _database;
        private IMongoCollection<Property> _collection;
        private IMongoCollection<Owner> _ownersCollection;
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
            _database = _mongoDbContext.Properties.Database;
            _collection = _mongoDbContext.Properties;
            _ownersCollection = _mongoDbContext.Owners;
            _propertyRepository = new PropertyRepository(_mongoDbContext);
        }

        [TearDown]
        public async Task TearDown()
        {
            // Clean up: drop the test database
            await _database.Client.DropDatabaseAsync(_databaseName);
        }

        [Test]
        public async Task AddAsync_ShouldAddProperty_AndReturnPropertyWithId()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var property = new Property
            {
                Name = "Test Property",
                Address = "123 Test Street",
                Price = 500000,
                CodeInternal = "PROP001",
                Year = 2023,
                OwnerId = ownerId
            };

            // Act
            var result = await _propertyRepository.AddAsync(property);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreNotEqual(Guid.Empty, result.Id);
            Assert.AreEqual(property.Name, result.Name);
            Assert.AreEqual(property.Address, result.Address);
            Assert.AreEqual(property.Price, result.Price);
            Assert.AreEqual(property.CodeInternal, result.CodeInternal);
            Assert.AreEqual(property.Year, result.Year);
            Assert.AreEqual(property.OwnerId, result.OwnerId);

            // Verify it was actually saved to database
            var savedProperty = await _collection.Find(p => p.Id == result.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(savedProperty);
            Assert.AreEqual(property.Name, savedProperty.Name);
            Assert.AreEqual(property.Address, savedProperty.Address);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnProperty_WhenExists()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var property = new Property
            {
                Id = Guid.NewGuid(),
                Name = "Test Property",
                Address = "123 Test Street",
                Price = 500000,
                CodeInternal = "PROP001",
                Year = 2023,
                OwnerId = ownerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _collection.InsertOneAsync(property);

            // Act
            var result = await _propertyRepository.GetByIdAsync(property.Id.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(property.Id, result.Id);
            Assert.AreEqual(property.Name, result.Name);
            Assert.AreEqual(property.Address, result.Address);
            Assert.AreEqual(property.Price, result.Price);
            Assert.AreEqual(property.CodeInternal, result.CodeInternal);
            Assert.AreEqual(property.Year, result.Year);
            Assert.AreEqual(property.OwnerId, result.OwnerId);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act
            var result = await _propertyRepository.GetByIdAsync(nonExistentId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act
            var result = await _propertyRepository.GetByIdAsync(invalidId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnAllProperties()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Property 1", Address = "Address 1", Price = 100000, CodeInternal = "PROP001", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Property 2", Address = "Address 2", Price = 200000, CodeInternal = "PROP002", Year = 2021, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Property 3", Address = "Address 3", Price = 300000, CodeInternal = "PROP003", Year = 2022, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            // Act
            var result = await _propertyRepository.GetAllAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count());
        }

        [Test]
        public async Task GetAllAsync_WithFilter_ShouldReturnFilteredProperties()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Luxury Villa", Address = "Beverly Hills", Price = 1000000, CodeInternal = "LUX001", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Modern Apartment", Address = "Downtown", Price = 500000, CodeInternal = "MOD001", Year = 2021, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Country House", Address = "Countryside", Price = 300000, CodeInternal = "CTR001", Year = 2019, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                Search = "Luxury"
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Data.Count());
            Assert.AreEqual("Luxury Villa", result.Data.First().Name);
            Assert.AreEqual(1, result.TotalCount);
            Assert.AreEqual(1, result.Page);
            Assert.AreEqual(10, result.Limit);
        }

        [Test]
        public async Task GetAllAsync_WithNameFilter_ShouldReturnMatchingProperties()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Modern Villa", Address = "Address 1", Price = 100000, CodeInternal = "PROP001", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Classic House", Address = "Address 2", Price = 200000, CodeInternal = "PROP002", Year = 2021, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Modern Apartment", Address = "Address 3", Price = 300000, CodeInternal = "PROP003", Year = 2022, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                Name = "Modern"
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Data.Count());
            Assert.IsTrue(result.Data.All(p => p.Name.Contains("Modern")));
        }

        [Test]
        public async Task GetAllAsync_WithPriceFilter_ShouldReturnPropertiesInRange()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Cheap House", Address = "Address 1", Price = 100000, CodeInternal = "PROP001", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Mid Range House", Address = "Address 2", Price = 500000, CodeInternal = "PROP002", Year = 2021, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Expensive Villa", Address = "Address 3", Price = 1000000, CodeInternal = "PROP003", Year = 2022, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                PriceFrom = 200000,
                PriceTo = 800000
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Data.Count());
            Assert.AreEqual("Mid Range House", result.Data.First().Name);
            Assert.AreEqual(500000, result.Data.First().Price);
        }

        [Test]
        public async Task GetAllAsync_WithYearFilter_ShouldReturnPropertiesInYearRange()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Old House", Address = "Address 1", Price = 100000, CodeInternal = "PROP001", Year = 1990, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Recent House", Address = "Address 2", Price = 500000, CodeInternal = "PROP002", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "New House", Address = "Address 3", Price = 1000000, CodeInternal = "PROP003", Year = 2023, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                YearFrom = 2015,
                YearTo = 2022
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Data.Count());
            Assert.AreEqual("Recent House", result.Data.First().Name);
            Assert.AreEqual(2020, result.Data.First().Year);
        }

        [Test]
        public async Task GetAllAsync_WithOwnerIdFilter_ShouldReturnPropertiesForOwner()
        {
            // Arrange
            var owner1Id = Guid.NewGuid();
            var owner2Id = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Owner1 Property1", Address = "Address 1", Price = 100000, CodeInternal = "PROP001", Year = 2020, OwnerId = owner1Id },
                new Property { Id = Guid.NewGuid(), Name = "Owner1 Property2", Address = "Address 2", Price = 200000, CodeInternal = "PROP002", Year = 2021, OwnerId = owner1Id },
                new Property { Id = Guid.NewGuid(), Name = "Owner2 Property1", Address = "Address 3", Price = 300000, CodeInternal = "PROP003", Year = 2022, OwnerId = owner2Id }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                OwnerId = owner1Id.ToString()
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Data.Count());
            Assert.IsTrue(result.Data.All(p => p.OwnerId == owner1Id));
        }

        [Test]
        public async Task GetAllAsync_WithPagination_ShouldReturnCorrectPage()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>();
            for (int i = 1; i <= 15; i++)
            {
                properties.Add(new Property
                {
                    Id = Guid.NewGuid(),
                    Name = $"Property {i:D2}",
                    Address = $"Address {i}",
                    Price = i * 100000,
                    CodeInternal = $"PROP{i:D3}",
                    Year = 2020 + (i % 4),
                    OwnerId = ownerId
                });
            }
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 2,
                Limit = 5,
                SortBy = "name",
                SortOrder = "asc"
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(5, result.Data.Count());
            Assert.AreEqual(15, result.TotalCount);
            Assert.AreEqual(2, result.Page);
            Assert.AreEqual(5, result.Limit);
            
            // Check that we got the second page (items 6-10 when sorted by name)
            var firstItemName = result.Data.First().Name;
            Assert.AreEqual("Property 06", firstItemName);
        }

        [Test]
        public async Task GetAllAsync_WithSorting_ShouldReturnSortedResults()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Charlie Property", Address = "Address 1", Price = 300000, CodeInternal = "PROP001", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Alpha Property", Address = "Address 2", Price = 100000, CodeInternal = "PROP002", Year = 2021, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Beta Property", Address = "Address 3", Price = 200000, CodeInternal = "PROP003", Year = 2022, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                SortBy = "name",
                SortOrder = "asc"
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Data.Count());
            
            var sortedNames = result.Data.Select(p => p.Name).ToList();
            Assert.AreEqual("Alpha Property", sortedNames[0]);
            Assert.AreEqual("Beta Property", sortedNames[1]);
            Assert.AreEqual("Charlie Property", sortedNames[2]);
        }

        [Test]
        public async Task GetAllAsync_WithDescendingSorting_ShouldReturnDescendingSortedResults()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Property A", Address = "Address 1", Price = 100000, CodeInternal = "PROP001", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Property B", Address = "Address 2", Price = 300000, CodeInternal = "PROP002", Year = 2021, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Property C", Address = "Address 3", Price = 200000, CodeInternal = "PROP003", Year = 2022, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                SortBy = "price",
                SortOrder = "desc"
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Data.Count());
            
            var sortedPrices = result.Data.Select(p => p.Price).ToList();
            Assert.AreEqual(300000, sortedPrices[0]);
            Assert.AreEqual(200000, sortedPrices[1]);
            Assert.AreEqual(100000, sortedPrices[2]);
        }

        [Test]
        public async Task UpdateAsync_ShouldUpdateProperty_AndReturnUpdatedProperty()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var property = new Property
            {
                Id = Guid.NewGuid(),
                Name = "Original Property",
                Address = "Original Address",
                Price = 500000,
                CodeInternal = "ORIG001",
                Year = 2020,
                OwnerId = ownerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _collection.InsertOneAsync(property);

            // Modify the property
            property.Name = "Updated Property";
            property.Address = "Updated Address";
            property.Price = 600000;

            // Act
            var result = await _propertyRepository.UpdateAsync(property);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(property.Id, result.Id);
            Assert.AreEqual("Updated Property", result.Name);
            Assert.AreEqual("Updated Address", result.Address);
            Assert.AreEqual(600000, result.Price);

            // Verify it was actually updated in database
            var updatedProperty = await _collection.Find(p => p.Id == property.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(updatedProperty);
            Assert.AreEqual("Updated Property", updatedProperty.Name);
            Assert.AreEqual("Updated Address", updatedProperty.Address);
            Assert.AreEqual(600000, updatedProperty.Price);
        }

        [Test]
        public async Task DeleteAsync_ShouldRemoveProperty_WhenExists()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var property = new Property
            {
                Id = Guid.NewGuid(),
                Name = "To Be Deleted",
                Address = "Delete Address",
                Price = 500000,
                CodeInternal = "DEL001",
                Year = 2020,
                OwnerId = ownerId
            };
            await _collection.InsertOneAsync(property);

            // Verify property exists before deletion
            var existingProperty = await _collection.Find(p => p.Id == property.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(existingProperty);

            // Act
            await _propertyRepository.DeleteAsync(property.Id.ToString());

            // Assert
            var deletedProperty = await _collection.Find(p => p.Id == property.Id).FirstOrDefaultAsync();
            Assert.IsNull(deletedProperty);
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenPropertyDoesNotExist()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _propertyRepository.DeleteAsync(nonExistentId));
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _propertyRepository.DeleteAsync(invalidId));
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleEmptyCollection()
        {
            // Arrange
            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Data.Count());
            Assert.AreEqual(0, result.TotalCount);
        }

        [Test]
        public async Task GetAllAsync_WithCombinedFilters_ShouldReturnMatchingProperties()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var properties = new List<Property>
            {
                new Property { Id = Guid.NewGuid(), Name = "Modern Villa", Address = "Beverly Hills", Price = 800000, CodeInternal = "MOD001", Year = 2020, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Modern Apartment", Address = "Downtown", Price = 400000, CodeInternal = "MOD002", Year = 2021, OwnerId = ownerId },
                new Property { Id = Guid.NewGuid(), Name = "Classic House", Address = "Suburbs", Price = 600000, CodeInternal = "CLA001", Year = 2019, OwnerId = ownerId }
            };
            await _collection.InsertManyAsync(properties);

            var filter = new PropertyFilter
            {
                Page = 1,
                Limit = 10,
                Name = "Modern",
                PriceFrom = 500000,
                YearFrom = 2020
            };

            // Act
            var result = await _propertyRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Data.Count());
            Assert.AreEqual("Modern Villa", result.Data.First().Name);
        }
    }
}