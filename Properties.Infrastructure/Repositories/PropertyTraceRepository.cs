using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Infrastructure.Data;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.Infrastructure.Repositories
{
    public class PropertyTraceRepository : IPropertyTraceRepository
    {
        private readonly IMongoCollection<PropertyTrace> _propertyTraces;

        public PropertyTraceRepository(MongoDbContext context)
        {
            _propertyTraces = context.PropertyTraces;
        }

        public async Task<PropertyTrace> AddAsync(PropertyTrace propertyTrace)
        {
            await _propertyTraces.InsertOneAsync(propertyTrace);
            return propertyTrace;
        }

        public async Task<PropertyTrace> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return null;
            return await _propertyTraces.Find(trace => trace.Id == guidId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PropertyTrace>> GetAllAsync(string idProperty)
        {
            if (!Guid.TryParse(idProperty, out Guid guidId))
                return null;
            return await _propertyTraces.Find(trace => trace.IdProperty == guidId).ToListAsync();
        }

        public async Task<PropertyTrace> UpdateAsync(PropertyTrace propertyTrace)
        {
            await _propertyTraces.ReplaceOneAsync(trace => trace.Id == propertyTrace.Id, propertyTrace);
            return propertyTrace;
        }

        public async Task DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return;
            await _propertyTraces.DeleteOneAsync(trace => trace.Id == guidId);
        }
    }
}