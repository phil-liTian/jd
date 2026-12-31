import { defineConfig, loadEnv } from 'vite';

// 导入插件
import { injectPublicPathPlugin } from './plugins/inject-public-path.js';
import { apiIndexGenPlugin } from './plugins/api-index-gen.js';
import { nunjucksCompilePlugin } from './plugins/nunjucks-compile.js';
import { apiProxyPlugin } from './plugins/api-proxy.js';

// 定义 sitePath 常量
const sitePath = '/a/liteapp/';

// 主配置导出
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');

  return {
    base: sitePath,
    build: {
      emptyOutDir: false, // 不清空输出目录，让 nunjucks 插件管理
      rollupOptions: {
        output: {
          assetFileNames: 'assets/[ext]/[name].[ext]'
        }
      }
    },
    server: {
      port: 3000,
      host: '0.0.0.0'
    },
    plugins: [
      injectPublicPathPlugin(sitePath),
      apiIndexGenPlugin(),
      nunjucksCompilePlugin(sitePath),
      apiProxyPlugin(sitePath)
    ]
  };
});