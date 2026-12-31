/*
 * @Author: phil
 * @Date: 2025-05-09 10:18:57
 */
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  server: {
    port: "8080",
  },
});
