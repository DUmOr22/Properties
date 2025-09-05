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
    public class OwnerRepositoryTests
    {
        private IOwnerRepository _ownerRepository;
        private MongoDbContext _mongoDbContext;
        private IMongoDatabase _database;
        private IMongoCollection<Owner> _collection;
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
            _database = _mongoDbContext.Owners.Database;
            _collection = _mongoDbContext.Owners;
            _ownerRepository = new OwnerRepository(_mongoDbContext);
        }

        [TearDown]
        public async Task TearDown()
        {
            // Clean up: drop the test database
            await _database.Client.DropDatabaseAsync(_databaseName);
        }

        [Test]
        public async Task AddAsync_ShouldAddOwner_AndReturnOwnerWithId()
        {
            // Arrange
            var owner = new Owner
            {
                Name = "John Doe",
                Address = "123 Main St",
                BirthDate = new DateTime(1980, 1, 1),
                Photo = "base64photodata"
            };

            // Act
            var result = await _ownerRepository.AddAsync(owner);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreNotEqual(Guid.Empty, result.Id);
            Assert.AreEqual(owner.Name, result.Name);
            Assert.AreEqual(owner.Address, result.Address);
            Assert.AreEqual(owner.BirthDate, result.BirthDate);

            // Verify it was actually saved to database
            var savedOwner = await _collection.Find(o => o.Id == result.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(savedOwner);
            Assert.AreEqual(owner.Name, savedOwner.Name);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnOwner_WhenExists()
        {
            // Arrange
            var owner = new Owner
            {
                Id = Guid.NewGuid(),
                Name = "Jane Smith",
                Address = "456 Oak Ave",
                BirthDate = new DateTime(1985, 5, 15),
                Photo = "base64photodata"
            };
            await _collection.InsertOneAsync(owner);

            // Act
            var result = await _ownerRepository.GetByIdAsync(owner.Id.ToString());

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(owner.Id, result.Id);
            Assert.AreEqual(owner.Name, result.Name);
            Assert.AreEqual(owner.Address, result.Address);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act
            var result = await _ownerRepository.GetByIdAsync(nonExistentId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act
            var result = await _ownerRepository.GetByIdAsync(invalidId);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnAllOwners()
        {
            // Arrange
            var owners = new List<Owner>
            {
                new Owner { Id = Guid.NewGuid(), Name = "Owner 1", Address = "Address 1", BirthDate = DateTime.Now.AddYears(-30) },
                new Owner { Id = Guid.NewGuid(), Name = "Owner 2", Address = "Address 2", BirthDate = DateTime.Now.AddYears(-25) },
                new Owner { Id = Guid.NewGuid(), Name = "Owner 3", Address = "Address 3", BirthDate = DateTime.Now.AddYears(-35) }
            };
            await _collection.InsertManyAsync(owners);

            // Act
            var result = await _ownerRepository.GetAllAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count());
        }

        [Test]
        public async Task GetAllAsync_WithFilter_ShouldReturnFilteredAndPaginatedResults()
        {
            // Arrange
            var owners = new List<Owner>
            {
                new Owner { Id = Guid.NewGuid(), Name = "John Doe", Address = "123 Main St", BirthDate = new DateTime(1980, 1, 1) },
                new Owner { Id = Guid.NewGuid(), Name = "Jane Smith", Address = "456 Oak Ave", BirthDate = new DateTime(1985, 5, 15) },
                new Owner { Id = Guid.NewGuid(), Name = "Bob Johnson", Address = "789 Pine Rd", BirthDate = new DateTime(1990, 10, 20) },
                new Owner { Id = Guid.NewGuid(), Name = "Alice Brown", Address = "321 Elm St", BirthDate = new DateTime(1975, 3, 8) }
            };
            await _collection.InsertManyAsync(owners);

            var filter = new OwnerFilter
            {
                Page = 1,
                Limit = 2,
                SortBy = "name",
                SortOrder = "asc"
            };

            // Act
            var result = await _ownerRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(4, result.TotalCount);
            Assert.AreEqual(1, result.Page);
            Assert.AreEqual(2, result.Limit);
            Assert.AreEqual(2, result.Data.Count());
            
            // Verify sorting (should be Alice, Bob alphabetically)
            var sortedOwners = result.Data.ToList();
            Assert.AreEqual("Alice Brown", sortedOwners[0].Name);
            Assert.AreEqual("Bob Johnson", sortedOwners[1].Name);
        }

        [Test]
        public async Task GetAllAsync_WithSearchFilter_ShouldReturnMatchingOwners()
        {
            // Arrange
            var owners = new List<Owner>
            {
                new Owner { Id = Guid.NewGuid(), Name = "John Doe", Address = "123 Main St", BirthDate = DateTime.Now.AddYears(-30) },
                new Owner { Id = Guid.NewGuid(), Name = "Jane Smith", Address = "456 Oak Ave", BirthDate = DateTime.Now.AddYears(-25) },
                new Owner { Id = Guid.NewGuid(), Name = "Bob Johnson", Address = "789 Main Rd", BirthDate = DateTime.Now.AddYears(-35) }
            };
            await _collection.InsertManyAsync(owners);

            var filter = new OwnerFilter
            {
                Search = "Main",
                Page = 1,
                Limit = 10
            };

            // Act
            var result = await _ownerRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.TotalCount); // John and Bob have "Main" in address
            Assert.AreEqual(2, result.Data.Count());
        }

        [Test]
        public async Task GetAllAsync_WithDateFilter_ShouldReturnMatchingOwners()
        {
            // Arrange
            var owners = new List<Owner>
            {
                new Owner { Id = Guid.NewGuid(), Name = "John Doe", Address = "123 Main St", BirthDate = new DateTime(1980, 1, 1) },
                new Owner { Id = Guid.NewGuid(), Name = "Jane Smith", Address = "456 Oak Ave", BirthDate = new DateTime(1985, 5, 15) },
                new Owner { Id = Guid.NewGuid(), Name = "Bob Johnson", Address = "789 Pine Rd", BirthDate = new DateTime(1990, 10, 20) }
            };
            await _collection.InsertManyAsync(owners);

            var filter = new OwnerFilter
            {
                BirthDateFrom = new DateTime(1985, 1, 1),
                BirthDateTo = new DateTime(1990, 12, 31),
                Page = 1,
                Limit = 10
            };

            // Act
            var result = await _ownerRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.TotalCount); // Jane and Bob
            Assert.AreEqual(2, result.Data.Count());
        }

        [Test]
        public async Task UpdateAsync_ShouldUpdateOwner_AndReturnUpdatedOwner()
        {
            // Arrange
            var owner = new Owner
            {
                Id = Guid.NewGuid(),
                Name = "Original Name",
                Address = "Original Address",
                BirthDate = new DateTime(1980, 1, 1),
                Photo = "original photo"
            };
            await _collection.InsertOneAsync(owner);

            // Modify the owner
            owner.Name = "Updated Name";
            owner.Address = "Updated Address";

            // Act
            var result = await _ownerRepository.UpdateAsync(owner);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Updated Name", result.Name);
            Assert.AreEqual("Updated Address", result.Address);

            // Verify it was actually updated in database
            var updatedOwner = await _collection.Find(o => o.Id == owner.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(updatedOwner);
            Assert.AreEqual("Updated Name", updatedOwner.Name);
            Assert.AreEqual("Updated Address", updatedOwner.Address);
        }

        [Test]
        public async Task DeleteAsync_ShouldRemoveOwner_WhenExists()
        {
            // Arrange
            var owner = new Owner
            {
                Id = Guid.NewGuid(),
                Name = "To Be Deleted",
                Address = "Delete Me Address",
                BirthDate = new DateTime(1980, 1, 1)
            };
            await _collection.InsertOneAsync(owner);

            // Verify owner exists before deletion
            var existingOwner = await _collection.Find(o => o.Id == owner.Id).FirstOrDefaultAsync();
            Assert.IsNotNull(existingOwner);

            // Act
            await _ownerRepository.DeleteAsync(owner.Id.ToString());

            // Assert
            var deletedOwner = await _collection.Find(o => o.Id == owner.Id).FirstOrDefaultAsync();
            Assert.IsNull(deletedOwner);
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenOwnerDoesNotExist()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid().ToString();

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _ownerRepository.DeleteAsync(nonExistentId));
        }

        [Test]
        public async Task DeleteAsync_ShouldNotThrow_WhenInvalidId()
        {
            // Arrange
            var invalidId = "invalid-guid";

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _ownerRepository.DeleteAsync(invalidId));
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleEmptyCollection()
        {
            // Arrange - no data inserted

            // Act
            var result = await _ownerRepository.GetAllAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [Test]
        public async Task GetAllAsync_WithFilter_ShouldHandleEmptyResults()
        {
            // Arrange
            var filter = new OwnerFilter
            {
                Search = "NonExistentSearch",
                Page = 1,
                Limit = 10
            };

            // Act
            var result = await _ownerRepository.GetAllAsync(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.TotalCount);
            Assert.AreEqual(0, result.Data.Count());
        }
    }
}