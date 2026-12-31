/*
 * @Author: phil
 * @Date: 2025-07-07 19:51:14
 */
import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    globals: true,
    environment: 'jsdom',
  },
});
