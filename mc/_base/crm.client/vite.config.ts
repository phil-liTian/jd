import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import AutoImport from 'unplugin-auto-import/vite'
import { VueRouterAutoImports } from 'unplugin-vue-router'
import Components from 'unplugin-vue-components/vite'
import { VantResolver, ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import VueMacros from 'unplugin-vue-macros/vite'
import VueRouter from 'unplugin-vue-router/vite'
import Layouts from 'vite-plugin-vue-layouts'
import { fileURLToPath, URL } from 'node:url'
import sass from 'sass'
import basicSsl from '@vitejs/plugin-basic-ssl'
import { federation } from '@module-federation/vite'
import { createClyconfigFederationConfig } from './module-federation.config'
import type { Plugin } from 'vite'

/** MF vite 会把 shared 推进 optimizeDeps.include，预构建出第二份 vue；此处剔除。 */
function stripMfSharedFromOptimizeDeps(sharedNames: string[]): Plugin {
  const shouldStrip = (dep: string) =>
    sharedNames.some((name) => dep === name || dep.startsWith(`${name}/`) || dep.startsWith(`${name} >`))

  const scrub = (optimizeDeps: { include?: string[]; exclude?: string[] }) => {
    if (optimizeDeps.include) {
      optimizeDeps.include = optimizeDeps.include.filter((dep) => !shouldStrip(dep))
    }
    optimizeDeps.exclude = [...new Set([...(optimizeDeps.exclude ?? []), ...sharedNames])]
  }

  return {
    name: 'strip-mf-shared-from-optimize-deps',
    enforce: 'post',
    config(userConfig) {
      const optimizeDeps = { ...(userConfig.optimizeDeps ?? {}) }
      scrub(optimizeDeps)
      return { optimizeDeps }
    },
    configResolved(config) {
      scrub(config.optimizeDeps)
    }
  }
}

const MF_SHARED = ['vue', 'vue-router', 'pinia']

// https://vitejs.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, __dirname)
  const isDev = mode === 'development'
  const port = 8888
  const remoteBase = env.VITE_APP_REMOTE_URL || '/a/base/'
  const legacyRemoteUrl = `${remoteBase.replace(/\/?$/, '/') }js/remoteEntry.js`

  console.log('env:', env)

  return {
    base: `/a/clyconfig`,
    plugins: [
      VueRouter({
        dts: './src/typed-router.d.ts',
        routesFolder: 'src/pages',
        extensions: ['.vue'],
        importMode: 'sync',
        exclude: ['**/components/**']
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
      federation(
        createClyconfigFederationConfig({
          baseRemote: env.VITE_MF_BASE_REMOTE || 'https://paascrm.mallcoo.cn/a/mf/mf-manifest.json',
          legacyRemoteUrl
        })
      ),
      stripMfSharedFromOptimizeDeps(MF_SHARED),
      basicSsl(),
      AutoImport({
        imports: [
          'vue',
          VueRouterAutoImports,
          'pinia',
          '@vueuse/core',
          {
            '@element-plus/icons-vue': ['*']
          }
        ],
        dts: './src/auto-imports.d.ts',
        dirs: ['./src/composables', './src/stores', 'src/api/**', 'src/utils/**'],
        vueTemplate: true,
        resolvers: [ElementPlusResolver()]
      }),
      Components({
        resolvers: [
          VantResolver(),
          ElementPlusResolver({
            importStyle: 'sass'
          })
        ],
        dts: './src/components.d.ts',
        dirs: ['./src/components']
      })
    ],
    css: {
      preprocessorOptions: {
        scss: {
          implementation: sass,
          quietDeps: true,
          logger: {
            warn: () => {}
          }
        }
      }
    },
    resolve: {
      alias: [
        {
          find: '@',
          replacement: fileURLToPath(new URL('./src', import.meta.url as string))
        },
        // dayjs CJS 插件没有 named/default export；统一走到 ESM 入口
        {
          find: /^dayjs$/,
          replacement: fileURLToPath(new URL('./node_modules/dayjs/esm/index.js', import.meta.url as string))
        },
        {
          find: /^dayjs\/plugin\/(.+?)(?:\.js)?$/,
          replacement: `${fileURLToPath(new URL('./node_modules/dayjs/esm/plugin', import.meta.url as string))}/$1/index.js`
        }
      ],
      dedupe: ['vue', 'vue-router', 'pinia', 'dayjs']
    },
    optimizeDeps: {
      noDiscovery: true,
      exclude: ['vue', 'vue-router', 'pinia', '@vueuse/core', '@unhead/vue', 'dayjs'],
      include: [
        'axios',
        'js-cookie',
        'lodash',
        'qs',
        '@module-federation/runtime',
        '@module-federation/runtime/helpers',
        // codemirror 5 为 CJS，MF + noDiscovery 下需显式预构建才有 default export
        'codemirror',
        'codemirror-editor-vue3'
      ],
      needsInterop: ['codemirror']
    },
    server: {
      hmr: true,
      host: '0.0.0.0',
      https: false,
      port,
      origin: `http://localhost:${port}`,
      strictPort: false,
      open: true,
      headers: {
        'Access-Control-Allow-Origin': '*'
      },
      // 业务后端按前缀分流：本地联调时 /api/clyconfig 与 /api/clyops 分别指向本地两个服务（8080/8085），
      // 未配置对应变量时回退 VITE_API_BASE_URL（测试环境网关），其余 /api（登录 pmsn、mpres 等）仍走回退地址
      proxy: {
        // 配了本地后端变量才剥离网关前缀（本地服务无前缀）；未配则回退测试环境网关（必须保留前缀）
        '^/api/clyconfig': {
          target: env.VITE_API_CLYCONFIG_BASE_URL || env.VITE_API_BASE_URL,
          changeOrigin: true,
          rewrite: env.VITE_API_CLYCONFIG_BASE_URL ? (path: string) => path.replace(/^\/api\/clyconfig/, '') : undefined
        },
        '^/api/clyops': {
          target: env.VITE_API_CLYOPS_BASE_URL || env.VITE_API_BASE_URL,
          changeOrigin: true,
          rewrite: env.VITE_API_CLYOPS_BASE_URL ? (path: string) => path.replace(/^\/api\/clyops/, '') : undefined
        },
        '^/api': {
          target: env.VITE_API_BASE_URL,
          changeOrigin: true
        },
        '^/a/mf/a/': {
          target: 'https://paascrm.mallcoo.cn',
          changeOrigin: true,
          secure: false,
          // 基座 manifest 内 remoteEntry 以自身 URL 为基准解析，会拼出 /a/mf/a/mf、/a/mf/a/base 重复前缀，去重后再代理
          rewrite: (path: string) => path.replace(/^\/a\/mf\/a\//, '/a/')
        },
        '^/a/mf': {
          target: 'https://paascrm.mallcoo.cn',
          changeOrigin: true,
          secure: false
        },
        '^/a/base': {
          target: 'https://paascrm.mallcoo.cn',
          changeOrigin: true,
          rewrite: (path) => path
        }
      }
    },
    logLevel: 'info',
    build: {
      outDir: 'dist',
      assetsDir: 'assets',
      sourcemap: isDev,
      minify: 'esbuild',
      chunkSizeWarningLimit: 1000,
      target: 'chrome89',
      cssTarget: 'chrome89',
      rollupOptions: {
        output: {
          entryFileNames: 'js/[name]-[hash].js',
          chunkFileNames: 'js/[name]-[hash].js',
          assetFileNames(assetsInfo) {
            if (assetsInfo.name) {
              if (assetsInfo.name.endsWith('.css')) {
                return 'css/[name]-[hash].css'
              }
              const fontExts = ['.ttf', '.otf', '.woff', '.woff2', '.eot']
              if (fontExts.some((ext) => assetsInfo.name!.endsWith(ext))) {
                return 'font/[name]-[hash].[ext]'
              }
              const imgExts = ['.png', '.jpg', '.jpeg', '.webp', '.gif', '.svg', '.icon']
              if (imgExts.some((ext) => assetsInfo.name!.endsWith(ext))) {
                return 'img/[name]-[hash].[ext]'
              }
              const videoExts = ['.mp4', '.avi', '.wmv', '.ram', '.mpg', 'mpeg']
              if (videoExts.some((ext) => assetsInfo.name!.endsWith(ext))) {
                return 'video/[name]-[hash].[ext]'
              }
            }
            return 'assets/[name]-[hash].[ext]'
          }
        }
      }
    },
    esbuild: {
      charset: 'ascii',
      drop: mode === 'production' ? ['console', 'debugger'] : [],
      target: 'es2022'
    }
  }
})
