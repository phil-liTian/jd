/*
 * @Author: phil
 * @Date: 2026-03-25 18:03:16
 */
import { fileURLToPath, URL } from 'node:url'
import { createHtmlPlugin } from 'vite-plugin-html'

import { defineConfig, ConfigEnv, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'

// https://vitejs.dev/config/

export default defineConfig(({ mode }: ConfigEnv) => {
  const env = loadEnv(mode, __dirname)
  return {
    base: '/a/console/',
    plugins: [
      vue({
        template: {
          compilerOptions: {
            isCustomElement: (tag) => /^micro-app/.test(tag),
          },
        },
      }),
      createHtmlPlugin({
        inject: {
          data: {
            i1Path: env.VITE_APP_PIC_ROOT,
            resUrl: env.VITE_APP_RESOURCE_PATH,
            jsversion: Date.now(),
          },
        },
      }),
    ],
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    server: {
      host: 'f.mem-mp-t.shenyejituan.com',
      // port: 80,
      proxy: {
        '^/apiv1': {
          target: 'https://mem-mp-t.shenyejituan.com/api/bi/api', //对应自己的接口
          changeOrigin: true,
          ws: true,
          rewrite: (path) => path.replace(/^\/apiv1/, ''),
        },
        '^/apiv2': {
          target: 'https://mem-mp.shenyejituan.com/api/bi/api', //对应自己的接口 https://bi.mp-t.mallcoo.cnbiapi/ https://localhost:8003/
          changeOrigin: true,
          ws: true,
          rewrite: (path) => path.replace(/^\/apiv2/, ''),
        },
        '^/api_bim': {
          target: 'https://mem-mp.shenyejituan.com/api/bim', //对应自己的接口
          changeOrigin: true,
          ws: true,
          rewrite: (path) => path.replace(/^\/api_bim/, ''),
        },
        '/biapi': {
          target: 'https://mem-mp.shenyejituan.com/api/bi/api',
          changeOrigin: true,
          rewrite: (path) => path.replace(/^\/biapi/, ''),
        },
        '^/api': {
          target: 'https://mem-mp.shenyejituan.com/',
          changeOrigin: true,
        },
        '^/authapi': {
          target: 'https://mem-mp.shenyejituan.com/',
          rewrite: (path) => path.replace(/^\/authapi/, '/api'),
          changeOrigin: true,
        },
        '^/consoleapi': {
          target: 'https://mem-mp.shenyejituan.com/api/bim/',
          rewrite: (path) => path.replace(/^\/consoleapi/, '/api'),
          changeOrigin: true,
        },
        '^/api/email': {
          target: 'https://mem-mp.shenyejituan.com',
          changeOrigin: true,
        },
        '^/skynetapi': {
          target: 'https://mem-mp.shenyejituan.com/api/skynet/',
          rewrite: (path) => path.replace(/^\/skynetapi/, ''),
          changeOrigin: true,
        },
      },
    },
  }
})
