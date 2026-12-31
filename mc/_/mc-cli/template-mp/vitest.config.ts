import { defineConfig } from 'vitest/config';
import vue from '@vitejs/plugin-vue';
import { fileURLToPath } from 'node:url';

export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
      '@r': fileURLToPath(new URL('./src/router', import.meta.url)),
      '@s': fileURLToPath(new URL('./src/store', import.meta.url)),
      '@a': fileURLToPath(new URL('./src/apis', import.meta.url)),
      // vitest 不加载 vite-plugin-federation，无法解析 crm.base 模块联邦远程模块。
      // 直接复用 crm.base 真实源码作为 remoteApp/* 的解析目标（取值与运行时一致），
      // 同 crm.base/src/views/introduce/index.vue 引用 @/enums、@/utils 的方式。
      // JDUtils 仅指向 export.ts（定义 handleExportResult/ExportBizResult，仅依赖 element-plus），
      // 避免拉入 common.ts → vue-clipboard3（CJS，在 vitest 下报 ESM 错）。
      'remoteApp/JDEnums': fileURLToPath(
        new URL('../crm.base/src/enums/index.ts', import.meta.url)
      ),
      'remoteApp/JDUtils': fileURLToPath(
        new URL('../crm.base/src/utils/export.ts', import.meta.url)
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
