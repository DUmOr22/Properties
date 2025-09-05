using Properties.Application.DTOs;

namespace Properties.Application.Interfaces
{
    public interface IPropertyImageService
    {
        Task<PropertyImageDto> AddAsync(PropertyImageDto propertyImageDto);
        Task<PropertyImageDto> UpdateAsync(PropertyImageDto propertyImageDto);
        Task DeleteAsync(string id);
        Task<PropertyImageDto> GetByIdAsync(string id);
        Task<IEnumerable<PropertyImageDto>> GetAllAsync(string propertyId);
    }
}