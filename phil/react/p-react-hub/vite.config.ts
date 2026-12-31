/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { defineConfig, loadEnv } from "vite";
// import react from "@vitejs/plugin-react";
import { setupVitePlugin } from "./build/plugins/index";
import { createViteProxy, getBuildTime } from './build/config/index'

// https://vite.dev/config/
export default defineConfig((configEnv) => {
  const env = loadEnv(configEnv.mode, process.cwd());

  const buildTime = getBuildTime();

  const enableProxy = configEnv.command === "serve";
  return {
    plugins: setupVitePlugin(buildTime),
    // base: "/p-react-hub/",
    base: '/',
    define: {
      BUILD_TIME: JSON.stringify(buildTime),
    },
    server: {
      port: 6789,
      proxy: createViteProxy(env as any, enableProxy),
    },
    build: {
      rollupOptions: {
        output: {
          assetFileNames: (chunkInfo) => {
            const name = chunkInfo.names[0];

            if (name?.endsWith(".css")) {
              return "css/[name]-[hash].css";
            }

            const imgExts = ["png", "jpg", "jpeg", "gif", "svg", "webp"];

            if (imgExts.some((ext) => name?.endsWith(`.${ext}`))) {
              return "images/[name]-[hash].[ext]";
            }

            if (name?.endsWith(".js")) {
              return "js/[name]-[hash].js";
            }

            return "assets/[name]-[hash].[ext]";
          },
          chunkFileNames: (chunkInfo) => {
            const filePath = chunkInfo.facadeModuleId;
            if (filePath) {
              // 提取文件的父文件夹作为文件名
              const pageName = filePath.split("/src/pages/")[1];
              // 替换 [name] 为  name 因为vite不支持
              const newPath = pageName.replace(/\[([^\]]+)\]/g, "$1");
              const path = newPath.slice(0, newPath.lastIndexOf("/"));

              return `js/pages/${path}/[name]-[hash].js`;
            }
            return "js/[name]-[hash].js";
          },

          manualChunks: {
            i18n: ["react-i18next", "i18next"],
            antd: ["antd"],
            react: ["react", "react-dom"],
            reactRouter: ["react-router-dom"],
            pa: ["@pa/materials"],
          },
        },
      },
    },
    resolve: {
      alias: {
        "@": "/src",
        "@c": "/src/components",
        "@ca": "/src/components/admin",
        "@admin": "/src/pages/admin",
      },
    },
  };
});
