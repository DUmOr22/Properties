using MongoDB.Driver;
using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Infrastructure.Data;
using Properties.Domain.ValueObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.Infrastructure.Repositories
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly IMongoCollection<Owner> _owners;

        public OwnerRepository(MongoDbContext context)
        {
            _owners = context.Owners;
        }

        public async Task<Owner> AddAsync(Owner owner)
        {
            await _owners.InsertOneAsync(owner);
            return owner;
        }

        public async Task<Owner> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return null;
            return await _owners.Find(owner => owner.Id == guidId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Owner>> GetAllAsync()
        {
            return await _owners.Find(owner => true).ToListAsync();
        }

        public async Task<PaginatedResult<Owner>> GetAllAsync(OwnerFilter filter)
        {
            var filterBuilder = Builders<Owner>.Filter;
            var filters = new List<FilterDefinition<Owner>>();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchFilter = filterBuilder.Or(
                    filterBuilder.Regex(o => o.Name, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i")),
                    filterBuilder.Regex(o => o.Address, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i"))
                );
                filters.Add(searchFilter);
            }

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                filters.Add(filterBuilder.Regex(o => o.Name, new MongoDB.Bson.BsonRegularExpression(filter.Name, "i")));
            }

            if (!string.IsNullOrWhiteSpace(filter.Address))
            {
                filters.Add(filterBuilder.Regex(o => o.Address, new MongoDB.Bson.BsonRegularExpression(filter.Address, "i")));
            }

            if (filter.BirthDateFrom.HasValue)
            {
                filters.Add(filterBuilder.Gte(o => o.BirthDate, filter.BirthDateFrom.Value));
            }

            if (filter.BirthDateTo.HasValue)
            {
                filters.Add(filterBuilder.Lte(o => o.BirthDate, filter.BirthDateTo.Value));
            }

            var combinedFilter = filters.Count > 0 
                ? filterBuilder.And(filters) 
                : filterBuilder.Empty;

            var sortDefinition = GetSortDefinition(filter.SortBy, filter.SortOrder);

            var totalCount = await _owners.CountDocumentsAsync(combinedFilter);

            var owners = await _owners.Find(combinedFilter)
                .Sort(sortDefinition)
                .Skip((filter.Page - 1) * filter.Limit)
                .Limit(filter.Limit)
                .ToListAsync();

            return new PaginatedResult<Owner>
            {
                Data = owners,
                TotalCount = (int)totalCount,
                Page = filter.Page,
                Limit = filter.Limit
            };
        }

        private SortDefinition<Owner> GetSortDefinition(string sortBy, string sortOrder)
        {
            var isAscending = sortOrder?.ToLower() != "desc";
            
            return sortBy?.ToLower() switch
            {
                "name" => isAscending ? Builders<Owner>.Sort.Ascending(o => o.Name) : Builders<Owner>.Sort.Descending(o => o.Name),
                "address" => isAscending ? Builders<Owner>.Sort.Ascending(o => o.Address) : Builders<Owner>.Sort.Descending(o => o.Address),
                "birthdate" => isAscending ? Builders<Owner>.Sort.Ascending(o => o.BirthDate) : Builders<Owner>.Sort.Descending(o => o.BirthDate),
                "createdat" => isAscending ? Builders<Owner>.Sort.Ascending(o => o.CreatedAt) : Builders<Owner>.Sort.Descending(o => o.CreatedAt),
                _ => Builders<Owner>.Sort.Ascending(o => o.Name)
            };
        }

        public async Task<Owner> UpdateAsync(Owner owner)
        {
            await _owners.ReplaceOneAsync(o => o.Id == owner.Id, owner);
            return owner;
        }

        public async Task DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return;
            await _owners.DeleteOneAsync(owner => owner.Id == guidId);
        }
    }
}