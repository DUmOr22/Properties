import React, { type ReactElement } from 'react';
import { render, type RenderOptions } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { ThemeProvider } from '@mui/material/styles';
import { createTheme } from '@mui/material/styles';

const theme = createTheme();

interface AllTheProvidersProps {
    children: React.ReactNode;
}

const AllTheProviders: React.FC<AllTheProvidersProps> = ({ children }) => {
    return (
        <BrowserRouter>
            <ThemeProvider theme={theme}>
                {children}
            </ThemeProvider>
        </BrowserRouter>
    );
};

const customRender = (
    ui: ReactElement,
    options?: Omit<RenderOptions, 'wrapper'>
) => render(ui, { wrapper: AllTheProviders, ...options });

export * from '@testing-library/react';
export { customRender as render };

export interface PaginatedResponse<T> {
    data: T[];
    totalCount: number;
    page: number;
    limit: number;
    totalPages: number;
}

export interface ApiResponse<T> {
    data: T;
    message: string;
    success: boolean;
}

export const mockOwner = (overrides?: Partial<any>) => ({
    id: '1',
    name: 'John Doe',
    address: '123 Main St',
    photo: 'data:image/jpeg;base64,mockphoto',
    birthDate: new Date('1990-01-01'),
    ...overrides
});

export const mockProperty = (overrides?: Partial<any>) => ({
    id: '1',
    name: 'Modern Apartment',
    address: '456 Oak Avenue',
    price: 750000,
    codeInternal: 'PROP-001',
    year: 2020,
    ownerId: '1',
    images: [],
    traces: [],
    ...overrides
});

export const mockPropertyImage = (overrides?: Partial<any>) => ({
    id: '1',
    idProperty: '1',
    file: 'data:image/jpeg;base64,mockimage',
    enabled: true,
    ...overrides
});

export const mockPropertyTrace = (overrides?: Partial<any>) => ({
    id: '1',
    dateSale: new Date('2023-01-01'),
    name: 'Initial Purchase',
    value: 500000,
    tax: 25000,
    idProperty: '1',
    ...overrides
});

export const mockPaginatedResponse = <T,>(
    data: T[], 
    overrides?: Partial<PaginatedResponse<T>>
): PaginatedResponse<T> => ({
    data,
    totalCount: data.length,
    page: 1,
    limit: 10,
    totalPages: Math.ceil(data.length / 10),
    ...overrides
});

export const mockApiResponse = <T,>(
    data: T, 
    overrides?: Partial<ApiResponse<T>>
): ApiResponse<T> => ({
    data,
    message: 'Success',
    success: true,
    ...overrides
});

export const mockPaginatedApiResponse = <T,>(
    data: T[],
    overrides?: Partial<PaginatedResponse<T>>
): ApiResponse<PaginatedResponse<T>> => {
    const paginatedData = mockPaginatedResponse(data, overrides);
    return mockApiResponse(paginatedData);
};