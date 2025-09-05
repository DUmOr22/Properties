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
    public class PropertyImageServiceTests
    {
        private Mock<IPropertyImageRepository> _propertyImageRepositoryMock;
        private IPropertyImageService _propertyImageService;

        [SetUp]
        public void SetUp()
        {
            _propertyImageRepositoryMock = new Mock<IPropertyImageRepository>();
            _propertyImageService = new PropertyImageService(_propertyImageRepositoryMock.Object);
        }

        [Test]
        public async Task AddAsync_ShouldCallRepositoryAddAsync_AndReturnPropertyImageDto()
        {
            // Arrange
            var propertyImageDto = new PropertyImageDto
            {
                Id = Guid.NewGuid().ToString(),
                IdProperty = Guid.NewGuid().ToString(),
                File = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEA...",
                Enabled = true
            };

            Guid.TryParse(propertyImageDto.Id, out Guid guidId);
            Guid.TryParse(propertyImageDto.IdProperty, out Guid guidIdProperty);

            var propertyImageEntity = new PropertyImage
            {
                Id = guidId,
                IdProperty = guidIdProperty,
                File = propertyImageDto.File,
                Enabled = propertyImageDto.Enabled
            };

            var createdEntity = new PropertyImage
            {
                Id = guidId,
                IdProperty = guidIdProperty,
                File = propertyImageDto.File,
                Enabled = propertyImageDto.Enabled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _propertyImageRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<PropertyImage>()))
                                      .ReturnsAsync(createdEntity);

            // Act
            var result = await _propertyImageService.AddAsync(propertyImageDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyImageDto.Id, result.Id);
            Assert.AreEqual(propertyImageDto.IdProperty, result.IdProperty);
            Assert.AreEqual(propertyImageDto.File, result.File);
            Assert.AreEqual(propertyImageDto.Enabled, result.Enabled);

            _propertyImageRepositoryMock.Verify(repo => repo.AddAsync(It.Is<PropertyImage>(img => 
                img.IdProperty == guidIdProperty && 
                img.File == propertyImageDto.File && 
                img.Enabled == propertyImageDto.Enabled)), Times.Once);
        }

        [Test]
        public async Task UpdateAsync_ShouldCallRepositoryUpdateAsync_AndReturnUpdatedPropertyImageDto()
        {
            // Arrange
            var propertyImageDto = new PropertyImageDto
            {
                Id = Guid.NewGuid().ToString(),
                IdProperty = Guid.NewGuid().ToString(),
                File = "data:image/jpeg;base64,updatedImageData...",
                Enabled = false
            };

            Guid.TryParse(propertyImageDto.Id, out Guid guidId);
            Guid.TryParse(propertyImageDto.IdProperty, out Guid guidIdProperty);

            var updatedEntity = new PropertyImage
            {
                Id = guidId,
                IdProperty = guidIdProperty,
                File = propertyImageDto.File,
                Enabled = propertyImageDto.Enabled,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow
            };

            _propertyImageRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<PropertyImage>()))
                                      .ReturnsAsync(updatedEntity);

            // Act
            var result = await _propertyImageService.UpdateAsync(propertyImageDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyImageDto.Id, result.Id);
            Assert.AreEqual(propertyImageDto.IdProperty, result.IdProperty);
            Assert.AreEqual(propertyImageDto.File, result.File);
            Assert.AreEqual(propertyImageDto.Enabled, result.Enabled);

            _propertyImageRepositoryMock.Verify(repo => repo.UpdateAsync(It.Is<PropertyImage>(img => 
                img.Id == guidId && 
                img.File == propertyImageDto.File && 
                img.Enabled == propertyImageDto.Enabled)), Times.Once);
        }

        [Test]
        public async Task DeleteAsync_ShouldCallRepositoryDeleteAsync()
        {
            // Arrange
            var propertyImageId = Guid.NewGuid().ToString();

            // Act
            await _propertyImageService.DeleteAsync(propertyImageId);

            // Assert
            _propertyImageRepositoryMock.Verify(repo => repo.DeleteAsync(propertyImageId), Times.Once);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnPropertyImageDto_WhenPropertyImageExists()
        {
            // Arrange
            var propertyImageId = Guid.NewGuid().ToString();
            var propertyImageEntity = new PropertyImage
            {
                Id = Guid.Parse(propertyImageId),
                IdProperty = Guid.NewGuid(),
                File = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAA...",
                Enabled = true,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };

            _propertyImageRepositoryMock.Setup(repo => repo.GetByIdAsync(propertyImageId))
                                      .ReturnsAsync(propertyImageEntity);

            // Act
            var result = await _propertyImageService.GetByIdAsync(propertyImageId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyImageEntity.Id.ToString(), result.Id);
            Assert.AreEqual(propertyImageEntity.IdProperty.ToString(), result.IdProperty);
            Assert.AreEqual(propertyImageEntity.File, result.File);
            Assert.AreEqual(propertyImageEntity.Enabled, result.Enabled);

            _propertyImageRepositoryMock.Verify(repo => repo.GetByIdAsync(propertyImageId), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnAllPropertyImageDtos_ForProperty()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            var propertyImageEntities = new List<PropertyImage>
            {
                new PropertyImage 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    File = "data:image/jpeg;base64,image1...", 
                    Enabled = true 
                },
                new PropertyImage 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    File = "data:image/png;base64,image2...", 
                    Enabled = true 
                },
                new PropertyImage 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    File = "data:image/gif;base64,image3...", 
                    Enabled = false 
                }
            };

            _propertyImageRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ReturnsAsync(propertyImageEntities);

            // Act
            var result = await _propertyImageService.GetAllAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            var resultList = result.ToList();
            Assert.AreEqual(3, resultList.Count);

            for (int i = 0; i < propertyImageEntities.Count; i++)
            {
                Assert.AreEqual(propertyImageEntities[i].Id.ToString(), resultList[i].Id);
                Assert.AreEqual(propertyImageEntities[i].IdProperty.ToString(), resultList[i].IdProperty);
                Assert.AreEqual(propertyImageEntities[i].File, resultList[i].File);
                Assert.AreEqual(propertyImageEntities[i].Enabled, resultList[i].Enabled);
            }

            _propertyImageRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenPropertyHasNoImages()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            _propertyImageRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ReturnsAsync(new List<PropertyImage>());

            // Act
            var result = await _propertyImageService.GetAllAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
            _propertyImageRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task AddAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyImageDto = new PropertyImageDto
            {
                Id = Guid.NewGuid().ToString(),
                IdProperty = Guid.NewGuid().ToString(),
                File = "test-image-data"
            };

            _propertyImageRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<PropertyImage>()))
                                      .ThrowsAsync(new InvalidOperationException("Database error"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyImageService.AddAsync(propertyImageDto));
            
            Assert.AreEqual("Database error", exception.Message);
            _propertyImageRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<PropertyImage>()), Times.Once);
        }

        [Test]
        public async Task UpdateAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyImageDto = new PropertyImageDto
            {
                Id = Guid.NewGuid().ToString(),
                IdProperty = Guid.NewGuid().ToString(),
                File = "updated-image-data"
            };

            _propertyImageRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<PropertyImage>()))
                                      .ThrowsAsync(new InvalidOperationException("Update failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyImageService.UpdateAsync(propertyImageDto));
            
            Assert.AreEqual("Update failed", exception.Message);
            _propertyImageRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<PropertyImage>()), Times.Once);
        }

        [Test]
        public async Task DeleteAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyImageId = Guid.NewGuid().ToString();
            _propertyImageRepositoryMock.Setup(repo => repo.DeleteAsync(propertyImageId))
                                      .ThrowsAsync(new InvalidOperationException("Delete failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyImageService.DeleteAsync(propertyImageId));
            
            Assert.AreEqual("Delete failed", exception.Message);
            _propertyImageRepositoryMock.Verify(repo => repo.DeleteAsync(propertyImageId), Times.Once);
        }

        [Test]
        public async Task GetByIdAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyImageId = Guid.NewGuid().ToString();
            _propertyImageRepositoryMock.Setup(repo => repo.GetByIdAsync(propertyImageId))
                                      .ThrowsAsync(new InvalidOperationException("Retrieval failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyImageService.GetByIdAsync(propertyImageId));
            
            Assert.AreEqual("Retrieval failed", exception.Message);
            _propertyImageRepositoryMock.Verify(repo => repo.GetByIdAsync(propertyImageId), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            _propertyImageRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ThrowsAsync(new InvalidOperationException("Retrieval failed"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                () => _propertyImageService.GetAllAsync(propertyId));
            
            Assert.AreEqual("Retrieval failed", exception.Message);
            _propertyImageRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task AddAsync_ShouldMapCorrectly_BetweenDtoAndEntity()
        {
            // Arrange
            var propertyImageDto = new PropertyImageDto
            {
                Id = Guid.NewGuid().ToString(),
                IdProperty = Guid.NewGuid().ToString(),
                File = "data:image/jpeg;base64,mappingTestData...",
                Enabled = true
            };

            Guid.TryParse(propertyImageDto.Id, out Guid guidId);
            Guid.TryParse(propertyImageDto.IdProperty, out Guid guidIdProperty);

            var createdEntity = new PropertyImage
            {
                Id = guidId,
                IdProperty = guidIdProperty,
                File = propertyImageDto.File,
                Enabled = propertyImageDto.Enabled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _propertyImageRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<PropertyImage>()))
                                      .ReturnsAsync(createdEntity);

            // Act
            var result = await _propertyImageService.AddAsync(propertyImageDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(propertyImageDto.Id, result.Id);
            Assert.AreEqual(propertyImageDto.IdProperty, result.IdProperty);
            Assert.AreEqual(propertyImageDto.File, result.File);
            Assert.AreEqual(propertyImageDto.Enabled, result.Enabled);

            // Verify the entity passed to repository has correct mapping
            _propertyImageRepositoryMock.Verify(repo => repo.AddAsync(It.Is<PropertyImage>(entity =>
                entity.Id == guidId &&
                entity.IdProperty == guidIdProperty &&
                entity.File == propertyImageDto.File &&
                entity.Enabled == propertyImageDto.Enabled)), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleEnabledAndDisabledImages()
        {
            // Arrange
            var propertyId = Guid.NewGuid().ToString();
            var propertyImageEntities = new List<PropertyImage>
            {
                new PropertyImage 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    File = "enabled-image.jpg", 
                    Enabled = true 
                },
                new PropertyImage 
                { 
                    Id = Guid.NewGuid(), 
                    IdProperty = Guid.Parse(propertyId), 
                    File = "disabled-image.jpg", 
                    Enabled = false 
                }
            };

            _propertyImageRepositoryMock.Setup(repo => repo.GetAllAsync(propertyId))
                                      .ReturnsAsync(propertyImageEntities);

            // Act
            var result = await _propertyImageService.GetAllAsync(propertyId);

            // Assert
            Assert.IsNotNull(result);
            var resultList = result.ToList();
            Assert.AreEqual(2, resultList.Count);

            var enabledImage = resultList.FirstOrDefault(img => img.Enabled);
            var disabledImage = resultList.FirstOrDefault(img => !img.Enabled);

            Assert.IsNotNull(enabledImage, "Should have enabled image");
            Assert.IsNotNull(disabledImage, "Should have disabled image");
            Assert.AreEqual("enabled-image.jpg", enabledImage.File);
            Assert.AreEqual("disabled-image.jpg", disabledImage.File);

            _propertyImageRepositoryMock.Verify(repo => repo.GetAllAsync(propertyId), Times.Once);
        }

        [Test]
        public async Task UpdateAsync_ShouldHandleEnableDisableToggle()
        {
            // Arrange
            var propertyImageDto = new PropertyImageDto
            {
                Id = Guid.NewGuid().ToString(),
                IdProperty = Guid.NewGuid().ToString(),
                File = "toggle-test-image.jpg",
                Enabled = false // Disabling an image
            };

            Guid.TryParse(propertyImageDto.Id, out Guid guidId);
            Guid.TryParse(propertyImageDto.IdProperty, out Guid guidIdProperty);

            var updatedEntity = new PropertyImage
            {
                Id = guidId,
                IdProperty = guidIdProperty,
                File = propertyImageDto.File,
                Enabled = false,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow
            };

            _propertyImageRepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<PropertyImage>()))
                                      .ReturnsAsync(updatedEntity);

            // Act
            var result = await _propertyImageService.UpdateAsync(propertyImageDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Enabled, "Image should be disabled");
            Assert.AreEqual(propertyImageDto.File, result.File);

            _propertyImageRepositoryMock.Verify(repo => repo.UpdateAsync(It.Is<PropertyImage>(img => 
                img.Enabled == false)), Times.Once);
        }
    }
}