using Properties.Domain.Repositories;
using Properties.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Properties.Application.DTOs;
using Properties.Application.Extensions;

namespace Properties.Application.Services
{
    public class OwnerService : IOwnerService
    {
        private readonly IOwnerRepository _ownerRepository;

        public OwnerService(IOwnerRepository ownerRepository)
        {
            _ownerRepository = ownerRepository;
        }

        public async Task<OwnerDto> AddOwnerAsync(OwnerDto ownerDto)
        {
            var owner = ownerDto.MapToEntity();
            var createdOwner = await _ownerRepository.AddAsync(owner);
            return createdOwner.MapToDTO();
        }

        public async Task<OwnerDto> UpdateOwnerAsync(OwnerDto ownerDto)
        {
            var ownerEntity = ownerDto.MapToEntity();
            var updatedOwner = await _ownerRepository.UpdateAsync(ownerEntity);
            return updatedOwner.MapToDTO();
        }

        public async Task DeleteOwnerAsync(string ownerId)
        {
            await _ownerRepository.DeleteAsync(ownerId);
        }

        public async Task<OwnerDto> GetOwnerByIdAsync(string ownerId)
        {
            var owner = await _ownerRepository.GetByIdAsync(ownerId);
            return owner.MapToDTO();
        }

        public async Task<IEnumerable<OwnerDto>> GetAllOwnersAsync()
        {
            var owners = await _ownerRepository.GetAllAsync();
            return owners.MapToDTO();
        }

        public async Task<PaginatedResponseDto<OwnerDto>> GetAllOwnersAsync(OwnerFilterDto filter)
        {
            var domainFilter = filter.ToEntity();
            var result = await _ownerRepository.GetAllAsync(domainFilter);
            return result.ToDto(owner => owner.MapToDTO());
        }
    }
}