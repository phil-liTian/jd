import { defineConfig } from 'vitest/config';
import vue from '@vitejs/plugin-vue';
import AutoImport from 'unplugin-auto-import/vite';
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers';
import { fileURLToPath } from 'node:url';

export default defineConfig({
  plugins: [
    vue(),
    // 与 vite.config.ts 的 AutoImport 保持一致，避免删除手动 import 后单测报 undefined
    // （vitest 不走 vite.config 的插件链，必须在此镜像一份）
    AutoImport({
      imports: [
        'vue',
        'vue-router',
        {
          'element-plus': ['ElMessage', 'ElMessageBox'],
        },
      ],
      dirs: ['src/apis/**', 'src/utils/**'],
      dirsScanOptions: {
        filePatterns: ['**/*.{ts,tsx}'],
        fileFilter: file =>
          !/[\\/]__tests__[\\/]/.test(file) && !/\.spec\./.test(file) && !/\.test\./.test(file),
      },
      resolvers: [ElementPlusResolver({ importStyle: false })],
      dts: 'src/types/auto-imports.d.ts',
      vueTemplate: true,
    }),
  ],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
      '@r': fileURLToPath(new URL('./src/router', import.meta.url)),
      '@s': fileURLToPath(new URL('./src/store', import.meta.url)),
      '@a': fileURLToPath(new URL('./src/apis', import.meta.url)),
      // vitest 不加载 vite-plugin-federation；JDUtils 使用本地桩（与 remoteApp.d.ts 契约一致）
      'remoteApp/JDEnums': fileURLToPath(
        new URL('../crm.base/src/enums/index.ts', import.meta.url)
      ),
      'remoteApp/JDUtils': fileURLToPath(
        new URL('./src/test-stubs/remoteApp/JDUtils.ts', import.meta.url)
      ),
      'remoteApp/JDProjectSelector': fileURLToPath(
        new URL('./src/test-stubs/remoteApp/JDProjectSelector.ts', import.meta.url)
      ),
    },
  },
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: ['./vitest.setup.ts'],
    include: ['src/**/*.{test,spec}.ts'],
    coverage: {
      provider: 'v8',
      reporter: ['text', 'html', 'lcov'],
      include: ['src/utils/**', 'src/store/**', 'src/apis/**', 'src/components/**'],
      thresholds: { lines: 30, functions: 30, branches: 30, statements: 30 },
    },
  },
});
