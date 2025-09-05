using Properties.Application.DTOs;

namespace Properties.Application.Interfaces
{
    public interface IPropertyTraceService
    {
        Task<PropertyTraceDto> AddAsync(PropertyTraceDto propertyTraceDto);
        Task<PropertyTraceDto> UpdateAsync(PropertyTraceDto propertyTraceDto);
        Task DeleteAsync(string id);
        Task<PropertyTraceDto> GetByIdAsync(string id);
        Task<IEnumerable<PropertyTraceDto>> GetAllAsync(string idProperty);
    }
}