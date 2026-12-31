import { defineConfig, loadEnv } from 'vite';
import vue from '@vitejs/plugin-vue';
import path from 'path';
import AutoImport from 'unplugin-auto-import/vite';
import Components from 'unplugin-vue-components/vite';
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers';
import { terser } from 'rollup-plugin-terser';

const pathSrc = path.resolve(__dirname, 'src');

// https://vitejs.dev/config/
// @ts-ignore
export default ({ mode }) => {
  const env = loadEnv(mode, process.cwd());
  return defineConfig({
    base: env.VITE_APP_PUBLIC_PATH,
    plugins: [
      vue(),
      AutoImport({
        imports: ['vue', 'vue-router'],
        dts: 'src/types/auto-import.d.ts',
        resolvers: [
          ElementPlusResolver({
            importStyle: 'sass',
            directives: true,
          }),
        ],
      }),
      Components({
        // allow auto load markdown components under `./src/components/`
        extensions: ['vue'],
        // allow auto import and register components used in markdown
        include: [/\.vue$/, /\.vue\?vue/],
        resolvers: [
          ElementPlusResolver({
            importStyle: 'sass',
            directives: true,
          }),
        ],
        dts: 'src/types/auto-components.d.ts',
      }),
    ],
    resolve: {
      alias: {
        '@/': `${pathSrc}/`,
      },
    },
    server: {
      proxy: {
        '/admin': {
          target: env.VITE_APP_PROXY_URL,
          changeOrigin: true,
        },
      },
    },
    css: {
      preprocessorOptions: {
        scss: {
          additionalData: '@use "@/assets/style/variable.scss" as *;',
        },
      },
    },
    build: {
      minify: false,
      rollupOptions: {
        plugins: [
          terser({
            format: {
              comments: false,
            },
          }),
        ],
      },
    },
  });
};
