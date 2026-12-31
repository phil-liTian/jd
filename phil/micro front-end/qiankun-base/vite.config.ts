/*
 * @Author: phil
 * @Date: 2025-07-03 16:38:02
 */
/*
 * @Author: phil
 * @Date: 2025-07-03 16:38:02
 */
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import qiankun from "./plugins/index";
// import qiankun from "vite-plugin-qiankun";

import path from "path";

const root = process.cwd();

// https://vite.dev/config/
export default defineConfig({
  server: {
    port: 5174,
  },
  plugins: [
    vue(),
    qiankun("main-app", {
      // 'main-app' 为主应用名称（唯一ID）
      // useDevMode: true, // 开发模式下启用
    }),
  ],
  resolve: {
    alias: {
      "@": path.resolve(root, "./src"),
    },
  },
  define: {
    // 确保File对象在微前端环境中可用
    global: "globalThis",
  },
});
