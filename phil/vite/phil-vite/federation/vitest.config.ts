/*
 * @Author: phil
 * @Date: 2025-07-31 10:45:34
 */
import { defineConfig } from 'vitest/config'

export default defineConfig({
  test: {
    exclude: ['**/node_modules/**', '**/dist/**', './packages/examples/**/*.*', './packages/temp/**/*.*'],
    globals: true,
    testTimeout: 20000
  },
  esbuild: {
    target: 'node18'
  }
})
