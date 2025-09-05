using NUnit.Framework;
using Moq;
using Properties.Application.Interfaces;
using Properties.Application.Services;
using Properties.Application.DTOs;
using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Properties.Application.Tests.Services
{
    [TestFixture]
    public class OwnerServiceTests
    {
        private Mock<IOwnerRepository> _ownerRepositoryMock;
        private IOwnerService _ownerService;

        [SetUp]
        public void SetUp()
        {
            _ownerRepositoryMock = new Mock<IOwnerRepository>();
            _ownerService = new OwnerService(_ownerRepositoryMock.Object);
        }

        [Test]
        public async Task AddOwnerAsync_ShouldCallRepositoryAddAsync_AndReturnOwnerDto()
        {
            // Arrange
            var ownerDto = new OwnerDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "John Doe",
                Address = "123 Main St",
                BirthDate = new DateTime(1990, 1, 1),
                Photo = "base64photodata"
            };

            Guid.TryParse(ownerDto.Id, out Guid guidId);

            var ownerEntity = new Owner
            {
                Id = guidId,
                Name = ownerDto.Name,
                Address = ownerDto.Address,
                BirthDate = ownerDto.BirthDate,
                Photo = ownerDto.Photo
            };

            var createdOwnerEntity = new Owner
            {
                Id = guidId,
                Name = ownerDto.Name,
                Address = ownerDto.Address,
                BirthDate = ownerDto.BirthDate,
                Photo = ownerDto.Photo,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _ownerRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Owner>()))
                              .ReturnsAsync(createdOwnerEntity);

            // Act
            var result = await _ownerService.AddOwnerAsync(ownerDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(ownerDto.Id, result.Id);
            Assert.AreEqual(ownerDto.Name, result.Name);
            Assert.AreEqual(ownerDto.Address, result.Address);
            Assert.AreEqual(ownerDto.BirthDate, result.BirthDate);
            Assert.AreEqual(ownerDto.Photo, result.Photo);

            _ownerRepositoryMock.Verify(repo => repo.AddAsync(It.Is<Owner>(o => 
                o.Name == ownerDto.Name && 
                o.Address == ownerDto.Address && 
                o.BirthDate == ownerDto.BirthDate)), Times.Once);
        }

        [Test]
        public async Task UpdateOwnerAsync_ShouldCallRepositoryUpdateAsync_AndReturnUpdatedOwnerDto()
        {
            // Arrange
            var ownerDto = new OwnerDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Jane Smith",
                Address = "456 Oak Ave",
                BirthDate = new DateTime(1985, 5, 15),
                Photo = "updatedphotodata"
            };

            Guid.TryParse(ownerDto.Id, out Guid guidId);

            var updatedOwnerEntity = new Owner
            {
                Id = guidId,
                Name = ownerDto.Name,
                Address = ownerDto.Address,
                BirthDate = ownerDto.BirthDate,
                Photo = ownerDto.Photo,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow
            };

            _ownerRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<Owner>()))
                              .ReturnsAsync(updatedOwnerEntity);

            // Act
            var result = await _ownerService.UpdateOwnerAsync(ownerDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(ownerDto.Id, result.Id);
            Assert.AreEqual(ownerDto.Name, result.Name);
            Assert.AreEqual(ownerDto.Address, result.Address);
            Assert.AreEqual(ownerDto.BirthDate, result.BirthDate);
            Assert.AreEqual(ownerDto.Photo, result.Photo);

            _ownerRepositoryMock.Verify(repo => repo.UpdateAsync(It.Is<Owner>(o => 
                o.Id == guidId && 
                o.Name == ownerDto.Name && 
                o.Address == ownerDto.Address)), Times.Once);
        }

        [Test]
        public async Task DeleteOwnerAsync_ShouldCallRepositoryDeleteAsync()
        {
            // Arrange
            var ownerId = Guid.NewGuid().ToString();

            // Act
            await _ownerService.DeleteOwnerAsync(ownerId);

            // Assert
            _ownerRepositoryMock.Verify(repo => repo.DeleteAsync(ownerId), Times.Once);
        }

        [Test]
        public async Task GetOwnerByIdAsync_ShouldReturnOwnerDto_WhenOwnerExists()
        {
            // Arrange
            var ownerId = Guid.NewGuid().ToString();
            var ownerEntity = new Owner
            {
                Id = Guid.Parse(ownerId),
                Name = "Bob Johnson",
                Address = "789 Pine Rd",
                BirthDate = new DateTime(1980, 12, 25),
                Photo = "bobphotodata",
                CreatedAt = DateTime.UtcNow.AddDays(-60),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };

            _ownerRepositoryMock.Setup(repo => repo.GetByIdAsync(ownerId))
                              .ReturnsAsync(ownerEntity);

            // Act
            var result = await _ownerService.GetOwnerByIdAsync(ownerId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(ownerId, result.Id);
            Assert.AreEqual(ownerEntity.Name, result.Name);
            Assert.AreEqual(ownerEntity.Address, result.Address);
            Assert.AreEqual(ownerEntity.BirthDate, result.BirthDate);
            Assert.AreEqual(ownerEntity.Photo, result.Photo);

            _ownerRepositoryMock.Verify(repo => repo.GetByIdAsync(ownerId), Times.Once);
        }

        [Test]
        public async Task GetAllOwnersAsync_ShouldReturnAllOwnerDtos()
        {
            // Arrange
            var ownersEntities = new List<Owner>
            {
                new Owner { Id = Guid.NewGuid(), Name = "Alice Cooper", Address = "111 First St", BirthDate = new DateTime(1975, 3, 10) },
                new Owner { Id = Guid.NewGuid(), Name = "Charlie Brown", Address = "222 Second St", BirthDate = new DateTime(1988, 7, 20) },
                new Owner { Id = Guid.NewGuid(), Name = "Diana Prince", Address = "333 Third St", BirthDate = new DateTime(1992, 11, 5) }
            };

            _ownerRepositoryMock.Setup(repo => repo.GetAllAsync())
                              .ReturnsAsync(ownersEntities);

            // Act
            var result = await _ownerService.GetAllOwnersAsync();

            // Assert
            Assert.IsNotNull(result);
            var resultList = result.ToList();
            Assert.AreEqual(3, resultList.Count);

            for (int i = 0; i < ownersEntities.Count; i++)
            {
                Guid.TryParse(resultList[i].Id, out Guid guidId);
                Assert.AreEqual(ownersEntities[i].Id, guidId);
                Assert.AreEqual(ownersEntities[i].Name, resultList[i].Name);
                Assert.AreEqual(ownersEntities[i].Address, resultList[i].Address);
                Assert.AreEqual(ownersEntities[i].BirthDate, resultList[i].BirthDate);
            }

            _ownerRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Test]
        public async Task GetAllOwnersAsync_ShouldReturnEmptyCollection_WhenNoOwnersExist()
        {
            // Arrange
            _ownerRepositoryMock.Setup(repo => repo.GetAllAsync())
                              .ReturnsAsync(new List<Owner>());

            // Act
            var result = await _ownerService.GetAllOwnersAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
            _ownerRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Test]
        public async Task GetAllOwnersAsync_WithFilter_ShouldReturnPaginatedOwnerDtos()
        {
            // Arrange
            var filterDto = new OwnerFilterDto
            {
                Page = 1,
                Limit = 10,
                Name = "John"
            };

            var ownersEntities = new List<Owner>
            {
                new Owner { Id = Guid.NewGuid(), Name = "John Doe", Address = "123 Main St", BirthDate = new DateTime(1990, 1, 1) },
                new Owner { Id = Guid.NewGuid(), Name = "John Smith", Address = "456 Oak Ave", BirthDate = new DateTime(1985, 5, 15) }
            };

            var paginatedResult = new PaginatedResult<Owner>
            {
                Data = ownersEntities,
                TotalCount = 2,
                Page = 1,
                Limit = 10
            };

            _ownerRepositoryMock.Setup(repo => repo.GetAllAsync(It.IsAny<OwnerFilter>()))
                              .ReturnsAsync(paginatedResult);

            // Act
            var result = await _ownerService.GetAllOwnersAsync(filterDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Data.Count());
            Assert.AreEqual(2, result.TotalCount);
            Assert.AreEqual(1, result.Page);
            Assert.AreEqual(10, result.Limit);

            var resultData = result.Data.ToList();
            Assert.AreEqual("John Doe", resultData[0].Name);
            Assert.AreEqual("John Smith", resultData[1].Name);

            _ownerRepositoryMock.Verify(repo => repo.GetAllAsync(It.Is<OwnerFilter>(f => 
                f.Page == filterDto.Page && 
                f.Limit == filterDto.Limit && 
                f.Name == filterDto.Name)), Times.Once);
        }

        [Test]
        public async Task GetAllOwnersAsync_WithFilter_ShouldReturnEmptyResult_WhenNoMatchesFound()
        {
            // Arrange
            var filterDto = new OwnerFilterDto
            {
                Page = 1,
                Limit = 10,
                Name = "NonExistentName"
            };

            var paginatedResult = new PaginatedResult<Owner>
            {
                Data = new List<Owner>(),
                TotalCount = 0,
                Page = 1,
                Limit = 10
            };

            _ownerRepositoryMock.Setup(repo => repo.GetAllAsync(It.IsAny<OwnerFilter>()))
                              .ReturnsAsync(paginatedResult);

            // Act
            var result = await _ownerService.GetAllOwnersAsync(filterDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Data.Count());
            Assert.AreEqual(0, result.TotalCount);
            Assert.AreEqual(1, result.Page);
            Assert.AreEqual(10, result.Limit);

            _ownerRepositoryMock.Verify(repo => repo.GetAllAsync(It.IsAny<OwnerFilter>()), Times.Once);
        }

        [Test]
        public void OwnerService_Constructor_ShouldNotThrowException_WhenRepositoryIsNull()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => new OwnerService(null));
        }

        [Test]
        public async Task AddOwnerAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var ownerDto = new OwnerDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test Owner",
                Address = "Test Address"
            };

            _ownerRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Owner>()))
                              .ThrowsAsync(new InvalidOperationException("Database error"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _ownerService.AddOwnerAsync(ownerDto));
            
            Assert.AreEqual("Database error", exception.Message);
            _ownerRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Owner>()), Times.Once);
        }

        [Test]
        public async Task UpdateOwnerAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var ownerDto = new OwnerDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test Owner",
                Address = "Test Address"
            };

            _ownerRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<Owner>()))
                              .ThrowsAsync(new InvalidOperationException("Update failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _ownerService.UpdateOwnerAsync(ownerDto));
            
            Assert.AreEqual("Update failed", exception.Message);
            _ownerRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<Owner>()), Times.Once);
        }

        [Test]
        public async Task DeleteOwnerAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var ownerId = Guid.NewGuid().ToString();
            _ownerRepositoryMock.Setup(repo => repo.DeleteAsync(ownerId))
                              .ThrowsAsync(new InvalidOperationException("Delete failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _ownerService.DeleteOwnerAsync(ownerId));
            
            Assert.AreEqual("Delete failed", exception.Message);
            _ownerRepositoryMock.Verify(repo => repo.DeleteAsync(ownerId), Times.Once);
        }

        [Test]
        public async Task GetOwnerByIdAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var ownerId = Guid.NewGuid().ToString();
            _ownerRepositoryMock.Setup(repo => repo.GetByIdAsync(ownerId))
                              .ThrowsAsync(new InvalidOperationException("Retrieval failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _ownerService.GetOwnerByIdAsync(ownerId));
            
            Assert.AreEqual("Retrieval failed", exception.Message);
            _ownerRepositoryMock.Verify(repo => repo.GetByIdAsync(ownerId), Times.Once);
        }

        [Test]
        public async Task AddOwnerAsync_ShouldMapCorrectly_BetweenDtoAndEntity()
        {
            // Arrange
            var ownerDto = new OwnerDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Mapping Test Owner",
                Address = "123 Mapping St",
                BirthDate = new DateTime(1995, 6, 15),
                Photo = "mappingphotodata"
            };

            Guid.TryParse(ownerDto.Id, out Guid guidId);

            var createdOwnerEntity = new Owner
            {
                Id = guidId,
                Name = ownerDto.Name,
                Address = ownerDto.Address,
                BirthDate = ownerDto.BirthDate,
                Photo = ownerDto.Photo,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _ownerRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Owner>()))
                              .ReturnsAsync(createdOwnerEntity);

            // Act
            var result = await _ownerService.AddOwnerAsync(ownerDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(ownerDto.Id, result.Id);
            Assert.AreEqual(ownerDto.Name, result.Name);
            Assert.AreEqual(ownerDto.Address, result.Address);
            Assert.AreEqual(ownerDto.BirthDate, result.BirthDate);
            Assert.AreEqual(ownerDto.Photo, result.Photo);

            // Verify the entity passed to repository has correct mapping
            _ownerRepositoryMock.Verify(repo => repo.AddAsync(It.Is<Owner>(entity =>
                entity.Id == guidId &&
                entity.Name == ownerDto.Name &&
                entity.Address == ownerDto.Address &&
                entity.BirthDate == ownerDto.BirthDate &&
                entity.Photo == ownerDto.Photo)), Times.Once);
        }

        [Test]
        public async Task GetAllOwnersAsync_WithComplexFilter_ShouldPassFilterCorrectly()
        {
            // Arrange
            var filterDto = new OwnerFilterDto
            {
                Page = 2,
                Limit = 5,
                Name = "Complex Filter Test"
            };

            var paginatedResult = new PaginatedResult<Owner>
            {
                Data = new List<Owner>(),
                TotalCount = 0,
                Page = 2,
                Limit = 5
            };

            _ownerRepositoryMock.Setup(repo => repo.GetAllAsync(It.IsAny<OwnerFilter>()))
                              .ReturnsAsync(paginatedResult);

            // Act
            await _ownerService.GetAllOwnersAsync(filterDto);

            // Assert
            _ownerRepositoryMock.Verify(repo => repo.GetAllAsync(It.Is<OwnerFilter>(filter =>
                filter.Page == 2 &&
                filter.Limit == 5 &&
                filter.Name == "Complex Filter Test")), Times.Once);
        }
    }
}