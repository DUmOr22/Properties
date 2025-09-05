import { renderHook, act } from '@testing-library/react';
import { describe, it, expect, vi } from 'vitest';
import { useFilters } from './useFilters';

interface TestFilter {
    page?: number;
    limit?: number;
    sortBy?: string;
    sortOrder?: 'asc' | 'desc';
    name?: string;
    category?: string;
}

describe('useFilters', () => {
    const initialFilters: TestFilter = {
        page: 1,
        limit: 10,
        sortBy: 'name',
        sortOrder: 'asc'
    };

    it('should initialize with provided initial filters', () => {
        const { result } = renderHook(() => useFilters({ initialFilters }));

        expect(result.current.filters).toEqual(initialFilters);
        expect(result.current.isLoading).toBe(false);
    });

    it('should update a single filter', () => {
        const { result } = renderHook(() => useFilters({ initialFilters }));

        act(() => {
            result.current.updateFilter('name', 'test');
        });

        expect(result.current.filters.name).toBe('test');
        expect(result.current.filters.page).toBe(1);
    });

    it('should update multiple filters', () => {
        const { result } = renderHook(() => useFilters({ initialFilters }));

        act(() => {
            result.current.updateFilters({
                name: 'test',
                category: 'electronics'
            });
        });

        expect(result.current.filters.name).toBe('test');
        expect(result.current.filters.category).toBe('electronics');
        expect(result.current.filters.page).toBe(1);
    });

    it('should reset filters to initial state', () => {
        const { result } = renderHook(() => useFilters({ initialFilters }));

        act(() => {
            result.current.updateFilter('name', 'test');
        });

        act(() => {
            result.current.resetFilters();
        });

        expect(result.current.filters).toEqual(initialFilters);
    });

    it('should call onFiltersChange when filters change', () => {
        const onFiltersChange = vi.fn();
        const { result } = renderHook(() => 
            useFilters({ initialFilters, onFiltersChange })
        );

        act(() => {
            result.current.updateFilter('name', 'test');
        });

        expect(onFiltersChange).toHaveBeenCalledWith(
            expect.objectContaining({ name: 'test' })
        );
    });

    it('should set loading state', () => {
        const { result } = renderHook(() => useFilters({ initialFilters }));

        act(() => {
            result.current.setIsLoading(true);
        });

        expect(result.current.isLoading).toBe(true);

        act(() => {
            result.current.setIsLoading(false);
        });

        expect(result.current.isLoading).toBe(false);
    });
});