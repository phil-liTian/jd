# Mallcoo WeApp Mall - 项目 Wiki

## 项目概述

**项目名称**: mallcoo.weapp.mall  
**类型**: 微信小程序（WeChat Mini Program）  
**仓库地址**: `ssh://git@git.mallcoo.cn:33890/ShoppingMall/Mallcoo.Weapp.Mall.git`  
**Node 版本**: 14.21.3（通过 `.nvmrc` 或 Volta 管理）  
**小程序 AppID**: `wxdce05c1655ba15bd`

这是一个商场（Shopping Mall）微信小程序的**定制化开发平台**。通过标准版小程序（Mall 子模块）+ 定制目录（custom）的架构，支持为不同商场快速构建差异化的小程序应用。

---

## 架构设计

### 核心架构

```
weapp/
├── Mall/              # 标准版小程序（Git 子模块，develop4.0 分支）
├── custom/            # 定制目录（每个商场一个子目录，约 195 个商场）
├── dist/              # 构建产物（最终发布目录）
├── bin/               # 构建工具脚本
├── build/             # 构建配置
├── config/            # 全局路由配置
└── gulpfile.js        # Gulp 构建流程
```

### 设计理念

1. **标准版与定制版隔离**: Mall 目录通过 Git 子模块引入，包含所有通用功能
2. **定制化通过覆盖实现**: 每个商场的定制内容放在 `custom/{商场名}/` 下
3. **路由替换机制**: 构建时根据定制路由配置，将标准版页面替换为定制页面
4. **统一构建流程**: 通过 Gulp 实现自动打包、SCSS 编译、路由合并

---

## 目录结构详解

### Mall/ — 标准版小程序

作为 Git 子模块引入，包含完整的小程序功能模块：

| 目录 | 说明 |
|------|------|
| `pages/` | 主包页面（首页、登录、支付等） |
| `views/` | 分包页面（停车、优惠券、商城、活动等） |
| `components/` | 公共组件 |
| `utils/` | 工具函数、路由配置 |
| `lib/` | 第三方库 |
| `static/` | 静态资源 |
| `template/` | 模板文件 |

### custom/ — 定制目录

每个商场以名称（或 MID）作为子目录，典型结构：

```
custom/{商场名}/
├── config/
│   ├── ext.json       # 小程序扩展配置（mallId、域名、AppID 等）
│   ├── route.js       # 路由覆盖规则
│   └── bin.js         # 构建配置
├── extra/             # 定制公共资源（样式、字体、组件）
│   ├── _variables.scss
│   ├── extra.scss
│   ├── customapp.js   # App.js 注入代码
│   └── utils/         # 定制工具函数
└── views/             # 定制页面
```

### 定制通用文件夹

`custom/定制通用文件夹/` 作为新定制项目的**模板**，包含空的路由配置和基础结构。

---

## 核心功能模块

### 页面分包（Subpackages）

标准版包含以下分包：

| 分包 | 功能 |
|------|------|
| `views/park` | 停车缴费、绑车、找车 |
| `views/shopping` | 商城、商品、订单 |
| `views/coupon` | 优惠券管理 |
| `views/user` | 用户中心、积分、会员 |
| `views/activity` | 活动报名 |
| `views/gift` | 礼品兑换 |
| `views/promotion` | 营销推广 |
| `views/content` | 内容服务、租赁 |
| `views/cinema` | 影院 |
| `views/lottery` | 抽奖 |
| `views/tuan` | 团购 |
| `views/storedCard` | 储值卡 |
| `views/article` | 文章资讯 |
| `views/payvip` | 付费会员 |
| `views/sns` | 社交圈子 |
| `views/consumeAssistant` | 消费助手 |
| `views/mallcoopay` | Mallcoo 支付 |
| `views/mix` | 优惠券中心、AICS |

---

## 构建系统

### 环境配置

1. **`.env.local`**: 本地环境变量，指定当前开发的商场

```json
{ "MALL": "珠光集团" }
```

2. **Node 环境**: v14.21.3 + node-sass

### 构建命令

| 命令 | 说明 |
|------|------|
| `npm run gulp` | 监听 SCSS 变化，编译生成 wxss（生产模式） |
| `npm run gulp:dev` | 监听 SCSS 变化（开发模式） |
| `npm run gulp:ts` | 监听 TypeScript 编译 |
| `npm run build` | 完整构建 |
| `npm run release` | 发布构建 |
| `npm run iconfont` | 图标字体生成 |
| `npm run ext` | 设置 ext.json（如 `npm run ext 10232`） |
| `npm run bin:local` | 生成本地商场列表 |
| `npm run clean` | 清空 dist 目录 |

### 构建流程（Gulp）

1. **清空 dist**: 移除旧构建产物
2. **复制 Mall**: 将标准版小程序完整复制到 dist
3. **复制 Custom**: 将定制文件覆盖到 dist 对应位置
4. **路由合并**: 读取定制路由配置，修改 `dist/utils/route/routeConfig.js`
5. **SCSS 编译**: 将 `.scss` 编译为 `.wxss`
6. **变量注入**: 插入自定义 SCSS 变量和额外样式
7. **App.js 注入**: 将定制的 customapp.js 内容注入主 app.js
8. **ext.json 生成**: 复制商场配置到 dist

---

## 路由系统

### 路由配置格式

定制路由在 `custom/{商场名}/config/route.js` 中定义：

```javascript
const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*$',  // URL 正则匹配规则
    path: '/custom/home/index/index',       // 定制页面路径
    isHome: true,                            // 是否替换首页
    subpackage: 'views/content',            // 所属分包
    isNew: true,                             // 是否为新增页面
    retain: true,                            // 是否保留老页面内容
    auth: false,                             // 是否需要登录
  }
]
```

### 路由类型

| 属性 | 说明 |
|------|------|
| `isHome: true` | 替换首页 |
| `isNew: true` | 新增页面（不替换已有页面） |
| `isPark: true` | 停车页面特殊处理 |
| `retain: true` | 保留老页面内容 |
| `subpackage` | 指定分包路径 |
| `replaceattr` | 仅替换指定属性 |

### 路由合并逻辑

构建时遍历标准版路由配置，如果定制路由的 `rule` 与标准版匹配：
- 默认清空老页面（生成空的 wxml/wxss/js）
- 将路径替换为定制页面路径
- 支持分包级别的页面替换

---

## ext.json 配置

每个商场的 `ext.json` 包含核心业务配置：

```json
{
  "extEnable": true,
  "extAppid": "wx...",
  "ext": {
    "mallId": 10008,
    "appId": "wx...",
    "homePageUrl": "https://m.mallcoo.cn/a/home/10008",
    "homePageRoute": "/custom/home/index/index",
    "authPageRoute": "/pages/identity/identity",
    "needLogin": false,
    "domain": "https://m.mallcoo.cn/",
    "domain_res": "https://res.mallcoo.net/",
    "appName": "商场名称",
    "appVersion": "1.0.0",
    "isGroup": false,
    "jifen": "积分",
    "goldParadise": false
  }
}
```

使用 `npm run ext {mallId}` 可从服务端拉取并更新配置。

---

## 开发流程

### 新商场定制开发

1. **初始化子模块**
   ```bash
   git submodule update --init --recursive
   ```

2. **安装依赖**
   ```bash
   npm i
   ```

3. **创建/修改 `.env.local`**
   ```json
   { "MALL": "商场名称" }
   ```

4. **创建定制目录**（参考 `custom/定制通用文件夹/` 模板）
   ```
   custom/{商场名}/
   ├── config/ext.json
   ├── config/route.js
   └── ...
   ```

5. **启动开发监听**
   ```bash
   npm run gulp:dev
   ```

6. **微信开发者工具打开 `dist/` 目录**

### 开发注意事项

- 定制页面命名约定：在分包中定制的页面，最后一级文件夹加 `_c` 后缀（如 `FeeDetails_c`）
- 停车页面（park）特殊处理：新页面必须放到 park 内部同层级路径，重命名加 `_1` 后缀
- `project.config.json` 中设置 `"miniprogramRoot": "dist/"` 指向构建产物
- 域名白名单配置：`https://i1.mallcoo.cn, https://m.mallcoo.cn, https://thirdwx.qlogo.cn, https://wx.qlogo.cn`

---

## 技术栈

| 技术 | 用途 |
|------|------|
| 微信小程序原生 | 前端框架 |
| SCSS/Sass | 样式预处理 |
| TypeScript | 部分页面支持 TS |
| Gulp | 构建工具 |
| Node.js 14 | 构建环境 |
| Git Submodule | 标准版代码管理 |
| ESLint + Prettier | 代码规范 |
| Husky + lint-staged | Git Hooks |
| @antv/f2-wx | 数据可视化（图表） |

---

## 已定制商场（部分列举）

项目共包含约 **194** 个商场定制目录，覆盖全国多个知名商业体：

- **高端商业**: 三里屯太古里、北京国贸、新天地、银泰、恒隆集团
- **大悦城系**: 朝阳大悦城、重庆大悦城、长风大悦城、厦门大悦城
- **万达系**: 万达、万达-南京江宁
- **国际品牌**: 重庆IFS、长沙IFS、北京IFC
- **其他**: 荟聚、星河COCO、华熙LIVE五棵松、世茂广场、珠光集团 等

---

## 公共组件库

项目提供了完善的 UI 组件库，分为**基础组件**（Mall/components）和**扩展组件**（定制通用文件夹/extra）两层。

### 基础组件（Mall/components/）

| 组件 | 用途 | 引入路径 |
|------|------|---------|
| **mc-dialog** | 对话框/模态框 | `/components/mc-dialog/mc-dialog` |
| **mc-confirm** | 确认框 | `/components/mc-confirm/mc-confirm` |
| **mc-loading** | 加载提示 | `/components/mc-loading/mc-loading` |
| **mc-empty** | 空状态提示 | `/components/mc-empty/mc-empty` |
| **mc-toast** | 轻提示 | 内置组件 |

### 表单组件

| 组件 | 用途 |
|------|------|
| **mc-delinput** | 删除输入框 |
| **mc-search** | 搜索框 |
| **mc-switch** | 开关 |
| **mc-uploadImg** | 图片上传 |
| **mc-areacode-picker** | 区号选择器 |
| **mc-datetime-picker** | 日期时间选择器 |
| **mc-calendar** | 日历组件 |

### 导航组件

| 组件 | 用途 |
|------|------|
| **mc-navbar** | 自定义导航栏 |
| **mc-float-navi** | 浮动导航 |
| **mc-floatnavi-global** | 全局浮动导航 |

### 展示组件

| 组件 | 用途 |
|------|------|
| **mc-swiper** | 轮播图 |
| **mc-marquee** | 跑马灯/公告滚动 |
| **mc-richtext** | 富文本渲染 |
| **mc-star** | 星级评分 |
| **mc-countdown** | 倒计时 |

### 扩展组件（推荐优先使用）

位于 `custom/定制通用文件夹/extra/components/` 和 `extraComponents/`，功能更完善：

| 组件 | 用途 | 引入路径 |
|------|------|---------|
| **mc-popup** | 通用弹窗 | `/extra/components/mc-popup/index` |
| **mc-image** | 增强图片（懒加载、错误处理） | `/extra/components/mc-image/index` |
| **mc-confirm** | 增强确认框 | `/extra/components/mc-confirm/index` |
| **memberQrcode** | 会员二维码 | `/extra/components/memberQrcode/index` |

### 组件使用规范

```json
// 页面 .json 中按需引入（绝对路径）
{
  "usingComponents": {
    "mc-dialog": "/components/mc-dialog/mc-dialog",
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

```xml
<!-- WXML 中使用 -->
<mc-dialog visible="{{dialogVisible}}" title="提示" bind:confirm="handleConfirm">
  对话框内容
</mc-dialog>

<mc-image src="{{url}}" mode="aspectFill" lazy-load="{{true}}" error-img="/static/error.png" />
```

**注意事项**：
- 按需引入，不要全局引入所有组件
- 使用绝对路径引入，避免相对路径出错
- 事件绑定使用 `bind:事件名` 语法
- 自定义样式通过 `custom-class` 属性传入，不要修改组件源码

---

## 工具函数库

### 核心工具（Mall/utils/common.js）

| 功能分类 | 主要函数 | 说明 |
|---------|---------|------|
| **路由跳转** | `goRoutePage`, `goHomePage`, `goAuthPage` | 统一路由管理 |
| **网络请求** | `invokeAPI` | 统一 API 请求封装 |
| **日期时间** | `formatTime`, `dateFormat`, `getServerTime` | 时间处理 |
| **图片处理** | `formatImgUrl`, `imgPreview`, `uploadBase64` | 图片 URL 及上传 |
| **URL 处理** | `getQueryString`, `objToQueryString`, `getShareUrl` | URL 参数操作 |
| **通用工具** | `showToast`, `copy`, `throttle`, `hexToRgba`, `Guid` | 常用工具 |
| **数据验证** | `isMobile`, `isEmail`, `checkIDCard`, `isCardNo` | 表单验证 |
| **统计埋点** | `saSetPageData`, `saAddEventArg`, `saTrackOpts` | 数据埋点 |
| **用户认证** | `isLogin`, `getUid`, `getAuthToken` | 登录状态管理 |
| **Cookie** | `setCookie`, `getCookie`, `removeCookie` | 本地存储 |

### 扩展工具（extraUtils）

位于 `custom/定制通用文件夹/extra/extraUtils/extraUtils.js`，提供更高级的功能：

```javascript
import { getRect, debounce, throttle, dealWidthImage, toChinesNum, 
         thousandSeparator, getPageObj, getPageUrl, goBack 
} from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'
```

| 函数 | 用途 | 示例 |
|------|------|------|
| `getRect(ctx, selector)` | 获取元素位置尺寸 | `await getRect(this, '.box')` |
| `debounce(fn, delay)` | 防抖 | `debounce(fn, 300)` |
| `throttle(fn, delay)` | 节流 | `throttle(fn, 100)` |
| `dealWidthImage(src, opts)` | CDN 图片处理（宽高/形状/质量） | `dealWidthImage(src, {w:200})` |
| `toChinesNum(num, str)` | 数字转中文 | `toChinesNum(5)` → '五' |
| `thousandSeparator(num)` | 千分位格式化 | `thousandSeparator(1234567)` → '1,234,567' |
| `getPageObj(n)` | 获取页面栈实例 | `getPageObj(-1)` 获取上一页 |
| `getPageUrl(paths)` | 批量生成页面 URL | 见路由章节 |
| `goBack(url)` | 智能返回 | 栈为空时跳转指定页面 |

### 网络请求规范

```javascript
// 基础请求
const res = await common.invokeAPI({
  url: '/api/user/info',
  method: 'GET'
})

// 定制项目 API — 统一放在 custom/{项目名}/extra/apis/ 下
// 目录结构：
//   apis/apiConfig.js    — 配置 baseUrl
//   apis/instance.js     — 请求实例封装
//   apis/customv3.js     — 具体 API 方法

import { receiveCouponByEmployee } from '../../extra/apis/customv3'
const res = await receiveCouponByEmployee({ couponId: '123' })
```

### Behaviors（行为复用）

#### pageBehaviors — 页面行为

```javascript
import pageBehaviors from '../../custom/定制通用文件夹/extra/behaviors/pageBehaviors'

Page({
  behaviors: [pageBehaviors],
  async init(options) {
    // 自动处理下拉刷新时调用
    // 自动处理导航栏透明度渐变
  }
})
```

功能：自动下拉刷新、导航栏背景透明度渐变、滚动防抖优化

#### commonBehavior — 组件行为

```javascript
import commonBehavior from '../../custom/定制通用文件夹/extra/components/commonBehavior'

Component({
  behaviors: [commonBehavior],
  // 自动获得 gotoPage、tapProxy 方法
  // 支持 WXML 中 data-url 跳转 + 埋点
})
```

### 路由跳转详解

#### goRoutePage — 统一跳转

```javascript
// H5 风格 URL（推荐）
common.goRoutePage('https://m.mallcoo.cn/a/shopping/10008/product/list?id=123', 'navigateTo')

// 跳转方式：navigateTo | redirectTo | reLaunch | switchTab
// 自动处理：页面栈溢出(>9层自动reLaunch)、登录检查、路由匹配
```

#### getPageUrl — 批量生成 URL

```javascript
const urls = getPageUrl([
  { name: 'productList', pre: 'shopping', next: 'product/list' },
  { name: 'orderList', pre: 'shopping', next: 'order/list' },
])
// → { productListUrl: 'https://...', orderListUrl: 'https://...' }

this.setData({ ...urls })
```

```xml
<!-- WXML 中配合 commonBehavior 使用 -->
<view bindtap="gotoPage" data-url="{{productListUrl}}">商品列表</view>
<view bindtap="tapProxy" data-url="{{orderListUrl}}" data-need-auth="true">我的订单</view>
```

### 统计埋点

```javascript
// 页面埋点
common.saSetPageData({ pageName: '商品详情', pageType: 'detail' })

// 事件埋点
common.saAddEventArg({ eventName: 'click_buy', productId: '123', price: 99 })

// UTM 渠道追踪
common.saSetUtmData({ source: 'wechat', medium: 'miniprogram', campaign: 'spring_sale' })
```

### 开发最佳实践

1. **先查已有再创建**：创建函数前检查 `common.js` 和 `extraUtils.js`
2. **防抖/节流**：滚动事件必须使用 `debounce` 或 `throttle`
3. **服务器时间**：倒计时等场景使用 `common.getServerTime()`，不要用客户端时间
4. **图片处理选择**：简单场景用 `formatImgUrl`，需要 CDN 参数用 `dealWidthImage`
5. **路由跳转**：使用 `getPageUrl` + `goRoutePage`，不要手动拼接 URL
6. **API 方法管理**：统一放在 `custom/{项目名}/extra/apis/` 目录下

---

## 辅助工具

| 文件 | 说明 |
|------|------|
| `checkTrackConfig.js` | 检查埋点配置 |
| `globalchange.js` | 全局批量修改工具 |
| `curl-converter.html` | cURL 命令转换工具 |
| `bin/svg.js` | SVG 图标处理 |
| `bin/setExtJson.js` | ext.json 远程配置拉取 |
| `bin/mall_list.js` | 生成本地商场列表 |
| `trace_query.py` | 链路追踪查询工具 |

---

## 常见问题：路径找不到

### 问题：引入 `../../apis/a.js` 找不到文件，但代码是正确的

**核心原因**：代码中的相对路径是相对于**构建产物（dist/）中的最终运行位置**解析的，而不是相对于你编辑的源码位置。

**路径解析流程**：

```
源码位置（你编辑的地方）          →  构建后位置（实际运行的地方）
─────────────────────────────     ──────────────────────────────
custom/{商场}/views/page/index.js → dist/views/{subpackage}/page/index.js
custom/{商场}/extra/apis/a.js     → dist/extra/apis/a.js
custom/{商场}/extra/utils/x.js    → dist/extra/utils/x.js (或 dist/utils/x.js)
Mall/utils/common.js              → dist/utils/common.js
Mall/components/mc-dialog/        → dist/components/mc-dialog/
```

**举例**：

假设你的页面源码在：
```
custom/珠光集团/views/mypage/index.js
```

构建后它被复制到（根据 route.js 中的 subpackage 配置）：
```
dist/views/content/mypage/index.js
```

那么 `../../apis/a.js` 解析为：
```
dist/views/content/../../apis/a.js → 实际不存在！
```

而 `../../extra/apis/a.js` 或使用绝对路径才能找到 `dist/extra/apis/a.js`。

### 如何定位文件实际位置

1. **先看 dist/ 目录**：运行 `npm run build` 后查看 dist 中文件的实际路径
2. **确认 subpackage**：检查 `config/route.js` 中该页面的 `subpackage` 字段，确定页面在 dist 中的层级
3. **从 dist 中的位置反推**：从文件在 dist 中的位置出发，数 `../` 的层级

### 常见路径对照表

| 引入目标 | 源码位置 | dist 中位置 | 从 dist 页面引入 |
|---------|---------|------------|-----------------|
| 核心工具 | `Mall/utils/common.js` | `dist/utils/common.js` | `../../utils/common.js`（视层级而定） |
| 扩展工具 | `custom/{商场}/extra/extraUtils/` | `dist/extra/extraUtils/` | `../../extra/extraUtils/extraUtils.js` |
| 自定义 API | `custom/{商场}/extra/apis/` | `dist/extra/apis/` | `../../extra/apis/customv3.js` |
| 扩展组件 | `custom/定制通用文件夹/extra/components/` | `dist/extra/components/` | `/extra/components/{组件名}/index`（JSON 中用绝对路径） |
| 基础组件 | `Mall/components/` | `dist/components/` | `/components/{组件名}/{组件名}`（JSON 中用绝对路径） |
| Behaviors | `custom/定制通用文件夹/extra/behaviors/` | `dist/extra/behaviors/` | `../../extra/behaviors/pageBehaviors` |

### 不启动项目如何查找

即使没有构建（没执行 `npm run build`），也可以通过**构建规则**推算出文件在 dist 中的最终位置。

#### 第一步：理解复制规则

| 源码路径 | 复制到 dist 的规则 |
|---------|------------------|
| `Mall/**` | 原样复制 → `dist/**` |
| `custom/{商场}/extra/` | 整体复制 → `dist/extra/` |
| `custom/{商场}/config/ext.json` | 复制 → `dist/ext.json` |
| `custom/{商场}/views/` 下的页面 | **由 route.js 决定位置** |

#### 第二步：看 route.js 确定页面的 dist 位置

打开 `custom/{商场}/config/route.js`，找到对应页面的配置：

```javascript
{
  rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/service\\/list',
  path: '/service/list_c/index',          // ← 页面在分包内的路径
  subpackage: 'views/content',            // ← 所属分包
  isNew: true,
}
```

**推算公式**：`dist/{subpackage}{path}` → `dist/views/content/service/list_c/index.js`

#### 第三步：推算引入目标的 dist 位置

常见目标的固定 dist 位置：

| 目标 | dist 中的位置 |
|------|-------------|
| 核心工具 common.js | `dist/utils/common.js` |
| 扩展工具 extraUtils | `dist/extra/extraUtils/extraUtils.js` |
| 自定义 APIs | `dist/extra/apis/*.js` |
| Behaviors | `dist/extra/behaviors/*.js` |
| 基础组件 | `dist/components/{名称}/{名称}` |
| 扩展组件 | `dist/extra/components/{名称}/index` |

#### 第四步：数层级，验证路径

**示例：从 `dist/views/content/service/list_c/index.js` 引入 `../../apis/a.js`**

```
dist/views/content/service/list_c/index.js
                          ↑ ../   ↑ ../../
../../ → dist/views/content/service/../../ → dist/views/content/
所以 ../../apis/a.js → dist/views/content/apis/a.js
```

但自定义 API 实际在 `dist/extra/apis/a.js`，所以正确路径应该是 `../../../../extra/apis/a.js`。

#### 完整示例

```
场景：custom/珠光集团/views/mypage/index.js 中写了 import x from '../../apis/a'

1. 看 route.js：
   { path: '/mypage/index', subpackage: 'views/user' }

2. 推算页面 dist 位置：
   dist/views/user/mypage/index.js

3. 推算 ../../ 指向哪里：
   dist/views/user/mypage/ → ../ → dist/views/user/ → ../../ → dist/views/
   所以 ../../apis/a.js → dist/views/apis/a.js

4. 确认 apis/a.js 的源码在哪：
   - 如果是 custom/{商场}/extra/apis/a.js → 构建后在 dist/extra/apis/a.js
   - 如果是 Mall/views/apis/a.js → 构建后在 dist/views/apis/a.js ✓

5. 结论：
   - 去 Mall/views/ 下找 apis/a.js → 如果存在说明路径正确
   - 如果不存在，说明路径写错了，应该用到 dist/extra/apis/a.js 的正确相对路径
```

#### 快速查找命令（不需构建）

```bash
# 找 apis/a.js 在源码中的位置
find . -name "a.js" -path "*/apis/*" -not -path "*/node_modules/*" -not -path "*/dist/*"

# 查看当前商场的路由配置，确定页面分包位置
cat custom/珠光集团/config/route.js

# 查看标准版路由（如果定制路由中没有）
grep -n "path.*mypage" Mall/utils/route/routeConfig.js
```

#### 简记口诀

> **源码找不到 ≠ 文件不存在**。
> 1. 找页面 → 看 `route.js` 的 `subpackage` + `path`
> 2. 找目标 → 看复制规则确定 dist 位置
> 3. 从页面 dist 位置数 `../` 到目标 dist 位置

### 建议

- **组件引入**：JSON 中使用**绝对路径**（如 `/components/mc-dialog/mc-dialog`），永远不会出错
- **JS 引入**：需要根据页面在 dist 中的**实际层级**计算相对路径
- **快速验证**：在微信开发者工具中打开 dist 目录，直接查看文件树确认路径关系

---

## 版本历史关键节点

| 时间 | 变更 |
|------|------|
| 2019.4 | 初版路由系统 |
| 2019.12.24 | 支持分包（subpackage），引入 `_c` 命名规范 |
| 2020.2.25 | 新小程序需配置授权绑定服务器域名 |
| 2020.3.13 | 小程序多首页配置（homePageData） |
| 2020.4.16 | 支持自建分包（如 newPackage） |
| 2021.3.19 | 修复 gulpfile sass 编译报错，统一打包分支 |
| 2021.12.28 | 定制登录页商场修复登录开卡流程 |
