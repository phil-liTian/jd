/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import federation from '@originjs/vite-plugin-federation';
import { viteMockServe } from 'vite-plugin-mock';

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  // 加载环境变量
  // const env = loadEnv(mode, process.cwd(), '');

  return {
    plugins: [
      vue(),
      viteMockServe({
        mockPath: 'mock',
        enable: mode === 'development',
      }),
      federation({
        name: 'meta-app',
        remotes: {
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
