export interface BaseFilter {
    page?: number;
    limit?: number;
    sortBy?: string;
    sortOrder?: 'asc' | 'desc';
    search?: string;
}

export interface OwnerFilter extends BaseFilter {
    name?: string;
    address?: string;
    birthDateFrom?: string;
    birthDateTo?: string;
}

export interface PropertyFilter extends BaseFilter {
    name?: string;
    address?: string;
    codeInternal?: string;
    ownerId?: string;
    ownerName?: string;
    priceFrom?: number;
    priceTo?: number;
    yearFrom?: number;
    yearTo?: number;
    hasImages?: boolean;
}

export interface PaginatedResponse<T> {
    data: T[];
    totalCount: number;
    page: number;
    limit: number;
    totalPages: number;
}