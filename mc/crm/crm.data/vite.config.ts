/*
 * @Author: phil
 * @Date: 2025-10-15 13:53:20
 */
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import federation from "@originjs/vite-plugin-federation";

// https://vite.dev/config/
export default defineConfig({
  plugins: [
    vue(),
    federation({
      name: "data-app",
      remotes: {
        remoteApp: "http://localhost:4173/assets/remoteEntry.js",
      },
      shared: {
        vue: {
          // This is an invalid configuration, because the generate attribute is not supported on the host side
          generate: false,
          modulePreload: true,
        },
        "element-plus": {
          generate: false,
          modulePreload: true,
        },
      },
    }),
  ],
});
