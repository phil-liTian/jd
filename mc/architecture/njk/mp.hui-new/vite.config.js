import { defineConfig } from 'vite';
import { resolve } from 'path';
import { viteMockServe } from 'vite-plugin-mock';

export default defineConfig({
  plugins: [
    viteMockServe({
      mockPath: 'mock',
      localEnabled: true,
      prodEnabled: false,
      injectFile: resolve('src/main.js'),
      injectCode: `
        import { setupProdMockServer } from '../mock/mock-server';
        setupProdMockServer();
      `
    })
  ],
  server: {
    port: 3000,
    open: true,
    proxy: {
      '/a/hui': {
        target: 'http://localhost:3000',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/a\/hui/, '/api')
      }
    }
  },
  build: {
    outDir: 'dist',
    assetsDir: 'assets',
    rollupOptions: {
      input: {
        main: resolve(__dirname, 'src/main.js')
      }
    }
  }
});