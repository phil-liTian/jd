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
  return {
    base: '/a/paas-custom',
    plugins: [
      vue({
        template: {
          compilerOptions: {
            // 将 mp-layout 视为自定义元素（Web Component），避免 Vue 解析告警
            isCustomElement: (tag) => tag === 'mp-layout',
          },
        },
      }),
      createHtmlPlugin({
        inject: {
          data: {
            title: '',
            jsversion: Date.now(),
            resUrl: env.VITE_RESOURCE_PATH,
            picUrl: env.VITE_pic,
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
        include: [/\.vue$/, /\.vue\?vue/],
        resolvers: [
          ElementPlusResolver(),
          IconsResolver({
            enabledCollections: ['ep'], //    重点     <el-icon :size="20"><i-ep-Document /><i-ep-document /></el-icon> 一这种格式编写
          }),
        ],
        dts: true, // 路径
      }),
      Icons({ autoInstall: true }),
    ],
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    server: {
      hmr: true,
      https: true,
      host: 'f.mp-t.mallcoo.cn',
      port: 8821,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        '^/api/paas-custom/': {
          target: `http://localhost:8080/`, //`${env.VITE_local}/`,
          rewrite: (path) => path.replace(/^\/api\/paas-custom/, ''),
          changeOrigin: true,
        },
        '/api/paas-custom': {
          target: `https://mp-t.mallcoo.cn`, //`${env.VITE_local}/`,
          changeOrigin: true,
        },
        '/api/pmsn': {
          target: `https://mp-t.mallcoo.cn`, //`${env.VITE_local}/`,
          changeOrigin: true,
        },
        '/api/pms': {
          target: `https://mp-t.mallcoo.cn`, //`${env.VITE_local}/`,
          changeOrigin: true,
        },
        '/api/sysapi': {
          target: `https://mp-t.mallcoo.cn`, //`${env.VITE_local}/`,
          rewrite: (path) => path.replace('/sysapi', ''),
          changeOrigin: true,
        },
        '/sysapi': {
          target: `https://mp-t.mallcoo.cn`, //`${env.VITE_local}/`,
          rewrite: (path) => path.replace('/sysapi', ''),
          changeOrigin: true,
        },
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
  }
})
