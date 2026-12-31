/*
 * @Author: phil
 * @Date: 2025-10-16 17:34:16
 */
import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import AutoImport from 'unplugin-auto-import/vite'
import { VueRouterAutoImports } from 'unplugin-vue-router'
import Components from 'unplugin-vue-components/vite'
import { VantResolver } from 'unplugin-vue-components/resolvers'
import VueMacros from 'unplugin-vue-macros/vite'
import VueRouter from 'unplugin-vue-router/vite'
import Layouts from 'vite-plugin-vue-layouts'
import { fileURLToPath, URL } from 'node:url'
import legacy from '@vitejs/plugin-legacy'
import sass from 'sass'
import basicSsl from '@vitejs/plugin-basic-ssl'
import federation from '@originjs/vite-plugin-federation'
import { viteMockServe } from 'vite-plugin-mock'

// https://vitejs.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, __dirname)
  const isDev = mode === 'development'

  console.log('env:', env)

  return {
    base: `/a/crm/`,
    plugins: [
      VueRouter({
        dts: './src/typed-router.d.ts',
        routesFolder: 'src/pages',
        extensions: ['.vue'],
        importMode: 'sync',
        exclude: ['src/pages/page/components']
      }),
      Layouts({
        layoutsDirs: 'src/layouts',
        defaultLayout: 'default'
      }),
      VueMacros({
        plugins: {
          vue: vue()
        }
      }),
      legacy({
        targets: ['defaults', 'not IE 11', 'chrome 52', 'firefox 52', 'safari 10', 'iOS 9', 'android 4.4'],
        additionalLegacyPolyfills: ['regenerator-runtime/runtime'],
        renderLegacyChunks: true,
        polyfills: true,
        modernPolyfills: true
      }),
      basicSsl(),
      AutoImport({
        imports: ['vue', VueRouterAutoImports, 'pinia', '@vueuse/core'],
        dts: './src/auto-imports.d.ts',
        dirs: ['./src/composables', './src/stores', 'src/api/**', 'src/utils/**'],
        vueTemplate: true
      }),
      Components({
        resolvers: [VantResolver()],
        dts: './src/components.d.ts',
        dirs: ['./src/components']
      }),
      federation({
        name: 'meta-app',
        remotes: {
          remoteApp: 'http://localhost:4173/assets/remoteEntry.js'
        },
        shared: {
          vue: {
            // This is an invalid configuration, because the generate attribute is not supported on the host side
            generate: false,
            modulePreload: true
          },
          'element-plus': {
            generate: false,
            modulePreload: true
          }
        }
      }),
      // mock配置
      viteMockServe({
        mockPath: 'src/mock',
        enable: isDev,
        logger: true
      })
    ],
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url as string)),
        '@a': '/src/apis/'
      }
    },
    server: {
      hmr: true,
      https: false,
      host: '0.0.0.0',
      port: 8888,
      strictPort: false,
      open: true,
      headers: {
        'Access-Control-Allow-Origin': '*'
      },
      proxy: {
        '^/api': {
          target: env.VITE_API_BASE_URL,
          changeOrigin: true
          // rewrite: (path) => path.replace(/^\/api/, ''),
        }
      }
    },
    logLevel: 'info',
    build: {
      outDir: 'dist', // 构建得包名  默认：dist
      assetsDir: 'assets', // 静态资源得存放路径文件名  assets
      sourcemap: isDev, //构建后是否生成 source map 文件
      minify: 'esbuild', // 项目压缩 :boolean | 'terser' | 'esbuild'
      chunkSizeWarningLimit: 1000, //chunk 大小警告的限制（以 kbs 为单位）默认：500
      cssTarget: 'chrome61', //防止 vite 将 rgba() 颜色转化为 #RGBA 十六进制符号的形式  (要兼容的场景是安卓微信中的 webview 时,它不支持 CSS 中的 #RGBA 十六进制颜色符号)
      rollupOptions: {
        output: {
          entryFileNames: 'js/[name]-[hash].js',
          chunkFileNames: 'js/[name]-[hash].js',
          manualChunks(id) {
            // 处理单文件大小超出1000kb情况
            if (id.includes('node_modules')) {
              return id.toString().split('node_modules/')[1].split('/')[0].toString()
            }
          },
          assetFileNames(assetsInfo) {
            if (assetsInfo.name) {
              //  css样式文件
              if (assetsInfo.name.endsWith('.css')) {
                return 'css/[name]-[hash].css'
              }
              //  字体文件
              const fontExts = ['.ttf', '.otf', '.woff', '.woff2', '.eot']
              if (fontExts.some((ext) => assetsInfo.name!.endsWith(ext))) {
                return 'font/[name]-[hash].[ext]'
              }
              //  图片文件
              const imgExts = ['.png', '.jpg', '.jpeg', '.webp', '.gif', '.svg', '.icon']
              if (imgExts.some((ext) => assetsInfo.name!.endsWith(ext))) {
                return 'img/[name]-[hash].[ext]'
              }
              //  视频文件
              const videoExts = ['.mp4', '.avi', '.wmv', '.ram', '.mpg', 'mpeg']
              if (videoExts.some((ext) => assetsInfo.name!.endsWith(ext))) {
                return 'video/[name]-[hash].[ext]'
              }
            }
            //  其它文件
            return 'assets/[name]-[hash].[ext]'
          }
        }
      }
    },
    esbuild: {
      charset: 'ascii',
      drop: mode === 'production' ? ['console', 'debugger'] : []
    }
  }
})
