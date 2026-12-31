import { defineConfig, loadEnv } from "vite";
import fs, { copyFileSync, mkdirSync, readdirSync, statSync, rmSync } from "fs";
import { join } from "path";
import basicSsl from '@vitejs/plugin-basic-ssl'

const isMinify = process.env.MINIFY === "true";

// 代理目标统一从环境变量中读取，便于多环境部署
// 这里同时兼容 process.env（手动注入 / CI 场景）与 .env 文件（loadEnv）
const envFromFile = loadEnv(
  process.env.NODE_ENV || "development",
  process.cwd(),
  ""
);
const API_TARGET =
  process.env.VITE_API_BASE_URL ||
  envFromFile.VITE_API_BASE_URL ||
  "https://bmp-mp.gxyylp.com";

function copyDir(src: string, dest: string) {
  mkdirSync(dest, { recursive: true });
  const entries = readdirSync(src);
  for (const entry of entries) {
    const srcPath = join(src, entry);
    const destPath = join(dest, entry);
    if (statSync(srcPath).isDirectory()) {
      copyDir(srcPath, destPath);
    } else {
      copyFileSync(srcPath, destPath);
    }
  }
}

export default defineConfig(({ command }) => ({
  base: "/",
  server: {
    host: 'f.mp.mallcoo.cn',
    port: 4399,
    proxy: {
      "/api/pmsn": {
        target: 'https://mp-t.mallcoo.cn/' || API_TARGET,
        changeOrigin: true,
      },
      "/api/shopping": {
        target: API_TARGET,
        changeOrigin: true,
      },
    },
  },
  build: {
    outDir: isMinify ? "dist/temp_min" : "dist/assets",
    lib: {
      entry: "./src/mp-layout-custom-element.js",
      name: "MPLayout",
      formats: ["iife"],
      fileName: (format) =>
        `mp-layout${isMinify ? ".min" : ""}.js`,
    },
    rollupOptions: {
      output: {
        chunkFileNames: "chunks/[name].js",
        assetFileNames: "[name].[ext]",
        // 防止共享 chunk 让产物体积膨胀：所有依赖 inline 进入口
        inlineDynamicImports: true,
      },
    },
    ...(command === "build" && {
      minify: isMinify ? "terser" : false,
      terserOptions: isMinify
        ? {
            compress: {
              drop_console: true,
              drop_debugger: true,
            },
            format: {
              ascii_only: true,
            },
          }
        : undefined,
      cssMinify: isMinify,
    }),
    chunkSizeWarningLimit: 1000,
  },
  plugins: [
    basicSsl(),
    {
      name: "copy-min-and-cleanup",
      closeBundle() {
        if (command === "build" && isMinify) {
          copyDir("dist/temp_min", "dist/assets");
          rmSync("dist/temp_min", { recursive: true, force: true });
        }
      },
    },
    {
      name: "serve-dist",
      configureServer(server) {
        server.middlewares.use("/assets", (req: any, res: any, next: any) => {
          const url = (req.url || "").replace(/^\//, "");
          const filePath = join(__dirname, "dist/assets", url);
          if (fs.existsSync(filePath) && fs.statSync(filePath).isFile()) {
            const content = fs.readFileSync(filePath);
            const ext = (url.split(".").pop() || "") as string;
            const mimeTypes: Record<string, string> = {
              js: "application/javascript; charset=utf-8",
              css: "text/css; charset=utf-8",
              html: "text/html; charset=utf-8",
            };
            res.setHeader("Content-Type", mimeTypes[ext] || "text/plain; charset=utf-8");
            res.end(content);
          } else {
            next();
          }
        });
      },
    },
  ],
}));