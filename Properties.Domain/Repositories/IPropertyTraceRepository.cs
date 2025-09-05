using Properties.Domain.Entities;

namespace Properties.Domain.Repositories
{
    public interface IPropertyTraceRepository
    {
        Task<PropertyTrace> AddAsync(PropertyTrace propertyTrace);
        Task<PropertyTrace> GetByIdAsync(string id);
        Task<IEnumerable<PropertyTrace>> GetAllAsync(string idProperty);
        Task<PropertyTrace> UpdateAsync(PropertyTrace propertyTrace);
        Task DeleteAsync(string id);
    }
}