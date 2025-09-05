using Properties.Domain.Repositories;
using Properties.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Properties.Application.Extensions;
using Properties.Application.DTOs;

namespace Properties.Application.Services
{
    public class PropertyImageService : IPropertyImageService
    {
        private readonly IPropertyImageRepository _propertyImageRepository;

        public PropertyImageService(IPropertyImageRepository propertyImageRepository)
        {
            _propertyImageRepository = propertyImageRepository;
        }

        public async Task<PropertyImageDto> AddAsync(PropertyImageDto propertyImageDto)
        {
            var propertyImage = propertyImageDto.MapToEntity();
            var createdEntity = await _propertyImageRepository.AddAsync(propertyImage);
            return createdEntity.MapToDTO();
        }

        public async Task<PropertyImageDto> UpdateAsync(PropertyImageDto propertyImageDto)
        {
            var propertyImage = propertyImageDto.MapToEntity();
            var updatedEntity = await _propertyImageRepository.UpdateAsync(propertyImage);
            return updatedEntity.MapToDTO();
        }

        public async Task DeleteAsync(string id)
        {
            await _propertyImageRepository.DeleteAsync(id);
        }

        public async Task<PropertyImageDto> GetByIdAsync(string id)
        {
            var propertyImage = await _propertyImageRepository.GetByIdAsync(id);
            return propertyImage.MapToDTO();
        }

        public async Task<IEnumerable<PropertyImageDto>> GetAllAsync(string propertyId)
        {
            var propertyImages = await _propertyImageRepository.GetAllAsync(propertyId);
            return propertyImages.MapToDTO();
        }
    }
}