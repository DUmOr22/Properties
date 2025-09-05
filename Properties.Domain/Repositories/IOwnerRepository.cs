using Properties.Domain.Entities;
using Properties.Domain.ValueObjects;

namespace Properties.Domain.Repositories
{
    public interface IOwnerRepository
    {
        Task<Owner> AddAsync(Owner owner);
        Task<Owner> GetByIdAsync(string id);
        Task<IEnumerable<Owner>> GetAllAsync();
        Task<PaginatedResult<Owner>> GetAllAsync(OwnerFilter filter);
        Task<Owner> UpdateAsync(Owner owner);
        Task DeleteAsync(string id);
    }
}