/*
 * @Author: phil
 * @Date: 2025-06-12 19:51:34
 */
import { defineConfig } from "vite";
import { resolve } from "path";
import react from "@vitejs/plugin-react";
const root = process.cwd(); //

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    open: true,
    port: 8888,
  },
  base: "./",
  resolve: {
    alias: {
      "@": resolve(root, "src"),
      "@c": resolve(root, "src/components"),
      "@r": resolve(root, "src/router"),
      "@v": resolve(root, "src/views"),
    },
  },
});
