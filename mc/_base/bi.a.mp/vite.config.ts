import { fileURLToPath, URL } from 'node:url'

import { ConfigEnv, defineConfig, loadEnv } from 'vite'
import { createHtmlPlugin } from 'vite-plugin-html'
import vue from '@vitejs/plugin-vue'

export default defineConfig(({ mode }: ConfigEnv) => {
  const env = loadEnv(mode, __dirname)
  return {
    plugins: [
      vue(),
      createHtmlPlugin({
        inject: {
          data: {
            jsversion: Date.now(),
            i1Path: env.VITE_APP_PIC_ROOT,
          },
        },
      }),
    ],
    base: '/a/bi/', //生产环境路径
    server: {
      host: 'f.mp-cdp-t.mallcoo.cn',
      port: 3001,
      open: true, //自动打开
      proxy: {
        // 本地开发环境通过代理实现跨域，生产环境使用 nginx 转发
        '^/biapi': {
          target: 'http://mp-cdp-t.mallcoo.cn/api/bi/api/',
          changeOrigin: true, //开启代理
          rewrite: (path) => path.replace(/^\/biapi/, ''),
        },
        '^/api_bim': {
          target: 'http://mp-cdp-t.mallcoo.cn/api/bim/',
          changeOrigin: true, //开启代理
          rewrite: (path) => path.replace(/^\/api_bim/, ''),
        },
        '^/api': {
          target: 'http://mp-cdp-t.mallcoo.cn/',
          changeOrigin: true,
        },
      },
    },
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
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
    },
    css: {
      preprocessorOptions: {
        // 导入scss预编译程序
        scss: {
          additionalData: `@use "@/assets/style/_theme.scss" as *;`,
        },
      },
    },
  }
})
