import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: './tests/setup.tsx',
    include: ['src/**/*.{test,spec}.{js,ts,jsx,tsx}'],
  },
});