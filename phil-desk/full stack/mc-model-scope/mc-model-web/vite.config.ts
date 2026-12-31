/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { defineConfig, loadEnv } from 'vite';
import VueRouter from 'unplugin-vue-router/vite';
import vue from '@vitejs/plugin-vue';
import federation from '@originjs/vite-plugin-federation';
import { viteMockServe } from 'vite-plugin-mock';
import AutoImport from 'unplugin-auto-import/vite';
import Components from 'unplugin-vue-components/vite';
import Icons from 'unplugin-icons/vite';
import IconsResolver from 'unplugin-icons/resolver';
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers';
import basicSsl from '@vitejs/plugin-basic-ssl';
import type { Plugin } from 'vite';

// 内联 HTML 模板变量注入插件（替代 vite-plugin-html，无需额外安装）
function htmlInjectPlugin(vars: Record<string, string | number>): Plugin {
  return {
    name: 'html-inject',
    transformIndexHtml(html) {
      return html.replace(/<%=\s*(\w+)\s*%>/g, (_, key) => String(vars[key] ?? ''));
    },
  };
}

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');

  return {
    base: '/a/modelscope',
    plugins: [
      htmlInjectPlugin({
        jsversion: Date.now(),
        resUrl: env.VITE_RESOURCE_PATH,
      }),
      basicSsl(),
      VueRouter({
        routesFolder: [{ src: 'src/views', path: '' }],
        dts: true,
        importMode: 'async',
      }),
      vue(),
      // 自动引入：vue / vue-router 组合式 API + element-plus API（ElMessage 等）+ src/apis + src/utils 命名导出
      AutoImport({
        imports: ['vue', 'vue-router'],
        dirs: ['src/apis', 'src/utils'],
        dirsScanOptions: {
          // 递归扫描子目录，排除测试文件
          filePatterns: ['**/*.{ts,tsx}'],
          fileFilter: file =>
            !/[\\/]__tests__[\\/]/.test(file) && !/\.spec\./.test(file) && !/\.test\./.test(file),
        },
        resolvers: [ElementPlusResolver({ importStyle: false })],
        dts: 'src/types/auto-imports.d.ts',
        // 生成 ESLint 全局变量声明，避免 no-undef 误报自动引入的标识符
        eslintrc: {
          enabled: true,
          filepath: './.eslintrc-auto-import.json',
        },
      }),
      // 自动注册组件：element-plus 组件 + unplugin-icons（<i-ep-xxx />）+ src/components 本地组件
      Components({
        dirs: ['src/components'],
        resolvers: [ElementPlusResolver({ importStyle: false }), IconsResolver({ prefix: 'i' })],
        dts: 'src/types/components.d.ts',
      }),
      Icons({ compiler: 'vue3' }),
      viteMockServe({
        mockPath: 'mock',
        enable: false,
      }),
      federation({
        name: 'meta-app',
        remotes: {
          // 开发走 Vite 同源代理，避免跨域加载 remoteEntry 导致白屏
          // 生产仍指向基座绝对地址
          remoteApp:
            mode === 'development'
              ? '/a/basic/js/remoteEntry.js'
              : 'https://mp-t.mallcoo.cn/a/basic/js/remoteEntry.js',
        },
        shared: {
          vue: {
            // This is an invalid configuration, because the generate attribute is not supported on the host side
            modulePreload: true,
          },
          'element-plus': {
            modulePreload: true,
          },
        },
      }),
    ],
    server: {
      hmr: true,
      host: 'f.mp-t.mallcoo.cn',
      port: 8888,
      headers: {
        // 设置本地开发服务支持接受跨域请求
        'Access-Control-Allow-Origin': '*',
      },
      proxy: {
        '/a/base': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
          secure: false,
        },
        '/a/basic': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
          secure: false,
        },
        '/api/pmsn': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
          secure: false,
        },
        '/api/modelengine':
          mode === 'development'
            ? {
                // target: 'http://localhost:8081',
                // changeOrigin: true,
                // rewrite: path => path.replace(/^\/api\/modelengine/, ''),
                target: 'https://mp-t.mallcoo.cn',
                changeOrigin: true,
                // target: 'https://mp-t.mallcoo.cn',
                // changeOrigin: true,
              }
            : {
                target: 'https://mp-t.mallcoo.cn',
                changeOrigin: true,
                secure: false,
              },
        '/model-eval': {
          target: 'http://localhost:8081',
          changeOrigin: true,
        },
      },
    },
    resolve: {
      alias: {
        '@': '/src',
        '@r': '/src/router',
        '@s': '/src/store',
        '@a': '/src/apis',
      },
    },
  };
});
