import { UserConfig, loadEnv, ConfigEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import path, { join } from 'path'
import fs, { writeFileSync } from 'fs'
import { createHtmlPlugin } from 'vite-plugin-html'
import { fileURLToPath, URL } from 'node:url'
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import NutUIResolver from '@nutui/nutui/dist/resolver'
import { VantResolver } from '@vant/auto-import-resolver'
import basicSsl from '@vitejs/plugin-basic-ssl'
import esbuild from 'rollup-plugin-esbuild'
// import SgmWebVitePlugin from '@jd/sgm-web/vite'
// https://vitejs.dev/config/
export default ({ command, mode }: ConfigEnv): UserConfig => {
  const env = loadEnv(mode, process.cwd())
  const IS_DEV = env.VITE_USER_NODE_ENV !== 'production'
  return {
    base: `/m/butler/`,
    resolve: {
      //设置别名
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    plugins: [
      vue(),
      basicSsl(),
      // SgmWebVitePlugin({
      //   sid: '4dd23fdd4b8b465081ae4e59262f83b9',
      //   pid: '9HwAEg@oXCko0z9sNhw6sEp',
      //   options: {
      //     isRemote: env.VITE_USER_NODE_ENV === 'production',
      //     include: ['index.html'],
      //   },
      // }),
      createHtmlPlugin({
        inject: {
          data: {
            title: 'Vue3.x',
            jsversion: Date.now(),
          },
        },
      }),
      AutoImport({
        imports: ['vue', 'vue-router'],
        dirs: ['src/api/**', 'src/store/**', 'src/utils/**'],
        resolvers: [VantResolver()],
        dts: 'src/auto-import.d.ts',
      }),
      Components({
        resolvers: [NutUIResolver(), VantResolver()],
        dts: 'src/components.d.ts', // 路径
      }),
      esbuild({
        target: 'chrome64',
        loaders: {
          '.vue': 'js',
          '.ts': 'js',
        },
      }),
    ],
    server: {
      https: true,
      host: 'f.mp-t.mallcoo.cn',
      port: 8081,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        '^/a/coupon/': {
          target: 'https://mp-t.mallcoo.cn/',
          changeOrigin: true,
        },

        '^/api/': {
          target: 'https://mp-t.mallcoo.cn/',
          changeOrigin: true,
        },
      },
    },
    css: {
      devSourcemap: IS_DEV,
      preprocessorOptions: {
        scss: {
          additionalData: '@use "@/styles/index.scss" as *;@import "@nutui/nutui/dist/styles/variables.scss";',
        },
      },
    },
    // ******项目构建配置******
    build: {
      // target: 'modules', //设置最终构建的浏览器兼容目标  //es2015(编译成es5) | modules
      outDir: 'dist', // 构建得包名  默认：dist
      assetsDir: 'assets', // 静态资源得存放路径文件名  assets
      sourcemap: false, //构建后是否生成 source map 文件
      // minify: 'esbuild', // 项目压缩 :boolean | 'terser' | 'esbuild'
      chunkSizeWarningLimit: 1000, //chunk 大小警告的限制（以 kbs 为单位）默认：500
      cssTarget: 'chrome61', //防止 vite 将 rgba() 颜色转化为 #RGBA 十六进制符号的形式  (要兼容的场景是安卓微信中的 webview 时,它不支持 CSS 中的 #RGBA 十六进制颜色符号)
      minify: 'terser',
      target: ['edge90', 'chrome90', 'firefox90', 'safari15'], // 适配低版本浏览器
    },
  }
}
