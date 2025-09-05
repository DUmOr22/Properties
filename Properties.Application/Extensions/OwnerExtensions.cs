using Properties.Application.DTOs;
using Properties.Domain.Entities;

namespace Properties.Application.Extensions
{
    public static class OwnerExtensions
    {
        public static OwnerDto MapToDTO(this Owner owner)
        {
            return new OwnerDto
            {
                Id = owner.Id.ToString(),
                Name = owner.Name,
                Address = owner.Address,
                Photo = owner.Photo,
                BirthDate = owner.BirthDate
            };
        }

        public static Owner MapToEntity(this OwnerDto dto)
        {
            return new Owner
            {
                Id = Guid.TryParse(dto.Id, out var id) ? id : Guid.NewGuid(),
                Name = dto.Name,
                Address = dto.Address,
                Photo = dto.Photo,
                BirthDate = dto.BirthDate
            };
        }

        public static IEnumerable<OwnerDto> MapToDTO(this IEnumerable<Owner> owners)
        {
            return owners.Select(owner => owner.MapToDTO());
        }
    }
}