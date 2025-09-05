using Properties.Application.DTOs;
using Properties.Domain.ValueObjects;

namespace Properties.Application.Extensions
{
    public static class FilterExtensions
    {
        public static OwnerFilter ToEntity(this OwnerFilterDto dto)
        {
            return new OwnerFilter
            {
                Page = dto.Page,
                Limit = dto.Limit,
                SortBy = dto.SortBy,
                SortOrder = dto.SortOrder,
                Search = dto.Search,
                Name = dto.Name,
                Address = dto.Address,
                BirthDateFrom = dto.BirthDateFrom,
                BirthDateTo = dto.BirthDateTo
            };
        }

        public static PropertyFilter ToEntity(this PropertyFilterDto dto)
        {
            return new PropertyFilter
            {
                Page = dto.Page,
                Limit = dto.Limit,
                SortBy = dto.SortBy,
                SortOrder = dto.SortOrder,
                Search = dto.Search,
                Name = dto.Name,
                Address = dto.Address,
                CodeInternal = dto.CodeInternal,
                OwnerId = dto.OwnerId,
                OwnerName = dto.OwnerName,
                PriceFrom = dto.PriceFrom,
                PriceTo = dto.PriceTo,
                YearFrom = dto.YearFrom,
                YearTo = dto.YearTo,
                HasImages = dto.HasImages
            };
        }

        public static PaginatedResponseDto<TDto> ToDto<TEntity, TDto>(
            this PaginatedResult<TEntity> result,
            Func<TEntity, TDto> mapper)
        {
            return new PaginatedResponseDto<TDto>
            {
                Data = result.Data.Select(mapper).ToList(),
                TotalCount = result.TotalCount,
                Page = result.Page,
                Limit = result.Limit,
                TotalPages = result.TotalPages
            };
        }
    }
}