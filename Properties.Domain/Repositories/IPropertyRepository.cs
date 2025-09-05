using Properties.Domain.Entities;
using Properties.Domain.ValueObjects;

namespace Properties.Domain.Repositories
{
    public interface IPropertyRepository
    {
        Task<Property> AddAsync(Property property);
        Task<Property> GetByIdAsync(string id);
        Task<IEnumerable<Property>> GetAllAsync();
        Task<PaginatedResult<Property>> GetAllAsync(PropertyFilter filter);
        Task<Property> UpdateAsync(Property property);
        Task DeleteAsync(string id);
    }
}