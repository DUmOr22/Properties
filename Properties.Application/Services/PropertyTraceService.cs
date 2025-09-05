using Properties.Application.Interfaces;
using Properties.Domain.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using Properties.Application.Extensions;
using Properties.Application.DTOs;

namespace Properties.Application.Services
{
    public class PropertyTraceService : IPropertyTraceService
    {
        private readonly IPropertyTraceRepository _propertyTraceRepository;

        public PropertyTraceService(IPropertyTraceRepository propertyTraceRepository)
        {
            _propertyTraceRepository = propertyTraceRepository;
        }

        public async Task<PropertyTraceDto> AddAsync(PropertyTraceDto propertyTraceDto)
        {
            var propertyTrace = propertyTraceDto.MapToEntity();
            var createdEntity = await _propertyTraceRepository.AddAsync(propertyTrace);
            return createdEntity.MapToDTO();
        }

        public async Task<PropertyTraceDto> UpdateAsync(PropertyTraceDto propertyTraceDto)
        {
            var propertyTrace = propertyTraceDto.MapToEntity();
            var updatedEntity = await _propertyTraceRepository.UpdateAsync(propertyTrace);
            return updatedEntity.MapToDTO();
        }

        public async Task DeleteAsync(string id)
        {
            await _propertyTraceRepository.DeleteAsync(id);
        }

        public async Task<PropertyTraceDto> GetByIdAsync(string id)
        {
            var propertyTrace = await _propertyTraceRepository.GetByIdAsync(id);
            return propertyTrace.MapToDTO();
        }

        public async Task<IEnumerable<PropertyTraceDto>> GetAllAsync(string idProperty)
        {
            var propertyTraces = await _propertyTraceRepository.GetAllAsync(idProperty);
            return propertyTraces.MapToDTO();
        }
    }
}