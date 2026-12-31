import { defineConfig, loadEnv } from 'vite';
import path from 'path';
import legacy from '@vitejs/plugin-legacy';
import { viteMockServe } from 'vite-plugin-mock';
import nunjucksDevPlugin from './src/plugins/nunjucks-dev-plugin';
import nunjucksBuildPlugin from './src/plugins/nunjucks-build-plugin';



export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');

  // 基础插件配置
  const basePlugins = [
    legacy({
      targets: ['defaults', 'not IE 11'],
    }),
  ];

  // 开发环境插件
  const devPlugins = mode === 'development' ? [
    nunjucksDevPlugin({}, env),
    viteMockServe({
      mockPath: 'mock',
      enable: true,
    }),
  ] : [];

   // 生产环境插件
  const buildPlugins = mode === 'production' ? [
    nunjucksBuildPlugin({
      templateDir: path.join(process.cwd(), 'src/templates'),
      outputDir: path.join(process.cwd(), 'dist'),
      env: {
        NODE_ENV: 'production',
        ...env
      }
    }),
  ] : [];
  return {
    base: '/a/mp/', // 添加基地址前缀
    plugins: [
      ...basePlugins,
      ...devPlugins,
      ...buildPlugins,
    ],
  
    optimizeDeps: {
      // 核心配置：排除 fsevents
      exclude: ['fsevents']
    },
  
    server: {
      port: 3000,
      // host: '0.0.0.0',
      open: true,
      host: 'f.mp-base.mallcoo.net',
      fs: {
        strict: false,
      },
  
      proxy: {
        '/api': {
          target: 'https://mp-base.mallcoo.net',
          changeOrigin: true,
        },
        '/a/hui-demo': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
          rewrite(url) {
            return url.replace('/a/hui-demo', '/a/hui');
          }
        },
        '/api/mp': {
          target: 'https://mp-base.mallcoo.net',
          changeOrigin: true,
          rewrite(url) {
            return url.replace('/api/mp', '');
          }
        },
        '/MallGroup': {
          target: 'https://mp-t.mallcoo.cn',
          changeOrigin: true,
        },
        '/mp/layout/': {
          // target: 'http://localhost:4399/',
          target: 'https://mpres-midend-t.mallcoo.net/',
          changeOrigin: true,
        }
      },
      // 添加静态文件服务配置
      middlewareMode: false,
    },
  
    publicDir: 'public',
  
    resolve: {
      alias: {
        '@': path.resolve(__dirname, 'src'),
        '@assets': path.resolve(__dirname, 'src/assets'),
        '@templates': path.resolve(__dirname, 'src/templates'),
      },
    },
  
    build: {
      outDir: 'dist',
      emptyOutDir: true,
      sourcemap: true,
      rollupOptions: {
        output: {
          assetFileNames: 'assets/[name].[hash][extname]',
          chunkFileNames: 'assets/[name].[hash].js',
          entryFileNames: 'assets/[name].[hash].js',
        },
      },
    },
  }
});