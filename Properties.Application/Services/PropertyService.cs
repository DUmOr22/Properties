using Properties.Domain.Repositories;
using Properties.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Properties.Application.Extensions;
using Properties.Application.DTOs;

namespace Properties.Application.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;

        public PropertyService(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public async Task<PropertyDto> AddPropertyAsync(PropertyDto propertyDto)
        {
            var property = propertyDto.MapToEntity();
            var createdProperty = await _propertyRepository.AddAsync(property);
            return createdProperty.MapToDTO();
        }

        public async Task<PropertyDto> UpdatePropertyAsync(PropertyDto propertyDto)
        {
            var property = propertyDto.MapToEntity();
            var updatedProperty = await _propertyRepository.UpdateAsync(property);
            return updatedProperty.MapToDTO();
        }

        public async Task DeletePropertyAsync(string propertyId)
        {
            await _propertyRepository.DeleteAsync(propertyId);
        }

        public async Task<PropertyDto> GetPropertyByIdAsync(string propertyId)
        {
            var property = await _propertyRepository.GetByIdAsync(propertyId);
            return property.MapToDTO();
        }

        public async Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync()
        {
            var properties = await _propertyRepository.GetAllAsync();
            return properties.MapToDTO();
        }

        public async Task<PaginatedResponseDto<PropertyDto>> GetAllPropertiesAsync(PropertyFilterDto filter)
        {
            var domainFilter = filter.ToEntity();
            var result = await _propertyRepository.GetAllAsync(domainFilter);
            return result.ToDto(property => property.MapToDTO());
        }
    }
}