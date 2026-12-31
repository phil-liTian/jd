# 静态资源站点改造：从 gulp + .env.local 切换到 Vite + 线上环境变量

## Context

当前项目 `mid-mpres` 是一套老的静态资源站点，构建方式是：

- 本地维护 `.env.local`（JSON 格式），存放「待替换 key → 替换值」的映射（如 `mpres.mallcoo.net` → UAT 域名、`'themeColor'` → `#4a90e2`）。
- `gulpfile.js` 读取 `.env.local`，对仓库内所有 `*.js` / `*.css` / `*.html` 做正则替换，**原地覆写**源文件。
- `.env.local` 被 `.gitignore` 忽略，每个开发者本地自备，线上构建也依赖这个文件存在于构机器器上。

问题：

1. 构建结果依赖本地未受版本控制的文件，环境配置不可复现。
2. 线上发布系统不能灵活切换环境变量。
3. gulp 是上一代构建工具，团队希望统一到 Vue/Vite 现代化构建链路，便于将来引入 Vue 组件。

目标：

- **不重写任何页面**，所有现有 js/css/html 当作静态资源原样输出。
- **URL 路径完全不变**（`/mp/js/layout.js` 仍是 `/mp/js/layout.js`）。
- 移除 `.env.local` 依赖，构建时从 `process.env` 读取替换值，线上发布系统注入环境变量。
- 用 Vite 作为构建工具，输出到 `dist/`，发布系统部署 `dist/` 内容到站点根。

## 现状关键事实

- 顶层资源目录：`2.0.0/`、`img/`、`libs/`、`map/`、`mc/`、`mobile/`、`mp/`、`mpcustom/`、`mpoa/`、`mpshop/`、`public/`、`util/`。
- 仅 `gulpfile.js` 与 `package.json` / `package-lock.json` 引用 gulp / .env.local，无其他代码引用。
- `.env.local` 共 8 条映射，**顺序敏感**：`mallcoo.cn` 必须在所有 `*.mallcoo.cn` 子域之后处理，否则子域会被先匹配走，导致替换错误（源文件里 `m.mallcoo.cn` 中的 `mallcoo.cn` 子串会被替换）。原 gulp 用 `for...in` 遍历对象，依赖 JS 对象键的插入顺序，等价于按文件中书写顺序。
- `package.json` 中 `volta.node: 14.16.0`，本地也是 `v14.16.0`。**Vite 5 需 Node 18+**，必须升级。
- 待替换 key 中含特殊形式：`'themeColor'`（带单引号），源文件 `mp/css/mphamberger.css` 里写成 `background: 'themeColor';`，替换后变成 `background: #4a90e2;`。

## 设计方案

### 1. Node 版本升级

`package.json` 的 `volta.node` 从 `14.16.0` 升到 `20.11.0`（LTS，Vite 5 全面支持）。本地需同步切换。

### 2. 依赖替换

`package.json` `devDependencies`：

- 移除：`gulp`、`gulp-replace`
- 移除：`fs-extra`（仅 gulpfile 用，纯 Node 内置 `fs` 已够用）
- 新增：`vite`（`^5.x`）

`scripts`：

```json
"scripts": {
  "dev": "vite",
  "build": "vite build",
  "preview": "vite preview"
}
```

### 3. 新建 `vite.config.js`

核心是一个自定义 Vite 插件 `envReplaceStatic`，在 `generateBundle` 钩子里把所有顶层资源目录的 `*.js` / `*.css` / `*.html` 原样拷贝到 `dist/`，**拷贝过程中做基于 `process.env` 的正则替换**。不走 Rollup 的模块打包流程，避免 Vite 把老的 jQuery/zepto 脚本当 ES Module 处理而报错。

```js
import { defineConfig } from 'vite'
import { readdirSync, readFileSync, statSync } from 'node:fs'
import { join, relative, sep } from 'node:path'

const ROOT = process.cwd()

const TOP_DIRS = ['2.0.0', 'img', 'libs', 'map', 'mc', 'mobile', 'mp', 'mpcustom', 'mpoa', 'mpshop', 'public', 'util']

// 替换映射：env 变量名 → 源文件中待替换的字符串
// 顺序必须保持：通配性强的 key（如 mallcoo.cn）放在所有具体子域之后
const ENV_MAPPING = [
  { from: 'mpres.mallcoo.net', env: 'MPRES_DOMAIN' },
  { from: 'm.mallcoo.cn',      env: 'M_DOMAIN' },
  { from: 'mp.mallcoo.cn',     env: 'MP_DOMAIN' },
  { from: 'upload3.mallcoo.cn',env: 'UPLOAD3_DOMAIN' },
  { from: 'i1.mallcoo.cn',     env: 'I1_DOMAIN' },
  { from: 'track.mallcoo.cn',  env: 'TRACK_DOMAIN' },
  { from: 'mallcoo.cn',        env: 'MALLOCOO_DOMAIN' },
  { from: "'themeColor'",      env: 'THEME_COLOR' },
]

const REPLACE_EXT = new Set(['.js', '.css', '.html', '.htm'])

function walk(dir, out = []) {
  for (const name of readdirSync(dir)) {
    if (name === 'node_modules' || name === 'dist' || name === '.git') continue
    const p = join(dir, name)
    const s = statSync(p)
    if (s.isDirectory()) walk(p, out)
    else if (REPLACE_EXT.has(name.slice(name.lastIndexOf('.')))) out.push(p)
  }
  return out
}

function envReplaceStatic() {
  return {
    name: 'env-replace-static',
    apply: 'build',
    generateBundle() {
      const files = []
      for (const d of TOP_DIRS) walk(join(ROOT, d), files)

      const rules = []
      for (const { from, env } of ENV_MAPPING) {
        const to = process.env[env]
        if (to !== undefined && to !== '') rules.push({ from, to, re: new RegExp(from, 'g') })
      }

      for (const abs of files) {
        let content = readFileSync(abs, 'utf8')
        for (const { re, to } of rules) content = content.replace(re, to)
        const rel = relative(ROOT, abs).split(sep).join('/')
        this.emitFile({ type: 'asset', fileName: rel, source: content })
      }
    },
  }
}

export default defineConfig({
  plugins: [envReplaceStatic()],
  build: {
    emptyOutDir: true,
    rollupOptions: { input: 'vite-empty-entry.js' },
  },
})
```

补充：Vite 默认会找一个 `index.html` 作为入口，本项目根目录没有，需在 `vite.config.js` 里显式 `rollupOptions.input` 指向占位文件 `vite-empty-entry.js`（内容 `export {}`）。

`dev` 脚本：`vite` 启动开发服务器时默认会找 `index.html`。本项目没有根入口，开发预览改用 `vite preview`（预览 `dist/`）。或本地用任意静态服务器（如 `npx serve`）。

### 4. 删除文件

- `gulpfile.js`
- `.env.local`
- 根目录新增 `vite-empty-entry.js`（内容 `export {}`）

### 5. `.gitignore` 调整

当前 `.gitignore` 仅两行：`node_modules/` 和 `.env.local`。删除 `.env.local` 这一行，新增 `dist/`：

```
node_modules/
dist/
```

### 6. 环境变量约定（给线上发布系统配置）

线上发布系统在构建前注入以下变量（仅注入需要替换的，未注入的 key 跳过替换、保留源文件原值）：

| 环境变量 | 替换源文件中的 | 示例值（UAT） |
|---|---|---|
| `MPRES_DOMAIN` | `mpres.mallcoo.net` | `mem-mpres-uat.shenyejituan.com` |
| `M_DOMAIN` | `m.mallcoo.cn` | `mem-mp-uat.shenyejituan.com` |
| `MP_DOMAIN` | `mp.mallcoo.cn` | `mem-m-uat.shenyejituan.com` |
| `UPLOAD3_DOMAIN` | `upload3.mallcoo.cn` | `mem-upload3-uat.shenyekeji.com` |
| `I1_DOMAIN` | `i1.mallcoo.cn` | `mem-i1-uat.shenyekeji.com` |
| `TRACK_DOMAIN` | `track.mallcoo.cn` | `mem-m.shenyekeji.com/api/track` |
| `MALLOCOO_DOMAIN` | `mallcoo.cn` | `shenyejituan.com` |
| `THEME_COLOR` | `'themeColor'`（含单引号） | `#4a90e2` |

**生产构建可不注入任何变量**：源文件本身写的就是生产域名（`mpres.mallcoo.net` 等），不替换即保留原值，等价于直接部署源文件。

### 7. 构建产物与部署

- `npm run build` 输出到 `dist/`，目录结构与源一致：`dist/mp/js/layout.js`、`dist/mobile/css/...` 等。
- URL 路径完全不变，发布系统把 `dist/` 内容部署到站点根即可。
- `vite-empty-entry.js` 不会被拷贝到 `dist/`（不在顶层资源目录里，且插件只遍历 `TOP_DIRS`）。

### 8. 顺序敏感性风险

替换映射的顺序是关键不变量：`mallcoo.cn` 必须最后处理。已在 `ENV_MAPPING` 数组里按原 `.env.local` 顺序排列，并在代码注释里标注。后续维护增删条目时需保持这一约束——任何 `*.mallcoo.cn` 子域新条目必须插在 `mallcoo.cn` 兜底条目之前。

## 待修改文件清单

| 文件 | 操作 |
|---|---|
| `package.json` | 改 `scripts`、`devDependencies`、`volta.node`；删 `dependencies.fs-extra` |
| `package-lock.json` | `npm install` 后自动重生成 |
| `vite.config.js` | 新建 |
| `vite-empty-entry.js` | 新建（一行：`export {}`） |
| `gulpfile.js` | 删除 |
| `.env.local` | 删除 |
| `.gitignore` | 删 `.env.local` 行，加 `dist/` |
| `.joycode/rules` | 空目录，不动；若发布系统需要构建脚本配置文件，由发布系统侧重后续单独提供，本次不涉及 |

## 验证步骤

1. 切换 Node：`volta pin node@20.11.0`（或本地 `nvm use 20`），`node -v` 应为 20.x。
2. 安装依赖：`npm install`，确认 `vite` 入 `node_modules`。
3. **不注入任何 env 变量**：`npm run build`，检查 `dist/` 内 `mp/js/layout.js` 等文件中 `mpres.mallcoo.net` 等域名**未被替换**（保留源值）。
4. 注入 UAT 变量后构建：
   ```bash
   MPRES_DOMAIN=mem-mpres-uat.shenyejituan.com \
   M_DOMAIN=mem-mp-uat.shenyejituan.com \
   MP_DOMAIN=mem-m-uat.shenyejituan.com \
   UPLOAD3_DOMAIN=mem-upload3-uat.shenyekeji.com \
   I1_DOMAIN=mem-i1-uat.shenyekeji.com \
   TRACK_DOMAIN=mem-m.shenyekeji.com/api/track \
   MALLOCOO_DOMAIN=shenyejituan.com \
   THEME_COLOR=#4a90e2 \
   npm run build
   ```
   验证：
   - `dist/mp/js/layout.js` 中 `mpres.mallcoo.net` → `mem-mpres-uat.shenyejituan.com`、`i1.mallcoo.cn` → `mem-i1-uat.shenyekeji.com`。
   - `dist/mp/css/mphamberger.css` 中 `'themeColor'`（带单引号）→ `#4a90e2`。
   - `dist/mobile/css/1.0.0/reset.css` 等含 `mallcoo.cn` 的文件，确认所有具体子域都已先被替换为 `shenyejituan.com` / `shenyekeji.com`，再无残留 `mallcoo.cn` 字样。
   - 目录结构与源一致：`ls dist/mp/js/`、`ls dist/mobile/css/` 等。
5. 抽查未被替换污染的文件：`grep -r "mallcoo" dist/ | head`，仅应出现在预期位置（如未被映射覆盖的注释、未注入 env 的条目对应的源域名）。
6. 本地预览：`npm run preview`，浏览器访问 `http://localhost:4173/mp/js/layout.js` 等，能 200 返回。
7. 部署：发布系统把 `dist/` 内容拷到站点根，访问 `https://<domain>/mp/js/layout.js` 路径不变。

## 风险与注意点

- **Node 版本**：升级到 20 会影响所有开发者本地环境。需团队同步，CI 也要更新。
- **发布系统**：原方案是 gulp 原地覆写源文件、部署仓库根；新方案部署 `dist/`。发布系统的部署路径配置需对应调整：从「部署仓库根目录」改为「部署 `dist/` 目录」。这是与运维侧的对接点，需要在上线前确认。
- **顺序敏感**：`ENV_MAPPING` 数组顺序不可随意调整（见上文）。
- **环境变量未注入时静默跳过**：避免构建因少配变量而失败，但也意味着配错变量名不会报错。可在 `vite.config.js` 里加 `console.warn` 提示哪些变量被实际应用、哪些被跳过，方便联调（不影响线上）。
