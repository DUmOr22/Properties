using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Infrastructure.Data;
using Properties.Domain.ValueObjects;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.Infrastructure.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly IMongoCollection<Property> _properties;

        public PropertyRepository(MongoDbContext context)
        {
            _properties = context.Properties;
        }

        public async Task<Property> AddAsync(Property property)
        {
            await _properties.InsertOneAsync(property);
            return property;
        }

        public async Task<Property> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return null;
            return await _properties.Find(p => p.Id == guidId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Property>> GetAllAsync()
        {
            return await _properties.Find(p => true).ToListAsync();
        }

        public async Task<PaginatedResult<Property>> GetAllAsync(PropertyFilter filter)
        {
            var filterBuilder = Builders<Property>.Filter;
            var filters = new List<FilterDefinition<Property>>();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchFilter = filterBuilder.Or(
                    filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i")),
                    filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i")),
                    filterBuilder.Regex(p => p.CodeInternal, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i"))
                );
                filters.Add(searchFilter);
            }

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(filter.Name, "i")));
            }

            if (!string.IsNullOrWhiteSpace(filter.Address))
            {
                filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(filter.Address, "i")));
            }

            if (!string.IsNullOrWhiteSpace(filter.CodeInternal))
            {
                filters.Add(filterBuilder.Regex(p => p.CodeInternal, new MongoDB.Bson.BsonRegularExpression(filter.CodeInternal, "i")));
            }

            if (!string.IsNullOrWhiteSpace(filter.OwnerId) && Guid.TryParse(filter.OwnerId, out Guid ownerGuid))
            {
                filters.Add(filterBuilder.Eq(p => p.OwnerId, ownerGuid));
            }

            if (filter.PriceFrom.HasValue)
            {
                filters.Add(filterBuilder.Gte(p => p.Price, filter.PriceFrom.Value));
            }

            if (filter.PriceTo.HasValue)
            {
                filters.Add(filterBuilder.Lte(p => p.Price, filter.PriceTo.Value));
            }

            if (filter.YearFrom.HasValue)
            {
                filters.Add(filterBuilder.Gte(p => p.Year, filter.YearFrom.Value));
            }

            if (filter.YearTo.HasValue)
            {
                filters.Add(filterBuilder.Lte(p => p.Year, filter.YearTo.Value));
            }

            var combinedFilter = filters.Count > 0 
                ? filterBuilder.And(filters) 
                : filterBuilder.Empty;

            var sortDefinition = GetSortDefinition(filter.SortBy, filter.SortOrder);

            var totalCount = await _properties.CountDocumentsAsync(combinedFilter);

            var properties = await _properties.Find(combinedFilter)
                .Sort(sortDefinition)
                .Skip((filter.Page - 1) * filter.Limit)
                .Limit(filter.Limit)
                .ToListAsync();

            return new PaginatedResult<Property>
            {
                Data = properties,
                TotalCount = (int)totalCount,
                Page = filter.Page,
                Limit = filter.Limit
            };
        }

        private SortDefinition<Property> GetSortDefinition(string sortBy, string sortOrder)
        {
            var isAscending = sortOrder?.ToLower() != "desc";
            
            return sortBy?.ToLower() switch
            {
                "name" => isAscending ? Builders<Property>.Sort.Ascending(p => p.Name) : Builders<Property>.Sort.Descending(p => p.Name),
                "address" => isAscending ? Builders<Property>.Sort.Ascending(p => p.Address) : Builders<Property>.Sort.Descending(p => p.Address),
                "codeinternal" => isAscending ? Builders<Property>.Sort.Ascending(p => p.CodeInternal) : Builders<Property>.Sort.Descending(p => p.CodeInternal),
                "price" => isAscending ? Builders<Property>.Sort.Ascending(p => p.Price) : Builders<Property>.Sort.Descending(p => p.Price),
                "year" => isAscending ? Builders<Property>.Sort.Ascending(p => p.Year) : Builders<Property>.Sort.Descending(p => p.Year),
                "createdat" => isAscending ? Builders<Property>.Sort.Ascending(p => p.CreatedAt) : Builders<Property>.Sort.Descending(p => p.CreatedAt),
                _ => Builders<Property>.Sort.Ascending(p => p.Name)
            };
        }

        public async Task<Property> UpdateAsync(Property property)
        {
            await _properties.ReplaceOneAsync(p => p.Id == property.Id, property);
            return property;
        }

        public async Task DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return;
            await _properties.DeleteOneAsync(p => p.Id == guidId);
        }
    }
}