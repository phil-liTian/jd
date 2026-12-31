import { fileURLToPath, URL } from 'node:url'
import { createHtmlPlugin } from 'vite-plugin-html'

import { defineConfig, ConfigEnv, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import basicSsl from '@vitejs/plugin-basic-ssl'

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
      basicSsl(),
      createHtmlPlugin({
        inject: {
          data: {
            i1Path: env.VITE_APP_PIC_ROOT,
          },
        },
      }),
    ],
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    css: {
      preprocessorOptions: {
        scss: {
          api: 'modern-compiler',
          silenceDeprecations: ['mixed-decls'],
        },
      },
    },
    server: {
      host: 'f.mp-cdp-t.mallcoo.cn',
      port: 8888,
      https: true,
      proxy: {
        '^/apiv1': {
          target: 'https://mp-cdp-t.mallcoo.cn/api/bi/api', //对应自己的接口
          changeOrigin: true,
          ws: true,
          rewrite: (path) => path.replace(/^\/apiv1/, ''),
        },
        '^/apiv2': {
          target: 'https://mp-cdp-t.mallcoo.cn/api/bi/api', //对应自己的接口 https://bi.mp-t.mallcoo.cnbiapi/ https://localhost:8003/
          changeOrigin: true,
          ws: true,
          rewrite: (path) => path.replace(/^\/apiv2/, ''),
        },
        '^/api_bim': {
          target: 'https://mp-cdp-t.mallcoo.cn/api/bim', //对应自己的接口
          changeOrigin: true,
          ws: true,
          rewrite: (path) => path.replace(/^\/api_bim/, ''),
        },
        '/biapi': {
          target: 'https://mp-cdp-t.mallcoo.cn/api/bi/api',
          changeOrigin: true,
          rewrite: (path) => path.replace(/^\/biapi/, ''),
        },
        '^/api': {
          target: 'https://mp-cdp-t.mallcoo.cn/',
          changeOrigin: true,
        },
        '^/authapi': {
          target: 'https://mp-cdp-t.mallcoo.cn/',
          rewrite: (path) => path.replace(/^\/authapi/, '/api'),
          changeOrigin: true,
        },
        '^/consoleapi': {
          target: 'https://mp-cdp-t.mallcoo.cn/api/bim/',
          rewrite: (path) => path.replace(/^\/consoleapi/, '/api'),
          changeOrigin: true,
        },
        '^/api/email': {
          target: 'https://mp-cdp-t.mallcoo.cn',
          changeOrigin: true,
        },
      },
    },
  }
})
