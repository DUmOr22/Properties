import { useState, useCallback, useEffect } from 'react';
import type { BaseFilter } from '../types/filters';

interface UseFiltersProps<T extends BaseFilter> {
    initialFilters: T;
    onFiltersChange?: (filters: T) => void;
}

export const useFilters = <T extends BaseFilter>({ 
    initialFilters, 
    onFiltersChange 
}: UseFiltersProps<T>) => {
    const [filters, setFilters] = useState<T>(initialFilters);
    const [isLoading, setIsLoading] = useState(false);

    const updateFilter = useCallback((key: keyof T, value: any) => {
        setFilters(prev => ({
            ...prev,
            [key]: value,
            page: 1
        }));
    }, []);

    const updateFilters = useCallback((newFilters: Partial<T>) => {
        setFilters(prev => ({
            ...prev,
            ...newFilters,
            page: 1
        }));
    }, []);

    const resetFilters = useCallback(() => {
        setFilters(initialFilters);
    }, [initialFilters]);

    const clearFilter = useCallback((key: keyof T) => {
        setFilters(prev => ({
            ...prev,
            [key]: undefined
        }));
    }, []);

    useEffect(() => {
        if (onFiltersChange) {
            onFiltersChange(filters);
        }
    }, [filters, onFiltersChange]);

    return {
        filters,
        updateFilter,
        updateFilters,
        resetFilters,
        clearFilter,
        isLoading,
        setIsLoading
    };
};