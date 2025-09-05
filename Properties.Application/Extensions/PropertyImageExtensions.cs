using Properties.Application.DTOs;
using Properties.Domain.Entities;

namespace Properties.Application.Extensions
{
    public static class PropertyImageExtensions
    {
        public static PropertyImageDto MapToDTO(this PropertyImage propertyImage)
        {
            return new PropertyImageDto
            {
                Id = propertyImage.Id.ToString(),
                IdProperty = propertyImage.IdProperty.ToString(),
                File = propertyImage.File,
                Enabled = propertyImage.Enabled
            };
        }

        public static PropertyImage MapToEntity(this PropertyImageDto dto)
        {
            return new PropertyImage
            {
                Id = Guid.TryParse(dto.Id, out var id) ? id : Guid.NewGuid(),
                IdProperty = Guid.TryParse(dto.IdProperty, out var propId) ? propId : Guid.Empty,
                File = dto.File,
                Enabled = dto.Enabled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static IEnumerable<PropertyImageDto> MapToDTO(this IEnumerable<PropertyImage> propertyImages)
        {
            return propertyImages.Select(image => image.MapToDTO());
        }
    }
}