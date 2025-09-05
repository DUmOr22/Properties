using Properties.Application.DTOs;

namespace Properties.Application.Interfaces
{
    public interface IPropertyService
    {
        Task<PropertyDto> AddPropertyAsync(PropertyDto propertyDto);
        Task<PropertyDto> UpdatePropertyAsync(PropertyDto propertyDto);
        Task DeletePropertyAsync(string propertyId);
        Task<PropertyDto> GetPropertyByIdAsync(string propertyId);
        Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync();
        Task<PaginatedResponseDto<PropertyDto>> GetAllPropertiesAsync(PropertyFilterDto filter);
    }
}