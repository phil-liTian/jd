/* eslint-disable */
// 一次性合并脚本：将 cdp 项目的 api / views 复制进 mall 主项目的 cdp 子目录，并改写引用。
// 使用：node scripts/merge_cdp.js
const fs = require("fs");
const path = require("path");

const CDP_SRC = path.resolve(__dirname, "../../cdp/mp.msg/src");
const MALL_SRC = path.resolve(__dirname, "../src");

function ensureDir(dir) {
  fs.mkdirSync(dir, { recursive: true });
}

function readDirFiles(dir) {
  const out = [];
  for (const name of fs.readdirSync(dir)) {
    const full = path.join(dir, name);
    const stat = fs.statSync(full);
    if (stat.isDirectory()) out.push(...readDirFiles(full));
    else out.push(full);
  }
  return out;
}

// 改写 api 文件内容
function transformApi(content) {
  // 业务请求实例改为 cdp 专用（带 Project-Type: cdp 头）
  content = content.replace(
    /import\s*\{\s*request\s*\}\s*from\s*["']@\/utils\/request["']/g,
    'import { request } from "@/utils/request_cdp"'
  );
  // request 与 request_auth 混合导入：request 走 cdp，request_auth 保持原实例
  content = content.replace(
    /import\s*\{\s*request\s*,\s*request_auth\s*\}\s*from\s*["']@\/utils\/request["']/g,
    'import { request } from "@/utils/request_cdp";\nimport { request_auth } from "@/utils/request"'
  );
  return content;
}

// 改写 view 文件内容
function transformView(content) {
  // api 引用指向 cdp 副本
  content = content.replace(/from\s*(["'])@\/api\//g, "from $1@/api/cdp/");
  // 组件包别名
  content = content.replace(/from\s*(["'])mp\.msg\/src\//g, "from $1mp.msg.cdp/src/");
  content = content.replace(/from\s*(["'])mp\.msg(["'])/g, "from $1mp.msg.cdp$2");
  content = content.replace(
    /from\s*(["'])@mcmidend\/mp-msgsend(["'])/g,
    "from $1@mcmidend/mp-msgsend-cdp$2"
  );
  return content;
}

function copyTree(srcDir, dstDir, transform) {
  ensureDir(dstDir);
  for (const file of readDirFiles(srcDir)) {
    const rel = path.relative(srcDir, file);
    const dst = path.join(dstDir, rel);
    ensureDir(path.dirname(dst));
    let content = fs.readFileSync(file, "utf-8");
    if (transform && /\.(vue|js)$/.test(file)) content = transform(content);
    fs.writeFileSync(dst, content, "utf-8");
    console.log("copied:", path.relative(MALL_SRC, dst));
  }
}

// 1) api → api/cdp
copyTree(path.join(CDP_SRC, "api"), path.join(MALL_SRC, "api/cdp"), transformApi);

// 2) views → views/cdp
copyTree(path.join(CDP_SRC, "views"), path.join(MALL_SRC, "views/cdp"), transformView);

console.log("\nDone.");