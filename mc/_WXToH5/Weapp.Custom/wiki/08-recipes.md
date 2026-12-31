# 08 · 任务配方（可直接照做的操作序列）

> 基准：2026-09-11 · commit `469a2be66`。
> 本篇是**动作说明书**。原理见 [01](01-architecture.md)/[02](02-build-pipeline.md)/[05](05-routing.md)，规范见 [07](07-conventions.md)，陷阱见 [09](09-pitfalls.md)。
> 每个配方末尾都有校验命令。**所有配方都不含构建步骤** —— 构建由开发者手工执行（[07 §2 红线 1](07-conventions.md)）。

---

## 0. 通用前置：先摸清上下文（每个任务都做）

```bash
node bin/wxa.js status          # 当前商场、已有目录、共享层已有组件(sharedComponents)
cat .env.local                  # { "MALL": "商场名" }
```

`bin/wxa.js` 的完整 CLI（实测 usage）：

```
node bin/wxa.js status                        当前商场真实上下文
node bin/wxa.js audit [--path <dir>]          扫描违规(落盘后必跑)
node bin/wxa.js scaffold component <name>     生成合规组件骨架
node bin/wxa.js scaffold page <feature>       生成合规页面骨架

开关: --json  --dry-run  --mall <商场名>  --key <配置key>  --page home|user|custom
```

> ⚠️ `audit` 的路径参数是 **`--path <dir>`**，不是位置参数。

### 两个易混目录（必须分清）

| 目录 | 性质 | 怎么用 |
|---|---|---|
| `custom/定制模版/` | **初始化骨架源**，只有 3 个文件：`config/bin.js`、`config/route.js`、`extra/_variables.scss`（**没有 ext.json**） | 建新商场时复制一次，之后自管 |
| `custom/定制通用文件夹/` | **运行时共享层**，构建时自动合并进 dist（不覆盖商场同名文件） | **永远不要复制它的内容到商场目录** |

---

## 1. 配方 A —— 新增定制组件（配置中心驱动）

适用：首页 / 个人中心 / 自定义页要加一个后台可配的组件。

### A.0 前置信息

```
组件名（camelCase）  如 customSwiperPeek
配置 key（中文）     {商场}-小程序-{页面}-{功能}，如 南湾华发商都-小程序-首页-轮播组件
目标页面             首页 / 个人中心 / 自定义页
```

### A.1 首选：脚手架一键生成

```bash
node bin/wxa.js scaffold component customSwiperPeek --page home --key "南湾华发商都-小程序-首页-轮播组件"
```

生成：四件套 + `extra/templates/{name}.wxml` + `templateMapping_c.js` 映射占位，且 **import 路径已固化**（不必自己数 `../`）。
加 `--dry-run` 先看会写哪些文件。

### A.2 手写时的 5 个文件

**① 模板** `custom/{商场}/extra/templates/{name}.wxml`

```xml
<template name="customSwiperPeekCCode">
  <customSwiperPeek isLogin="{{isLogin}}" />
</template>
```

> **`name` 必须带 `CCode` 后缀**。`getData.js` 执行 `value + 'CCode'` 拼接，所以下一步 `templateMapping_c.js` 的 `value` **绝不能带 CCode**。

**② 组件四件套** `custom/{商场}/extra/components/{name}/index.{js,wxml,scss,json}`

```js
// index.js —— 配置中心驱动标准模式
import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
      observer (value) {
        if (value) this.loadData()
      },
    },
  },
  data: { show: false, list: [] },
  methods: {
    loadData () {
      getDataByTemplate2('{配置key}', '{name}', ['photo', 'link'])
        .then(list => {
          if (!list || !list.length) return
          this.setData({ show: true, list })
        })
        .catch(err => console.warn('[{name}]', err))
    },
  },
})
```

```json
// index.json —— usingComponents 必须绝对路径
{
  "component": true,
  "usingComponents": {
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

> 上面两个 import 路径对应「组件直接放 `extra/components/{name}/`」的**扁平**布局。
> 若放进分组目录 `extra/components/{组}/{name}/`，各加一层：`'../../commonBehavior'` / `'../../../extraUtils/getDataByTemplate2'`。
> **一定先 `ls` 核实**（[07 §6.4](07-conventions.md)）。

**③ 模板映射** `custom/{商场}/extra/page/templateMapping_c.js`

```js
module.exports = {
  templates: [{
    key: '南湾华发商都-小程序-首页-轮播组件',   // 中文，必须与 MCP 注册的 name 完全一致
    value: 'customSwiperPeek',                 // 组件标签名，不带 CCode
    convert: function (data) { return data },
  }],
}
```

**④ 页面 json** `{page}/index.json` 的 `usingComponents` 加：

```json
"customSwiperPeek": "/extra/components/customSwiperPeek/index"
```

**⑤ 页面 wxml** 顶部加：

```xml
<import src="/extra/templates/customSwiperPeek.wxml" />
```

常用页面路径：

```
首页      views/home/index_c/   （或 index/，以 route.js 为准）
个人中心  views/user/center/
自定义页  views/index/
```

### A.3 MCP 注册（不做则后台无法配置）

调用 `mp-mcp customComponent`：

```json
{
  "name": "南湾华发商都-小程序-首页-轮播组件",
  "template": "<customSwiperPeek isLogin=\"{{isLogin}}\"/>",
  "usedForType": 1,
  "mallName": "Mall测试商场",
  "html": "", "js": "", "css": ""
}
```

- `name` **必须**与 `templateMapping_c.js` 的 `key` 逐字一致。
- `usedForType`：`1` = 首页，`2` = 个人中心。
- 测试环境 `mallName: "Mall测试商场"`（mallId **11916**）。

### A.4 如果要覆盖标准页面

仅当目标是标准版 `Mall/views/index/`：

1. 在 `custom/{商场}/views/index/` 建四件套 `index.{js,json,wxml,scss}`
2. **在 `config/bin.js` 的 `act()` 里加 `copy('views/index')`** —— 否则文件不进 dist
3. wxml 的 template data **必须透传 `isLogin`**：

```xml
<template is="{{item.template}}"
  data="{{data:item, idx:idx, urlJson:urlJson,
         countdown:countdown, IsGrayTheme:IsGrayTheme,
         pageKey:pageKey, isLogin:isLogin}}" />
```

### A.5 校验

```bash
node bin/wxa.js audit --path custom/{商场}/extra/components/{name}
npx eslint custom/{商场}/extra/components/{name}
```

`audit` 覆盖：四件套齐全、`usingComponents` 绝对路径、无原生 `<image>`、无 `.wxss`、`templateMapping` value 不带 CCode、无行尾分号。**exit 0 才算完成。**

### A.6 六个常见错误

| 错误 | 后果 | 修复 |
|---|---|---|
| 跳过 MCP 注册 | 后台配不了组件 | 落盘后必须调 `customComponent` |
| 跳过模板映射 | 组件根本不渲染 | 补 `templateMapping_c.js` 的 key/value |
| `value` 带 `CCode` | 模板名拼成 `xxxCCodeCCode` | `value` 只写组件名 |
| json 用相对/完整项目路径 | 构建后找不到组件 | 用 `/extra/components/{name}/index` |
| 覆盖页面漏透传 `isLogin` | 依赖 isLogin 的组件不加载数据 | template data 补 `isLogin:isLogin` |
| 覆盖页面漏 `bin.js` 的 `copy` | 文件不进 dist | `act()` 加 `copy('views/index')` |

---

## 2. 配方 B —— 新增功能页面

### B.1 首选：脚手架

```bash
node bin/wxa.js scaffold page smartFindCar
```

### B.2 手写：四件套

`custom/{商场}/views/{featureName}/index.{js,wxml,scss,json}`

```js
// index.js —— 必须过 master.build，否则拿不到 pageExt/埋点/wrapStyle
const master = require('../../../utils/app/master.js')
Page(master.build({}))
```

```xml
<!-- index.wxml -->
<mc-head backdelta="1" homeurl="123123" title="智能寻车" />
<view class="page-container"></view>
```

```scss
// index.scss
@import "../../../extra/_variables";
.page-container { width: 100vw; min-height: 100vh; }
```

```json
// index.json
{
  "usingComponents": {
    "mc-head": "/components/mc-head/mc-head",
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

> `mc-head` 路径是 `/components/mc-head/mc-head` —— 基座组件**入口文件名与目录同名**，不是 `index`。
> 注意 `mc-shopping-head/` 目录里的入口也叫 `mc-head.js`，别搞混（[03 §3](03-mall-baseline.md)）。

### B.3 功能子路由 `custom/{商场}/config/{feature}.js`

```js
module.exports = [{
  rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/smartFindCar',
  path: '/index/index',
  subpackage: 'views/smartFindCar',
  isNew: true,
  meta: {
    businessSrc: 5,
    mrk: '',        // 第 B.5 步回填
  },
}]
```

### B.4 主路由汇入 `custom/{商场}/config/route.js`

```js
const smartFindCar = require('./smartFindCar')
module.exports = [...smartFindCar, ...otherRoutes]
```

> **不写进 `route.js` 的页面，构建会静默通过但 dist 里没有文件 → 运行时 404。**
> `custom()` 是**按 route.js 逐条搬运页面**的，不是整目录复制（[02](02-build-pipeline.md)）。
> 组件放 `extra/components/` 则不需要登记（`extra/` 是整体复制）。

### B.5 埋点注册（顺序不能错）

```
1. shell-mcp query_projects      → 拿 projectID
2. shell-mcp add_track_mark      → 添加埋点
3. shell-mcp query_track_marks   → 拿到 mrk 值
4. 回填 config/{feature}.js 的 meta.mrk
```

```json
// add_track_mark
{
  "marks": [{ "name": "页面名称", "trackType": "page", "scope": "CUSTOMIZED", "firstModule": 26 }],
  "projects": [projectID]
}
// query_track_marks
{ "keyword": "页面名称", "trackType": "Page", "scope": "CUSTOMIZED" }
```

> 注意 `add_track_mark` 的 `trackType` 是小写 `page`，`query_track_marks` 是大写 `Page`。
> `meta.mrk` 为空 → 该页**没有 PV 埋点且不报错**（[06 §4.4](06-runtime.md)）。

### B.6 校验

```bash
node bin/wxa.js audit --path custom/{商场}/views/{feature}
npx eslint custom/{商场}/views/{feature}
```

```
□ 四件套齐全（js/json/wxml/scss —— 不是 wxss）
□ config/{feature}.js 已建
□ config/route.js 已 require 并展开
□ rule 正则能匹配目标 H5 URL（手工验证）
□ meta.mrk 已回填
□ audit exit 0
```

---

## 3. 配方 C —— 初始化新商场

### C.0 禁止创建

**`app.json`、`project.config.json`** —— 由构建系统生成（`bin/a.js` 的 `createPageConfig` / `releaseProjectConfig`），手写必冲突。

### C.1 步骤

**① 更新 `.env.local`**（不提交 git，缺失则构建启动即崩）

```json
{ "MALL": "新商场名" }
```

> 商场名 = `custom/` 下的中文目录名，**逐字符精确**。
> `npm run bin:local` 可把 `custom/` 下所有商场回写进 `.env.local` 的 `list` 字段备查。

**② 从 `custom/定制模版/` 复制骨架**

```
custom/{商场名}/
├── config/
│   ├── route.js          ← 复制 custom/定制模版/config/route.js（空数组模板）
│   ├── bin.js            ← 复制 custom/定制模版/config/bin.js
│   └── ext.json          ← 见 ③，用命令拉取，模板里没有
├── extra/
│   └── _variables.scss   ← 复制 custom/定制模版/extra/_variables.scss 后改主题色（必须有）
└── views/
    └── home/index_c/     ← 首页定制（如需）
```

**③ 拉取 `ext.json`（不要手写）**

```bash
npm run ext 10232        # 参数是 mallId，写入 custom/{商场}/config/ext.json
```

> ⚠️ `npm run ext` 属于[红线 1](07-conventions.md) 禁止 agent 执行的命令，**请开发者手工执行**。

拉取后确认 `ext` 对象核心字段：

| 字段 | 说明 |
|---|---|
| `mallId` | 商场 ID（运营提供） |
| `appId` | 小程序 appid（微信公众平台） |
| `domain` | 接口域名，通常 `https://m.mallcoo.cn/` |
| `appName` | 小程序名 |
| `homePageUrl` / `homePageRoute` | 首页地址 / 路由 |
| `domain_res` / `domain_dynamicImagePath` | 资源 / 图片域名 |

拉取失败通常是 mallId 未注册 → 先去 mallcoo 后台建商场。

**④ 按需复制 `extra/` 文件**

```bash
node bin/wxa.js status   # 看 sharedComponents，共享层已有的一律不复制
```

共享层已有（**不要复制**）：`mc-image`、`mc-confirm`、`mc-switch`、`commonBehavior`、`getDataByTemplate2`、
`apis/{apiConfig,common,instance,upload,userApi}.js`、`extraUtils/*`（11 个）、`behaviors/{pageBehaviors,paginationBehaviors}.js`、
`extraComponents/mc-popup`、`extraComponents/memberQrcode`、`wxs/common.wxs`。

**⑤ 改 `extra/_variables.scss` 主题色**（复制来的是默认值）

### C.2 校验清单

```
□ 未创建 app.json / project.config.json
□ 样式是 .scss 不是 .wxss
□ _variables.scss 已建且改过主题色
□ ext.json 是 npm run ext 拉的，不是手写
□ extra 无与 定制通用文件夹 重复的文件
□ .env.local 的 MALL 已更新
```

---

## 4. 配方 D —— 从别的商场复用功能

核心原则：**先查共享层，已有的不复制；只搬页面文件 + 项目特有依赖；搬完精简路由。**

### D.1 步骤

**① 分析依赖** —— 读源页面 `index.js`，把所有 `import` 列出来。

**② 查共享层**

```bash
node bin/wxa.js status
ls custom/定制通用文件夹/extra/apis/
ls custom/定制通用文件夹/extra/extraUtils/
ls custom/定制通用文件夹/extraComponents/
```

**③ 按需复制**

| 类型 | 操作 |
|---|---|
| `views/{feature}/*` | ✅ 复制 |
| `views/{feature}/components/*` | ✅ 复制 |
| `views/{feature}/utils/*` | ✅ 复制 |
| `extra/` 下的 api / 组件 | ⚠️ 先查共享层，只复制没有的 |

**④ 配路由** —— 建 `config/{feature}.js` + 汇入 `config/route.js`。

**⑤ 精简** —— 删掉没用到的路由条目和组件，别留空目录。

### D.2 实例：复用「智能寻车」

```bash
# 查共享层
ls custom/定制通用文件夹/extra/extraUtils/getDataByTemplate2.js   # ✅ 已存在 → 不复制
ls custom/定制通用文件夹/extra/apis/park.js                       # ❌ 不存在 → 需复制

# 复制
cp -r custom/星河集团/views/park/smartFindCar/* custom/新商场/views/park/smartFindCar/
cp -r Mall/views/park/components/ParkMenu       custom/新商场/views/park/components/
cp    Mall/views/park/utils/util.js             custom/新商场/views/park/utils/
cp    custom/星河集团/extra/apis/park.js        custom/新商场/extra/apis/
```

### D.3 复制后必查 import 路径

源商场与目标商场的目录**深度可能不同**，直接搬过来的相对路径经常错一层。逐个 `ls` 核实（[07 §6.4](07-conventions.md) 有基准表）。

### D.4 校验

```bash
node bin/wxa.js audit --path custom/{商场}/views/{feature}
npx eslint custom/{商场}/views/{feature}
```

---

## 5. 配方 E —— 覆写一个标准版页面

### E.1 三种意图，三种写法

| 意图 | route.js 写法 | 效果 |
|---|---|---|
| 完全替换页面实现 | 命中 `rule` 的条目，**不写 `retain`** | 标准页被清空成 `Page({data:{}})`，你的文件生效 |
| 保留标准页内容，只加东西 | `retain: true` | 标准页内容保留 |
| **只改路由属性**（如加 `auth`），页面代码不动 | `replaceattr: true` | 只合并属性，不搬文件 |

> **漏写 `retain` 是高频事故**：标准页会被清空，线上表现为白屏（[05](05-routing.md)、[09](09-pitfalls.md)）。

### E.2 首页替换

```js
{ rule: '...', path: '/home/index', subpackage: 'views/home/index_c', isHome: true, ... }
```

`isHome: true` → `createPageConfig` 会 `pages.unshift(该页)`，顶到 `dist/app.json` 的 `pages[0]`。

### E.3 别忘了 `bin.js`

覆写 `views/index/` 这类**不在 route.js 逐条搬运范围内**的目录时，要在 `custom/{商场}/config/bin.js` 的 `act()` 里显式 `copy('views/index')`。

---

## 6. 配方 F —— 找一个页面的跳转链接

组件里的「查看更多」要跳到某个页面时：

```
1. 先查 Mall/utils/route/routeConfig.js（33 域 / 268 规则）找目标页的 rule
2. 再查 custom/{商场}/config/route.js 看本商场是否覆写/新增
3. 用 getPageUrl 拼 —— 注意它在 custom 层，不在 Mall/
```

```js
import { getPageUrl } from '../../extra/extraUtils/extraUtils'
import { goRoutePage } from '../../../utils/route/route.js'

// getPageUrl 收「数组」入参，返回值要展开使用
goRoutePage(...getPageUrl(['shop', shopId]))
```

> `getPageUrl` **不在 `Mall/` 基座**，真身是 `custom/{商场}/extra/extraUtils/extraUtils.js`（共享层也有一份）。
> `goRoutePage(url, routeType, useH5, needAuth)` 的**第一个参数是 H5 网址**，由 `findRouter` 反查成小程序路径（[05](05-routing.md)）。

更省事的做法：WXML 上直接用基座给的 `gotoPage`

```xml
<view bindtap="gotoPage" data-url="{{h5Url}}" data-routeType="navigateTo" />
```

专用 skill：`route-link-finder`。

---

## 7. 配方 G —— 定制 app 级 / 页面级生命周期钩子

```js
// custom/{商场}/extra/customStruts.js
var struts = {
  app: {
    onLaunch: [{ url: '../../extra/behaviors/myLaunch.js', eventName: 'execute' }],
  },
  page: {
    afterLoad: [{ url: '../../extra/behaviors/myHook.js', eventName: 'execute' }],
  },
}
module.exports = { config: struts }
```

```js
// custom/{商场}/extra/behaviors/myHook.js
var IMaster = require('../../utils/IMaster.js')
var Hook = IMaster.create()
Hook.prototype.initialize = function (page, options) {
  // page 是页面实例
}
module.exports = { execute: Hook }
```

四条硬约束（[06 §2~§4](06-runtime.md)）：

1. `page` 只有 **`preLoad` / `afterShow` / `afterLoad`** 三个 key 可用，写别的**静默失效**。
2. `url` 是 `require` 相对路径，**基准是 `dist/utils/struts/`**。
3. 事件用 `new Fn(...)` 调用 → 必须是**可 new 的构造器**，箭头函数会被 try/catch 静默吞掉。
4. 定制事件永远排在标准事件**之后**，无法插队。

---

## 8. 配方 H —— 加一个接口调用

```js
import { invokeAPI } from '../../../utils/common.js'
const api = require('../../../utils/config/api.js')

async loadList () {
  const res = await invokeAPI(api.ApiRootUrl_Shopping + 'Shop/GetList', {
    mallId: getApp().globalData.mallId,
    pageIndex: 1,
  }, { isShowLoading: true })
  if (res.m !== 1) return
  this.setData({ list: res.d.List || [] })
}
```

五条要点（[06 §6](06-runtime.md)）：

1. **不要同时用 `await` 和 `successCallback`** —— 传了 `successCallback` 就永不 resolve。
2. 成功判据 `res.m === 1`，数据在 `res.d`。
3. token 由 `invokeAPI` 自动注入到 **`data.Header.Token`**，不用你管。
4. 域名常量都在 `utils/config/api.js`，**不要硬编码域名**（测试/生产靠 `globalData.domain` 反解自动切）。
5. 商场专属接口放 `custom/{商场}/extra/apis/{name}.js`，组件里 `import { xx } from '../../apis/{name}'`（扁平布局）。

---

## 9. 配方 I —— 发布 / 记录版本

```
publish-miniprogram skill        → 发体验版/正式版 + createTemplate
release-history-tracker skill    → 发布后记录本次迭代
```

发布相关命令（`npm run build` / `release`）由**开发者手工执行**。`gulp release` 是交互式确认（`releaseConfirm`），并且会跑 `checkLoginVersion` 门禁：

> 非白名单商场（白名单只有 `恒隆集团v2` / `香港置地` / `荟聚`）若检测到登录版本不一致，**直接 reject 构建**。

---

## 10. 配方选择速查

| 你要做的事 | 配方 | 关键动作 | 相关 skill |
|---|---|---|---|
| 首页/个人中心加后台可配组件 | A | 模板 CCode + templateMapping + MCP 注册 | `create-custom-component` |
| 加一个新页面 | B | `master.build` + route.js 登记 + meta.mrk | `create-page` |
| 从零建商场 | C | 复制 `定制模版` + `npm run ext` | `create-project` |
| 搬别的商场的功能 | D | 查共享层 → 按需复制 → 改 import | `feature-reuse` |
| 改标准页 | E | `retain` / `replaceattr` 选对 | — |
| 找跳转链接 | F | `getPageUrl` + `goRoutePage` | `route-link-finder` |
| 挂生命周期钩子 | G | `customStruts.js`（只 3 个 key） | — |
| 调接口 | H | `invokeAPI` + `res.m===1` | `common-utils-helper` |
| 发版 | I | 交给开发者 | `publish-miniprogram` |
| 设计稿转代码 | — | — | `figma-to-component` / `relay-to-component` / `zero-ui-to-code` |
| 查接口日志 | — | 用 TraceId | `query-trace-logs` |
| 后台加换礼/优惠 | — | 需 CardVoucherID | `add-gift` / `add-promotion` |

完整 skill 索引见 [10-tooling.md](10-tooling.md)。
