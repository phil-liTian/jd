import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import { createSvgIconsPlugin } from 'vite-plugin-svg-icons'
import { viteMockServe } from 'vite-plugin-mock'
import { resolve } from 'path'
import { qiankun } from 'vite-plugin-jd-qiankun'

// https://vitejs.dev/config/
export default defineConfig(({ command, mode }) => {
  const env = loadEnv(mode, process.cwd(), '')
  const isH = env.VITE_APP_ISH === 'true'

  return {
    base: '/a/pay/',
    plugins: [
      vue(),
      qiankun('PayApp', { useDevMode: true }),
      createSvgIconsPlugin({
        iconDirs: [resolve(process.cwd(), 'src/icons/svg')],
        symbolId: 'icon-[name]',
      }),
      viteMockServe({
        mockPath: 'mock',
        localEnabled: command === 'serve',
        ignore: /mock-server/,
      }),
    ],
    resolve: {
      alias: {
        '@': resolve(__dirname, 'src'),
      },
    },
    server: {
      host: 'f.mp-t.mallcoo.cn',
      port: 8001,
      // https: true,
      proxy: {
        '^/api/pay': {
          target: isH ? env.VITE_APP_PAGELOCAL : env.VITE_APP_LOCAL,
          rewrite: (path) => (isH ? path.replace(/^\/api\/pay/, '') : path),
          changeOrigin: true,
        },
        '^/authapi': {
          target: env.VITE_APP_LOCAL,
          rewrite: (path) => path.replace(/^\/authapi/, '/api'),
          changeOrigin: true,
        },
        '^/api': {
          target: env.VITE_APP_LOCAL,
          changeOrigin: true,
        },
      },
    },
    build: {
      sourcemap: false,
      minify: 'terser',
      terserOptions: {
        compress: {
          drop_console: true,
          drop_debugger: true,
        },
      },
    },
    css: {
      preprocessorOptions: {
        scss: {
          // additionalData: `@import "@/styles/common.scss";`,
        },
      },
    },
  }
})
