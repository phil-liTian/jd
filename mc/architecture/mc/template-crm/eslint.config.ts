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
    ],
  },
  [
    {
      files: ['**/*.{js,mjs,cjs,ts,mts,cts,vue}'],
      plugins: { js },
      extends: ['js/recommended'],
      languageOptions: {
        globals: { ...globals.browser, definePage: 'readonly' },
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
