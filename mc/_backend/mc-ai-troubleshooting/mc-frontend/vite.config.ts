import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  base: '/a/troubleshooting/',
  plugins: [vue()],
  server: {
    port: 5173,
    proxy: {
      // dev 模拟 nginx 目录代理：/api/troubleshooting/api/xxx rewrite 剥前缀转后端 /api/xxx
      '/api/troubleshooting/api': {
        target: 'http://localhost:8080',
        changeOrigin: true,
        rewrite: (p) => p.replace(/^\/api\/troubleshooting\/api/, '/api'),
      },
    },
  },
  build: {
    outDir: 'dist',
    emptyOutDir: true,
  },
})
