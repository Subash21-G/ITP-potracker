import {
  defineConfig,
} from 'vitest/config';

export default defineConfig({
  test: {
    // Keep the full suite within the memory available on developer machines.
    maxWorkers: 2,
    // Transform the viewer's extensionless imports through Vite before Node loads them.
    server: {
      deps: {
        inline: ['dxf-viewer'],
      },
    },
    environment: 'jsdom',
    globals: true,
    setupFiles: [
      './.direct-vitest-setup.ts',
    ],
  },
});
