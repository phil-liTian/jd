import { defineConfig, loadEnv } from "vite";
import fs, { copyFileSync, mkdirSync, readdirSync, statSync, rmSync } from "fs";
import { join } from "path";

const isMinify = process.env.MINIFY === "true";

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

export default defineConfig(({ mode }) => {
  // loadEnv 会按 mode 加载 .env、.env.{mode}、.env.local、.env.{mode}.local
  // dev 默认 mode=development，build 通过 --mode test / --mode prod 指定
  const env = loadEnv(mode, __dirname, "");

  const domainMp = env.VITE_DOMAIN_MP || "https://mp-t.mallcoo.cn";

  return {
    base: "/",
    server: {
      port: 4399,
      proxy: {
        "/api/pmsn": {
          target: domainMp,
          changeOrigin: true,
        },
        "/api/shopping": {
          target: domainMp,
          changeOrigin: true,
        },
      },
    },
    build: {
      outDir: isMinify ? "dist/temp_min" : "dist/assets",
      rollupOptions: {
        input: {
          "mp-layout": "./src/mp-layout-custom-element.js",
        },
        output: {
          // 产物用 IIFE 闭包包裹，避免污染全局作用域
          format: "iife",
          name: "MPLayout",
          inlineDynamicImports: true,
          entryFileNames: `[name]${isMinify ? ".min" : ""}.js`,
          assetFileNames: "[name].[ext]",
        },
      },
      ...(mode !== "development" && {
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
      {
        name: "copy-min-and-cleanup",
        closeBundle() {
          if (mode !== "development" && isMinify) {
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
      {
        name: "html-env-inject",
        transformIndexHtml(html) {
          return html.replace(/%VITE_(\w+)%/g, (match, key) => {
            return env[`VITE_${key}`] || match;
          });
        },
      },
    ],
  };
});
