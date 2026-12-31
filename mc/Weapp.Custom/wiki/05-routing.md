# 05 · 路由系统

> 这是本项目**最反直觉**的子系统。跳转传的是 H5 网址，不是小程序路径。

## 1. 心智模型

```
业务代码                    routeConfig 正则反查              小程序
goRoutePage(H5网址)  ──→  268 条 rule 匹配  ──→  wx.navigateTo(小程序path)
```

**所有页面跳转都以 H5 地址为"通用语"**，因为同一套业务同时存在 H5 版与小程序版，后台配置下发的也是 H5 链接。`routeConfig` 是 H5 URL → 小程序 path 的映射表。

## 2. 运行时 API（`Mall/utils/route/route.js`，387 行）

```js
module.exports = {
  init,                            // (homePage, authPage) 动态注册首页/授权页
  findRouter,                      // (k) 按小程序 path（去掉开头 /）反查规则对象
  goRoutePage,                     // async (url, routeType, useH5, needAuth)
  goHomePage,                      // 跳首页
  goAuthPage,                      // 跳授权页
  goAuthPageParamter,
  addParametsForLoginAndOpencard,  // (currentpages, redirectUrl='', nowOptionsData={})
}
```

**只有这 6 + 1 个函数。`getPageUrl` 不在其中。**

### `goRoutePage(url, routeType, useH5, needAuth)` ★

| 参数 | 语义 |
|---|---|
| `url` | **H5 web 地址**，如 `https://m.mallcoo.cn/a/shopping/10008/product/detail?id=1`。**不是小程序路径** |
| `routeType` | `navigateTo`(默认) / `redirectTo` / `reLaunch` / `switchTab`。**页面栈 > 9 时强制改 `reLaunch`** |
| `useH5` | 是否强制走 H5 |
| `needAuth` | 是否需要登录 |

**url 的处理规则：**

- 不以 `http`/`https` 开头、且不含 `mallcoo.cn/`、不含 `plugin` → **自动拼上 `getApp().globalData.domain`**
- 为空 → 直接 `return false`
- 为字符串 `"undefined"` / `"null"` → 回落 `globalData.homePageUrl`

**内部处理链路顺序：**

```
vroute 短链换算
  → _needLogin=1 检查
  → 第三方小程序跳转
  → 官方插件
  → 定制插件
  → 企微客服（utils/route/qy.js）
  → await privacyConfigs.checkPrivacyAuth(url)
  → /a/code 通用码
  → 正则匹配 routeConfig
  → wx.navigateTo / redirectTo / reLaunch
```

### 正确 / 错误用法

```js
import { goRoutePage } from '../../../utils/route/route.js'

// ✅ 传 H5 地址
goRoutePage('https://m.mallcoo.cn/a/shop/10008/detail?id=123')

// ✅ 相对地址（会自动拼 globalData.domain）
goRoutePage('a/shop/10008/detail?id=123')

// ❌ 传小程序路径 —— 匹配不到任何 rule
goRoutePage('/views/shop/detail/detail?id=123')
```

### `getPageUrl` — custom 层自建的**拼 H5 地址**工具

定义在 `custom/定制通用文件夹/extra/extraUtils/extraUtils.js:140`（**不在 `Mall/` 中，`Mall/` 全量 grep 零匹配**）：

```js
export const getPageUrl = (paths) => {
  const { domain, mallId } = getApp().globalData
  return paths.reduce((res, item) => {
    res[`${item.name}Url`] = `${domain}a/${item.pre}/${mallId}${item.next ? `/${item.next}` : ''}`
    return res
  }, {})
}
```

**它是批量生成 H5 地址的语法糖，产出物喂给 `goRoutePage`。** 典型用法：

```js
import { getPageUrl } from '../../extraUtils/extraUtils'

data: {
  ...getPageUrl([
    { name: 'shop',   pre: 'shop' },              // → shopUrl:   {domain}a/shop/{mallId}
    { name: 'coupon', pre: 'coupon', next: 'list' } // → couponUrl: {domain}a/coupon/{mallId}/list
  ])
}
```

然后 wxml 里 `data-url="{{shopUrl}}"` + `bindtap` 调 `goRoutePage`。

> 相关工具（同文件）：`getPageObj(n)` 取页面栈对象、`goBack(url)`（栈深为 1 时 `reLaunch` 到首页，否则 `navigateBack`）。

## 3. `Mall/utils/route/routeConfig.js` 数据结构

33 个业务域 / 268 条 path 规则。

```js
module.exports = {
  custom: [],          // ← 定制占位域，构建时被 custom/{商场}/config/route.js 的 isNew 条目填充
  shopping: [
    {
      rule: '/a\\/shopping\\/\\d*\\/product\\/detail',   // H5 路径正则（字符串形式）
      shortRule: '\\d*\\/shpg\\/det',                    // 短链正则（可选）
      path: '/views/shopping/product/detail/detail',     // 小程序页面路径
      auth: true,                                       // 是否需登录（可选）
      meta: {
        hasRef: true,          // 该页面需采集具体对象（哪个活动/哪张券）
        businessSrc: 3,        // 业务来源枚举 ID（埋点）
        businessSrcKey: 'id',  // 从路由参数取哪个 key 作为对象标识
      },
    },
  ],
  order: [...], aics: [...],
  shop, storedCard, incentive,   // 引入 utils/route/ 下的子文件
  ...assistant,                  // 展开子文件的多个域（注意是展开，非嵌套）
}
```

`route.js` 启动时把所有域**扁平化**成单一数组（第 16~23 行双层 for 拼接）。

## 4. `custom/{商场}/config/route.js` 字段语义 ★

**以 `bin/a.js` 的实际消费为准，而非文档描述。**

| 字段 | 类型 | 构建期真实行为 |
|---|---|---|
| `rule` | String（正则源码） | **匹配键**。与标准 `routeConfig` 条目的 `rule` 做字符串比对（剥离 `mallcoo.cn` 前缀后）。匹配到 → 覆盖；匹配不到 + `isNew` → 新增 |
| `path` | String | 目标页面路径。最终写入时拼成 `/${subpackage}${path}` 或原样 `path` |
| `subpackage` | String | ① `path` 前缀 ② 决定落在 `dist/app.json` 哪个分包 ③ 决定 `custom()` 从 `custom/{商场}/{subpackage}/` 取源 |
| `isNew` | Boolean | 条目 **push 进 `routeConfig.custom` 数组**（新增路由，不动标准路由）；缺 `meta.businessSrc` 时补 `20000` |
| `isHome` | Boolean | `app_pages.unshift(page)` —— 顶到 `dist/app.json` `pages[0]`，成为启动页 |
| `retain` | Boolean | ⚠️ **默认 falsy 时，构建会清空 dist 中被覆盖的标准页面**：`.wxml`/`.scss`/`.wxss` 写空串，`.js` 写 `Page({data:{}})`。`retain: true` 才保留 |
| `auth` | Boolean | 覆写标准条目的 `auth`，控制运行时是否强制登录 |
| `meta` | Object | `Object.assign(标准.meta, 定制.meta)` 浅合并 |
| `replaceattr` | Boolean | **只改属性不搬文件**：把定制条目所有属性拷到标准条目上，且 `custom()` 会 `continue` 跳过文件复制 |
| `isPark` | Boolean | ⚠️ **死字段**。`grep -rn "isPark" bin/ gulpfile.js gulpfile2.js build/ Mall/` 在**构建代码与基座里零匹配**，无任何消费方。实测只有 3 个商场的 `route.js` 声明过：`银泰`(8 处)、`吾悦集团`(1)、`吾悦集团-单`(1)。park 定制实际靠 `path: '/Park_1/index'` + `subpackage: 'views/park'` 生效。<br>⚠️ 别把它跟 **`isParkInvoice`** 搞混 —— 后者是「是否分车场开票」的页面 `data` 字段，活跃使用中（`Mall/views/park/Invoice/ApplyInvoice.js` 及 `大悦城PASS` / `招商集团PAAS` / `前滩太古里` 的定制页），与路由无关 |

### 三种意图 → 三种写法（最重要的决策表）★

| 意图 | 写法 | 后果 |
|---|---|---|
| **新增页面** | `isNew: true` + `subpackage` | push 到 `routeConfig.custom`，不动标准路由 |
| **完整替换标准页** | 默认（不写 retain/replaceattr） | 标准页被清空，用你的页面 |
| **保留标准页内容 + 微调** | `retain: true` | 标准页内容不被清空 |
| **只改路由属性（如加 auth）** | `replaceattr: true` | 不搬文件、不清空 |
| **替换首页** | `isHome: true` | 顶到 `pages[0]` |

> ⚠️ **只加 `auth: true` 却没加 `replaceattr: true` → 标准页被清空 + 定制页没实现 → 白屏。**

## 5. 真实代码摘录

### 模块化拆分写法 — `custom/新天地V3/config/route.js`（全文）

```js
const shop = require('./shop')
const memberRights = require('./memberRights')
const communityAuth = require('./communityAuth')

const customRoute = [
  ...shop,
  ...memberRights,
  ...communityAuth
]

module.exports = customRoute
```

`custom/新天地V3/config/shop.js`：

```js
module.exports = [
  {
    rule: 'mallcoo.cn\\/a\\/shop\\/\\d*$',
    path: '/shop/index',
    subpackage: 'views/shop',
    isNew: true
  },
  {
    rule: 'mallcoo.cn\\/a\\/shop\\/\\d*\\/detail',
    path: '/detail/index',
    subpackage: 'views/shop'
  }
]
```

### 平铺覆盖写法（含 auth）— `custom/西岸中環/config/route.js`（节选）

```js
const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: true
  },
  {
    rule: 'mallcoo.cn\\/a\\/coupon\\/\\d*\\/list',
    path: '/list_c/list',
    subpackage: 'views/coupon'
  }
]
module.exports = customRoute
```

### `isHome` 替换首页 — `custom/荟聚/config/route.js`

```js
{
  rule: 'mallcoo.cn\\/a\\/home\\/\\d*$',
  path: '/views/home/index_c/index',
  isHome: true,
  auth: false,
  meta: { businessSrc: 15 }
}
```

### park 定制 `_1` — `custom/吾悦集团/config/route.js`

```js
{
  rule: 'mallcoo.cn\\/a\\/park\\/\\d*$',
  path: '/Park_1/index',
  subpackage: 'views/park',
  isPark: true          // ← 死字段，可省略
}
```

## 6. `rule` 与 `path` 命名规律

`rule` 一律是**正则字符串**，反斜杠需双写（`\\/`）。

| 模式 | 示例 | 语义 |
|---|---|---|
| `mallcoo.cn\\/a\\/{模块}\\/\\d*$` | `mallcoo.cn\\/a\\/home\\/\\d*$` | 模块首页（`\d*` = mallId） |
| `mallcoo.cn\\/a\\/{模块}\\/\\d*\\/{动作}` | `mallcoo.cn\\/a\\/user\\/\\d*\\/center` | 模块子页 |
| `mallcoo.cn\\/a\\/{模块}\\/\\d*\\/{动作}\\?` | 带查询串 | 参数化页面 |

`path` 命名：

| 场景 | 写法 |
|---|---|
| 定制覆盖标准页 | 原名 + `_c`（`/center_c/center` `/list_c/list`） |
| park 定制 | 原名 + `_1`（`/Park_1/index`） |
| 新增页 | 直接用业务名（`/shop/index`） |

## 7. 合并算法（`bin/a.js`）★

入口：`gulpfile.js:23`

```js
const { createRouteConfig, createPageConfig, customRoute,
        releaseObjectConfig, releaseProjectConfig } = require('./bin/a')
```

`bin/a.js` 内：

```js
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
const customRoute = require(`../custom/${customRoot}/config/route.js`)
const routeConfig = require('../Mall/utils/route/routeConfig.js')
```

### `createRouteConfig` → `dist/utils/route/routeConfig.js`

```
1. 遍历标准 routeConfig 全部条目 i
2. 在 customRoute 中按 rule（剥 mallcoo.cn）查找同 rule 的 c
3. c.replaceattr  → Object.assign(i, c)，不动文件
4. !c.retain      → 清空 dist 中标准页的 .wxml/.scss/.wxss，.js 写 Page({data:{}})
5. i.path = c.subpackage ? '/' + c.subpackage + c.path : c.path
6. i.auth 被 c.auth 覆写；Object.assign(i.meta, c.meta)
7. customRoute 中带 isNew 的 → push 到 routeConfig.custom，缺 meta.businessSrc 补 20000
8. 输出 module.exports = {...} 到 dist/utils/route/routeConfig.js
```

### `createPageConfig` → `dist/app.json`

```
读 Mall/app.json，然后：
  isHome                          → app_pages.unshift(page)
  subpackage 命中标准 subpackages[].root → 该分包内 push（剥掉 root 前缀）
  subpackage 为 custom / pages     → 落主包
  其余                             → 新建 { root, pages: [...] } 分包
最后 jsonUniq 去重
```

### 文件搬运（`gulpfile.js:166` `custom()`）

```js
function custom () {
  src([`./custom/${customRoot}/extra/**/*`, `!./custom/${customRoot}/extra/**/*.ts`])
    .pipe(dest('dist/extra'))            // extra 整体复制
  for (const item of customRoute) {
    if (item.replaceattr) continue       // 只改属性 → 跳过复制
    ...                                  // 按 item.path / item.subpackage 复制页面目录
  }
  ...copyCommonDirNotCover()
}
```

> **★ 最重要的路由事实：`views/` 下的页面不是整体复制，而是按 `route.js` 逐条搬运。没写进 route.js 的页面目录，构建后在 dist 里根本不存在，且构建不报错。**

## 8. 找跳转链接的方法

需要给某个入口配跳转时：

```
1. 在 Mall/utils/route/routeConfig.js 里搜业务关键词（如 coupon / activity / shop）
2. 找到目标条目，读它的 rule 正则
3. 按 rule 反推 H5 地址：把 \d* 换成真实 mallId，去掉转义
   rule: 'mallcoo.cn\\/a\\/coupon\\/\\d*\\/list'
   →  {domain}a/coupon/{mallId}/list
4. 用 getPageUrl 批量生成，或直接字符串拼 domain + mallId
5. 传给 goRoutePage
```

> 也可以直接用 skill `route-link-finder`。

## 9. 其它路由子系统

| 文件 | 作用 |
|---|---|
| `Mall/utils/route/vrouteConfig.js` | **v 短链 → a 长链换算**。扫码得到的短链先在这里还原 |
| `Mall/utils/route/qy.js` | 企微客服链接识别，走特殊跳转 |
| `Mall/utils/util/checkpage.js` | 页面/开卡来源参数计算，被 `route.js` 调用 |
| `Mall/pages/redirect/redirect` | **通用重定向枢纽**，外部 H5 链接落地后在此分发 |
| `Mall/views/oauth/pluginOauth` | 插件授权中转 |

## 10. 不要做的事

| ❌ | 原因 |
|---|---|
| `wx.switchTab` | `app.json` 无 `tabBar`，底部导航是自绘的 |
| `wx.navigateTo` 直接跳业务页 | 绕过 `goRoutePage` 的登录检查、隐私协议检查、埋点采集 |
| 给 `goRoutePage` 传小程序路径 | 匹配不到 rule |
| 在 `Mall/utils/route/routeConfig.js` 里加定制规则 | 那是子模块，改动会丢；应在 `custom/{商场}/config/route.js` |
| 新增页面只建文件不改 route.js | 页面不进 dist |
