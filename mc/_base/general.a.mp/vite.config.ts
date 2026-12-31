import type { UserConfig, ConfigEnv } from 'vite'
import { loadEnv } from 'vite'
import { createHtmlPlugin } from 'vite-plugin-html'
import { fileURLToPath, URL } from 'node:url'
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import IconsResolver from 'unplugin-icons/resolver'
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import Icons from 'unplugin-icons/vite'
import vue from '@vitejs/plugin-vue'

import basicSsl from '@vitejs/plugin-basic-ssl'

// https://vitejs.dev/config/
export default ({ command, mode }: ConfigEnv): UserConfig => {
  const env = loadEnv(mode, process.cwd())
  const IS_DEV = env.VITE_APP_PACKAGE_ENV !== 'production'
  console.log('dddddd', IS_DEV,env.VITE_local)
  return {
    base: `/a/general/`,
    plugins: [
      vue({
        template: {
          compilerOptions: {
            isCustomElement: (tag) => tag.startsWith('svg-icon'),
          },
        },
      }),
      basicSsl(),
      createHtmlPlugin({
        inject: {
          data: {
            title: 'Vue3.x',
            jsversion: Date.now(),
            icoUrl: env.VITE_pic + '/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico',
            resUrl: env.VITE_APP_RESOURCE_PATH,
          },
        },
      }),
      AutoImport({
        imports: ['vue', 'vue-router', 'vuex'],
        dirs: ['src/api/**', 'src/store/**', 'src/utils/**'],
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
    resolve: {
      //设置别名
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    server: {
      https: true,
      host:'f.mp-t.mallcoo.cn',
      port: 8081,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        '^/api': {
          target: `${env.VITE_local}/`,
          changeOrigin: true,
        },
      },
    },
    // css: {
    //   devSourcemap: IS_DEV,
    //   preprocessorOptions: {
    //     scss: {
    //       additionalData: '@use "@/styles/index.scss" as *;',
    //     },
    //   },
    // },
    // ******项目构建配置******
    build: {
      target: 'modules', //设置最终构建的浏览器兼容目标  //es2015(编译成es5) | modules
      outDir: 'dist', // 构建得包名  默认：dist
      assetsDir: 'assets', // 静态资源得存放路径文件名  assets
      sourcemap: IS_DEV, //构建后是否生成 source map 文件
      minify: 'esbuild', // 项目压缩 :boolean | 'terser' | 'esbuild'
      chunkSizeWarningLimit: 1000, //chunk 大小警告的限制（以 kbs 为单位）默认：500
      cssTarget: 'chrome61', //防止 vite 将 rgba() 颜色转化为 #RGBA 十六进制符号的形式  (要兼容的场景是安卓微信中的 webview 时,它不支持 CSS 中的 #RGBA 十六进制颜色符号)
    },
  }
}
