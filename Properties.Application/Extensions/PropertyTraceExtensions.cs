using Properties.Application.DTOs;
using Properties.Domain.Entities;

namespace Properties.Application.Extensions
{
    public static class PropertyTraceExtensions
    {
        public static PropertyTraceDto MapToDTO(this PropertyTrace propertyTrace)
        {
            return new PropertyTraceDto
            {
                Id = propertyTrace.Id.ToString(),
                DateSale = propertyTrace.DateSale,
                Name = propertyTrace.Name,
                Value = propertyTrace.Value,
                Tax = propertyTrace.Tax,
                IdProperty = propertyTrace.IdProperty.ToString()
            };
        }

        public static PropertyTrace MapToEntity(this PropertyTraceDto dto)
        {
            return new PropertyTrace
            {
                Id = Guid.TryParse(dto.Id, out var id) ? id : Guid.NewGuid(),
                DateSale = dto.DateSale,
                Name = dto.Name,
                Value = dto.Value,
                Tax = dto.Tax,
                IdProperty = Guid.TryParse(dto.IdProperty, out var propId) ? propId : Guid.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static IEnumerable<PropertyTraceDto> MapToDTO(this IEnumerable<PropertyTrace> propertyTraces)
        {
            return propertyTraces.Select(trace => trace.MapToDTO());
        }
    }
}