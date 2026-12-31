# 01 · 三层合并架构

> 核心问题：**我写的这个文件，构建后会去 `dist/` 的哪里？** 这一篇回答它。

## 1. 三层模型

```
┌─────────────────────────────────────────────┐
│  custom/{商场名}/     商场定制层（最高优先级）  │
├─────────────────────────────────────────────┤
│  custom/定制通用文件夹/  通用层（无条件叠加）    │
├─────────────────────────────────────────────┤
│  Mall/                标准版基座（git 子模块）  │
└─────────────────────────────────────────────┘
                    ↓ gulp
                  dist/  ← 微信开发者工具打开这里
```

**优先级：商场层 > 通用层 > 基座。**

但注意实现方式与直觉不同：

| 直觉 | 实际 |
|---|---|
| "先复制 Mall，再用 custom 覆盖"（串行） | 两套 gulpfile 都是 `parallel(custom, mall)` / `copyAll = parallel(copyCustom, copyMall)` |
| 优先级靠任务先后顺序保证 | 优先级靠**不覆盖式复制**（`bin/utils.js` 的 `copyWithoutOverwrite`）+ 排除表保证 |

`copyCustom` 用同步 `fs.copySync` 并在内部 `await copyCommonDirNotCover()`；`copyMall` 走 gulp stream 异步。通用层用 `overwrite: false` 语义铺进 `dist/`，**已存在的文件跳过** → 商场文件天然优先。

## 2. 目录映射表（源码 → dist）★核心

| 源码位置 | dist 位置 | 机制 |
|---|---|---|
| `Mall/**` | `dist/**` | 整体复制，排除 5 个文件（见 §3） |
| `custom/{商场}/extra/**`（除 `.ts`） | `dist/extra/**` | **整体复制** |
| `custom/{商场}/extra/utils/**` | **`dist/utils/**`** ⚠️ | `gulpfile.js:93` `utils()` 特例搬运；随后 `deleteUtils()` 删掉 `dist/extra/utils` |
| `custom/{商场}/views/{mod}/{page}/` | `dist/views/{mod}/{page}/` | **按 `config/route.js` 声明逐条搬运**，没声明就不进 dist |
| `custom/{商场}/custom/**` | `dist/custom/**` | 首页等根级页面，落主包 |
| `custom/{商场}/pages/**` | `dist/pages/**` | 根包页面覆盖 |
| `custom/{商场}/newPackage/**` | `dist/newPackage/**` | 商场自建分包 |
| `custom/{商场}/{分包}/components/**` | `dist/{分包}/components/**` | `customComponents()` 单独处理 |
| `custom/定制通用文件夹/**` | `dist/**` | `copyWithoutOverwrite`（不覆盖已有） |
| `custom/定制通用文件夹/extraComponents/**` | **`dist/extraComponents/**`** ⚠️ | 与 `extra/` **平级**，不在 `dist/extra/` 下 |
| `custom/定制通用文件夹/config/**` | `dist/config/**` | 整目录复制的副作用，构建期文件进了运行时产物（**既有行为，别清理**） |
| `custom/{商场}/config/ext.json` | `dist/ext.json` | `gulpfile.js:120` `ext()` |
| `custom/{商场}/config/route.js` + `Mall/utils/route/routeConfig.js` | `dist/utils/route/routeConfig.js` | `bin/a.js` `createRouteConfig` 合并 |
| `custom/{商场}/config/route.js` + `Mall/app.json` | `dist/app.json` | `bin/a.js` `createPageConfig` 合并 |
| `custom/{商场}/extra/_variables.scss` | prepend `@import "../../extra/variables";` 到 `dist/static/asset/_variables.scss` | `prependScssVar()` |
| `custom/{商场}/extra/extra.scss` | prepend `@import "../../extra/extra";` 到 `dist/static/asset/reset.scss` | 同上 |
| `custom/{商场}/extra/customapp.js` | 内容 prepend 到 `dist/app.js`，**源文件随后被 `fs.unlinkSync` 删除** | 同上 |
| `custom/{商场}/extra/customStruts.js` | 不搬运；**运行时**由 `dist/utils/struts/struts.js` `require('../../extra/customStruts.js')` | 见 [06](06-runtime.md) |
| `custom/{商场}/svgs/**` | 经 `bin/svg.js` 生成 iconfont wxss | `compileSvg` |
| `custom/{商场}/**/*.ts` | **不进 dist**，被 copy 阶段过滤；须先经 `tsTask` 编译成 `.js` 写回**源码目录** | `bin/ts.js` |

### 三个最容易搞错的目录

```
extra/                  → dist/extra/            ✅ 直觉正确
extraComponents/        → dist/extraComponents/   ⚠️ 在 dist 根，不在 extra 下
extra/utils/            → dist/utils/             ⚠️ 被"提"到根，且 dist/extra/utils 被删
```

对应的运行时引用路径：

```json
"mc-image":  "/extra/components/mc-image/index"
"mc-popup":  "/extraComponents/mc-popup/index"
```

```js
// extra/utils/foo.js 的运行时路径是 /utils/foo，不是 /extra/utils/foo
```

> `extra/utils/` 只有 5 个商场在用（`长沙IFS-会员OfficeClub`、`南翔印象城`、`南通印象城`、`阿拉丁埋点`、`上海七宝万科广场`），全是扁平文件。`deleteUtils()` 用 `fs.unlinkSync` 逐条删，**放子目录会抛 EISDIR 让构建失败**。放商场私有工具请用 `extra/extraUtils/`（44 个商场在用，无特例）或自建目录名如 `新天地V3` 的 `extra/utilsv3/`。

## 3. `Mall/` 复制时的排除表

`build/config.js` `mallExcludePaths`：

```js
['!Mall/package.json', '!Mall/package-lock.json', '!project.private.config.json',
 '!Mall/gulpfile.js', '!Mall/checkTrackConfig.js']
```

目的：避免子模块自带的构建配置污染根仓库配置。

## 4. `custom/` 顶层目录频次（199 个目录统计）

| 子目录 | 商场数 | 职责 |
|---|---|---|
| `config/` | 197 | **唯一必需目录**。`route.js` / `ext.json` / `package_config.json` / `bin.js` |
| `extra/` | 179 | 定制资源根，跨页面共享代码的家 |
| `views/` | 168 | 页面覆盖/新增，层级对齐 `Mall/views/{module}/` |
| `custom/` | 74 | 首页等根级页面（**与外层 `custom/` 同名，注意语境**） |
| `newPackage/` | 43 | 商场自建分包 |
| `pages/` | 41 | 根包页面覆盖 |
| `svgs/` | 12 | iconfont 源 SVG |
| `@types/` | 6 | TS 类型补充 |
| `utils/`（顶层） | 5 | 少数商场直挂 |

## 5. `extra/` 二级目录频次（179 个含 extra 的商场）

| 目录 | 商场数 | dist 引用前缀 |
|---|---|---|
| `components/` | 170 | `/extra/components/` |
| `apis/` | 100 | `/extra/apis/` |
| `images/` | 51 | `/extra/images/` |
| `extraUtils/` | 44 | `/extra/extraUtils/` |
| `templates/` | 42 | `/extra/templates/` |
| `behaviors/` | 33 | `/extra/behaviors/` |
| `wxs/` | 15 | `/extra/wxs/` |
| `styles/` | 12 | `/extra/styles/` |
| `utils/` | 5 | **`/utils/`** ⚠️ 特例 |

## 6. 为什么 `usingComponents` 必须写绝对路径

源码相对深度与 dist 相对深度**不保证一致**，因为：

1. `bin/a.js` 会把页面 path 改写成 `'/' + subpackage + path`；
2. `createPageConfig` 按分包 root **剥掉或加上前缀**（`item.path.replace(subp, '')`）；
3. `custom()` 按 route 条目**重新组织目录**；
4. `extra/utils/` 这类特例会整体移位。

绝对路径以 dist 根为基准，是唯一稳定写法。实测 12861 处引用里 87% 是绝对路径。

```json
✅ "mc-image": "/extra/components/mc-image/index"
✅ "mc-popup": "/extraComponents/mc-popup/index"
✅ "mc-confirm": "/extra/components/mc-confirm/mc-confirm"   // 文件名不是 index，特例
❌ "mc-image": "../../../extra/components/mc-image/index"
```

## 7. 两套组件文件名约定并存 ★

| 层 | 约定 | 示例 |
|---|---|---|
| **`Mall/components/`** | **文件名 = 目录名** | `Mall/components/mc-navbar/mc-navbar.js` |
| **`custom/*/extra/components/`** | **文件名 = `index`** | `custom/新天地V3/extra/components/home-explore/index.js` |

基座还有 4 个目录名 ≠ 文件名的例外，见 [03](03-mall-baseline.md#组件命名规律)。通用层也有一个例外：`mc-confirm/mc-confirm.js`。

## 8. 非商场的特殊目录（放在 `custom/` 下但不是商场）

| 目录 | 文件数 | 性质 |
|---|---|---|
| `定制通用文件夹` | 46 | **通用层**，`gulpfile.js:16` 硬编码 `baseDir`，每次构建无条件叠加 |
| `custom/Mall` | 3 | ⚠️ 与根 `Mall/` 子模块**同名不同物**，是个只有 config 的可构建"商场" |
| `aibee_sdk` | 69 | VR 室内导航 SDK，无 `route.js` 不可单独构建 |
| `park1903` | 105 | 停车模块 1903 版快照 |
| `社群` / `社群1.0` | 134 / 64 | 社群功能两代 |
| `京东小魔方` | 53 | 第三方渠道接入 |
| `阿拉丁埋点` / `埋点` | 7 / 4 | 第三方统计 / 埋点基线 |
| `定制模版` | 3 | 另一套更瘦的模板 |
| `金币乐园` | 8 | 对应 `ext.goldParadise` 开关 |
| `数村电商` / `银泰电商` / `全城热逛` | 13/23/22 | 电商导购模块 |
| `微信对话平台Demo` | 10 | Demo，非生产 |
| `跳转第三方加会员认证` | 6 | 组合能力 |
| `荟聚集团_bak` / `西安熙地港_bak` | 327 / — | ⚠️ 归档快照，**带完整 route.js 能被误构建** |
| `大悦城通用` / `TaiKooLi_ForMe` / `aibee_sdk` | — | 无 `route.js`，不可构建（共 3 个） |

## 9. 商场目录命名形态

绝大多数是纯中文名。含拉丁字母/数字的 35 个：

```
BFC外滩国际金融中心 ITC NESpace TX淮海 TX长沙年轻力中心 ZX创趣场
客+Village 星河COCO 北京IFC 重庆IFS 长沙IFS 长沙IFS-会员OfficeClub
华熙LIVE五棵松 首开LONG街 吉宝PAC 龙凤PRSCO 厦门SM商业城
星河龙岗CPP 成都环贸ICD 欢乐海岸PLUS 朝阳大悦城(NoChooseHabit) ...
```

| 子类 | 实例 | 注意 |
|---|---|---|
| 版本后缀 | `新天地V2` / `新天地V3` / `恒隆集团v2` | **V 大小写不统一**，`.env.local` 必须精确 |
| PAAS/PASS | `联投PAAS` / `招商集团PAAS` / `大悦城PASS` | `PASS` 是历史拼写错误，**不要顺手修正** |
| `_bak` | `荟聚集团_bak` | 归档但可构建 |
| 带括号 | `朝阳大悦城(NoChooseHabit)` | shell 下必须引号包裹 |
| `-` 变体 | `长沙IFS-会员OfficeClub` / `万达-南京江宁` | 同品牌子项目 |

**mallId 不出现在目录名里**，一律在 `config/ext.json` 的 `ext.mallId`。
