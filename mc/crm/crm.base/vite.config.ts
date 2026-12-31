/*
 * @Author: phil
 * @Date: 2025-10-15 13:52:10
 */
import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import vueJsx from '@vitejs/plugin-vue-jsx';
import federation from '@phil/vite-plugin-federation';
import { viteMockServe } from 'vite-plugin-mock';
import basicSsl from '@vitejs/plugin-basic-ssl'
import path from 'path';
import { jdRichTextStatic } from './vite.jd-richText-static';

// https://vite.dev/config/
export default defineConfig({
  base: '/a/base/',
  plugins: [
    basicSsl(),
    vue(),
    vueJsx(),
    viteMockServe({
      mockPath: 'mock',
      localEnabled: true,
    }),
    federation({
      name: 'crm-base',
      filename: 'remoteEntry.js',
      exposes: {
        './JDHttp': './src/http/index',
        './JDTable': './src/components/jd-table/index.ts',
        './JDForm': './src/components/jd-form/index.ts',
        './JDButton': './src/components/jd-button/BasicButton.vue',
        './JDModal': './src/components/jd-modal/index.ts',
        './JDPage': './src/components/jd-page/BasicPage.vue',
        './JDMenu': './src/components/jd-menu/NavigationMenu.vue',
        './JDHooks': './src/hooks/index.ts',
        './MpLayout': './src/components/mp-layout/default/index.vue',
        './JDUtils': './src/utils/index.ts',
        './JDRichText': './src/components/jd-business/jd-richText/jd-richText.vue',
        './JDCropper': './src/components/jd-business/jd-cropper/jd-cropper.vue',
        './JDEnums': './src/enums/index.ts',
        './JDProjectSelector': './src/components/jd-business/jd-project-selector/jd-project-selector.vue',
        './JDPagination': './src/components/jd-business/jd-pagination/index.ts'
      },
      cssDir: 'css',
      shared: {
        vue: {
          singleton: true,
          requiredVersion: '^3.5.17',
          import: true,
        },
        'element-plus': {
          singleton: true,
          requiredVersion: '^2.11.4',
          import: true,
        },
        'vue-router': {
          singleton: true,
          requiredVersion: '^4.6.0',
          import: true,
        },
      } as any,
    }),
    jdRichTextStatic(),
  ],
  server: {
    port: 8008,
    proxy: {
      '/api/pmsn': {
        target: 'https://mp-base.mallcoo.net/',
        changeOrigin: true,
      },
      '/api/customer': {
        target: 'https://midendpub.mallcoo.cn',
        changeOrigin: true,
      },

      '/api': {
        target: 'https://midendpub.mallcoo.cn',
        changeOrigin: true,
      },
      // '/api': {
      //   target: 'https://mp-base.mallcoo.net',
      //   changeOrigin: true,
      // },
      
    },
  },
  build: {
    target: 'esnext', // 支持顶级 await
    assetsDir: 'js', // 设置模块联邦插件的输出目录为 js
    rollupOptions: {
      output: {
        // 分包配置
        // manualChunks: {
        //   // 将第三方库分包
        //   // vendor: ['vue', 'vue-router', 'element-plus'],
        //   // 将项目公共代码分包
        //   // common: ['@/utils/index', '@/hooks/index'],
        // },
        // 配置输出目录结构
        chunkFileNames: 'js/[name]-[hash].js',
        entryFileNames: 'js/[name]-[hash].js',
        assetFileNames: (assetInfo) => {
          // if (assetInfo.name?.endsWith('.css')) {
          //   return 'css/[name]-[hash][extname]';
          // }
          const ext = path.extname(assetInfo.name || '');
          console.log('assetInfo.name', assetInfo.name);
          
          // 3. 确保CSS输出到css文件夹，并生成带base的绝对路径
          if (['.css', '.less', '.scss'].includes(ext)) {
            return 'css/[name]-[hash][extname]';
          }
          return 'js/[name]-[hash][extname]';
        },
      },
    },
  },
  resolve: {
    alias: {
      '@': '/src',
      '@c': '/src/components/',
      '@hooks': '/src/hooks/',
      '@utils': '/src/utils/',
      '@api': '/src/api/',
    },
  },
});


