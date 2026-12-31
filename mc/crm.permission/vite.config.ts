/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { defineConfig, loadEnv } from 'vite';
import vue from '@vitejs/plugin-vue';
import federation from '@originjs/vite-plugin-federation';
import { viteMockServe } from 'vite-plugin-mock';
import AutoImport from 'unplugin-auto-import/vite';
import Components from 'unplugin-vue-components/vite';
import IconsResolver from 'unplugin-icons/resolver';
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers';
import Icons from 'unplugin-icons/vite';

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  // 加载环境变量
  // const env = loadEnv(mode, process.cwd(), '');

  const env = loadEnv(mode, __dirname);
  const IS_DEV = env.VITE_APP_PACKAGE_ENV !== 'production';

  return {
    base: '/a/permission/',
    plugins: [
      vue(),
      viteMockServe({
        mockPath: 'mock',
        enable: mode === 'development',
      }),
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
      federation({
        name: 'meta-app',
        remotes: {
          remoteApp: `${env.VITE_APP_REMOTE_URL}assets/remoteEntry.js`,
        },
        shared: {
          vue: {
            // This is an invalid configuration, because the generate attribute is not supported on the host side
            // generate: false,
            modulePreload: true,
            requiredVersion: '^3.5.17',
            import: true,
          },
          'element-plus': {
            // generate: false,
            modulePreload: true,
            requiredVersion: '^2.11.4',
            import: true,
          },
          'vue-router': {
            // generate: false,
            modulePreload: true,
            requiredVersion: '^4.6.0',
            import: true,
          },
        },
      }),
    ],

    server: {
      open: true,
      proxy: {
        '/api/pmsn/role': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        '/api/pmsn/tableStructure': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        '/api/pmsn/roleDataPermission': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        '/api/pmsn': {
          target: 'https://mp-t.mallcoo.cn/',
          changeOrigin: true,
        },
      },
    },

    resolve: {
      alias: {
        '@': '/src',
        '@r': '/src/router',
        '@c': '/src/components',
        '@s': '/src/store',
        '@a': '/src/apis',
        '@u': '/src/utils',
      },
    },

    // ******项目构建配置******
    build: {
      outDir: 'dist', // 构建得包名  默认：dist
      assetsDir: 'assets', // 静态资源得存放路径文件名  assets
      sourcemap: IS_DEV, //构建后是否生成 source map 文件
      minify: 'esbuild', // 项目压缩 :boolean | 'terser' | 'esbuild'
      chunkSizeWarningLimit: 1000, //chunk 大小警告的限制（以 kbs 为单位）默认：500
      cssTarget: 'chrome61', //防止 vite 将 rgba() 颜色转化为 #RGBA 十六进制符号的形式  (要兼容的场景是安卓微信中的 webview 时,它不支持 CSS 中的 #RGBA 十六进制颜色符号)
    },
  };
});
