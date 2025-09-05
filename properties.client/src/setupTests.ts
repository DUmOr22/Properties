import '@testing-library/jest-dom';
import { configure } from '@testing-library/react';
import { vi, beforeEach, afterEach } from 'vitest';

configure({ testIdAttribute: 'data-testid' });

beforeEach(() => {
    vi.clearAllMocks();
});

afterEach(() => {
    vi.restoreAllMocks();
});

vi.mock('axios', () => ({
    default: {
        get: vi.fn(),
        post: vi.fn(),
        put: vi.fn(),
        delete: vi.fn(),
        create: vi.fn(() => ({
            get: vi.fn(),
            post: vi.fn(),
            put: vi.fn(),
            delete: vi.fn(),
        })),
    },
}));

// Mock IntersectionObserver
global.IntersectionObserver = class IntersectionObserver {
    root: Element | Document | null = null;
    rootMargin: string = '0px';
    thresholds: ReadonlyArray<number> = [0];
    
    constructor() {}
    observe() { return null; }
    disconnect() { return null; }
    unobserve() { return null; }
    takeRecords(): IntersectionObserverEntry[] { return []; }
};

// Mock ResizeObserver
global.ResizeObserver = class ResizeObserver {
    constructor() {}
    observe() { return null; }
    disconnect() { return null; }
    unobserve() { return null; }
};

// Mock window.matchMedia
Object.defineProperty(window, 'matchMedia', {
    writable: true,
    value: vi.fn().mockImplementation(query => ({
        matches: false,
        media: query,
        onchange: null,
        addListener: vi.fn(),
        removeListener: vi.fn(),
        addEventListener: vi.fn(),
        removeEventListener: vi.fn(),
        dispatchEvent: vi.fn(),
    })),
});

// Mock FileReader
global.FileReader = class FileReader {
    readAsDataURL() {
        setTimeout(() => {
            this.onload?.({
                target: { result: 'data:image/jpeg;base64,mockbase64data' }
            } as any);
        }, 0);
    }
    onload: ((event: any) => void) | null = null;
    onerror: ((event: any) => void) | null = null;
    result: string | null = null;
} as any;

global.fetch = vi.fn();

global.console = {
    ...console,
    warn: vi.fn(),
    error: vi.fn(),
};

// Mock window.URL.createObjectURL
global.URL.createObjectURL = vi.fn(() => 'mocked-url');
global.URL.revokeObjectURL = vi.fn();