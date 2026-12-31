/*
 * @Author: phil
 * @Date: 2025-06-12 19:51:34
 */
import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    open: true,
    port: 8888,
  },
  resolve: {
    basbase: "./",
    alias: {
      "@": resolve(root, "src"),
      "@c": resolve(root, "src/components"),
    },
  },
});
