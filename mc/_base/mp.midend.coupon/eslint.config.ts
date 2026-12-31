/*
 * @Author: phil
 * @Date: 2026-07-09 13:58:00
 */
import js from '@eslint/js';
import globals from 'globals';
import tseslint from 'typescript-eslint';
import pluginVue from 'eslint-plugin-vue';
import eslintConfigPrettier from 'eslint-config-prettier';
import { defineConfig } from 'eslint/config';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

// 读取 unplugin-auto-import 生成的全局变量，避免 no-undef 误报自动引入的标识符（ref / ElMessage 等）。
// 文件由 vite 启动时生成（见 vite.config.ts AutoImport.eslintrc），首次检出或 CI 可能不存在，缺失时回退为空对象。
let autoImportGlobals: Record<string, true> = {};
try {
  autoImportGlobals = JSON.parse(
    readFileSync(fileURLToPath(new URL('./.eslintrc-auto-import.json', import.meta.url)), 'utf8')
  ).globals;
} catch {
  autoImportGlobals = {};
}

export default defineConfig(
  {
    ignores: [
      '**/*.cjs',
      'src/assets/**',
      '.history/**',
      'views/aichat/**',
      'lib/**',
      'coverage/**',
      'playwright-report/**',
      'test-results/**',
      'e2e/**',
      'dist/**',
    ],
  },
  [
    {
      files: ['**/*.{js,mjs,cjs,ts,mts,cts,vue}'],
      plugins: { js },
      extends: ['js/recommended'],
      languageOptions: {
        globals: { ...globals.browser, ...autoImportGlobals, definePage: 'readonly' },
      },
    },
    tseslint.configs.recommended,
    pluginVue.configs['flat/essential'],
    { files: ['**/*.vue'], languageOptions: { parserOptions: { parser: tseslint.parser } } },
    {
      rules: {
        '@typescript-eslint/no-explicit-any': 'off',
        // 'no-unused-expressions': 'off',
        // '@typescript-eslint/no-unsafe-function-type': 'off',
        // '@typescript-eslint/ban-ts-comment': 'off',
        '@typescript-eslint/no-empty-object-type': 'off',
      },
    },
  ],
  eslintConfigPrettier
);
