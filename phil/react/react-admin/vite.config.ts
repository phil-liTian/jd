/*
 * @Author: phil
 * @Date: 2025-06-20 13:39:15
 */
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
  },
  resolve: {
    alias: {
      '@': '/src',
      '@a': '/src/assets',
      '@api': '/src/api',
      '@c': '/src/components',
      '@p': '/src/pages',
      '@s': '/src/stores',
      '@h': '/src/hooks',
      '@u': '/src/utils',
      '@v': '/src/views',
      '@i': '/src/interfaces',
    },
  },
});
