using Properties.Application.DTOs;

namespace Properties.Application.Interfaces
{
    public interface IOwnerService
    {
        Task<OwnerDto> AddOwnerAsync(OwnerDto ownerDto);
        Task<OwnerDto> UpdateOwnerAsync(OwnerDto ownerDto);
        Task DeleteOwnerAsync(string ownerId);
        Task<OwnerDto> GetOwnerByIdAsync(string ownerId);
        Task<IEnumerable<OwnerDto>> GetAllOwnersAsync();
        Task<PaginatedResponseDto<OwnerDto>> GetAllOwnersAsync(OwnerFilterDto filter);
    }
}