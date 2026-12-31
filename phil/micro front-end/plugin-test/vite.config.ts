/*
 * @Author: phil
 * @Date: 2025-09-12 16:51:34
 */
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import qiankun from "vite-plugin-qiankun";
// import qiankun from "./src/plugins/index";

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue(), qiankun("ccApp")],
});
