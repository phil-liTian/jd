/*
 * @Author: phil
 * @Date: 2026-06-11 20:01:38
 */
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import VueRouter from 'unplugin-vue-router/vite'
import { VueRouterAutoImports } from 'unplugin-vue-router'
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import { resolve } from 'path'

export default defineConfig({
  base: '/a/demo/',
  plugins: [
    VueRouter({
      routesFolder: 'src/pages',
      dts: 'src/typed-router.d.ts',
      importMode: 'async',
      extendRoute(route) {
        if (!route.meta) (route as any).meta = {}
        if (route.path !== '/login' && route.path !== '/register') {
          ;(route.meta as Record<string, unknown>).requiresAuth = true
        }
      },
    }),
    vue({
      template: {
        compilerOptions: {
          isCustomElement: (tag) => tag.startsWith('mp-')
        }
      }
    }),
    AutoImport({
      imports: ['vue', 'vue-router', 'pinia', VueRouterAutoImports],
      resolvers: [ElementPlusResolver()],
      dts: 'src/auto-imports.d.ts',
    }),
    Components({
      resolvers: [ElementPlusResolver()],
      dts: 'src/components.d.ts',
    }),
  ],
  resolve: {
    alias: {
      '@': resolve(__dirname, 'src'),
    },
  },
  server: {
    proxy: {
      '/api': {
        target: 'https://mp-t.mallcoo.cn',
        changeOrigin: true,
      },
      '/sp_mall': {
        target: 'https://i1-t.mallcoo.cn',
        changeOrigin: true,
      },
      '/a/commpage': {
        target: 'https://mp-t.mallcoo.cn',
        changeOrigin: true,
        configure(proxy) {
          proxy.on('proxyRes', (_proxyRes, _req, res) => {
            res.removeHeader('x-frame-options')
            res.removeHeader('content-security-policy')
          })
        },
      },
    },
  },
})
