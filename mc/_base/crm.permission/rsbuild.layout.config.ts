import { defineConfig } from '@rsbuild/core';
import { pluginVue } from '@rsbuild/plugin-vue';
import path from 'node:path';

const layoutRoot = path.resolve(__dirname, '../base_component');

/**
 * 在 crm.permission 工作区内构建 mp-layout（避开 sandbox 无法写 base_component/dist）。
 * 产物：public/mp-layout/index.js
 */
export default defineConfig({
  source: {
    entry: {
      index: path.join(layoutRoot, 'src/wc/index.ts'),
    },
    alias: {
      '@': path.join(layoutRoot, 'src'),
    },
  },
  output: {
    injectStyles: true,
    filename: { js: 'index.js' },
    distPath: {
      root: path.resolve(__dirname, 'public/mp-layout'),
      js: '',
    },
    assetPrefix: '/',
    // 不清空整个 public
    cleanDistPath: true,
  },
  performance: {
    chunkSplit: { strategy: 'all-in-one' },
  },
  tools: {
    rspack: {
      output: {
        library: {
          name: 'MpLayout',
          type: 'umd',
          export: 'default',
        },
        uniqueName: 'mpLayout',
      },
      resolve: {
        modules: [
          path.join(layoutRoot, 'node_modules'),
          'node_modules',
        ],
      },
    },
  },
  plugins: [pluginVue()],
  html: false,
});
