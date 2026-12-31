/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { defineConfig, loadEnv } from 'vite';
import VueRouter from 'unplugin-vue-router/vite';
import vue from '@vitejs/plugin-vue';
import federation from '@originjs/vite-plugin-federation';
import { viteMockServe } from 'vite-plugin-mock';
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
    base: '/a/demo',
    plugins: [
      htmlInjectPlugin({
        jsversion: Date.now(),
        resUrl: env.VITE_RESOURCE_PATH,
      }),
      VueRouter({
        routesFolder: [{ src: 'src/views', path: '' }],
        dts: true,
        importMode: 'async',
      }),
      vue(),
      viteMockServe({
        mockPath: 'mock',
        enable: mode === 'development',
      }),
      federation({
        name: 'meta-app',
        remotes: {
          // remoteApp: 'https://paascrm.mallcoo.cn/a/base/js/remoteEntry.js',
          remoteApp: 'http://localhost:4173/a/base/js/remoteEntry.js',
        },
        shared: {
          vue: {
            // This is an invalid configuration, because the generate attribute is not supported on the host side
            generate: false,
            modulePreload: true,
          },
          'element-plus': {
            generate: false,
            modulePreload: true,
          },
        },
      }),
    ],
    server: {
      open: true,
      port: 4173,
      proxy: {
        '/a/base': {
          target: 'https://paascrm.mallcoo.cn',
          changeOrigin: true,
          secure: false,
        },
        '/api/pmsn': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
          secure: false,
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
