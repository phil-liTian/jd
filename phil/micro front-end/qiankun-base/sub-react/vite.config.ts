import { defineConfig } from "vite";
import qiankun from "vite-plugin-qiankun";
// 在react中需要移除当前插件
// import react from "@vitejs/plugin-react";

// https://vite.dev/config/
export default defineConfig({
  plugins: [qiankun("reactApp", { useDevMode: true })],
  base: "/app-react",
  server: {
    port: 3001,
    headers: {
      "Access-Control-Allow-Origin": "*",
    },
  },
  build: {
    // 确保脚本以独立模式输出
    rollupOptions: {
      output: {
        format: "es", // 使用 ES 模块格式
        inlineDynamicImports: false, // 不内联动态导入
      },
    },
  },
});
