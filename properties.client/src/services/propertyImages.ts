import { ENDPOINTS } from '../utils/constants';
import type { PropertyImage, ApiResponse } from '../types';
import api from './api';

export const fetchPropertyImages = async (propertyId: string): Promise<ApiResponse<PropertyImage[]>> => {
    try {
        const response = await api.get(`${ENDPOINTS.PROPERTY_IMAGES}?idProperty=${propertyId}`);
        return {
            data: Array.isArray(response.data) ? response.data : [],
            message: 'Property images fetched successfully',
            success: true
        };
    } catch (error: any) {
        console.error(`Error fetching images for property ${propertyId}:`, error);
        return {
            data: [],
            message: error.message || 'Error fetching property images',
            success: false
        };
    }
};

export const addPropertyImage = async (image: Omit<PropertyImage, 'id'>): Promise<ApiResponse<PropertyImage>> => {
    try {
        const response = await api.post(ENDPOINTS.PROPERTY_IMAGES, image);
        return {
            data: response.data,
            message: 'Property image added successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: {} as PropertyImage,
            message: error.message || 'Error adding property image',
            success: false
        };
    }
};

export const deletePropertyImage = async (id: string): Promise<ApiResponse<void>> => {
    try {
        await api.delete(`${ENDPOINTS.PROPERTY_IMAGES}/${id}`);
        return {
            data: undefined,
            message: 'Property image deleted successfully',
            success: true
        };
    } catch (error: any) {
        return {
            data: undefined,
            message: error.message || 'Error deleting property image',
            success: false
        };
    }
};