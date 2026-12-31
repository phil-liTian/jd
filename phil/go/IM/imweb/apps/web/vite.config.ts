/*
 * @Author: phil
 * @Date: 2026-06-02 20:56:11
 */
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3002,
    proxy: {
      '/api/': { target: 'https://web.botgate.cn/', changeOrigin: true }
    }
  },
  resolve: {
    alias: { '@': '/src' }
  }
})
