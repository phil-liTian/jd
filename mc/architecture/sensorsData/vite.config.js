import { defineConfig } from "vite";
import { resolve } from "path";
import { readdirSync, existsSync } from "fs";

// 获取src目录下的所有子目录作为入口
function getEntries() {
  const srcPath = resolve(__dirname, "src");
  const entries = {};

  try {
    const dirs = readdirSync(srcPath, { withFileTypes: true })
      .filter((dirent) => dirent.isDirectory())
      .map((dirent) => dirent.name);

    dirs.forEach((dir) => {
      // 检查目录下是否有index.js文件
      const indexPath = resolve(srcPath, dir, "index.js");
      if (existsSync(indexPath)) {
        entries[dir] = indexPath;
      } else {
        console.warn(`跳过目录 ${dir}: 没有找到index.js文件`);
      }
    });
  } catch (error) {
    console.error("读取src目录失败:", error);
  }

  return entries;
}

export default defineConfig({
  build: {
    // 使用动态输入来支持多入口
    rollupOptions: {
      input: getEntries(),
      output: [
        {
          format: "es",
          dir: "dist",
          entryFileNames: "[name]/[name].es.js",
          chunkFileNames: "chunks/[name]-[hash].js",
          assetFileNames: "assets/[name]-[hash].[ext]",
          // 使用正确的变量名 - 观察构建输出，主变量是e
          footer: "export default t;",
        },
        {
          format: "umd",
          dir: "dist",
          entryFileNames: "[name]/[name].umd.js",
          chunkFileNames: "chunks/[name]-[hash].js",
          assetFileNames: "assets/[name]-[hash].[ext]",
          name: "[name]",
          globals: {},
        },
      ],
      // 外部依赖，不打包到库中
      external: [],
    },
    // 压缩代码
    minify: "terser",
    // 清空输出目录
    emptyOutDir: true,
  },
});
