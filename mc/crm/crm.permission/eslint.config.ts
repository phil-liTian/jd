import js from '@eslint/js';
import globals from 'globals';
import tseslint from 'typescript-eslint';
import pluginVue from 'eslint-plugin-vue';
import { defineConfig } from 'eslint/config';

export default defineConfig(
  {
    ignores: [
      '**/*.cjs',
      'src/assets/**',
      'dist/js/**',
      '.history/**',
      'views/aichat/**',
      'lib/**',
      'src/auto-import.d.ts',
      'src/components.d.ts',
    ],
  },
  [
    {
      files: ['**/*.{js,mjs,cjs,ts,mts,cts,vue}'],
      plugins: { js },
      extends: ['js/recommended'],
      languageOptions: { globals: globals.browser },
    },
    tseslint.configs.recommended,
    pluginVue.configs['flat/essential'],
    { files: ['**/*.vue'], languageOptions: { parserOptions: { parser: tseslint.parser } } },
    {
      rules: {
        '@typescript-eslint/no-explicit-any': 'off',
        'no-unused-expressions': 'off',
        '@typescript-eslint/no-unsafe-function-type': 'off',
        '@typescript-eslint/ban-ts-comment': 'off',
        '@typescript-eslint/no-empty-object-type': 'off',
        '@typescript-eslint/no-unused-expressions': 'off',
        'no-case-declarations': 'off',
        'no-undef': 'off',
        'no-used': 'off',
        'vue/multi-word-component-names': [
          'error',
          {
            ignores: ['403', '404', '500', 'index'],
          },
        ],
      },
    },
  ]
);
