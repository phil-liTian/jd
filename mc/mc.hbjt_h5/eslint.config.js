/*
 * @Author: phil
 * @Date: 2025-05-13 15:16:37
 */
import js from '@eslint/js';
import globals from 'globals';
import tseslint from 'typescript-eslint';
import pluginVue from 'eslint-plugin-vue';
import { defineConfig } from 'eslint/config';

export default defineConfig(
	{
		ignores: ['**/*.cjs', 'src/assets/**', '.history/**', 'views/aichat/**', 'lib/**']
	},
	[
		{
			files: ['**/*.{js,mjs,ts,vue}'],
			plugins: { js },
			extends: ['js/recommended']
		},
		{
			files: ['**/*.{js,mjs,ts,vue}'],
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
				'no-case-declarations': 'off',
				'no-undef': 'off',
				'no-used': "off"
			}
		}
	]
);
