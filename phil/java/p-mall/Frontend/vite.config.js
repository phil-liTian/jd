import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/oss': {
        target: 'http://localhost:8089',
        changeOrigin: true,
      },
      '/test': {
        target: 'http://localhost:8089',
        changeOrigin: true,
      },
      '/ws': {
        target: 'http://localhost:8089',
        changeOrigin: true,
        ws: true,
      },
    },
  },
})
