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
    base: '/a/ims',
    plugins: [
      vue(),
      createHtmlPlugin({
        inject: {
          data: {
            title: '',
            jsversion: Date.now(),
            mpresPath: env.VITE_mpres,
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
        directoryAsNamespace: true, // 允许子目录作为组件的命名空间前缀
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
      port: 8080,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        '^/api': {
          target: env.VITE_local, // 后端服务实际地址
          changeOrigin: true, //开启代理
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
            //  css样式文件
            if (assetsInfo.name.endsWith('.css')) {
              return 'css/[name]-[hash].css'
            }
            //  字体文件
            const fontExts = ['.ttf', '.otf', '.woff', '.woff2', '.eot']
            if (fontExts.some((ext) => assetsInfo.name.endsWith(ext))) {
              return 'font/[name]-[hash].[ext]'
            }
            //  图片文件
            const imgExts = ['.png', '.jpg', '.jpeg', '.webp', '.gif', '.svg', '.icon']
            if (imgExts.some((ext) => assetsInfo.name.endsWith(ext))) {
              return 'img/[name]-[hash].[ext]'
            }
            //  视频文件
            const videoExts = ['.mp4', '.avi', '.wmv', '.ram', '.mpg', 'mpeg']
            if (videoExts.some((ext) => assetsInfo.name.endsWith(ext))) {
              return 'video/[name]-[hash].[ext]'
            }
            //  其它文件
            return 'assets/[name]-[hash].[ext]'
          },
        },
      },
    },
    esbuild: {
      charset: 'ascii', // 修复iconfont打包后乱码
      drop: mode === 'production' ? ['console', 'debugger'] : [], // 去除生产环境控制台信息
    },
  }
})
