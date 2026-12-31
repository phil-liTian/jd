# 02 · 构建链

> ⛔ 读这一篇是为了**理解**构建，不是为了执行构建。AI 不跑任何构建命令。

## 1. 两套构建系统并存

| 维度 | `gulpfile.js`（legacy） | `gulpfile2.js`（模块化） |
|---|---|---|
| 行数 | 661 | 151（逻辑下沉到 `build/tasks/`） |
| 命令后缀 | 无 | `2` |
| 承载脚本 | `gulp` `gulp:dev` `gulp:ts` `build` `release` `toolrelease` `iconfont` | `gulp2` `gulp:dev2` `gulp:ts2` `build2` `release2` `toolrelease2` `iconfont2` |
| **生产路径** | ✅ **`npm run build` / `release` 仍走 legacy** | 增量迁移中 |
| 共享 | `bin/a.js` `bin/ts.js` `bin/utils.js` `bin/svg.js` `plugins_config.json` `.env.local` | 同上 + `build/config.js` |

**新构建逻辑优先放 `build/tasks/`，但不要以为 `npm run build` 会执行它。**

## 2. legacy 流水线编排（`gulpfile.js:534-607`）

```js
exports.scripts = series(                       // npm run gulp（开发 + watch）
  cleanCustom,
  parallel(custom, mall),                       // 并行复制两层
  customComponents,
  setAppId,
  parallel(utils, prependScssVar, ext, streamTask1, cb => streamTask2(cb), deleteUtils),
  customBin.act,                                // 商场钩子
  customBin2.act2,                              // 通用层钩子
  scss,                                         // 编译 SCSS
  checkLoginVersion,                            // 构建失败门
  svg,
  parallel(watchCustom, watchCommon, watchScss)  // 进入监听
)

exports.build = series(                         // npm run build
  releaseConfirm,                               // ← inquirer 交互确认
  cleanCustom, parallel(custom, mall), customComponents,
  parallel(utils, prependScssVar, ext, streamTask1, cb => streamTask2(cb, true), deleteUtils),
  customBin.act, customBin2.act2, scss, checkLoginVersion,
  releaseConfig                                 // ← 注入生产 AppId / 插件
)

exports.release   = 同 build（streamTask2 不传 setPlugin）
exports.toolrelease = 去掉 releaseConfirm 与 releaseConfig（供 CI）
exports.ts        = releaseConfirm → tsTask → …（TS 先编译再复制）
exports.iconfont  = series(svg)
```

### legacy 关键 task 一览

| 行号 | task | 干什么 |
|---|---|---|
| 36 | `streamTask1` | 调 `createRouteConfig` 生成 `dist/utils/route/routeConfig.js` |
| 43 | `streamTask2(cb, setPlugin)` | 调 `createPageConfig` 生成 `dist/app.json`；`setPlugin=true` 时注入插件 |
| 50 | `prependScssVar` | prepend `_variables.scss` / `extra.scss` / `customapp.js` 三个注入点 |
| 93 | `utils` | `custom/{商场}/extra/utils/**` → **`dist/utils/`**（特例） |
| 101 | `deleteUtils` | `fs.unlinkSync` 逐条删 `dist/extra/utils` 下文件（**遇子目录会崩**） |
| 120 | `ext` | `custom/{商场}/config/ext.json` → `dist/ext.json` |
| 129 | `mall` | `Mall/**` → `dist/`（含排除表） |
| 137 | `scss` | 编译 `dist/**/*.scss` → `.wxss` |
| 166 | `custom` | `extra/` 整体复制 + 按 route 条目逐页面搬运 + `copyCommonDirNotCover()` |
| 214 | `customComponents` | 分包内 `components/` 复制 |
| 254 | `jsonUniq` | app.json 页面数组去重 |
| 274/310/344 | `watchCustom` / `watchCommon` / `watchScss` | 文件监听 |
| 380 | `cleanCustom` | 清 dist |
| 391/405 | `confirm` / `releaseConfirm` | inquirer 交互确认 |
| 478 | `releaseConfig` | 调 `bin/a.js` 注入发布配置 |
| 513 | `setAppId` | 写测试/生产 AppId 到 `project.config.json` |
| 529 | `copyCommonDirNotCover` | `copyWithoutOverwrite(custom/定制通用文件夹/**, dist)` |
| 611 | `checkLoginVersion` | **构建失败门**，见 [00 §8](00-facts.md) |

### `custom()` 的核心逻辑（`gulpfile.js:166`）★

```js
function custom () {
  // 1. extra 整体复制（排除 .ts）
  src([`./custom/${customRoot}/extra/**/*`, `!./custom/${customRoot}/extra/**/*.ts`])
    .pipe(dest('dist/extra'))
  // 2. 逐条按 route 条目复制页面所在目录
  for (const item of customRoute) {
    if (item.replaceattr) continue        // 只改属性 → 跳过文件复制
    ...
  }
  ...copyCommonDirNotCover()
}
```

> **这是最重要的构建事实**：`views/` 下的页面**不是整体复制**，而是按 `config/route.js` 声明逐条搬运。**没写进 route.js 的页面目录，构建后在 dist 里根本不存在**（构建不报错，页面 404）。
> 而 `extra/` 是整体复制 → 新增组件放 `extra/components/` **不需要**改 route.js。

## 3. gulpfile2 流水线（`gulpfile2.js`）

```js
const baseBuild = series(
  cleanDist, copyAll, copyCustomComponents, setAppId,
  parallel(copyUtils, prependScssVar, copyExt, createRoutes, cb => createPages(cb), cleanUtils),
  customBin.act, customBin2.act2,
  compileScss, checkLoginVersion, compileSvg
)
const devBuild  = series(devConfirm, baseBuild, parallel(watchCustom, watchCommon, watchScss))
const prodBuild = series(releaseConfirm, cleanDist, copyAll, copyCustomComponents,
  parallel(copyUtils, prependScssVar, copyExt, createRoutes, cb => createPages(cb, true), cleanUtils),
  customBin.act, customBin2.act2, compileScss, checkLoginVersion, applyReleaseConfig)
const tsBuild   = series(releaseConfirm, cleanDist, tsTask, copyAll, ...)
```

| export | = | npm script |
|---|---|---|
| `scripts2` / `default` | `devBuild` | `gulp2` |
| `build2` | `prodBuild` | `build2` |
| `release2` | `prodBuild`（**同一个 task**） | `release2` |
| `ts2` | `tsBuild` | `gulp:ts2` |
| `toolrelease2` | `toolBuild`（无确认） | `toolrelease2` |
| `quick2` | `quickBuild` | ❌ **无对应 npm script** |
| `iconfont2` | `series(compileSvg)` | `iconfont2` |
| `clean` / `copy` / `compile` / `watch` | 单任务，供调试 | — |

### `build/` 目录结构

| 文件 | 导出的 task |
|---|---|
| `build/config.js` | 全局配置常量（39 行） |
| `build/tasks/clean.js` | `cleanDist` `cleanUtils` |
| `build/tasks/copy.js` | `copyMall` `copyExt` `copyUtils` `copyCustom` `copyCustomComponents` `copyCommonDirNotCover` `copyAll` |
| `build/tasks/compile.js` | `compileScss` `prependScssVar` `compileSvg` |
| `build/tasks/config.js` | `createRoutes` `createPages` `setAppId` `devConfirm` `releaseConfirm` `applyReleaseConfig` `checkLoginVersion` `loadCustomBin` |
| `build/tasks/watch.js` | `watchCustom` `watchCommon` `watchScss` `watchTs` |

`build/config.js` 真实内容要点：

```js
const baseDir = '定制通用文件夹'
const envLocal = fs.readJsonSync(path.join(_root, '.env.local'))   // 缺失即崩
const customRoot = envLocal.MALL
const paths = { src: 'dist/**/*.scss', exclude: ['!dist/node_modules/**/*.scss'] }
const mallExcludePaths = ['!Mall/package.json', '!Mall/package-lock.json',
  '!project.private.config.json', '!Mall/gulpfile.js', '!Mall/checkTrackConfig.js']
const loginVersionWhiteList = ['恒隆集团v2', '香港置地', '荟聚']
```

> **SCSS 编译源是 `dist/**/*.scss`，不是源码目录** —— 先 copy 后编译。这也是"AI 不能验证样式编译结果"的根因。

### ❌ `build/README.md` 里不存在的东西

| 文档声称 | 实际 |
|---|---|
| `@/*` `@custom/*` `@mall/*` `@utils/*` `@components/*` `@pages/*` `@static/*` `@project/*` `@extra/*` `@config/*` `@common/*` 共 11 个路径别名 | **全仓 grep 仅命中 README 自身与 `AGENTS.md:85` 的转述**。`tsconfig.json` 的 `paths` 是空 `{}` |
| `build/tasks/pathResolver.js` + `generatePathConfig()` | 文件不存在 |
| `tsconfig.paths.json` / `jsconfig.json` | 不存在 |
| `npm run path-config` / `npm run quick2` | package.json 里不存在 |

**写 `@custom/xxx` 会直接 module not found。** 引用规则仍是：先 `ls` 确认目标文件，再逐层数 `../`。

## 4. `bin/` 脚本清单

| 文件 | 职责 |
|---|---|
| `bin/a.js`（298 行） | **构建核心**。`createRouteConfig` / `createPageConfig` / `releaseObjectConfig` / `releaseProjectConfig` / `releaseExtConfig` / `releaseAppJsonConfig` |
| `bin/utils.js`（33 行） | `copyWithoutOverwrite` —— 不覆盖式递归复制，实现"商场优先于通用层" |
| `bin/setExtJson.js` | `npm run ext {mallId}` 入口，写 `dist/ext.json` |
| `bin/extJsonConfig.js` | mallId → appId 等的本地映射表 |
| `bin/mall_list.js` | `npm run bin:local`，回写 `.env.local` 的 `list` |
| `bin/ts.js` | `tsTask`：编译 `custom/{商场}` 的 `.ts`，产物 `dest('./')` **写回源码目录** |
| `bin/svg.js` | SVG → iconfont，套用 `svgIconfontTemplate.wxss` 模板 |
| `bin/wxa.js` | **自研门禁 CLI**（`status` / `scaffold` / `audit`），见 [10](10-tooling.md) |

### `bin/a.js` 的三件事

**① `createRouteConfig`** — 合并路由，输出 `dist/utils/route/routeConfig.js`。算法见 [05 §4](05-routing.md)。

**② `createPageConfig`** — 合并页面清单，输出 `dist/app.json`：

```
isHome                        → app_pages.unshift(page)    成为启动页
subpackage 命中标准 root      → 该分包内 push（剥掉 root 前缀）
subpackage 为 custom / pages  → 落主包
其余                          → 新建 { root, pages: [...] } 分包
```

**③ 发布配置注入**（release 流程）：

| 函数 | 改写目标 |
|---|---|
| `releaseProjectConfig` | `dist/project.config.json`：生产 AppId `wx06618861d3c19fc8` / 测试 `wxdce05c1655ba15bd`，开 `compileHotReLoad` |
| `releaseExtConfig` | `dist/ext.json`：读 `custom/{商场}/config/package_config.json` 的 `configs[0]`（`MallID`/`AppID`/`plugins`），覆写 `extAppid` 与 `ext.{mallId, appId, homePageUrl, domain, domain_res}` |
| `releaseAppJsonConfig` | `dist/app.json` 的 `plugins`：按 `package_config.json` 声明的名字查 `plugins_config.json` 注入 |

## 5. `dist/ext.json` 有三条互相覆盖的写入路径 ⚠️

| 优先级 | 写入者 | 源 | 时机 |
|---|---|---|---|
| 低 | `bin/setExtJson.js`（`npm run ext`） | `bin/extJsonConfig.js` 映射表 | 手动执行 |
| 中 | `gulpfile.js:120` `ext()` | `custom/{商场}/config/ext.json` | 每次构建 |
| **高** | `bin/a.js` `releaseExtConfig` | `custom/{商场}/config/package_config.json` `configs[0]` | release 流程 |

**先跑 `npm run ext` 再构建 → 改动被 custom 版覆盖。要持久化改动，改 `custom/{商场}/config/ext.json` 和 `package_config.json`，不要改 `dist/ext.json`。**

## 6. 构建钩子 `act` / `act2`

`gulpfile.js` ≈L480-535：

```js
let customBin  = { act:  () => Promise.resolve() }   // 默认空桩
let customBin2 = { act2: () => Promise.resolve() }
if (fs.existsSync(`./custom/${customRoot}/config/bin.js`)) {
  customBin = require(`./custom/${customRoot}/config/bin.js`)
}
if (fs.existsSync(`./custom/${baseDir}/config/bin.js`)) {
  customBin2 = require(`./custom/${baseDir}/config/bin.js`)
}
```

| 钩子 | 来源 | 签名 | 用途 |
|---|---|---|---|
| `act` | `custom/{商场}/config/bin.js` | `() => Promise<void>` | 商场专属补充搬运 |
| `act2` | `custom/定制通用文件夹/config/bin.js` | `() => Promise<void>` | 全商场统一补充搬运 |

调用位置：`custom` 复制之后、`scss` 编译之前。

**约束：必须返回 Promise**（gulp 靠它判定 task 结束），返回 `undefined` 会导致 `did not complete`。

**风险：`gulpfile.js` 取的是 `customBin.act`。给商场写只导出 `act2` 的 `bin.js` → 探测成功但 `.act` 为 `undefined` → 流水线抛错。** 商场级 `bin.js` 一律只导出 `act`；只有通用层导出 `act2`。

通用层实例（`custom/定制通用文件夹/config/bin.js` 全文）：

```js
const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`]).pipe(dest(`dist/${name}`)).on('end', resolve)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('views/user/obc')])
    resolve()
  })
}
module.exports.act2 = act
```

> 反直觉：通用层的 `bin.js` 自己也读 `.env.local`，`copy()` 的源是**当前商场**的 `views/user/obc`，不是通用层自己的目录。它是"给所有商场统一补搬一个目录"的钩子。

## 7. 插件注入：`plugins_config.json`

微信第三方插件注册表，29 个条目，被 `bin/a.js` `releaseAppJsonConfig()` 消费。

```json
{
  "livePlayerplugin": {
    "content": { "version": "1.2.4", "provider": "wx2b03c6e691cd7370" },
    "root": "",
    "title": "直播"
  },
  "businessCirclePlugin": {
    "content": { "version": "2.6.0", "provider": "wxfab2bf944bfc4da6" },
    "root": "views/general",
    "title": "商圈"
  }
}
```

| 字段 | 含义 |
|---|---|
| `content` | 原样写进 app.json 的 `{ version, provider }` |
| `root` | 空串 = 注入主包；非空 = 注入该 root 的分包 |
| `title` | 中文说明（仅人读） |

全部 key：`livePlayerplugin` `businessCirclePlugin` `mapPlugin` `TMPlugin` `chatbot` `indoorsaas` `WechatSI` `indoormap` `GMSPlugin` `ARPlugin` `AIPlugin` `QYPlugin` `JMPlugin` `bynPlugin` `bluetoothPosition` `syBillPlugin` `pluginOauth` `studentVerify` `captcha4` `aipj-plugin` `aipj-plugin-dyc` `hello-page` `contactPlugin` `AdPlusPlugin` `materialPlugin` `aipj-plugin-liantou` `routePlan` `jcapPlugin` `tdfp-plugin`

商场通过 `custom/{商场}/config/package_config.json` 的 `plugins` 字段按名字引用。

## 8. TS 的特殊处理

```
custom/{商场}/**/*.ts  ──tsTask(gulp-typescript)──> 同目录 .js（写回源码目录！）
                        ──copy 阶段过滤 .ts──────> 不进 dist
```

**后果：TS 商场的 `.js` 是提交进仓库的编译产物。** 只有 29/197 个商场用 TS（166 个 `.ts` vs 6340 个 `.js`）。改 TS 商场时要意识到同目录的 `.js` 是生成物。

## 9. 构建产物的意外内容（别"顺手清理"）

| dist 路径 | 为什么在那里 |
|---|---|
| `dist/config/`（含 `bin.js` `route.js` `ext.json`） | `copyCommonDirNotCover` 整目录复制通用层的副作用，构建期文件进了运行时产物 |
| `dist/extraComponents/` | 通用层 `extraComponents/` 与 `extra/` 平级 |
| `dist/utils/` 里混入商场文件 | `extra/utils/` 特例搬运 |
