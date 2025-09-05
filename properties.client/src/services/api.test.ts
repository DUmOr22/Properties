import { buildQueryParams } from './api';


describe('API Utils', () => {
    describe('buildQueryParams', () => {
        it('should build query string from object', () => {
            const params = {
                page: 1,
                limit: 10,
                name: 'test'
            };

            const result = buildQueryParams(params);
            
            expect(result).toBe('page=1&limit=10&name=test');
        });

        it('should exclude undefined and null values', () => {
            const params = {
                page: 1,
                name: undefined,
                category: null,
                active: true
            };

            const result = buildQueryParams(params);
            
            expect(result).toBe('page=1&active=true');
        });

        it('should exclude empty strings', () => {
            const params = {
                page: 1,
                name: '',
                category: 'electronics'
            };

            const result = buildQueryParams(params);
            
            expect(result).toBe('page=1&category=electronics');
        });

        it('should handle arrays', () => {
            const params = {
                tags: ['tag1', 'tag2'],
                categories: ['cat1']
            };

            const result = buildQueryParams(params);
            
            expect(result).toContain('tags=tag1%2Ctag2');
        });

        it('should return empty string for empty object', () => {
            const result = buildQueryParams({});
            
            expect(result).toBe('');
        });
    });
});