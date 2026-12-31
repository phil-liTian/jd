import { fileURLToPath, URL } from 'node:url'

import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [
    vue({
      template: {
        compilerOptions: {
          isCustomElement: (tag) => tag.includes('wx-open-launch-weapp'),
        },
      },
    }),
  ],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  base: '/v/view/',
  css: {
    postcss: {
      plugins: [require('autoprefixer')()],
    },
  },
  build: {
    target: 'es2015'
  },
  server: {
    host: '0.0.0.0',
    port: 80,
    origin: 'http://u.m-t.mallcoo.cn',
    proxy: {
      //配置跨域
      '/api': {
        target: `https://m-t.mallcoo.cn`,
        secure: false,
        changeOrigin: true, //支持跨域
      },
    },
  },
})
