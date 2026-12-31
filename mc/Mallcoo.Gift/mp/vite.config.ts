import type { UserConfig, ConfigEnv } from 'vite'
import { loadEnv } from 'vite'
import path, { join } from 'path'
import fs, { writeFileSync } from 'fs'
import { createHtmlPlugin } from 'vite-plugin-html'
import { fileURLToPath, URL } from 'node:url'
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import IconsResolver from 'unplugin-icons/resolver'
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import Icons from 'unplugin-icons/vite'
import vue from '@vitejs/plugin-vue'
import basicSsl from '@vitejs/plugin-basic-ssl'
import qiankun from './src/plugins/index.js'
import { qiankunWindow } from './src/plugins/helper.js'

function getApiConfig(env: any) {
  return [
    // {
    //   Proxy: '',
    //   ProxyTarget: ``,
    // },
  ]
}

function getLocalProxy() {
  const apiConfig = getApiConfig('-t')
  const localProxy: any = {}

  if (apiConfig.length) {
    for (const item of apiConfig) {
      localProxy[`^/${item.Proxy}`] = {
        target: item.ProxyTarget,
        changeOrigin: true,
        rewrite: (path1: string) => {
          const reg = new RegExp(`^/${item.Proxy}`, 'igm')
          return path1.replace(reg, '')
        },
      }
    }
  }

  return localProxy
}

// https://vitejs.dev/config/
export default ({ command, mode }: ConfigEnv): UserConfig => {
  const env = loadEnv(mode, process.cwd())
  const localProxy = getLocalProxy()
  return {
    base: qiankunWindow.__POWERED_BY_QIANKUN__ ? `${env.VITE_BASE_URL}/a/basic/gift/` : `${env.VITE_BASE_URL}/a/gift/`,
    resolve: {
      //设置别名
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    plugins: [
      vue(),
      basicSsl(),
      // @ts-ignore
      qiankun('GiftApp', { useDevMode: true }),
      createHtmlPlugin({
        inject: {
          data: {
            title: 'Vue3.x',
            jsversion: Date.now(),
          },
        },
      }),
      // 自定义插件
      (function () {
        let basePath = ''
        return {
          name: 'vite:micro-app',
          apply: 'build',
          configResolved(config) {
            basePath = `${config.base}${config.build.assetsDir}/`
          },
          writeBundle(options, bundle) {
            for (const chunkName in bundle) {
              if (Object.prototype.hasOwnProperty.call(bundle, chunkName)) {
                const chunk = bundle[chunkName]
                if (chunk.fileName && chunk.fileName.endsWith('.js')) {
                  chunk.code = chunk.code.replace(/(from|import\()(\s*['"])(\.\.?\/)/g, (all, $1, $2, $3) => {
                    return all.replace($3, new URL($3, basePath))
                  })
                  const fullPath = join(options.dir, chunk.fileName)
                  writeFileSync(fullPath, chunk.code)
                }
              }
            }
          },
        }
      })(),
      AutoImport({
        imports: ['vue', 'vue-router', 'vuex'],
        dirs: ['src/api/**'],
        resolvers: [ElementPlusResolver(), IconsResolver({ prefix: 'Icon' })],
        dts: 'src/auto-import.d.ts',
      }),
      Components({
        resolvers: [
          ElementPlusResolver(),
          IconsResolver({
            enabledCollections: ['ep'], //    重点     <el-icon :size="20"><i-ep-Document /><i-ep-document /></el-icon> 一这种格式编写
          }),
        ],
        dts: 'src/components.d.ts', // 路径
      }),
      Icons({ autoInstall: true }),
    ],
    server: {
      https: true,
      // https: {
      //   cert: fs.readFileSync(path.join(__dirname, 'keys/cert.crt')),
      //   key: fs.readFileSync(path.join(__dirname, 'keys/cert.key')),
      // },
      // host: 'mp-t.mallcoo.cn',
      host: 'f.mp-t.mallcoo.cn',
      port: 8080,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        '^/api/gift/': {
          // target: 'http://localhost:5110',
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
          // rewrite: (path) => path.replace(/^\/api\/gift/, '')
        },
        '^/api': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
        },
        ...localProxy,
      },
    },
    // ******项目构建配置******
    build: {
      target: 'modules', //设置最终构建的浏览器兼容目标  //es2015(编译成es5) | modules
      outDir: 'dist', // 构建得包名  默认：dist
      assetsDir: 'assets', // 静态资源得存放路径文件名  assets
      sourcemap: false, //构建后是否生成 source map 文件
      minify: 'esbuild', // 项目压缩 :boolean | 'terser' | 'esbuild'
      chunkSizeWarningLimit: 1000, //chunk 大小警告的限制（以 kbs 为单位）默认：500
      cssTarget: 'chrome61', //防止 vite 将 rgba() 颜色转化为 #RGBA 十六进制符号的形式  (要兼容的场景是安卓微信中的 webview 时,它不支持 CSS 中的 #RGBA 十六进制颜色符号)
      commonjsOptions: {
        transformMixedEsModules: true,
      },
    },
  }
}
