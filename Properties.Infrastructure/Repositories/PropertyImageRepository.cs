using Properties.Domain.Entities;
using Properties.Domain.Repositories;
using Properties.Infrastructure.Data;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.Infrastructure.Repositories
{
    public class PropertyImageRepository : IPropertyImageRepository
    {
        private readonly IMongoCollection<PropertyImage> _propertyImages;

        public PropertyImageRepository(MongoDbContext context)
        {
            _propertyImages = context.PropertyImages;
        }

        public async Task<PropertyImage> AddAsync(PropertyImage propertyImage)
        {
            await _propertyImages.InsertOneAsync(propertyImage);
            return propertyImage;
        }

        public async Task<PropertyImage> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return null;
            return await _propertyImages.Find(image => image.Id == guidId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PropertyImage>> GetAllAsync(string propertyId)
        {
            if (!Guid.TryParse(propertyId, out Guid guidId))
                return null;
            return await _propertyImages.Find(image => image.IdProperty == guidId && image.Enabled == true).ToListAsync();
        }

        public async Task<PropertyImage> UpdateAsync(PropertyImage propertyImage)
        {
            await _propertyImages.ReplaceOneAsync(image => image.Id == propertyImage.Id, propertyImage);
            return propertyImage;
        }

        public async Task DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out Guid guidId))
                return;
            await _propertyImages.DeleteOneAsync(image => image.Id == guidId);
        }
    }
}