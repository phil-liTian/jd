/*
 * @Author: phil
 * @Date: 2025-07-08 10:04:15
 */
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import federation from "@originjs/vite-plugin-federation";
import vueJsx from '@vitejs/plugin-vue-jsx';

// https://vitejs.dev/config/
export default defineConfig({
  server: {
    port: 5000, // Port for the host application
    strictPort: true, // Ensure the port is not changed if it's already in use
    open: true, // Open the browser automatically
  },
  cacheDir: "node_modules/.cacheDir",
  plugins: [
    vue(),
    vueJsx(),
    federation({
      name: "layout",
      filename: "remoteEntry.js",
      remotes: {
        remoteApp: "http://localhost:5001/assets/remoteEntry.js",
      },
      shared: {
        vue: {
          // This is an invalid configuration, because the generate attribute is not supported on the host side
          generate: false,
          modulePreload: true,
        },
        // pinia: {
        //   modulePreload: true,
        // },
        // myStore: {
        //   packagePath: "./src/store.js",
        //   modulePreload: true,
        // },
      },
    }),
  ],
  build: {
    target: "esnext",
    minify: false,
    cssCodeSplit: true,
    rollupOptions: {
      output: {
        minifyInternalExports: false,
      },
    },
  },
});
