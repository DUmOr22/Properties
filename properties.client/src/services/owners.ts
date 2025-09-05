import { ENDPOINTS } from '../utils/constants';
import type { Owner, ApiResponse } from '../types';
import type { OwnerFilter, PaginatedResponse } from '../types/filters';
import api from './api';

const buildQueryParams = (filters: OwnerFilter): string => {
    return new URLSearchParams(
        Object.entries(filters)
            .filter(([_, value]) => value !== undefined && value !== null)
            .reduce((acc, [key, value]) => ({ ...acc, [key]: String(value) }), {})
    ).toString();
};

export const fetchOwners = async (filters?: OwnerFilter): Promise<ApiResponse<PaginatedResponse<Owner>>> => {
    try {
        const queryString = filters ? buildQueryParams(filters) : '';
        const url = queryString ? `${ENDPOINTS.OWNERS}?${queryString}` : ENDPOINTS.OWNERS;
        
        const response = await api.get(url);
        return {
            data: response.data,
            message: 'Owners fetched successfully',
            success: true
        };
    } catch (error: any) {
        throw new Error('Error fetching owners: ' + error.message);
    }
};

export const fetchOwnerById = async (id: string): Promise<ApiResponse<Owner>> => {
    try {
        const response = await api.get(`${ENDPOINTS.OWNERS}/${id}`);
        return {
            data: response.data,
            message: 'Owner fetched successfully',
            success: true
        };
    } catch (error: any) {
        throw new Error('Error fetching owner: ' + error.message);
    }
};

export const createOwner = async (ownerData: Omit<Owner, 'id'>): Promise<ApiResponse<Owner>> => {
    try {
        const response = await api.post(ENDPOINTS.OWNERS, ownerData);
        return {
            data: response.data,
            message: 'Owner created successfully',
            success: true
        };
    } catch (error: any) {
        throw new Error('Error creating owner: ' + error.message);
    }
};

export const updateOwner = async (id: string, ownerData: Partial<Owner>): Promise<ApiResponse<Owner>> => {
    try {
        const response = await api.put(`${ENDPOINTS.OWNERS}/${id}`, ownerData);
        return {
            data: response.data,
            message: 'Owner updated successfully',
            success: true
        };
    } catch (error: any) {
        throw new Error('Error updating owner: ' + error.message);
    }
};

export const deleteOwner = async (id: string): Promise<ApiResponse<void>> => {
    try {
        await api.delete(`${ENDPOINTS.OWNERS}/${id}`);
        return {
            data: undefined as any,
            message: 'Owner deleted successfully',
            success: true
        };
    } catch (error: any) {
        throw new Error('Error deleting owner: ' + error.message);
    }
};
