import { fileURLToPath, URL } from 'node:url'
import { createHtmlPlugin } from 'vite-plugin-html'
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import IconsResolver from 'unplugin-icons/resolver'
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import Icons from 'unplugin-icons/vite'
import { ConfigEnv, defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import basicSsl from '@vitejs/plugin-basic-ssl'

export default defineConfig(({ mode }: ConfigEnv) => {
  const env = loadEnv(mode, __dirname)
  const IS_DEV = env.VITE_APP_PACKAGE_ENV !== 'production'
  console.log('env.VITE_APP_MPRES',env.VITE_APP_MPRES);
  
  return {
    base: '/a/shopping/',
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
      Icons({ autoInstall: true }),
      createHtmlPlugin({
      inject: {
        data: {
          resUrl:  env.VITE_APP_MPRES,
          // imgUrl: env.VITE_APP_PIC,
        },
      },
    }),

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
          // additionalData 已移除，因为 @/styles/index.scss 只包含普通样式而非变量/mixin
          // 如需全局注入变量，请在此配置变量文件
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
      host: 'f.mp-t.mallcoo.cn',
      port: 8080,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        // 本地开发环境通过代理实现跨域，生产环境使用 nginx 转发
       
        '^/mp/layout/': {
          target: `${env.VITE_APP_MPRES}`,
          changeOrigin: true,
          // rewrite: (path) => path.replace(/^\/aapi/, ''),
        },
        '^/src/': {
          target: `http://localhost:4399`,
          changeOrigin: true,
          // rewrite: (path) => path.replace(/^\/layout/, ''),
        },
        // '/shoppingapi/': {
        //   target:`${env.VITE_shopping}`,// 'https://mp-t.mallcoo.cn/', // 后端服务实际地址
        //   changeOrigin: true, //开启代理
        //   rewrite: (path) => path.replace(/^\/shoppingapi/, ''),
        // },
         '^/api/': {
          target: `${env.VITE_local}`,
          changeOrigin: true,
        },
         
      },
    },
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
})
