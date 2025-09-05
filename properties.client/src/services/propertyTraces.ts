import { ENDPOINTS } from '../utils/constants';
import type { PropertyTrace, ApiResponse } from '../types';
import api from './api';

export const fetchPropertyTraces = async (propertyId: string): Promise<ApiResponse<PropertyTrace[]>> => {
    try {
        const response = await api.get(`${ENDPOINTS.PROPERTY_TRACES}?idProperty=${propertyId}`);
        return {
            data: response.data,
            message: 'Property traces fetched successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: [],
            message: error.message || 'Error fetching property traces',
            success: false
        };
    }
};

export const addPropertyTrace = async (trace: Omit<PropertyTrace, 'id'>): Promise<ApiResponse<PropertyTrace>> => {
    try {
        const response = await api.post(ENDPOINTS.PROPERTY_TRACES, trace);
        return {
            data: response.data,
            message: 'Property trace added successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: {} as PropertyTrace,
            message: error.message || 'Error adding property trace',
            success: false
        };
    }
};

export const deletePropertyTrace = async (id: string): Promise<ApiResponse<void>> => {
    try {
        await api.delete(`${ENDPOINTS.PROPERTY_TRACES}/${id}`);
        return {
            data: undefined,
            message: 'Property trace deleted successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: undefined,
            message: error.message || 'Error deleting property trace',
            success: false
        };
    }
};