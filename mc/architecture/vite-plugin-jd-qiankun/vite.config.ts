import { defineConfig } from "vite";
import { nodePolyfills } from "vite-plugin-node-polyfills";
import dts from "vite-plugin-dts";

export default defineConfig({
  plugins: [
    nodePolyfills({
      // include: true, // 仅polyfill buffer模块（按需配置）
      include: ["process", "child_process", "http", "https"],
    }),
    dts(),
  ],
  build: {
    lib: {
      entry: "src/index.ts",
      name: "vitePluginJdQiankun",
      fileName: (format) => `index.${format}.js`,
    },
    rollupOptions: {
      external: ["vite", "jsdom"],
      output: {
        globals: {
          vite: "vite",
          jsdom: "jsdom",
        },
      },
    },
    sourcemap: true,
  },
});
