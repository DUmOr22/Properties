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
    default: mockAxiosInstance
}));

import { 
    fetchOwners, 
    fetchOwnerById, 
    createOwner, 
    updateOwner, 
    deleteOwner 
} from './owners';

describe('Owners Service', () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    describe('fetchOwners', () => {
        it('should fetch owners successfully', async () => {
            const owners = [
                { id: '1', name: 'John Doe', address: '123 Main St' },
                { id: '2', name: 'Jane Doe', address: '456 Oak Ave' }
            ];
            const paginatedData = {
                data: owners,
                totalCount: 2,
                page: 1,
                limit: 10,
                totalPages: 1
            };
            
            mockAxiosInstance.get.mockResolvedValueOnce({ data: paginatedData });

            const result = await fetchOwners();

            expect(mockAxiosInstance.get).toHaveBeenCalledWith('/Owners');
            expect(result.success).toBe(true);
            expect(result.data).toEqual(paginatedData);
        });

        it('should fetch owners with filters', async () => {
            const filters = { page: 2, limit: 5, name: 'John' };
            const owners = [{ id: '1', name: 'John Doe', address: '123 Main St' }];
            const paginatedData = {
                data: owners,
                totalCount: 1,
                page: 2,
                limit: 5,
                totalPages: 1
            };
            
            mockAxiosInstance.get.mockResolvedValueOnce({ data: paginatedData });

            const result = await fetchOwners(filters);

            expect(mockAxiosInstance.get).toHaveBeenCalledWith(
                '/Owners?page=2&limit=5&name=John'
            );
            expect(result.success).toBe(true);
            expect(result.data).toEqual(paginatedData);
        });

        it('should handle fetch owners error', async () => {
            const errorMessage = 'Network error';
            mockAxiosInstance.get.mockRejectedValueOnce(new Error(errorMessage));

            await expect(fetchOwners()).rejects.toThrow('Error fetching owners: Network error');
        });
    });

    describe('fetchOwnerById', () => {
        it('should fetch owner by id successfully', async () => {
            const owner = { id: '1', name: 'John Doe', address: '123 Main St' };
            
            mockAxiosInstance.get.mockResolvedValueOnce({ data: owner });

            const result = await fetchOwnerById('1');

            expect(mockAxiosInstance.get).toHaveBeenCalledWith('/Owners/1');
            expect(result.success).toBe(true);
            expect(result.data).toEqual(owner);
        });

        it('should handle fetch owner by id error', async () => {
            mockAxiosInstance.get.mockRejectedValueOnce(new Error('Not found'));

            await expect(fetchOwnerById('1')).rejects.toThrow('Error fetching owner: Not found');
        });
    });

    describe('createOwner', () => {
        it('should create owner successfully', async () => {
            const ownerData = {
                name: 'John Doe',
                address: '123 Main St',
                photo: '',
                birthDate: new Date('1990-01-01')
            };
            const createdOwner = { id: '1', ...ownerData };
            
            mockAxiosInstance.post.mockResolvedValueOnce({ data: createdOwner });

            const result = await createOwner(ownerData);

            expect(mockAxiosInstance.post).toHaveBeenCalledWith('/Owners', ownerData);
            expect(result.success).toBe(true);
            expect(result.data).toEqual(createdOwner);
        });

        it('should handle create owner error', async () => {
            const ownerData = {
                name: 'John Doe',
                address: '123 Main St',
                photo: '',
                birthDate: new Date('1990-01-01')
            };
            
            mockAxiosInstance.post.mockRejectedValueOnce(new Error('Validation error'));

            await expect(createOwner(ownerData)).rejects.toThrow('Error creating owner: Validation error');
        });
    });

    describe('updateOwner', () => {
        it('should update owner successfully', async () => {
            const ownerId = '1';
            const updateData = { name: 'John Updated' };
            const updatedOwner = { id: '1', name: 'John Updated', address: '123 Main St' };
            
            mockAxiosInstance.put.mockResolvedValueOnce({ data: updatedOwner });

            const result = await updateOwner(ownerId, updateData);

            expect(mockAxiosInstance.put).toHaveBeenCalledWith('/Owners/1', updateData);
            expect(result.success).toBe(true);
            expect(result.data).toEqual(updatedOwner);
        });
    });

    describe('deleteOwner', () => {
        it('should delete owner successfully', async () => {
            mockAxiosInstance.delete.mockResolvedValueOnce({});

            const result = await deleteOwner('1');

            expect(mockAxiosInstance.delete).toHaveBeenCalledWith('/Owners/1');
            expect(result.success).toBe(true);
        });
    });
});