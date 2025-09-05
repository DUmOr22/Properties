import { ENDPOINTS } from '../utils/constants';
import type { Property, ApiResponse } from '../types';
import type { PropertyFilter, PaginatedResponse } from '../types/filters';
import api from './api';
import { buildQueryParams } from './api';

export const fetchProperties = async (filters?: PropertyFilter): Promise<ApiResponse<PaginatedResponse<Property>>> => {
    try {
        const queryString = filters ? buildQueryParams(filters) : '';
        const url = queryString ? `${ENDPOINTS.PROPERTIES}?${queryString}` : ENDPOINTS.PROPERTIES;
        
        const response = await api.get(url);
        return {
            data: response.data,
            message: 'Properties fetched successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: { data: [], totalCount: 0, page: 1, limit: 10, totalPages: 0 },
            message: error.message || 'Error fetching properties',
            success: false
        };
    }
};

export const fetchPropertyById = async (id: string): Promise<ApiResponse<Property>> => {
    try {
        const response = await api.get(`${ENDPOINTS.PROPERTIES}/${id}`);
        return {
            data: response.data,
            message: 'Property fetched successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: {} as Property,
            message: error.message || 'Error fetching property',
            success: false
        };
    }
};

export const createProperty = async (property: Omit<Property, 'id'>): Promise<ApiResponse<Property>> => {
    try {
        const response = await api.post(ENDPOINTS.PROPERTIES, property);
        return {
            data: response.data,
            message: 'Property created successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: {} as Property,
            message: error.message || 'Error creating property',
            success: false
        };
    }
};

export const updateProperty = async (id: string, property: Omit<Property, 'id'>): Promise<ApiResponse<Property>> => {
    try {
        const response = await api.put(`${ENDPOINTS.PROPERTIES}/${id}`, property);
        return {
            data: response.data,
            message: 'Property updated successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: {} as Property,
            message: error.message || 'Error updating property',
            success: false
        };
    }
};

export const deleteProperty = async (id: string): Promise<ApiResponse<void>> => {
    try {
        await api.delete(`${ENDPOINTS.PROPERTIES}/${id}`);
        return {
            data: undefined,
            message: 'Property deleted successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: undefined,
            message: error.message || 'Error deleting property',
            success: false
        };
    }
};