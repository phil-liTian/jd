# 09 · 反直觉陷阱清单

> 基准：2026-09-11 · commit `469a2be66`。
> 这里收录的都是**"按常识写就会错"**的地方。每条给：现象 → 原因 → 正确做法。
> 大部分陷阱的共同特征是 **静默失败**（不报错、不中断、只是结果不对），所以必须提前知道。

**按危害排序的 Top 8**（时间紧只看这些）：

| # | 一句话 | 后果 |
|---|---|---|
| [P1](#p1-新增页面忘记写进-routejs) | 新页面没写进 `route.js` | dist 里没文件，运行时 404 |
| [P2](#p2-覆写标准页漏写-retain) | 覆写标准页漏 `retain` | 标准页被清空 → 白屏 |
| [P3](#p3-invokeapi-传了-successcallback-又-await) | `await` + `successCallback` 混用 | Promise 永久 pending |
| [P4](#p4-customstruts-里写了骨架外的-key) | `customStruts` 写骨架外 key | 钩子静默不生效 |
| [P5](#p5-getpageurl-不在-mall-基座里) | 以为 `getPageUrl` 在 `Mall/` | import 路径必错 |
| [P6](#p6-usingcomponents-用相对路径) | `usingComponents` 用相对路径 | 构建后层级错乱找不到组件 |
| [P7](#p7-templatemapping-的-value-带了-ccode) | `templateMapping` 的 `value` 带 CCode | 模板名拼错，组件不渲染 |
| [P8](#p8-import-路径少数或多数了一层-) | import 路径数错一层 | 构建报 `module is not defined` |

---

## A. 构建与文件流转

### P1 新增页面忘记写进 `route.js`

**现象**：源码里页面四件套齐全，构建成功无警告，但 `dist/` 里找不到该页面，运行时 404。

**原因**：`gulpfile.js` 的 `custom()` task **不是整目录复制 `custom/{商场}/`**，而是读 `config/route.js` **逐条按 `subpackage`/`path` 搬运页面文件**。没登记的页面根本不在搬运清单里。

**正确做法**：新页面必须在 `config/route.js`（或被它 require 的子路由文件）里有对应条目。

> 例外：`extra/` 目录是**整体复制**的，所以放 `extra/components/` 的组件不需要登记。

---

### P2 覆写标准页漏写 `retain`

**现象**：给某标准页加了个小定制，结果整页白屏 / 功能全没了。

**原因**：`route.js` 里命中 `rule` 的条目，**缺省行为是"清空标准页"** —— 构建会把该页的 `.js` 写成 `Page({data:{}})`，wxml 也置空，等你的定制文件来填。

**正确做法**：

```js
{ rule: '...', retain: true }        // 保留标准页内容，只做增量
{ rule: '...', replaceattr: true }   // 只改路由属性（如加 auth），完全不动页面文件
{ rule: '...' }                      // 完全替换（你必须提供全套文件）
```

---

### P3 覆写 `views/index/` 却忘了 `bin.js` 的 `copy`

**现象**：在 `custom/{商场}/views/index/` 建好了四件套，构建后 dist 里还是标准版。

**原因**：`views/index/` 不在 route.js 的逐条搬运范围内，需要 `config/bin.js` 的 `act()` 显式 `copy('views/index')` 注入构建流水线。

**正确做法**：`custom/{商场}/config/bin.js` 里

```js
exports.act = function ({ copy }) {
  copy('views/index')
}
```

> 商场级钩子叫 **`act`**，共享层 `custom/定制通用文件夹/config/bin.js` 里叫 **`act2`**，两个名字不同别写混。

---

### P4 `extra/utils/` 会落到 `dist/utils/`，不是 `dist/extra/utils/`

**现象**：在 `custom/{商场}/extra/utils/` 放了工具文件，import 时路径怎么都对不上。

**原因**：构建有专门的 `utils()` task 把 `extra/utils/` 里的文件**平铺到 `dist/utils/`**（与基座 utils 混在一起，可覆盖同名基座文件）。

**附带坑**：配套的 `deleteUtils()` 用 `unlinkSync` 清理，**删不掉子目录**。所以 `extra/utils/` 下**只能放扁平文件，不能建子目录**（现有 5 个使用该目录的商场全是扁平的）。

**正确做法**：普通工具函数放 `extra/extraUtils/`（→ `dist/extra/extraUtils/`）。只有真要覆盖基座 `utils/xxx.js` 时才用 `extra/utils/`。
`新天地V3` 的做法是另起一个 `extra/utilsv3/`，避开这个机制。

---

### P5 `dist/ext.json` 被三处写，最后一个赢

**现象**：改了 `custom/{商场}/config/ext.json`，构建后 `dist/ext.json` 却是别的内容。

**原因**：三条写入路径，优先级从低到高：

```
bin/setExtJson.js（配 extJsonConfig.js）  <  gulpfile.js 的 ext() task  <  bin/a.js 的 releaseExtConfig
```

`releaseExtConfig` 只在 `release` 流程跑，会按环境覆盖 `appId`（生产 `wx06618861d3c19fc8` / 测试 `wxdce05c1655ba15bd`）。

**正确做法**：日常改 `custom/{商场}/config/ext.json`（用 `npm run ext {mallId}` 拉，不手写）。发现 dist 结果不符先想是不是走了 release 分支。

---

### P6 `customapp.js` 会被构建删掉源文件

**现象**：写了 `custom/{商场}/extra/customapp.js`，构建后源文件不见了。

**原因**：注入逻辑是 **prepend 到 `dist/app.js` 后 `unlink` 掉 dist 里那份副本**。源码目录里的文件不受影响，但如果你在 `dist/` 里改，一构建就没了。

**正确做法**：只改 `custom/` 下的源文件，**永远不要在 `dist/` 里改代码**（`dist/` 是产物）。

---

### P7 `Mall/` 是空的 Git 子模块

**现象**：clone 下来后 `Mall/` 是空目录，构建直接失败。

**原因**：`Mall/` 是 Git submodule（`ssh://git@git.mallcoo.cn:33890/ShoppingMall/Mallcoo.Weapp.Mall.git`），**且 `.gitmodules` 没有 `branch` 字段**，所以不会自动跟随分支。

**正确做法**：

```bash
git submodule update --init --recursive
```

**并且：禁止直接修改 `Mall/`。** 所有定制走 `custom/` 覆盖。

---

### P8 `.env.local` 缺失 → 构建启动即崩

**原因**：`gulpfile.js` 在**模块加载阶段**就 `fs.readJsonSync('.env.local')`，不是在 task 里，所以任何 gulp 命令（包括 `--tasks`）都会崩。

**正确做法**：

```json
{ "MALL": "商场名" }
```

商场名是 `custom/` 下的中文目录名，**逐字符精确**（多个空格、繁简差异都会失配）。该文件不提交 git。

---

### P9 Node 版本必须 14.21.3

**原因**：`node-sass@4` / `gulp-sass@4` 是原生模块，Node 16+ 编译失败。这是**头号环境陷阱**。

**正确做法**：`nvm use`（读 `.nvmrc`）。**agent 不要为了跑构建去切 Node 版本**（[07 红线 1](07-conventions.md)）。

---

### P10 `build/README.md` 里一大半东西不存在

**现象**：照 `build/README.md` 用路径别名 `@/*`、`@custom/*`，全都不生效。

**原因**：文档漂移。以下**全部不存在**：11 个路径别名、`pathResolver.js`、`tsconfig.paths.json`、`npm run path-config`。

**正确做法**：**一律用相对路径。** 文档与代码冲突时以代码为准，`custom/AGENTS.md`（8 处失效）、根 `AGENTS.md:85` 同样有漂移。

---

### P11 两套 gulpfile 并存，生产走的是 legacy

```
npm run gulp / build / release       → gulpfile.js（legacy，生产路径）
npm run gulp2 / build2 / release2    → gulpfile2.js + build/tasks/（模块化，新逻辑）
```

- `release2` ≡ `build2` ≡ `prodBuild`（同一个 task，别以为 release2 多做了什么）。
- `gulpfile2.js` 导出的 `quick2` **没有对应 npm script**。

**正确做法**：新构建逻辑放 `build/tasks/`，但**验证要按 legacy 跑**，因为发版走 legacy。

---

### P12 优先级不是靠任务顺序实现的

**误解**：以为「先复制 Mall、再复制商场覆盖」靠 task 串行顺序。

**真相**：两套 gulpfile 里 custom/mall 的复制都是 **`parallel`**。优先级靠两个机制：

1. `copyWithoutOverwrite()` —— 共享层铺 dist 时**不覆盖**已有文件
2. **排除表** —— 复制 Mall 时排除掉会冲突的路径

**副作用**：`copyWithoutOverwrite` 会顺带在 dist 里生成 `dist/config/`、`dist/extraComponents/` 等**源码里不该有的目录**，这是正常产物不是 bug。

---

### P13 `checkLoginVersion` 有个 `resolve(true)` 后忘了 `return`

**位置**：`gulpfile.js` L611 附近。白名单（`恒隆集团v2` / `香港置地` / `荟聚`）命中后 `resolve(true)` 但**没有 `return`**，函数继续往下执行。

**影响**：目前不致命（后续逻辑不再 reject），但**改这段代码时要意识到它会跑完**。非白名单商场登录版本不一致会 **reject 整个构建**。

---

## B. 运行时

### P3'（重要）`invokeAPI` 传了 `successCallback` 又 `await`

**现象**：`await invokeAPI(...)` 永远不返回，页面卡在 loading。

**原因**（`netUtil.js` 实测）：

```js
case 1:
  if (typeof option.successCallback == 'function') option.successCallback(res)   // 不 resolve
  else if (typeof option.errorCallback == 'function') option.errorCallback(res)  // 成功也可能进这里
  else resolve(res)
```

**正确做法**：Promise 风格与回调风格**二选一**。
还有一条：**只传 `errorCallback` 不传 `successCallback` 时，`m===1` 的成功数据会被送进 `errorCallback`**。要么两个都传，要么都不传。

---

### P14 token 在请求体里，不在 HTTP header

**现象**：抓包看 header 找不到 token，以为没带。

**原因**：`invokeAPI` 注入的是 **`data.Header.Token`**（body 里的一个字段），同时带 `systemInfo`。`option.noHeader = true` 可跳过注入。

**正确做法**：查 token 看**请求体的 `Header.Token`**。Tracing 平台同理。

---

### P15 响应里所有「积分」二字会被全局替换

**原因**：`processData` 做的是

```js
JSON.stringify(data).replace(/积分/g, getApp().globalData.jifen)
```

**这是不区分 key 和 value 的全量字符串替换**。商场把积分叫「金豆」时，返回字段名里含「积分」的也会被改掉。
跳过条件只有两个：`globalData.jifen === '积分'`、或 URL 含 `/api/shopping`。

**正确做法**：解析返回数据时不要依赖含「积分」字样的字段名。定制商场调试数据异常时先想到这条。

---

### P16 项目没有 tabBar

**现象**：调 `wx.switchTab` 报错。

**原因**：`Mall/app.json` **没有 `tabBar` 配置**，底部导航是自绘组件。同时全局 `navigationStyle: custom`（导航栏也自绘）。

**正确做法**：跳转一律走 `goRoutePage` / `gotoPage`。顶部留白用 `{{wrapStyle}}`（pageExt 算好的 `statusBarHeight + 44`），不要自己算。

---

### P17 `app.json` 的 `subpackages` 是小写 p，且 29 个分包全无 `name`

**事实**：主包 23 页 + 29 个分包共 248 页。用的是 `subpackages`（小写 p，与 `subPackages` 都合法但项目统一小写）。
**29 个分包全部没有 `name` 字段**，其中 2 个的 `pages` 是空数组 `[]`。

**正确做法**：`dist/app.json` 是构建生成的（`createPageConfig`），**不要手改**，也不要手写 `custom/{商场}/app.json`。

---

### P18 `goRoutePage` 第一个参数是 H5 网址

```js
goRoutePage(url, routeType, useH5, needAuth)
```

**`url` 不是小程序路径**，是 H5 网址（如 `https://m.mallcoo.cn/a/...`）。内部 `findRouter` 用 `routeConfig` 的 `rule` 正则反查出小程序路径。

**另一个坑**：**页面栈 > 9 时强制改用 `reLaunch`**，此时 `navigateBack` 的层级预期会被打乱。

`route.js` 共导出 7 个：`init` `findRouter` `goRoutePage` `goHomePage` `goAuthPage` `goAuthPageParamter` `addParametsForLoginAndOpencard`。

---

### P19 `utils/config/api.js` 顶层就调 `getApp()`

```js
const globalData = getApp().globalData      // 模块加载时立即执行
```

→ **不能在 `app.js` 的 `onLaunch` 之前 require 它**，否则 `getApp()` 是 undefined。它由 `mallStruts` 的 `app.onLaunch` 阶段拉起。
页面/组件里 require 是安全的。

---

### P20 时间敏感逻辑不能用 `Date.now()`

**原因**：`netUtil` 会从响应 header 的 `Date` 算出与服务器的 `timeDiff`，写进 `common.setTimeDiff()`。

**正确做法**：倒计时、秒杀、活动起止判断一律 `common.getServerTime()`。

---

### P21 埋点的「上一页」信息来自 cookie，不是页面栈

**原因**：`mrk`（当前页标记）/ `pmrk`（上一页）/ `pt`（上一页访问时间）靠 storage 接力：`_currPn` / `_currVT` / `_pageUrl`。

**后果**：跨小程序冷启动、或从外部 scene 进来时，`pmrk` 可能是**上一次会话**的残留值。排查埋点串页时先看这三个 key。

---

### P22 `meta.mrk` 为空 → 该页完全没有 PV 埋点

`master.onShow` 写 `data._sa`，`watch._sa` 的 handler 里若 `mrk` 为空**直接 return**。不报错、不打日志。

**正确做法**：新页面走 `query_projects → add_track_mark → query_track_marks` 拿到 mrk 回填 `config/{feature}.js`（[08 §B.5](08-recipes.md)）。
详情页还要配 `meta.hasRef = true` 并在拿到数据后 `this.setData({'_sa.id': x, '_sa.tit': y})`。

---

### P4'（重要）`customStruts` 里写了骨架外的 key

**现象**：在 `extra/customStruts.js` 里配了 `page.afterReady` / `page.preShow` / `app.onError`，运行时钩子完全不执行，控制台无任何输出。

**原因**：`struts.js` 的 `mergeData` 是 `for (var item in itemFrom)` —— **只遍历硬编码骨架的 key**：

```js
{ statistics: [], firstPageLoad: [],
  app:  { onLaunch: [], onShow: [], onHide: [] },
  page: { preLoad: [], afterShow: [], afterLoad: [] } }
```

`master.js` 虽然导出了 `preShow`/`preInit`/`afterReady`/`catchLoad`，但骨架 `page` 里没有这四个 key，写了等于没写。

**正确做法**：`page` 只用 `preLoad` / `afterShow` / `afterLoad`。要用其它四个，只能在页面里手动 `master.afterReady(fn)`。

---

### P23 struts 事件必须是「可 new 的构造器」

**现象**：钩子文件写好了、`customStruts.js` 也配了，就是不执行，且**没有任何报错**。

**原因**：master 用 **`new Fn(this, options)`** 调用事件。写成箭头函数会抛 `is not a constructor`，而 `initialStruts` 的 try/catch 把异常吞了。

**正确做法**：用 `IMaster.create()` + `prototype.initialize`：

```js
var IMaster = require('../../utils/IMaster.js')
var Hook = IMaster.create()
Hook.prototype.initialize = function (page, options) { /* ... */ }
module.exports = { execute: Hook }
```

---

### P24 `customStruts.js` 的 `url` 基准是 `dist/utils/struts/`

**原因**：`require(launchEvent.url)` 这行代码**写在 `struts.js` 里**，所以相对路径以 `dist/utils/struts/` 为起点，不是以你的 customStruts.js 为起点（虽然两者恰好都需要 `../../extra/...`，容易误以为是后者）。

**正确做法**：`url: '../../extra/behaviors/myHook.js'`。

---

### P25 `getCustomStruts()` 的 catch 返回 `[]` 而不是 `{}`

```js
try { return require('../../extra/customStruts.js').config }
catch (ex) { return [] }
```

**含义**：商场**没有** `extra/customStruts.js` 是完全正常的，merge 时等价 no-op。

**不要做的事**：为了"补全结构"去创建一个空的 `customStruts.js`。

---

### P26 `app.onShow` 走的是 `wx.onAppShow`，不是 `App({onShow})`

**原因**：`initialStruts` 对 `app.onShow`/`app.onHide` 是注册 `wx.onAppShow`/`wx.onAppHide` 回调。`Mall/app.js` 自己的 `onShow` 只做一件事：存 `redirectUrl`。

**附带坑**：`onShow`/`onHide` 的**整个循环包在一个 try 里** —— 第一个事件抛错，后面的全都不执行（而 `onLaunch` 是逐个 try，互不影响）。

**另**：`app.onLaunch` 事件入参**只有 `app`，没有 `options`**（源码注释：需要 options 请用 `wx.getLaunchOptionsSync`）。

---

### P27 `catchLoad` 只有第 0 个生效

```js
if (catchLoadFunctionList.length > 0) new catchLoadFunctionList[0](this, options, () => 原onLoad)
```

注册第二个是死代码。

---

### P28 页面对象上动态赋值的 `onLoad` 不生效

**原因**：`master.reWriteEvent` 开头 `var pageResult = common.copy(page)`，原生命周期函数体从**副本**上取。`build()` 之后再往页面对象上挂 `onLoad` 不会被调用。

**正确做法**：所有生命周期在 `Page(master.build({ onLoad(){} }))` 的对象字面量里写全。

---

### P29 每个页面 preLoad 都会打一次停车接口

**现象**：调试网络时看到 `api/businesscircle/BusinessCircle/Entrance` 反复出现。

**原因**：`pageExt.js` 的 `initWithPage` 末尾有商圈会员停车状态同步，登录态下按 `globalData.parkEntranceTime`（4 小时 / 换商场）节流。

**结论**：这不是你的代码，属正常行为。

---

### P30 `removeUserCookie()` 不清 openid 和 lightUid

`setUserCookie(res)` 写 6 个：token / uid / mpOpenId / unionId / lightUid / mobile。
`removeUserCookie()` 只清 4 个：**token / uid / wxOpenId / mobile** —— `_mnp_openid`、`_light_uid` 会残留。

**影响**：登出后再登录的流程若依赖 openid 判断"新用户"，会拿到旧值。

---

### P31 `_token` cookie 的值是逗号拼接的

```
_token = `${token},${projectType}`
```

**正确做法**：判断登录用 `common.isLogin()`，取 token 用 `netUtil.getAuthToken()`，**不要自己 `getCookie('_token')` 当纯 token 用**。

---

## C. 命名与组件

### P5'（重要）`getPageUrl` 不在 `Mall/` 基座里

**现象**：`import { getPageUrl } from '.../utils/...'` 怎么都找不到。在 `Mall/` 里 grep 零匹配。

**真相**：它在 **`custom/{商场}/extra/extraUtils/extraUtils.js`**（共享层 `custom/定制通用文件夹/extra/extraUtils/` 也有一份）。

```js
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'

// 收「数组」入参，返回值要展开
goRoutePage(...getPageUrl(['shop', shopId]))
```

使用商场实例：`湖北交投` / `中海集团` / `天环广场` / `北京国贸`。

---

### P6'（重要）`usingComponents` 必须用绝对路径

**现象**：本地看着路径对，构建后报找不到组件。

**原因**：代码相对路径按 **`dist/` 里的最终位置**解析，而源码位置层级不同（`custom/{商场}/extra/components/x/` → `dist/extra/components/x/`），相对路径必然错乱。

**正确做法**：全用绝对路径（实测 87% 的现有代码已如此）。

```json
"mc-image":   "/extra/components/mc-image/index"
"mc-head":    "/components/mc-head/mc-head"
"mc-popup":   "/extraComponents/mc-popup/index"
"mc-confirm": "/extra/components/mc-confirm/mc-confirm"
```

注意后两个的**不规则形态**：`mc-popup` 在 `/extraComponents/`（不是 `/extra/components/`）；`mc-confirm` 的入口文件不是 `index`。

---

### P32 组件入口文件名有两套规则并存

| 层 | 入口文件名 | 例 |
|---|---|---|
| `Mall/components/` | **与目录同名** | `mc-navbar/mc-navbar.js` |
| `custom/**/extra/components/` | **`index.js`** | `mc-image/index.js` |

`Mall/` 的 4 个例外（目录名 ≠ 入口名）：

```
mc-pull-refresh2/  → mc-pull-refresh.js
mc-shopping-head/  → mc-head.js          ← 与 mc-head/ 目录容易混
adPlugin/          → apadcode.js
mc-richtext/       → html2wxml
```

`custom/` 的 1 个例外：`mc-confirm/mc-confirm.js`。

---

### P33 `mc-image` 不是基座组件

基座只有 `mc-img`。规范要求用的 `mc-image` 由**共享层** `custom/定制通用文件夹/extra/components/mc-image/` 提供，所以路径是 `/extra/components/mc-image/index`。

并且规范要求 **`mc-image` 必须用 `<view>` 包裹**（裸用在部分场景布局异常）：

```xml
<view class="banner-img">
  <mc-image src="{{url}}" mode="widthFix" lazy-load="{{true}}" />
</view>
```

---

### P7'（重要）`templateMapping_c.js` 的 `value` 带了 `CCode`

**原因**：`getData.js` 执行 `value + 'CCode'` 拼接模板名。

```
extra/templates/x.wxml 里  <template name="customSwiperPeekCCode">   ← 带
templateMapping_c.js 的    value: 'customSwiperPeek'                 ← 不带
```

写成 `value: 'customSwiperPeekCCode'` → 拼成 `customSwiperPeekCCodeCCode` → 模板找不到，组件不渲染且无报错。

---

### P34 MCP 注册的 `name` 与 `templateMapping` 的 `key` 必须逐字一致

两边都是中文串 `{商场}-小程序-{页面}-{功能}`。差一个字符（含全角/半角连字符）后台配了也渲染不出来。

---

### P8'（重要）import 路径少数或多数了一层

**现象**：构建报

```
module 'xxx.js' is not defined, require args is '<相对路径>'
```

错误信息**不告诉你正确路径**。

**真实事故**：`custom/新天地V3/extra/components/home-new-shops/index.js` 写了 `'../../../apis/shop'`（多一层）→ 指向不存在的 `custom/新天地V3/apis/shop`，应为 `'../../apis/shop'`。

**正确做法**：写 import 前先 `ls` / `find` 核实。基准表：

| 源 | 目标 | 路径 |
|---|---|---|
| `extra/components/{组}/{组件}/index.js` | `extra/apis/{n}.js` | `../../apis/{n}` |
| `extra/components/{组}/{组件}/index.js` | `extra/components/commonBehavior.js` | `../commonBehavior` |
| `extra/components/{组件}/index.js`（扁平） | `extra/extraUtils/{n}.js` | `../../extraUtils/{n}` |
| `extra/views/{页}/index.js` | `extra/apis/{n}.js` | `../../apis/{n}` |
| `extra/views/{页}/components/{组件}/index.js` | `extra/apis/{n}.js` | `../../../apis/{n}` |

**不要复制"层级看起来差不多"的其它文件的 import 字符串。**

---

### P35 缺失的模块通常在 `dist/` 基座里，不要造副本

`commonBehavior`、`apis/instance.js`、`utils/common.js` 属基座，custom 目录**通常没有本地副本**，运行时直接用 `dist/` 里 Mall 铺下来的那份。

```
找不到 → 去 dist/ 相同相对路径找源码参考（可读）
       → ❌ 不要在 custom 下建同名副本"补全" —— 污染覆写语义
       → dist 也没有 → 再外部探索或新增基座
```

---

### P36 `data-*` 用小驼峰，但 `tapProxy` 的四个字段是全小写

项目规范：`data-*` 与 `dataset.*` 都用小驼峰（`data-shopId` → `dataset.shopId`），因为**下划线不会被自动转驼峰**，而 kebab 会（导致两边写法不一致）。

**基座例外**：`pageExt` / `baseBehavior` 的 `tapProxy` 读的是全小写 **`eventarg` / `eventargs` / `msgkey` / `tap`**：

```xml
<view bindtap="tapProxy" data-tap="onRealTap" data-eventarg="标记" />
```

**另一个坑**：走了 `msgkey` 分支就**不会**调 `this[tap]`。且 `baseBehavior` 版的 `tapProxy` **没有 `canClick` 防抖**（组件里无该字段），只有页面版有。

---

### P37 WXML `{{}}` 不能调方法

```xml
<!-- ❌ 报错或静默无效 -->
class="{{arr.indexOf(item) > -1 ? 'active' : ''}}"
```

**正确做法**：JS 里维护 `xxxMap` 对象，WXML 只做属性访问 `{{tempSelectedMap[item.name]}}`。

---

### P38 禁 `<text>`、禁 flex `gap`

- `<text>` → 一律用 `<view>`（项目统一规范）。
- `gap` / `row-gap` / `column-gap` → 微信低版本基础库兼容性不足，用 `margin-*` 代替。
- 样式只写 `.scss`，**不要生成 `.wxss`**（构建自动转）。

---

## D. 质量门禁（都是"看起来有其实没有"）

### P39 项目没有测试

```json
"test": "echo \"Error: no test specified\" && exit 1"
```

**不要试图跑 `npm test`。**

---

### P40 `npm run lint` 只检查一个商场的 9 个文件

```json
"lint": "eslint custom/杭州复地活力广场"
```

硬编码单个商场目录（9 个文件，占全仓 **0.14%**），基线本身就有 **1101 个 error**。

**正确做法**：`npx eslint custom/{你改的商场}` 显式指定路径。

---

### P41 没有 pre-commit 门禁

`.husky/` 只有 `post-commit` / `post-checkout`（都在提交**之后**）。`lint-staged` 配置只做 `git add`，**不跑 lint**。

**结论**：提交前必须**手动**跑 lint / typecheck，没有任何自动拦截。

---

### P42 `npm run check` 能跑但基线就不通过；`npm run prettier` 能跑但不该跑

**`npm run check`（= `node checkTrackConfig`）** —— 脚本**存在且只读**（根目录 `checkTrackConfig.js`，41 行），agent 可以执行。
它只做一件事：读 `.env.local` 的 `MALL` → require 该商场 `config/route.js` → 逐条断言 `typeof route.meta.businessSrc === 'number'`。

- **实测当前商场基线就 throw** —— 有条目缺 `businessSrc`。所以它是**相对指标**（确认你的改动没让它多报新错），不是 exit-0 门禁。
- 它**只查 `businessSrc`，不查 `mrk`** —— `meta.mrk` 缺失依然静默失败（见 P22）。
- 它读的是**源码** `custom/{商场}/config/route.js`，**不是 `dist/`**，所以不需要先构建。
- 用 `throw` 而不是 exit code，输出是中文堆栈 → **判断结果看最后一行有没有「恭喜：埋点配置校验通过~~」**。
- 构建排除表里的 `'!Mall/checkTrackConfig.js'` 排的是**子模块里的同名文件**，与根目录这份无关。
- 不依赖 node-sass，Node 24 下也能跑（实测）。

**`npm run prettier`（= `prettier --write custom/杭州复地活力广场`）** —— Prettier **已安装（devDep `^1.16.4`，`node_modules/.bin/prettier` 存在）且能跑**。
问题不是"不可用"，而是**与 ESLint 有三处硬冲突**（引号 / 尾逗号 / 箭头括号），`--write` 跑完会批量制造 ESLint error。

**结论**：Prettier 不要执行，格式按 ESLint 规则手写（[07 §5](07-conventions.md)）；`npm run check` 可以跑，但按增量解读结果。

---

### P43 `npx tsc --noEmit` 基线就有 47 个 error

`tsconfig.json` 是 `strict: true`，且 **只 include `./custom/**/*` 与 `./@types`** —— `Mall/` 不在检查范围。

**正确做法**：把它当**相对指标**（改动前后数量不增即可），不要指望它 exit 0。

---

### P44 唯一真正可用的自动门禁是 `wxa audit`

```bash
node bin/wxa.js audit --path custom/{商场}/extra/components/{name}
```

检查：四件套齐全、`usingComponents` 绝对路径、无原生 `<image>`、无 `.wxss`、`templateMapping` value 不带 CCode、无行尾分号。

**注意参数形态是 `--path <dir>`，不是位置参数。**

---

## E. 其它零散事实

### P45 一些拼写/遗留问题（照抄别改）

- `getLigthUID` —— 基座里拼错了（应为 `Light`），但**已被广泛调用，不要修**。
- `Mall/utils/page/templates.wxml` —— wxml 文件混在 JS 目录里。
- `mallStruts.js` 里 `userAuth.js`（token 校验）**已被注释**，别以为它在跑。
- `Mall/` **没有 `apis/` 目录**（接口常量在 `utils/config/api.js`）。
- 真首页是 `views/home/index/index`，`views/index/index` 是**自定义页**。
- `app.json` 里 `debug: true`（发版流程会处理）。
- `isPark` 是**死字段**：构建代码（`gulpfile*.js` / `bin/` / `build/`）与基座 `Mall/` 里**全都零匹配**，没有消费方。实测只有 3 个商场声明过：`银泰`(8 处)、`吾悦集团`(1)、`吾悦集团-单`(1)。park 定制实际靠 `path: '/Park_1/index'` + `subpackage`。
  **别与 `isParkInvoice` 混淆** —— 后者是「是否分车场开票」的页面 `data` 字段，活跃使用中，与路由无关。

### P46 `custom/` 下不是所有目录都是商场

201 个条目 / 200 个目录，其中 **197 个含 `route.js`、178 个含 `ext.json`**。非商场特殊目录：

```
custom/定制通用文件夹/   共享层（构建自动合并）
custom/定制模版/         初始化骨架源（3 个文件）
custom/AGENTS.md         文档（8 处已失效）
```

活跃度（近 12 个月改动文件数）：`新天地V3`(2178) > `西岸中環`(383) > `招商集团PAS`(262) > `天环广场`(221) > `荟聚`(141)。
**找参考实现优先看这几个。**

### P47 `custom/定制通用文件夹/extra/_variables.scss` 是 0 字节

别以为共享层给了默认主题值。新商场必须自己从 `custom/定制模版/extra/_variables.scss` 复制并改主题色。
