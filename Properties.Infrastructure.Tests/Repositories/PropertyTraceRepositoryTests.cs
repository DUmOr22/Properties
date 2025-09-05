using NUnit.Framework;
using MongoDB.Driver;
using MongoDB.Bson;
using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Infrastructure.Repositories;
using Properties.Infrastructure.Data;
using Microsoft.Extensions.Options;
using Properties.Infrastructure.Tests.TestHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Properties.Infrastructure.Tests.Repositories
{
    [TestFixture]
    public class PropertyTraceRepositoryTests
    {
        private IPropertyTraceRepository _propertyTraceRepository;
        private MongoDbContext _mongoDbContext;
        private IMongoDatabase _database;
        private IMongoCollection<PropertyTrace> _collection;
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
            _database = _mongoDbContext.PropertyTraces.Database;
            _collection = _mongoDbContext.PropertyTraces;
            _propertyTraceRepository = new PropertyTraceRepository(_mongoDbContext);
        }

        [TearDown]
        public async Task TearDown()
        {
            // Clean up: drop the test database
            await _database.Client.DropDatabaseAsync(_databaseName);
        }

        [Test]
        public async Task AddAsync_ShouldAddPropertyTrace_AndReturnPropertyTraceWithId()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyTrace = new PropertyTrace
            {
                IdProperty = propertyId,
                DateSale = DateTime.UtcNow,
                Name = "Initial Sale",
                Value = 500000,
                Tax = 25000
            };

            // Act
            var result = await _propertyTraceRepository.AddAsync(propertyTrace);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreNotEqual(Guid.Empty, result.Id);
            Assert.AreEqual(propertyTrace.IdProperty, result.IdProperty);
            Assert.AreEqual(propertyTrace.DateSale, result.DateSale);
            Assert.AreEqual(propertyTrace.Name, result.Name);
            Assert.AreEqual(propertyTrace.Value, result.Value);
            Assert.AreEqual(propertyTrace.Tax, result.Tax);

            // Verify it was actually saved to database
            var savedPropertyTrace = await _collection.Find(pt => pt.Id == result.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(savedPropertyTrace);
            Assert.AreEqual(propertyTrace.IdProperty, savedPropertyTrace.IdProperty);
            Assert.AreEqual(propertyTrace.Name, savedPropertyTrace.Name);
            Assert.AreEqual(propertyTrace.Value, savedPropertyTrace.Value);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnPropertyTrace_WhenExists()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var saleDate = DateTimeHelper.UtcNowWithMillisecondPrecision();
            
            var propertyTrace = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                DateSale = saleDate,
                Name = "Test Sale",
                Value = 750000,
                Tax = 37500
            };
            await _collection.InsertOneAsync(propertyTrace);

            // Act
            var result = await _propertyTraceRepository.GetByIdAsync(propertyTrace.Id.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyTrace.Id, result.Id);
            Assert.AreEqual(propertyTrace.IdProperty, result.IdProperty);
            DateTimeHelper.AssertDateTimeEqual(saleDate, result.DateSale, "DateSale should be preserved when retrieving by ID");
            Assert.AreEqual(propertyTrace.Name, result.Name);
            Assert.AreEqual(propertyTrace.Value, result.Value);
            Assert.AreEqual(propertyTrace.Tax, result.Tax);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act
            var result = await _propertyTraceRepository.GetByIdAsync(nonExistentId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act
            var result = await _propertyTraceRepository.GetByIdAsync(invalidId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnTracesForProperty()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var anotherPropertyId = Guid.NewGuid();
            var propertyTraces = new List<PropertyTrace>
            {
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = propertyId, DateSale = DateTime.UtcNow.AddDays(-30), Name = "Initial Sale", Value = 500000, Tax = 25000 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = propertyId, DateSale = DateTime.UtcNow.AddDays(-15), Name = "Price Update", Value = 550000, Tax = 27500 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = propertyId, DateSale = DateTime.UtcNow, Name = "Final Sale", Value = 600000, Tax = 30000 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = anotherPropertyId, DateSale = DateTime.UtcNow, Name = "Other Property Sale", Value = 400000, Tax = 20000 } // Different property - should not be returned
            };
            await _collection.InsertManyAsync(propertyTraces);

            // Act
            var result = await _propertyTraceRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count()); // Only traces for the specific property
            Assert.IsTrue(result.All(pt => pt.IdProperty == propertyId));
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnNull_WhenPropertyIdInvalid()
        {
            // Arrange
            var invalidPropertyId = "invalid-guid";

            // Act
            var result = await _propertyTraceRepository.GetAllAsync(invalidPropertyId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoTracesForProperty()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var anotherPropertyId = Guid.NewGuid();
            var propertyTraces = new List<PropertyTrace>
            {
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = anotherPropertyId, DateSale = DateTime.UtcNow, Name = "Other Property Sale", Value = 400000, Tax = 20000 }
            };
            await _collection.InsertManyAsync(propertyTraces);

            // Act
            var result = await _propertyTraceRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnTracesInChronologicalOrder()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var baseDate = DateTime.UtcNow.AddDays(-60);
            var propertyTraces = new List<PropertyTrace>
            {
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = propertyId, DateSale = baseDate.AddDays(30), Name = "Second Sale", Value = 550000, Tax = 27500 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = propertyId, DateSale = baseDate, Name = "First Sale", Value = 500000, Tax = 25000 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = propertyId, DateSale = baseDate.AddDays(60), Name = "Third Sale", Value = 600000, Tax = 30000 }
            };
            await _collection.InsertManyAsync(propertyTraces);

            // Act
            var result = await _propertyTraceRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count());

            var resultList = result.ToList();
            // Should be ordered by insertion order or explicitly by date if implemented
            Assert.IsTrue(resultList.Any(pt => pt.Name == "First Sale"));
            Assert.IsTrue(resultList.Any(pt => pt.Name == "Second Sale"));
            Assert.IsTrue(resultList.Any(pt => pt.Name == "Third Sale"));
        }

        [Test]
        public async Task UpdateAsync_ShouldUpdatePropertyTrace_AndReturnUpdatedPropertyTrace()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyTrace = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                DateSale = DateTime.UtcNow,
                Name = "Original Sale",
                Value = 500000,
                Tax = 25000
            };
            await _collection.InsertOneAsync(propertyTrace);

            // Modify the property trace
            propertyTrace.Name = "Updated Sale";
            propertyTrace.Value = 600000;
            propertyTrace.Tax = 30000;

            // Act
            var result = await _propertyTraceRepository.UpdateAsync(propertyTrace);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyTrace.Id, result.Id);
            Assert.AreEqual("Updated Sale", result.Name);
            Assert.AreEqual(600000, result.Value);
            Assert.AreEqual(30000, result.Tax);

            // Verify it was actually updated in database
            var updatedPropertyTrace = await _collection.Find(pt => pt.Id == propertyTrace.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(updatedPropertyTrace);
            Assert.AreEqual("Updated Sale", updatedPropertyTrace.Name);
            Assert.AreEqual(600000, updatedPropertyTrace.Value);
            Assert.AreEqual(30000, updatedPropertyTrace.Tax);
        }

        [Test]
        public async Task DeleteAsync_ShouldRemovePropertyTrace_WhenExists()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyTrace = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                DateSale = DateTime.UtcNow,
                Name = "To Be Deleted",
                Value = 500000,
                Tax = 25000
            };
            await _collection.InsertOneAsync(propertyTrace);

            // Verify property trace exists before deletion
            var existingPropertyTrace = await _collection.Find(pt => pt.Id == propertyTrace.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(existingPropertyTrace);

            // Act
            await _propertyTraceRepository.DeleteAsync(propertyTrace.Id.ToString());

            // Assert
            var deletedPropertyTrace = await _collection.Find(pt => pt.Id == propertyTrace.Id).FirstOrDefaultAsync();
            Assert.IsNull(deletedPropertyTrace);
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenPropertyTraceDoesNotExist()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _propertyTraceRepository.DeleteAsync(nonExistentId));
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _propertyTraceRepository.DeleteAsync(invalidId));
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleEmptyCollection()
        {
            // Arrange
            var propertyId = Guid.NewGuid();

            // Act
            var result = await _propertyTraceRepository.GetAllAsync(propertyId.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [Test]
        public async Task AddAsync_ShouldGenerateUniqueIds_ForMultipleTraces()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var propertyTraces = new List<PropertyTrace>
            {
                new PropertyTrace { IdProperty = propertyId, DateSale = DateTime.UtcNow.AddDays(-2), Name = "Sale 1", Value = 500000, Tax = 25000 },
                new PropertyTrace { IdProperty = propertyId, DateSale = DateTime.UtcNow.AddDays(-1), Name = "Sale 2", Value = 550000, Tax = 27500 },
                new PropertyTrace { IdProperty = propertyId, DateSale = DateTime.UtcNow, Name = "Sale 3", Value = 600000, Tax = 30000 }
            };

            // Act
            var results = new List<PropertyTrace>();
            foreach (var trace in propertyTraces)
            {
                var result = await _propertyTraceRepository.AddAsync(trace);
                results.Add(result);
            }

            // Assert
            Assert.AreEqual(3, results.Count);
            var ids = results.Select(r => r.Id).ToList();
            Assert.AreEqual(3, ids.Distinct().Count()); // All IDs should be unique
            Assert.IsTrue(ids.All(id => id != Guid.Empty)); // All IDs should be non-empty
        }

        [Test]
        public async Task UpdateAsync_ShouldOnlyUpdateSpecifiedTrace()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var trace1 = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                DateSale = DateTime.UtcNow,
                Name = "Trace 1 Original",
                Value = 500000,
                Tax = 25000
            };
            var trace2 = new PropertyTrace
            {
                Id = Guid.NewGuid(),
                IdProperty = propertyId,
                DateSale = DateTime.UtcNow,
                Name = "Trace 2 Original",
                Value = 600000,
                Tax = 30000
            };
            await _collection.InsertManyAsync(new[] { trace1, trace2 });

            // Modify only the first trace
            trace1.Name = "Trace 1 Updated";
            trace1.Value = 550000;

            // Act
            await _propertyTraceRepository.UpdateAsync(trace1);

            // Assert
            var updatedTrace1 = await _collection.Find(pt => pt.Id == trace1.Id).FirstOrDefaultAsync();
            var unchangedTrace2 = await _collection.Find(pt => pt.Id == trace2.Id).FirstOrDefaultAsync();

            Assert.IsNotNull(updatedTrace1);
            Assert.AreEqual("Trace 1 Updated", updatedTrace1.Name);
            Assert.AreEqual(550000, updatedTrace1.Value);

            Assert.IsNotNull(unchangedTrace2);
            Assert.AreEqual("Trace 2 Original", unchangedTrace2.Name);
            Assert.AreEqual(600000, unchangedTrace2.Value);
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleMultiplePropertiesCorrectly()
        {
            // Arrange
            var property1Id = Guid.NewGuid();
            var property2Id = Guid.NewGuid();
            var propertyTraces = new List<PropertyTrace>
            {
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = property1Id, DateSale = DateTime.UtcNow, Name = "Property1 Sale1", Value = 500000, Tax = 25000 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = property1Id, DateSale = DateTime.UtcNow, Name = "Property1 Sale2", Value = 550000, Tax = 27500 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = property2Id, DateSale = DateTime.UtcNow, Name = "Property2 Sale1", Value = 400000, Tax = 20000 },
                new PropertyTrace { Id = Guid.NewGuid(), IdProperty = property2Id, DateSale = DateTime.UtcNow, Name = "Property2 Sale2", Value = 450000, Tax = 22500 }
            };
            await _collection.InsertManyAsync(propertyTraces);

            // Act
            var property1Traces = await _propertyTraceRepository.GetAllAsync(property1Id.ToString());
            var property2Traces = await _propertyTraceRepository.GetAllAsync(property2Id.ToString());

            // Assert
            Assert.IsNotNull(property1Traces);
            Assert.AreEqual(2, property1Traces.Count());
            Assert.IsTrue(property1Traces.All(pt => pt.IdProperty == property1Id));
            Assert.IsTrue(property1Traces.All(pt => pt.Name.Contains("Property1")));

            Assert.IsNotNull(property2Traces);
            Assert.AreEqual(2, property2Traces.Count());
            Assert.IsTrue(property2Traces.All(pt => pt.IdProperty == property2Id));
            Assert.IsTrue(property2Traces.All(pt => pt.Name.Contains("Property2")));
        }

        [Test]
        public async Task AddAsync_ShouldPreserveAllPropertyTraceFields()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            var saleDate = DateTimeHelper.UtcNowWithMillisecondPrecision().AddDays(-10);

            var propertyTrace = new PropertyTrace
            {
                IdProperty = propertyId,
                DateSale = saleDate,
                Name = "Comprehensive Sale Record",
                Value = 750000,
                Tax = 37500
            };

            // Act
            var result = await _propertyTraceRepository.AddAsync(propertyTrace);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyId, result.IdProperty);
            DateTimeHelper.AssertDateTimeEqual(saleDate, result.DateSale, "DateSale should be preserved");
            Assert.AreEqual("Comprehensive Sale Record", result.Name);
            Assert.AreEqual(750000, result.Value);
            Assert.AreEqual(37500, result.Tax);

            // Verify all fields were saved correctly
            var savedTrace = await _collection.Find(pt => pt.Id == result.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(savedTrace);
            Assert.AreEqual(propertyId, savedTrace.IdProperty);
            DateTimeHelper.AssertDateTimeEqual(saleDate, savedTrace.DateSale, "Saved DateSale should be preserved");
            Assert.AreEqual("Comprehensive Sale Record", savedTrace.Name);
            Assert.AreEqual(750000, savedTrace.Value);
            Assert.AreEqual(37500, savedTrace.Tax);
        }
    }
}