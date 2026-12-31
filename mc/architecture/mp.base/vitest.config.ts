/*
 * @Author: phil
 * @Date: 2025-07-31 14:30:06
 */
import { defineConfig } from 'vitest/config';

export default defineConfig({
	test: {
		// exclude: ['**/node_modules/**', '**/dist/**', './packages/examples/**/*.*', './packages/temp/**/*.*'],
		globals: true,
		testTimeout: 20000
	},
	esbuild: {
		target: 'node18'
	}
});
