/*
 * @Author: phil
 * @Date: 2025-08-01 13:31:35
 */
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import federation from "@originjs/vite-plugin-federation";

// https://vite.dev/config/
export default defineConfig({
  plugins: [
    vue(),
    federation({
      name: "layout",
      filename: "remoteEntry.js",
      remotes: {
        remoteApp: "http://localhost:4173/assets/remoteEntry.js",
      },
      shared: {
        vue: {
          generate: false,
          modulePreload: true,
        },
      },
    }),
  ],
});
