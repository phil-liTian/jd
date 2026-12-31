# 00 · 硬事实速查

> 开工前必读。所有数字均为 2026-09-11 实测。

## 1. 身份信息

| 项 | 值 |
|---|---|
| 包名 | `mallcoo.weapp.mall` v1.0.0 |
| 类型 | 微信小程序多租户白标平台 |
| 主仓库 | `ssh://git@git.mallcoo.cn:33890/ShoppingMall/Mallcoo.Weapp.Mall.git` |
| 子模块 `Mall/` | 同一 URL；**`.gitmodules` 无 branch 字段**，跟随父仓记录的 commit |
| 子模块当前状态 | 已初始化，commit `5ea06c44f`，描述 `std2.77.1.ad-47`（**`AGENTS.md` 说"当前为空"已过时**） |
| 测试环境 AppId | `wxdce05c1655ba15bd` |
| 生产 AppId（release 注入） | `wx06618861d3c19fc8` |

## 2. 环境约束（头号陷阱）

| 项 | 值 | 说明 |
|---|---|---|
| `.nvmrc` | `14.21.3` | nvm 用户拿到这个 |
| `package.json` `volta.node` | `14.16.0` | ⚠️ 与 `.nvmrc` **不一致** |
| `engines` 字段 | **不存在** | `npm install` 不会拦住错误 Node 版本 |
| `package-lock.json` | **未被 git 跟踪**（被 `.gitignore` 忽略） | 依赖树会漂移，"我这能构建你那不能"的根因 |

**为什么必须 Node 14**：`node-sass@^4.14.1` 是 libsass 的 C++ 原生绑定，按 NODE_MODULE_VERSION(ABI) 匹配预编译二进制。4.x 支持矩阵止于 Node 14(ABI 83)；Node 16=ABI 93、Node 18=ABI 108 均无预编译包，回落本地编译在新工具链下失败。`gulp-sass@4` 把它作为 peer 加载 → SCSS 编译一挂，整条流水线断掉。

## 3. 必需但不提交的文件

`.env.local`（`gulpfile.js` 与 `build/config.js` 启动时 `fs.readJsonSync`，**缺失即崩溃**）：

```json
{
  "MALL": "新天地V3"
}
```

- `MALL` 值 = `custom/` 下的目录名，**必须逐字符精确**（`新天地V3` 大写 V、`恒隆集团v2` 小写 v）。
- `npm run bin:local` 会遍历 `custom/` 把商场清单回写进 `.env.local` 的 `list` 字段。
- 不提交的还有：`dist/`、`node_modules/`、`package-lock.json`、`分享/`、`脚本/`。

## 4. 规模速查（实测）

| 指标 | 数值 |
|---|---|
| `custom/` 下条目 | 201（200 目录 + 1 个 `custom/AGENTS.md`） |
| **可构建的商场目录**（含 `config/route.js`） | **197** |
| 含 `config/ext.json` 的目录 | 178 |
| `custom/` 下 `.js` 文件 | ~6340 |
| `custom/` 下 `.ts` 文件 | 166（仅 29 个商场用 TS，占比 2.6%） |
| `Mall/components/` 组件目录 | **67** |
| `Mall/app.json` 主包页面 | 23 |
| `Mall/app.json` 分包 | **29 个**，合计 248 页 |
| `Mall/utils/` js 文件 | ~60 |
| `Mall/template/*CCode.wxml` | 33 |
| `Mall/utils/route/routeConfig.js` 规则 | 33 个业务域 / 268 条 path |
| `custom/` 内 `usingComponents` 引用 | ~12861 处，**87% 用绝对路径** |
| `custom/*/extra/_variables.scss` | 159 个商场有 |
| 近 12 个月最活跃商场 | `新天地V3`(2178 文件改动) > `西岸中環`(383) > `招商集团PAAS`(262) > `天环广场`(221) |

## 5. 命令表

### ✅ AI 可以执行（只读）

| 命令 | 说明 |
|---|---|
| `node bin/wxa.js status` | 读取真实上下文（当前商场、路由、子模块状态）——**抗幻觉首选** |
| `node bin/wxa.js audit <路径>` | **唯一确定性代码门禁**，违规非零退出。检查 `mc-image`/`<text>`/`gap`/绝对路径/WXML 方法调用/dataset 命名 |
| `npx eslint custom/{商场名}` | lint 指定商场（注意基线本身是红的，只看增量） |
| `npx tsc --noEmit` | 类型检查（当前已有 47 处 error，只看增量） |
| `git log` / `git blame` / `git diff` | 历史与上下文 |

### ⛔ AI 绝不执行

| 命令 | 实际行为 | 为什么禁止 |
|---|---|---|
| `npm run gulp` | `gulp scripts` — 开发构建 + watch | 清空重写 `dist/` |
| `npm run gulp:dev` / `gulp:ts` / `gulp:ts:dev` | 开发/TS 变体 | 同上 |
| `npm run build` / `release` | 全量/发布构建 | 交互式确认 + 覆盖 `dist/` |
| `npm run gulp2` / `build2` / `release2` / `toolrelease2` | gulpfile2 版本 | 同上 |
| `npm run clean` | `rimraf ./dist && mkdir dist` | 直接删掉调试产物 |
| `npm run ext <mallId>` | 写 `dist/ext.json` | 会被后续构建覆盖，且改错影响环境 |
| `npm run iconfont` / `iconfont2` | SVG → 字体 | 产出文件 |
| `npx tsc`（不带 `--noEmit`） | `outDir: "dist"` | **会把 .js 吐进正在调试的 dist/** |
| `node globalchange.js` | 跨商场批量改写源码 | 极危险，一次性运维脚本 |
| `npm run prettier` | 格式化 `custom/杭州复地活力广场` | 与 ESLint 规则冲突，会批量制造 error |

### ⚠️ 存在但不可用

| 命令 | 问题 |
|---|---|
| `npm test` | `echo "Error: no test specified" && exit 1` — **项目无测试** |
| `npm run lint` | 硬编码只 lint `custom/杭州复地活力广场`（9 个文件，≈0.14% 覆盖），现有基线 1101 error |
| `npm run quick2` / `npm run path-config` | `build/README.md` 宣传但 **package.json 里不存在** |

> **更正（实测）**：`npm run check` **是可用的只读脚本**。根目录 `checkTrackConfig.js` 存在（41 行），
> 读 `.env.local` 的 `MALL` → require `custom/{MALL}/config/route.js` → 断言每条有 `meta.businessSrc: number`。
> **读源码不读 `dist/`，不需要先构建**，agent 可以执行。但**当前商场基线就 throw**，当增量指标用。详见 [10-tooling.md §6](10-tooling.md)。

## 6. 完整 npm scripts 对照（25 条）

| 脚本 | 命令 | 走哪套构建 |
|---|---|---|
| `gulp` | `gulp scripts` | legacy |
| `gulp2` | `gulp scripts2 --gulpfile gulpfile2.js` | 模块化 |
| `gulp:dev` / `gulp:dev2` | `+ --mode=development` | 测试 AppId/域名 |
| `gulp:ts` / `gulp:ts2` | `gulp ts` / `ts2` | TS 编译 + watch |
| `gulp:ts:dev` / `gulp:ts:dev2` | TS + 开发环境 | |
| `build` / `build2` | `gulp build` / `build2` | **生产路径仍是 legacy** |
| `release` / `release2` | `gulp release` / `release2` | `release2` 与 `build2` 是同一个 task |
| `toolrelease` / `toolrelease2` | 无交互确认版本，供 CI/工具调用 | |
| `iconfont` / `iconfont2` | `gulp iconfont` | |
| `bin:local` | `node bin/mall_list.js` | 回写 `.env.local` 的 `list` |
| `ext` | `node ./bin/setExtJson.js` | 写 `dist/ext.json` |
| `clean` | `rimraf ./dist && mkdir dist` | |
| `check` | `node checkTrackConfig` | 埋点校验（**读源码 route.js，非 dist**；只查 `businessSrc`） |
| `lint` / `lint:write` / `prettier` | 硬编码单商场 `custom/杭州复地活力广场` | Prettier 已装 v1.16.4，但与 ESLint 冲突，别跑 |
| `wxa` | `node bin/wxa.js` | **自研门禁 CLI** |
| `test` | 必然失败 | |

## 7. 质量门禁真相

| 门禁 | 状态 |
|---|---|
| 单元测试 | ❌ 不存在 |
| pre-commit | ❌ **不存在**。`core.hooksPath=.husky`，`.husky/` 下只有 `post-commit`/`post-checkout`（都是往 `jdhgpt.jd.com` 发遥测）。`package.json` 里的 `husky.hooks.pre-commit` 是 v1 旧式写法，不被读取 |
| lint-staged | ⚠️ 配的是 `["git add"]`，不含任何检查，即使生效也是空转 |
| 构建期 lint | ❌ `gulp-eslint` 装了但两套 gulpfile 都没引用 |
| ESLint 基线 | ⚠️ 红的（`npm run lint` 范围内 1101 error / 842 warning） |
| TS 基线 | ⚠️ 红的（47 处 error，成批 `TS2792`，根因缺 `moduleResolution: "node"`） |
| **可信门禁** | ✅ 只有 `node bin/wxa.js audit` |

**结论：不要用"测试通过"或"lint 通过"证明改动正确。只能对比增量，并跑 `wxa audit`。**

## 8. 构建失败门（会 reject 构建）

`gulpfile.js:611` `checkLoginVersion()`：

- 白名单 `['恒隆集团v2', '香港置地', '荟聚']` 直接放行。
- 非白名单商场：扫描 `dist/` 全部 `.js`，若同时命中 `options._wxOpenIDX` 与 `/WeixinMember/OpenOrBindCardV2`，且后者所在文件不含 `privacyApiInterceptor` → `reject(new Error('登录版本有问题，请检查'))`。
- 白名单判断用了 `resolve(true)` 但**没有 return**，逻辑上仍会继续执行检查体（既有行为，不要"顺手修"）。

## 9. 三处必须记住的当前上下文

```
当前构建目标商场：新天地V3        （.env.local MALL）
当前分支：master                  （git branch --show-current）
通用层目录名：定制通用文件夹        （gulpfile.js:16 / build/config.js 硬编码 baseDir）
```
