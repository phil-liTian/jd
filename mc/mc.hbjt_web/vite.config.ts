import { fileURLToPath, URL } from 'node:url'
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import IconsResolver from 'unplugin-icons/resolver'
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import Icons from 'unplugin-icons/vite'
import { ConfigEnv, defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import basicSsl from '@vitejs/plugin-basic-ssl'
import { createHtmlPlugin } from 'vite-plugin-html'
export default defineConfig(({ mode }: ConfigEnv) => {
  const env = loadEnv(mode, __dirname)

  const IS_DEV = env.VITE_APP_PACKAGE_ENV !== 'production'
  // /hbcia/hbci/  /a/hbci
  return {
    base: `/hbcia/hbci/`,
    plugins: [
      vue({
        template: {
          compilerOptions: {
            isCustomElement: (tag) => tag.startsWith('svg-icon'),
          },
        },
      }),
      basicSsl(),
      AutoImport({
        imports: ['vue', 'vue-router', 'vuex'],
        dirs: ['src/api/**', 'src/utils/**'],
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
      createHtmlPlugin({
        inject: {
          data: {
            jsversion: Date.now(),
            imageIco: env.VITE_pic,
          },
        },
      }),
      Icons({ autoInstall: true }),
    ],
    css: {
      postcss: {
        plugins: [
          // autoprefixer({
          //   // 指定目标浏览器
          //   overrideBrowserslist: ['> 1%', 'last 2 versions'],
          // }),
        ],
      },
      preprocessorOptions: {
        scss: {
          additionalData: `@use "@/styles/index.scss" as *;`, // 全局注入变量文件
        },
      },
    },
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    server: {
      hmr: true,
      https: true,
      // host: 'f.mp.chudy.cn',
      host: 'f.mp-t.mallcoo.cn',
      port: 8080,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        // 本地开发环境通过代理实现跨域，生产环境使用 nginx 转发
        // '^/api/': {
        //   target: `${env.VITE_local}`, // 'https://mp.mallcoo.cn/', // 后端服务实际地址
        //   changeOrigin: true, // 开启代理
        //   rewrite: (path) => path.replace(/^\/api/, ''),
        // },
        // '^/api/': {
        //   target: 'http://localhost:80/', // `${env.VITE_local}/`,
        //   changeOrigin: true,
        // },
        '^/api': {
          target: 'https://mp-t.mallcoo.cn/', // 后端服务实际地址
          // target: 'https://mp.chudy.cn',
          changeOrigin: true, // 开启代理
        },
        '^/a/coupon': {
          // target: 'https://mp-t.mallcoo.cn/', // 后端服务实际地址
          target: 'https://mp.chudy.cn',
          changeOrigin: true, // 开启代理
        },
        '^/hbciapi': {
          target: 'https://mp-t.mallcoo.cn/', // 后端服务实际地址
          // target: 'https://mp.chudy.cn',
          changeOrigin: true, // 开启代理
        },
        // '^/api': {
        //   target: 'https://mp-t.mallcoo.cn/', // 后端服务实际地址
        //   changeOrigin: true, // 开启代理
        // },
        '^/tlbs': {
          target: 'https://apis.map.qq.com', // 后端服务实际地址
          changeOrigin: true, // 开启代理
          rewrite: (path) => path.replace(/^\/tlbs/, ''),
        },
      },
    },
    // ******项目构建配置******
    build: {
      target: 'modules', // 设置最终构建的浏览器兼容目标  //es2015(编译成es5) | modules
      outDir: 'dist', // 构建得包名  默认：dist
      assetsDir: 'assets', // 静态资源得存放路径文件名  assets
      sourcemap: IS_DEV, // 构建后是否生成 source map 文件
      minify: 'esbuild' as const, // 项目压缩 :boolean | 'terser' | 'esbuild'
      chunkSizeWarningLimit: 1000, // chunk 大小警告的限制（以 kbs 为单位）默认：500
      cssTarget: 'chrome61', // 防止 vite 将 rgba() 颜色转化为 #RGBA 十六进制符号的形式  (要兼容的场景是安卓微信中的 webview 时,它不支持 CSS 中的 #RGBA 十六进制颜色符号)
    },
  }
})
