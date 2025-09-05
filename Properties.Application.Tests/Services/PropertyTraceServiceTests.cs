using NUnit.Framework;
using Moq;
using Properties.Application.Interfaces;
using Properties.Application.Services;
using Properties.Application.DTOs;
using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Properties.Application.Tests.Services
{
    [TestFixture]
    public class PropertyTraceServiceTests
    {
        private Mock<IPropertyTraceRepository> _propertyTraceRepositoryMock;
        private IPropertyTraceService _propertyTraceService;

        [SetUp]
        public void SetUp()
        {
            _propertyTraceRepositoryMock = new Mock<IPropertyTraceRepository>();
            _propertyTraceService = new PropertyTraceService(_propertyTraceRepositoryMock.Object);
        }

        [Test]
        public async Task AddAsync_ShouldCallRepositoryAddAsync_AndReturnPropertyTraceDto()
        {
            // Arrange
            var propertyTraceDto = new PropertyTraceDto
            {
                Id = Guid.NewGuid().ToString(),
                DateSale = new DateTime(2023, 6, 15, 14, 30, 0, DateTimeKind.Utc),
                Name = "Property Sale Transaction",
                Value = 750000.50m,
                Tax = 37500.25m,
                IdProperty = Guid.NewGuid().ToString()
            };

            Guid.TryParse(propertyTraceDto.Id, out Guid guidId);
            Guid.TryParse(propertyTraceDto.IdProperty, out Guid guidIdProperty);

            var propertyTraceEntity = new PropertyTrace
            {
                Id = guidId,
                DateSale = propertyTraceDto.DateSale,
                Name = propertyTraceDto.Name,
                Value = propertyTraceDto.Value,
                Tax = propertyTraceDto.Tax,
                IdProperty = guidIdProperty
            };

            var createdPropertyTraceEntity = new PropertyTrace
            {
                Id = guidId,
                DateSale = propertyTraceDto.DateSale,
                Name = propertyTraceDto.Name,
                Value = propertyTraceDto.Value,
                Tax = propertyTraceDto.Tax,
                IdProperty = guidIdProperty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<PropertyTrace>()))
                                      .ReturnsAsync(createdPropertyTraceEntity);

            // Act
            var result = await _propertyTraceService.AddAsync(propertyTraceDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyTraceDto.Id, result.Id);
            Assert.AreEqual(propertyTraceDto.DateSale, result.DateSale);
            Assert.AreEqual(propertyTraceDto.Name, result.Name);
            Assert.AreEqual(propertyTraceDto.Value, result.Value);
            Assert.AreEqual(propertyTraceDto.Tax, result.Tax);
            Assert.AreEqual(propertyTraceDto.IdProperty, result.IdProperty);

            _propertyTraceRepositoryMock.Verify(repo => repo.AddAsync(It.Is<PropertyTrace>(pt => 
                pt.DateSale == propertyTraceDto.DateSale && 
                pt.Name == propertyTraceDto.Name && 
                pt.Value == propertyTraceDto.Value && 
                pt.Tax == propertyTraceDto.Tax && 
                pt.IdProperty == guidIdProperty)), Times.Once);
        }

        [Test]
        public async Task UpdateAsync_ShouldCallRepositoryUpdateAsync_AndReturnUpdatedPropertyTraceDto()
        {
            // Arrange
            var propertyTraceDto = new PropertyTraceDto
            {
                Id = Guid.NewGuid().ToString(),
                DateSale = new DateTime(2023, 6, 15, 14, 30, 0, DateTimeKind.Utc),
                Name = "Updated Sale Transaction",
                Value = 825000.75m,
                Tax = 41250.38m,
                IdProperty = Guid.NewGuid().ToString()
            };

            Guid.TryParse(propertyTraceDto.Id, out Guid guidId);
            Guid.TryParse(propertyTraceDto.IdProperty, out Guid guidIdProperty);

            var updatedPropertyTraceEntity = new PropertyTrace
            {
                Id = guidId,
                DateSale = propertyTraceDto.DateSale,
                Name = propertyTraceDto.Name,
                Value = propertyTraceDto.Value,
                Tax = propertyTraceDto.Tax,
                IdProperty = guidIdProperty,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<PropertyTrace>()))
                                      .ReturnsAsync(updatedPropertyTraceEntity);

            // Act
            var result = await _propertyTraceService.UpdateAsync(propertyTraceDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyTraceDto.Id, result.Id);
            Assert.AreEqual(propertyTraceDto.DateSale, result.DateSale);
            Assert.AreEqual(propertyTraceDto.Name, result.Name);
            Assert.AreEqual(propertyTraceDto.Value, result.Value);
            Assert.AreEqual(propertyTraceDto.Tax, result.Tax);
            Assert.AreEqual(propertyTraceDto.IdProperty, result.IdProperty);

            _propertyTraceRepositoryMock.Verify(repo => repo.UpdateAsync(It.Is<PropertyTrace>(pt => 
                pt.Id == guidId && 
                pt.Name == propertyTraceDto.Name && 
                pt.Value == propertyTraceDto.Value && 
                pt.Tax == propertyTraceDto.Tax)), Times.Once);
        }

        [Test]
        public async Task DeleteAsync_ShouldCallRepositoryDeleteAsync()
        {
            // Arrange
            var propertyTraceId = Guid.NewGuid().ToString();

            // Act
            await _propertyTraceService.DeleteAsync(propertyTraceId);

            // Assert
            _propertyTraceRepositoryMock.Verify(repo => repo.DeleteAsync(propertyTraceId), Times.Once);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnPropertyTraceDto_WhenPropertyTraceExists()
        {
            // Arrange
            var propertyTraceId = Guid.NewGuid().ToString();
            var propertyTraceEntity = new PropertyTrace
            {
                Id = Guid.Parse(propertyTraceId),
                DateSale = new DateTime(2023, 5, 10, 12, 0, 0, DateTimeKind.Utc),
                Name = "Historical Sale",
                Value = 650000.00m,
                Tax = 32500.00m,
                IdProperty = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow.AddDays(-60),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.GetByIdAsync(propertyTraceId))
                                      .ReturnsAsync(propertyTraceEntity);

            // Act
            var result = await _propertyTraceService.GetByIdAsync(propertyTraceId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyTraceEntity.Id.ToString(), result.Id);
            Assert.AreEqual(propertyTraceEntity.DateSale, result.DateSale);
            Assert.AreEqual(propertyTraceEntity.Name, result.Name);
            Assert.AreEqual(propertyTraceEntity.Value, result.Value);
            Assert.AreEqual(propertyTraceEntity.Tax, result.Tax);
            Assert.AreEqual(propertyTraceEntity.IdProperty.ToString(), result.IdProperty);

            _propertyTraceRepositoryMock.Verify(repo => repo.GetByIdAsync(propertyTraceId), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnAllPropertyTraceDtos_ForProperty()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            var propertyTraceEntities = new List<PropertyTrace>
            {
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    DateSale = new DateTime(2023, 1, 15, 10, 0, 0, DateTimeKind.Utc),
                    Name = "Initial Purchase", 
                    Value = 500000m, 
                    Tax = 25000m 
                },
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    DateSale = new DateTime(2023, 6, 20, 14, 30, 0, DateTimeKind.Utc),
                    Name = "Property Improvement", 
                    Value = 50000m, 
                    Tax = 2500m 
                },
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    DateSale = new DateTime(2023, 12, 10, 16, 45, 0, DateTimeKind.Utc),
                    Name = "Final Sale", 
                    Value = 650000m, 
                    Tax = 32500m 
                }
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ReturnsAsync(propertyTraceEntities);

            // Act
            var result = await _propertyTraceService.GetAllAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            var resultList = result.ToList();
            Assert.AreEqual(3, resultList.Count);

            for (int i = 0; i < propertyTraceEntities.Count; i++)
            {
                Assert.AreEqual(propertyTraceEntities[i].Id.ToString(), resultList[i].Id);
                Assert.AreEqual(propertyTraceEntities[i].DateSale, resultList[i].DateSale);
                Assert.AreEqual(propertyTraceEntities[i].Name, resultList[i].Name);
                Assert.AreEqual(propertyTraceEntities[i].Value, resultList[i].Value);
                Assert.AreEqual(propertyTraceEntities[i].Tax, resultList[i].Tax);
                Assert.AreEqual(propertyTraceEntities[i].IdProperty.ToString(), resultList[i].IdProperty);
            }

            _propertyTraceRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenPropertyHasNoTraces()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            _propertyTraceRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ReturnsAsync(new List<PropertyTrace>());

            // Act
            var result = await _propertyTraceService.GetAllAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
            _propertyTraceRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task AddAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyTraceDto = new PropertyTraceDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test Transaction",
                Value = 500000m,
                IdProperty = Guid.NewGuid().ToString()
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<PropertyTrace>()))
                                      .ThrowsAsync(new InvalidOperationException("Database error"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyTraceService.AddAsync(propertyTraceDto));
            
            Assert.AreEqual("Database error", exception.Message);
            _propertyTraceRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<PropertyTrace>()), Times.Once);
        }

        [Test]
        public async Task UpdateAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyTraceDto = new PropertyTraceDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test Transaction",
                Value = 500000m,
                IdProperty = Guid.NewGuid().ToString()
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<PropertyTrace>()))
                                      .ThrowsAsync(new InvalidOperationException("Update failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyTraceService.UpdateAsync(propertyTraceDto));
            
            Assert.AreEqual("Update failed", exception.Message);
            _propertyTraceRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<PropertyTrace>()), Times.Once);
        }

        [Test]
        public async Task DeleteAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyTraceId = Guid.NewGuid().ToString();
            _propertyTraceRepositoryMock.Setup(repo => repo.DeleteAsync(propertyTraceId))
                                      .ThrowsAsync(new InvalidOperationException("Delete failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyTraceService.DeleteAsync(propertyTraceId));
            
            Assert.AreEqual("Delete failed", exception.Message);
            _propertyTraceRepositoryMock.Verify(repo => repo.DeleteAsync(propertyTraceId), Times.Once);
        }

        [Test]
        public async Task GetByIdAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyTraceId = Guid.NewGuid().ToString();
            _propertyTraceRepositoryMock.Setup(repo => repo.GetByIdAsync(propertyTraceId))
                                      .ThrowsAsync(new InvalidOperationException("Retrieval failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyTraceService.GetByIdAsync(propertyTraceId));
            
            Assert.AreEqual("Retrieval failed", exception.Message);
            _propertyTraceRepositoryMock.Verify(repo => repo.GetByIdAsync(propertyTraceId), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            _propertyTraceRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ThrowsAsync(new InvalidOperationException("Retrieval failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyTraceService.GetAllAsync(propertyId));
            
            Assert.AreEqual("Retrieval failed", exception.Message);
            _propertyTraceRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task AddAsync_ShouldMapCorrectly_BetweenDtoAndEntity()
        {
            // Arrange
            var propertyTraceDto = new PropertyTraceDto
            {
                Id = Guid.NewGuid().ToString(),
                DateSale = new DateTime(2023, 8, 25, 11, 15, 30, DateTimeKind.Utc),
                Name = "Mapping Test Transaction",
                Value = 999999.99m,
                Tax = 49999.99m,
                IdProperty = Guid.NewGuid().ToString()
            };

            Guid.TryParse(propertyTraceDto.Id, out Guid guidId);
            Guid.TryParse(propertyTraceDto.IdProperty, out Guid guidIdProperty);

            var createdPropertyTraceEntity = new PropertyTrace
            {
                Id = guidId,
                DateSale = propertyTraceDto.DateSale,
                Name = propertyTraceDto.Name,
                Value = propertyTraceDto.Value,
                Tax = propertyTraceDto.Tax,
                IdProperty = guidIdProperty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<PropertyTrace>()))
                                      .ReturnsAsync(createdPropertyTraceEntity);

            // Act
            var result = await _propertyTraceService.AddAsync(propertyTraceDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyTraceDto.Id, result.Id);
            Assert.AreEqual(propertyTraceDto.DateSale, result.DateSale);
            Assert.AreEqual(propertyTraceDto.Name, result.Name);
            Assert.AreEqual(propertyTraceDto.Value, result.Value);
            Assert.AreEqual(propertyTraceDto.Tax, result.Tax);
            Assert.AreEqual(propertyTraceDto.IdProperty, result.IdProperty);

            // Verify the entity passed to repository has correct mapping
            _propertyTraceRepositoryMock.Verify(repo => repo.AddAsync(It.Is<PropertyTrace>(entity =>
                entity.Id == guidId &&
                entity.DateSale == propertyTraceDto.DateSale &&
                entity.Name == propertyTraceDto.Name &&
                entity.Value == propertyTraceDto.Value &&
                entity.Tax == propertyTraceDto.Tax &&
                entity.IdProperty == guidIdProperty)), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleChronologicalOrder()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            var baseDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            
            var propertyTraceEntities = new List<PropertyTrace>
            {
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    DateSale = baseDate.AddDays(60), // Latest
                    Name = "Third Transaction", 
                    Value = 700000m, 
                    Tax = 35000m 
                },
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    DateSale = baseDate, // Earliest
                    Name = "First Transaction", 
                    Value = 500000m, 
                    Tax = 25000m 
                },
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    DateSale = baseDate.AddDays(30), // Middle
                    Name = "Second Transaction", 
                    Value = 600000m, 
                    Tax = 30000m 
                }
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ReturnsAsync(propertyTraceEntities);

            // Act
            var result = await _propertyTraceService.GetAllAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            var resultList = result.ToList();
            Assert.AreEqual(3, resultList.Count);

            // Verify all traces are returned (order might be handled by repository)
            var firstTrace = resultList.FirstOrDefault(t => t.Name == "First Transaction");
            var secondTrace = resultList.FirstOrDefault(t => t.Name == "Second Transaction");
            var thirdTrace = resultList.FirstOrDefault(t => t.Name == "Third Transaction");

            Assert.IsNotNull(firstTrace, "Should contain first transaction");
            Assert.IsNotNull(secondTrace, "Should contain second transaction");
            Assert.IsNotNull(thirdTrace, "Should contain third transaction");

            Assert.AreEqual(500000m, firstTrace.Value);
            Assert.AreEqual(600000m, secondTrace.Value);
            Assert.AreEqual(700000m, thirdTrace.Value);

            _propertyTraceRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleDifferentTransactionTypes()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            var propertyTraceEntities = new List<PropertyTrace>
            {
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    Name = "Initial Purchase", 
                    Value = 500000m, 
                    Tax = 25000m 
                },
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    Name = "Property Improvement", 
                    Value = 75000m, 
                    Tax = 3750m 
                },
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    Name = "Price Correction", 
                    Value = -5000m, 
                    Tax = -250m 
                },
                new PropertyTrace 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    Name = "Final Sale", 
                    Value = 650000m, 
                    Tax = 32500m 
                }
            };

            _propertyTraceRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ReturnsAsync(propertyTraceEntities);

            // Act
            var result = await _propertyTraceService.GetAllAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            var resultList = result.ToList();
            Assert.AreEqual(4, resultList.Count);

            var purchase = resultList.FirstOrDefault(t => t.Name == "Initial Purchase");
            var improvement = resultList.FirstOrDefault(t => t.Name == "Property Improvement");
            var correction = resultList.FirstOrDefault(t => t.Name == "Price Correction");
            var sale = resultList.FirstOrDefault(t => t.Name == "Final Sale");

            Assert.IsNotNull(purchase, "Should handle purchase transactions");
            Assert.IsNotNull(improvement, "Should handle improvement transactions");
            Assert.IsNotNull(correction, "Should handle correction transactions with negative values");
            Assert.IsNotNull(sale, "Should handle sale transactions");

            Assert.AreEqual(500000m, purchase.Value);
            Assert.AreEqual(75000m, improvement.Value);
            Assert.AreEqual(-5000m, correction.Value);
            Assert.AreEqual(650000m, sale.Value);

            _propertyTraceRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }
    }
}