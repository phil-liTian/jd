/*
 * @Author: phil
 * @Date: 2025-07-09 18:02:55
 */
import js from '@eslint/js';
import globals from 'globals';
import tseslint from 'typescript-eslint';
import pluginVue from 'eslint-plugin-vue';
import { defineConfig } from 'eslint/config';

export default defineConfig([
	{ ignores: ['**/assets/**', 'dist/*', 'src/plugins/*'] },
	{
		files: ['**/*.{js,mjs,cjs,ts,mts,cts,vue}'],
		plugins: { js },
		extends: ['js/recommended']
	},
	{
		files: ['**/*.{js,mjs,cjs,ts,mts,cts,vue}'],
		languageOptions: { globals: globals.browser }
	},
	tseslint.configs.recommended,
	pluginVue.configs['flat/essential'],
	{
		files: ['**/*.vue'],
		languageOptions: { parserOptions: { parser: tseslint.parser } }
	},
	{
		rules: {
			'@typescript-eslint/no-explicit-any': 'off',
			'no-unused-expressions': 'off',
			'@typescript-eslint/no-unsafe-function-type': 'off',
			'@typescript-eslint/ban-ts-comment': 'off',
			'@typescript-eslint/no-empty-object-type': 'off',
			'@typescript-eslint/no-unused-expressions': 'off',
			'vue/prefer-import-from-vue': 'off',
			'no-case-declarations': 'off',
			'no-undef': 'off',
			'no-used': 'off'
		}
	}
]);
