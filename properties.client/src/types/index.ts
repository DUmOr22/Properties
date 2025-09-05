// This file exports TypeScript types and interfaces used throughout the application.

export interface Owner {
    id: string;
    name: string;
    address: string;
    photo?: string;
    birthDate?: Date;
}

export interface Property {
    id: string;
    name: string;
    address: string;
    price: number;
    codeInternal: string;
    year: number;
    ownerId: string;
    owner?: Owner;
    images?: PropertyImage[];
    traces?: PropertyTrace[];
    createdAt?: Date;
    updatedAt?: Date;
}

export interface PropertyImage {
    id: string;
    idProperty: string;
    file: string;
    enabled: boolean;
    createdAt?: Date;
    updatedAt?: Date;
}

export interface PropertyTrace {
    id: string;
    dateSale: Date;
    name: string;
    value: number;
    tax: number;
    idProperty: string;
    createdAt?: Date;
    updatedAt?: Date;
}

export interface ApiResponse<T> {
    data: T;
    message: string;
    success: boolean;
}