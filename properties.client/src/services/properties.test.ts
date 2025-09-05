import { describe, it, expect, vi, beforeEach } from 'vitest';

const mockAxiosInstance = vi.hoisted(() => ({
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    delete: vi.fn(),
    patch: vi.fn(),
    interceptors: {
        request: { use: vi.fn(), eject: vi.fn() },
        response: { use: vi.fn(), eject: vi.fn() }
    },
    defaults: {
        headers: {
            common: {},
            delete: {},
            get: {},
            head: {},
            post: {},
            put: {},
            patch: {}
        }
    }
}));

vi.mock('axios', () => ({
    default: {
        get: vi.fn(),
        post: vi.fn(),
        put: vi.fn(),
        delete: vi.fn(),
        patch: vi.fn(),
        create: vi.fn(() => mockAxiosInstance),
        interceptors: {
            request: { use: vi.fn(), eject: vi.fn() },
            response: { use: vi.fn(), eject: vi.fn() }
        },
        defaults: {
            headers: {
                common: {},
                delete: {},
                get: {},
                head: {},
                post: {},
                put: {},
                patch: {}
            }
        }
    }
}));

vi.mock('./api', () => ({
    default: mockAxiosInstance,
    buildQueryParams: vi.fn((params: any) => {
        const query = new URLSearchParams();
        Object.entries(params).forEach(([key, value]) => {
            if (value !== undefined && value !== null && value !== '') {
                query.append(key, String(value));
            }
        });
        return query.toString();
    })
}));

import { 
    fetchProperties,
    createProperty, 
    updateProperty
} from './properties';

describe('Properties Service', () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    describe('fetchProperties', () => {
        it('should fetch properties successfully', async () => {
            const properties = [
                { id: '1', name: 'Modern Apartment', price: 500000 },
                { id: '2', name: 'Luxury Villa', price: 1000000 }
            ];
            const paginatedData = {
                data: properties,
                totalCount: 2,
                page: 1,
                limit: 10,
                totalPages: 1
            };
            
            mockAxiosInstance.get.mockResolvedValueOnce({ data: paginatedData });

            const result = await fetchProperties();

            expect(mockAxiosInstance.get).toHaveBeenCalledWith('/Properties');
            expect(result.success).toBe(true);
            expect(result.data).toEqual(paginatedData);
        });

        it('should fetch properties with complex filters', async () => {
            const filters = {
                page: 1,
                limit: 10,
                name: 'Modern',
                priceFrom: 500000,
                priceTo: 1000000,
                ownerId: '1'
            };
            
            mockAxiosInstance.get.mockResolvedValueOnce({ 
                data: { data: [], totalCount: 0, page: 1, limit: 10, totalPages: 0 }
            });

            await fetchProperties(filters);

            expect(mockAxiosInstance.get).toHaveBeenCalledWith(
                '/Properties?page=1&limit=10&name=Modern&priceFrom=500000&priceTo=1000000&ownerId=1'
            );
        });

        it('should handle fetch properties error', async () => {
            mockAxiosInstance.get.mockRejectedValueOnce(new Error('Server error'));

            const result = await fetchProperties();

            expect(result.success).toBe(false);
            expect(result.message).toBe('Server error');
            expect(result.data).toEqual({ data: [], totalCount: 0, page: 1, limit: 10, totalPages: 0 });
        });
    });

    describe('createProperty', () => {
        it('should create property successfully', async () => {
            const propertyData = {
                name: 'Test Property',
                address: '123 Test St',
                price: 500000,
                codeInternal: 'TEST-001',
                year: 2023,
                ownerId: '1'
            };
            const createdProperty = { id: '1', ...propertyData };
            
            mockAxiosInstance.post.mockResolvedValueOnce({ data: createdProperty });

            const result = await createProperty(propertyData);

            expect(mockAxiosInstance.post).toHaveBeenCalledWith('/Properties', propertyData);
            expect(result.success).toBe(true);
            expect(result.data).toEqual(createdProperty);
        });
    });

    describe('updateProperty', () => {
        it('should update property successfully', async () => {
            const propertyId = '1';
            const updateData = { 
                name: 'Updated Property', 
                price: 600000,
                address: '123 Updated St',
                codeInternal: 'UPD-001',
                year: 2023,
                ownerId: '1'
            };
            const updatedProperty = { id: '1', ...updateData };
            
            mockAxiosInstance.put.mockResolvedValueOnce({ data: updatedProperty });

            const result = await updateProperty(propertyId, updateData);

            expect(mockAxiosInstance.put).toHaveBeenCalledWith('/Properties/1', updateData);
            expect(result.success).toBe(true);
            expect(result.data).toEqual(updatedProperty);
        });
    });
});