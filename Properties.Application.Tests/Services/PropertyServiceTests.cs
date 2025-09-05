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
    public class PropertyServiceTests
    {
        private Mock<IPropertyRepository> _propertyRepositoryMock;
        private IPropertyService _propertyService;

        [SetUp]
        public void SetUp()
        {
            _propertyRepositoryMock = new Mock<IPropertyRepository>();
            _propertyService = new PropertyService(_propertyRepositoryMock.Object);
        }

        [Test]
        public async Task AddPropertyAsync_ShouldCallRepositoryAddAsync_AndReturnPropertyDto()
        {
            // Arrange
            var propertyDto = new PropertyDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Modern Apartment",
                Address = "123 Main Street, Downtown",
                Price = 750000.00m,
                CodeInternal = "PROP-2023-001",
                Year = 2020,
                OwnerId = Guid.NewGuid().ToString()
            };

            Guid.TryParse(propertyDto.Id, out Guid guidId);
            Guid.TryParse(propertyDto.OwnerId, out Guid guidIdOwner);

            var propertyEntity = new Property
            {
                Id = guidId,
                Name = propertyDto.Name,
                Address = propertyDto.Address,
                Price = propertyDto.Price,
                CodeInternal = propertyDto.CodeInternal,
                Year = propertyDto.Year,
                OwnerId = guidIdOwner
            };

            var createdPropertyEntity = new Property
            {
                Id = guidId,
                Name = propertyDto.Name,
                Address = propertyDto.Address,
                Price = propertyDto.Price,
                CodeInternal = propertyDto.CodeInternal,
                Year = propertyDto.Year,
                OwnerId = guidIdOwner,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _propertyRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Property>()))
                                  .ReturnsAsync(createdPropertyEntity);

            // Act
            var result = await _propertyService.AddPropertyAsync(propertyDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyDto.Id, result.Id);
            Assert.AreEqual(propertyDto.Name, result.Name);
            Assert.AreEqual(propertyDto.Address, result.Address);
            Assert.AreEqual(propertyDto.Price, result.Price);
            Assert.AreEqual(propertyDto.CodeInternal, result.CodeInternal);
            Assert.AreEqual(propertyDto.Year, result.Year);
            Assert.AreEqual(propertyDto.OwnerId, result.OwnerId);

            _propertyRepositoryMock.Verify(repo => repo.AddAsync(It.Is<Property>(p => 
                p.Name == propertyDto.Name && 
                p.Address == propertyDto.Address && 
                p.Price == propertyDto.Price && 
                p.Year == propertyDto.Year)), Times.Once);
        }

        [Test]
        public async Task UpdatePropertyAsync_ShouldCallRepositoryUpdateAsync_AndReturnUpdatedPropertyDto()
        {
            // Arrange
            var propertyDto = new PropertyDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Updated Luxury Villa",
                Address = "456 Oak Avenue, Uptown",
                Price = 1250000.00m,
                CodeInternal = "PROP-2023-002",
                Year = 2022,
                OwnerId = Guid.NewGuid().ToString()
            };

            Guid.TryParse(propertyDto.Id, out Guid guidId);
            Guid.TryParse(propertyDto.OwnerId, out Guid guidIdOwner);

            var updatedPropertyEntity = new Property
            {
                Id = guidId,
                Name = propertyDto.Name,
                Address = propertyDto.Address,
                Price = propertyDto.Price,
                CodeInternal = propertyDto.CodeInternal,
                Year = propertyDto.Year,
                OwnerId = guidIdOwner,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow
            };

            _propertyRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<Property>()))
                                  .ReturnsAsync(updatedPropertyEntity);

            // Act
            var result = await _propertyService.UpdatePropertyAsync(propertyDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyDto.Id, result.Id);
            Assert.AreEqual(propertyDto.Name, result.Name);
            Assert.AreEqual(propertyDto.Address, result.Address);
            Assert.AreEqual(propertyDto.Price, result.Price);
            Assert.AreEqual(propertyDto.CodeInternal, result.CodeInternal);
            Assert.AreEqual(propertyDto.Year, result.Year);
            Assert.AreEqual(propertyDto.OwnerId, result.OwnerId);

            _propertyRepositoryMock.Verify(repo => repo.UpdateAsync(It.Is<Property>(p => 
                p.Id == guidId && 
                p.Name == propertyDto.Name && 
                p.Price == propertyDto.Price)), Times.Once);
        }

        [Test]
        public async Task DeletePropertyAsync_ShouldCallRepositoryDeleteAsync()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();

            // Act
            await _propertyService.DeletePropertyAsync(propertyId);

            // Assert
            _propertyRepositoryMock.Verify(repo => repo.DeleteAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task GetPropertyByIdAsync_ShouldReturnPropertyDto_WhenPropertyExists()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            var propertyEntity = new Property
            {
                Id = Guid.Parse(propertyId),
                Name = "Beautiful Townhouse",
                Address = "789 Pine Road, Suburbia",
                Price = 650000.00m,
                CodeInternal = "PROP-2023-003",
                Year = 2019,
                OwnerId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow.AddDays(-90),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            };

            _propertyRepositoryMock.Setup(repo => repo.GetByIdAsync(propertyId))
                                  .ReturnsAsync(propertyEntity);

            // Act
            var result = await _propertyService.GetPropertyByIdAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyEntity.Id.ToString(), result.Id);
            Assert.AreEqual(propertyEntity.Name, result.Name);
            Assert.AreEqual(propertyEntity.Address, result.Address);
            Assert.AreEqual(propertyEntity.Price, result.Price);
            Assert.AreEqual(propertyEntity.CodeInternal, result.CodeInternal);
            Assert.AreEqual(propertyEntity.Year, result.Year);
            Assert.AreEqual(propertyEntity.OwnerId.ToString(), result.OwnerId);

            _propertyRepositoryMock.Verify(repo => repo.GetByIdAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task GetAllPropertiesAsync_ShouldReturnAllPropertyDtos()
        {
            // Arrange
            var propertyEntities = new List<Property>
            {
                new Property 
                { 
                    Id = Guid.NewGuid(), 
                    Name = "Property One", 
                    Address = "111 First Ave", 
                    Price = 500000m, 
                    Year = 2018,
                    OwnerId = Guid.NewGuid()
                },
                new Property 
                { 
                    Id = Guid.NewGuid(), 
                    Name = "Property Two", 
                    Address = "222 Second Ave", 
                    Price = 600000m, 
                    Year = 2020,
                    OwnerId = Guid.NewGuid()
                },
                new Property 
                { 
                    Id = Guid.NewGuid(), 
                    Name = "Property Three", 
                    Address = "333 Third Ave", 
                    Price = 700000m, 
                    Year = 2021,
                    OwnerId = Guid.NewGuid()
                }
            };

            _propertyRepositoryMock.Setup(repo => repo.GetAllAsync())
                                  .ReturnsAsync(propertyEntities);

            // Act
            var result = await _propertyService.GetAllPropertiesAsync();

            // Assert
            Assert.IsNotNull(result);
            var resultList = result.ToList();
            Assert.AreEqual(3, resultList.Count);

            for (int i = 0; i < propertyEntities.Count; i++)
            {
                Assert.AreEqual(propertyEntities[i].Id.ToString(), resultList[i].Id);
                Assert.AreEqual(propertyEntities[i].Name, resultList[i].Name);
                Assert.AreEqual(propertyEntities[i].Address, resultList[i].Address);
                Assert.AreEqual(propertyEntities[i].Price, resultList[i].Price);
                Assert.AreEqual(propertyEntities[i].Year, resultList[i].Year);
            }

            _propertyRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Test]
        public async Task GetAllPropertiesAsync_ShouldReturnEmptyCollection_WhenNoPropertiesExist()
        {
            // Arrange
            _propertyRepositoryMock.Setup(repo => repo.GetAllAsync())
                                  .ReturnsAsync(new List<Property>());

            // Act
            var result = await _propertyService.GetAllPropertiesAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
            _propertyRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Test]
        public async Task GetAllPropertiesAsync_WithFilter_ShouldReturnPaginatedPropertyDtos()
        {
            // Arrange
            var filterDto = new PropertyFilterDto
            {
                Page = 1,
                Limit = 5,
                Name = "Modern",
                PriceFrom = 500000,
                PriceTo = 1000000,
                YearFrom = 2020
            };

            var propertyEntities = new List<Property>
            {
                new Property 
                { 
                    Id = Guid.NewGuid(), 
                    Name = "Modern Apartment", 
                    Address = "123 Modern St", 
                    Price = 750000m, 
                    Year = 2020,
                    OwnerId = Guid.NewGuid()
                },
                new Property 
                { 
                    Id = Guid.NewGuid(), 
                    Name = "Modern Condo", 
                    Address = "456 Modern Ave", 
                    Price = 850000m, 
                    Year = 2020,
                    OwnerId = Guid.NewGuid()
                }
            };

            var paginatedResult = new PaginatedResult<Property>
            {
                Data = propertyEntities,
                TotalCount = 2,
                Page = 1,
                Limit = 5
            };

            _propertyRepositoryMock.Setup(repo => repo.GetAllAsync(It.IsAny<PropertyFilter>()))
                                  .ReturnsAsync(paginatedResult);

            // Act
            var result = await _propertyService.GetAllPropertiesAsync(filterDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Data.Count());
            Assert.AreEqual(2, result.TotalCount);
            Assert.AreEqual(1, result.Page);
            Assert.AreEqual(5, result.Limit);

            var resultData = result.Data.ToList();
            Assert.AreEqual("Modern Apartment", resultData[0].Name);
            Assert.AreEqual("Modern Condo", resultData[1].Name);

            _propertyRepositoryMock.Verify(repo => repo.GetAllAsync(It.Is<PropertyFilter>(f => 
                f.Page == filterDto.Page && 
                f.Limit == filterDto.Limit && 
                f.Name == filterDto.Name && 
                f.PriceFrom == filterDto.PriceFrom && 
                f.PriceTo == filterDto.PriceTo && 
                f.YearFrom == filterDto.YearFrom)), Times.Once);
        }

        [Test]
        public async Task GetAllPropertiesAsync_WithFilter_ShouldReturnEmptyResult_WhenNoMatchesFound()
        {
            // Arrange
            var filterDto = new PropertyFilterDto
            {
                Page = 1,
                Limit = 10,
                Name = "NonExistentProperty",
                PriceTo = 10000000 // Very high price
            };

            var paginatedResult = new PaginatedResult<Property>
            {
                Data = new List<Property>(),
                TotalCount = 0,
                Page = 1,
                Limit = 10
            };

            _propertyRepositoryMock.Setup(repo => repo.GetAllAsync(It.IsAny<PropertyFilter>()))
                                  .ReturnsAsync(paginatedResult);

            // Act
            var result = await _propertyService.GetAllPropertiesAsync(filterDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Data.Count());
            Assert.AreEqual(0, result.TotalCount);
            Assert.AreEqual(1, result.Page);
            Assert.AreEqual(10, result.Limit);

            _propertyRepositoryMock.Verify(repo => repo.GetAllAsync(It.IsAny<PropertyFilter>()), Times.Once);
        }

        [Test]
        public async Task AddPropertyAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyDto = new PropertyDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test Property",
                Address = "Test Address",
                Price = 500000m
            };

            _propertyRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Property>()))
                                  .ThrowsAsync(new InvalidOperationException("Database error"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyService.AddPropertyAsync(propertyDto));
            
            Assert.AreEqual("Database error", exception.Message);
            _propertyRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Property>()), Times.Once);
        }

        [Test]
        public async Task UpdatePropertyAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyDto = new PropertyDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test Property",
                Address = "Test Address",
                Price = 500000m
            };

            _propertyRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<Property>()))
                                  .ThrowsAsync(new InvalidOperationException("Update failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyService.UpdatePropertyAsync(propertyDto));
            
            Assert.AreEqual("Update failed", exception.Message);
            _propertyRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<Property>()), Times.Once);
        }

        [Test]
        public async Task DeletePropertyAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            _propertyRepositoryMock.Setup(repo => repo.DeleteAsync(propertyId))
                                  .ThrowsAsync(new InvalidOperationException("Delete failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyService.DeletePropertyAsync(propertyId));
            
            Assert.AreEqual("Delete failed", exception.Message);
            _propertyRepositoryMock.Verify(repo => repo.DeleteAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task GetPropertyByIdAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            _propertyRepositoryMock.Setup(repo => repo.GetByIdAsync(propertyId))
                                  .ThrowsAsync(new InvalidOperationException("Retrieval failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyService.GetPropertyByIdAsync(propertyId));
            
            Assert.AreEqual("Retrieval failed", exception.Message);
            _propertyRepositoryMock.Verify(repo => repo.GetByIdAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task AddPropertyAsync_ShouldMapCorrectly_BetweenDtoAndEntity()
        {
            // Arrange
            var propertyDto = new PropertyDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Mapping Test Property",
                Address = "123 Mapping Street",
                Price = 999999.99m,
                CodeInternal = "MAP-TEST-001",
                Year = 2023,
                OwnerId = Guid.NewGuid().ToString()
            };

            Guid.TryParse(propertyDto.Id, out Guid guidId);
            Guid.TryParse(propertyDto.OwnerId, out Guid guidIdOwner);

            var createdPropertyEntity = new Property
            {
                Id = guidId,
                Name = propertyDto.Name,
                Address = propertyDto.Address,
                Price = propertyDto.Price,
                CodeInternal = propertyDto.CodeInternal,
                Year = propertyDto.Year,
                OwnerId = guidIdOwner,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _propertyRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Property>()))
                                  .ReturnsAsync(createdPropertyEntity);

            // Act
            var result = await _propertyService.AddPropertyAsync(propertyDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyDto.Id, result.Id);
            Assert.AreEqual(propertyDto.Name, result.Name);
            Assert.AreEqual(propertyDto.Address, result.Address);
            Assert.AreEqual(propertyDto.Price, result.Price);
            Assert.AreEqual(propertyDto.CodeInternal, result.CodeInternal);
            Assert.AreEqual(propertyDto.Year, result.Year);
            Assert.AreEqual(propertyDto.OwnerId, result.OwnerId);

            // Verify the entity passed to repository has correct mapping
            _propertyRepositoryMock.Verify(repo => repo.AddAsync(It.Is<Property>(entity =>
                entity.Id == guidId &&
                entity.Name == propertyDto.Name &&
                entity.Address == propertyDto.Address &&
                entity.Price == propertyDto.Price &&
                entity.CodeInternal == propertyDto.CodeInternal &&
                entity.Year == propertyDto.Year &&
                entity.OwnerId == guidIdOwner)), Times.Once);
        }

        [Test]
        public async Task GetAllPropertiesAsync_WithComplexFilter_ShouldPassFilterCorrectly()
        {
            // Arrange
            var filterDto = new PropertyFilterDto
            {
                Page = 3,
                Limit = 15,
                Name = "Complex Filter Test",
                Address = "Downtown",
                PriceFrom = 750000,
                PriceTo = 1500000,
                YearFrom = 2022,
                OwnerId = Guid.NewGuid().ToString()
            };

            var paginatedResult = new PaginatedResult<Property>
            {
                Data = new List<Property>(),
                TotalCount = 0,
                Page = 3,
                Limit = 15
            };

            _propertyRepositoryMock.Setup(repo => repo.GetAllAsync(It.IsAny<PropertyFilter>()))
                                  .ReturnsAsync(paginatedResult);

            // Act
            await _propertyService.GetAllPropertiesAsync(filterDto);

            // Assert
            _propertyRepositoryMock.Verify(repo => repo.GetAllAsync(It.Is<PropertyFilter>(filter =>
                filter.Page == 3 &&
                filter.Limit == 15 &&
                filter.Name == "Complex Filter Test" &&
                filter.Address == "Downtown" &&
                filter.PriceFrom == 750000 &&
                filter.PriceTo == 1500000 &&
                filter.YearFrom == 2022 &&
                filter.OwnerId == filterDto.OwnerId)), Times.Once);
        }
    }
}