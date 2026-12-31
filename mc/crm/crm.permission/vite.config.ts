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
import vueJsx from '@vitejs/plugin-vue-jsx';

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  // 加载环境变量
  // const env = loadEnv(mode, process.cwd(), '');

  const env = loadEnv(mode, __dirname);
  // const IS_DEV = env.VITE_APP_PACKAGE_ENV !== 'production';

  return {
    base: '/a/permission/',
    plugins: [
      vue({
        template: {
          compilerOptions: {
            // mp-layout 为 Web Component，避免被当成 Vue 组件解析
            isCustomElement: (tag) => tag === 'mp-layout',
          },
        },
      }),
      vueJsx(),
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
          remoteApp: `${env.VITE_APP_REMOTE_URL}js/remoteEntry.js`,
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
        '/api/pmsn/organization': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        '/api/pmsn/account': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        '/api/pmsn/app': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        '/api/pmsn/project': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        // '/api/pmsn': {
        //   target: 'https://mp-t.mallcoo.cn/',
        //   changeOrigin: true,
        // },
        '/api/pmsn': {
          target: 'https://paascrm.mallcoo.cn/',
          changeOrigin: true,
        },
        '^/a/base': {
          target: 'https://paascrm.mallcoo.cn',
          changeOrigin: true,
        }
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
      target: 'esnext', // 支持顶级 await
      assetsDir: 'js', // 设置模块联邦插件的输出目录为 js
      rollupOptions: {
        output: {
          // 分包配置
          // manualChunks: {
          //   // 将第三方库分包
          //   vendor: ['vue', 'vue-router', 'element-plus'],
          //   // 将项目公共代码分包
          //   // common: ['@/utils/index', '@/hooks/index'],
          // },
          // 配置输出目录结构
          chunkFileNames: 'js/[name]-[hash].js',
          entryFileNames: 'js/[name]-[hash].js',
          assetFileNames: assetInfo => {
            console.log('assetInfo.nam', assetInfo.name);

            if (assetInfo.name?.endsWith('.css')) {
              return 'css/[name]-[hash][extname]';
            }
            return 'js/[name]-[hash][extname]';
          },
        },
      },
    },
  };
});
