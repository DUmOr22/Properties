using Properties.Domain.Entities;

namespace Properties.Domain.Repositories
{
    public interface IPropertyImageRepository
    {
        Task<PropertyImage> AddAsync(PropertyImage propertyImage);
        Task<PropertyImage> GetByIdAsync(string id);
        Task<IEnumerable<PropertyImage>> GetAllAsync(string propertyId);
        Task<PropertyImage> UpdateAsync(PropertyImage propertyImage);
        Task DeleteAsync(string id);

    }
}