/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */

import { getBuildTime } from './build/config/index';
import { setupVitePlugin } from './build/plugins/index';
import { defineConfig, loadEnv } from 'vite';

import { MenuIdentify } from './src/constant/index';

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  // 加载环境变量
  // const env = loadEnv(mode, process.cwd(), '');
  const env = loadEnv(mode, __dirname);
  const IS_DEV = env.VITE_APP_PACKAGE_ENV !== 'production';

  return {
    base: MenuIdentify,
    plugins: setupVitePlugin(getBuildTime(), mode),
    server: {
      https: true,
      open: true,
      host: 'f.mp-t.mallcoo.cn',
      proxy: {
        '/a/basic/': {
          target: env.VITE_APP_LOCAL,
          changeOrigin: true,
        },
        '/api/pmsn/': {
          target: env.VITE_APP_LOCAL,
          changeOrigin: true,
        },
        '/api/': {
          target: env.VITE_APP_LOCAL,
          changeOrigin: true,
        },
        '/res1/': {
          target: env.VITE_APP_MPRES,
          changeOrigin: true,
          rewrite(path) {
            // 假设后端接口前缀是 /api
            return path.replace(/^\/res1\//, env.VITE_APP_MPRES);
          },
        },
      },
    },
    resolve: {
      alias: {
        '@': '/src',
        '@r': '/src/router',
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
      // rollupOptions: {
      //   output: {
      //     manualChunks: {
      //       elementPlus: ['element-plus'],
      //     },
      //   },
      // },
    },
  };
});
