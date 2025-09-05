using Properties.Application.DTOs;
using Properties.Domain.Entities;

namespace Properties.Application.Extensions
{
    public static class PropertyExtensions
    {
        public static PropertyDto MapToDTO(this Property property)
        {
            return new PropertyDto
            {
                Id = property.Id.ToString(),
                Name = property.Name,
                Address = property.Address,
                Price = property.Price,
                CodeInternal = property.CodeInternal,
                Year = property.Year,
                OwnerId = property.OwnerId.ToString()
            };
        }

        public static Property MapToEntity(this PropertyDto dto)
        {
            return new Property
            {
                Id = Guid.TryParse(dto.Id, out var id) ? id : Guid.NewGuid(),
                Name = dto.Name,
                Address = dto.Address,
                Price = dto.Price,
                CodeInternal = dto.CodeInternal,
                Year = dto.Year,
                OwnerId = Guid.TryParse(dto.OwnerId, out var ownerId) ? ownerId : Guid.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static IEnumerable<PropertyDto> MapToDTO(this IEnumerable<Property> properties)
        {
            return properties.Select(property => property.MapToDTO());
        }
    }
}