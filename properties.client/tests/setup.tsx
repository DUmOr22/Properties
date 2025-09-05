import '@testing-library/jest-dom';
import { configure } from '@testing-library/react';
import { vi, beforeEach, afterEach } from 'vitest';

// Configure testing library
configure({ testIdAttribute: 'data-testid' });

beforeEach(() => {
    vi.clearAllMocks();
});

afterEach(() => {
    vi.clearAllTimers();
});

const mockAxios = {
    get: vi.fn(() => Promise.resolve({ data: {} })),
    post: vi.fn(() => Promise.resolve({ data: {} })),
    put: vi.fn(() => Promise.resolve({ data: {} })),
    delete: vi.fn(() => Promise.resolve({ data: {} })),
    patch: vi.fn(() => Promise.resolve({ data: {} })),
    create: vi.fn(() => mockAxios),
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
    },
    interceptors: {
        request: { use: vi.fn(), eject: vi.fn() },
        response: { use: vi.fn(), eject: vi.fn() }
    }
};

vi.mock('axios', () => ({
    default: mockAxios,
    __esModule: true,
}));

// Mock para Material-UI para evitar "too many files"
vi.mock('@mui/material', () => ({
    Box: ({ children, ...props }: any) => <div data-testid="box" {...props}>{children}</div>,
    Typography: ({ children, ...props }: any) => <div data-testid="typography" {...props}>{children}</div>,
    Button: ({ children, ...props }: any) => <button data-testid="button" {...props}>{children}</button>,
    TextField: ({ ...props }: any) => <input data-testid="textfield" {...props} />,
    Card: ({ children, ...props }: any) => <div data-testid="card" {...props}>{children}</div>,
    CardContent: ({ children, ...props }: any) => <div data-testid="card-content" {...props}>{children}</div>,
    Grid: ({ children, ...props }: any) => <div data-testid="grid" {...props}>{children}</div>,
    Paper: ({ children, ...props }: any) => <div data-testid="paper" {...props}>{children}</div>,
    Dialog: ({ children, open, ...props }: any) => open ? <div data-testid="dialog" {...props}>{children}</div> : null,
    DialogTitle: ({ children, ...props }: any) => <div data-testid="dialog-title" {...props}>{children}</div>,
    DialogContent: ({ children, ...props }: any) => <div data-testid="dialog-content" {...props}>{children}</div>,
    DialogActions: ({ children, ...props }: any) => <div data-testid="dialog-actions" {...props}>{children}</div>,
    Accordion: ({ children, ...props }: any) => <div data-testid="accordion" {...props}>{children}</div>,
    AccordionSummary: ({ children, ...props }: any) => <div data-testid="accordion-summary" {...props}>{children}</div>,
    AccordionDetails: ({ children, ...props }: any) => <div data-testid="accordion-details" {...props}>{children}</div>,
    IconButton: ({ children, ...props }: any) => <button data-testid="icon-button" {...props}>{children}</button>,
    CircularProgress: (props: any) => <div data-testid="circular-progress" {...props} role="progressbar" />,
}));

vi.mock('@mui/icons-material', () => ({
    ExpandMore: (props: any) => <span data-testid="expand-more-icon" {...props}>▼</span>,
    Search: (props: any) => <span data-testid="search-icon" {...props}>🔍</span>,
    Clear: (props: any) => <span data-testid="clear-icon" {...props}>✕</span>,
    Add: (props: any) => <span data-testid="add-icon" {...props}>+</span>,
    Edit: (props: any) => <span data-testid="edit-icon" {...props}>✎</span>,
    Delete: (props: any) => <span data-testid="delete-icon" {...props}>🗑</span>,
    History: (props: any) => <span data-testid="history-icon" {...props}>⏰</span>,
}));

// Mock para react-router-dom
vi.mock('react-router-dom', () => ({
    BrowserRouter: ({ children }: any) => <div data-testid="router">{children}</div>,
    useNavigate: () => vi.fn(),
    useLocation: () => ({ pathname: '/' }),
    Link: ({ children, to, ...props }: any) => <a href={to} {...props}>{children}</a>,
}));

// Mock IntersectionObserver
global.IntersectionObserver = class IntersectionObserver {
    root: Element | Document | null = null;
    rootMargin: string = '0px';
    thresholds: ReadonlyArray<number> = [0];
    
    constructor(callback: IntersectionObserverCallback, options?: IntersectionObserverInit) {
        if (options) {
            this.root = options.root || null;
            this.rootMargin = options.rootMargin || '0px';
            this.thresholds = Array.isArray(options.threshold) ? options.threshold : [options.threshold || 0];
        }
    }
    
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

global.fetch = vi.fn(() => 
    Promise.resolve({
        ok: true,
        status: 200,
        json: () => Promise.resolve({}),
    } as Response)
);

// Mock window.URL
global.URL.createObjectURL = vi.fn(() => 'mocked-url');
global.URL.revokeObjectURL = vi.fn();

const originalConsole = { ...console };
global.console = {
    ...console,
    warn: vi.fn(),
    error: vi.fn(),
    log: originalConsole.log,
};