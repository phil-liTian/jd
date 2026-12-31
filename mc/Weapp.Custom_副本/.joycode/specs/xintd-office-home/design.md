# Design Document

## 1. Technical Architecture

### 1.1 Technology Selection

- **前端框架:** 微信小程序原生开发（WXML + SCSS + JavaScript）
- **样式预处理:** SCSS（编译为 WXSS，项目规范禁用 .wxss 直接编写）
- **组件模式:** 微信小程序 Component API + behaviors 复用
- **数据驱动:** 后台配置中心（templateMapping_c.js key 映射 → 组件渲染）
- **API 层:** 沿用 `extra/apis/config.js` 中的 `getHomeConfig` 方法，通过 `getDataByTemplate2` 获取分块配置

### 1.2 System Architecture

```
views/home/index/
├── index.wxml         # import 所有 template + 渲染主循环
├── index.json         # 注册所有自定义组件
├── index.js           # master.build 继承基础首页逻辑
└── index.scss         # 页面级样式（最小化）

extra/
├── templates/         # 每个组件对应一个 template wxml
│   ├── customOfficeBanner.wxml
│   ├── customOfficeFloat.wxml
│   ├── customOfficeMemberCard.wxml
│   ├── customOfficeServices.wxml
│   ├── customOfficePrivilege.wxml
│   ├── customOfficeNews.wxml
│   ├── customOfficeFood.wxml
│   ├── customOfficeGoods.wxml
│   └── customOfficeExplore.wxml
├── components/        # 组件实现
│   ├── customOfficeBanner/
│── customOfficeFloat/
│   ├── customOfficeMemberCard/
│   ├── customOfficeServices/
│   ├── customOfficePrivilege/
│   ├── customOfficeNews/
│   ├── customOfficeFood/
│   ├── customOfficeGoods/
│   └── customOfficeExplore/
└── page/
    └── templateMapping_c.js   # 所有组件的 key/value 映射
```

### 1.3 组件渲染数据流

```
后台配置中心
    ↓ key
templateMapping_c.js (key → value 映射)
    ↓ value (template name)
index.wxml (wx:for pageJson，template is="{{item.template}}")
    ↓ data
对应定制组件 (Component API)
    ↓
视图渲染
```

---

## 2. Detailed Design

### 2.1 首页框架（views/home/index/）

**index.js** — 继承 `Mall/views/home/index/index.js`，无需重写全量逻辑，只需 `master.build({})` 即可。

**index.wxml** — 在 Mall 基础模板基础上，增加所有定制 template 的 import，保持 `<template is="{{item.template}}" />` 主渲染循环不变。

**index.json** — 在 Mall 标准 `usingComponents` 基础上，注册所有 `extra/components/customOffice*` 组件路径（使用 `/extra/components/` 前缀，不含项目路径）。

**index.scss** — 继承 `_variables.scss`，最小化页面样式。

---

### 2.2 各组件详细设计

#### 2.2.1 customOfficeBanner（头部Banner）

**数据结构（来自后台配置 key: `新天地V3-小程序-首页-头部Banner`）：**
```json
{
  "bgImages": {
    "blackGold": "https://...",   // 黑金卡背景图
    "default": "https://..."       // 其他卡级背景图
  },
  "banners": [
    { "photo": "https://...", "url": "https://..." }
  ]
}
```

**关键逻辑：**
- `properties.isLogin` 触发 `getUserCardLevel()` 获取卡级
- 卡级为"黑金卡"时，`bgStyle` 使用 `bgImages.blackGold`；否则使用 `bgImages.default`
- swiper 轮播 banners，指示条数量随 `banners.length` 动态变化
- 点击 swiper-item 调用 `common.goRoutePage(item.url)`

**组件文件：** `index.js` / `index.wxml` / `index.scss` / `index.json`

---

#### 2.2.2 customOfficeFloat（浮标）

**数据结构：**
```json
{
  "floats": [
    { "photo": "https://...", "url": "https://...", "title": "停车" },
    { "photo": "https://...", "url": "https://...", "title": "积分" }
  ]
}
```

**关键逻辑：**
- 最多展示 3浮标，`floats.length` 决定显示数量
- 固定定位在页面右侧（`position: fixed; right: 0;`）
- 每个浮标：圆形图标 + 文字标签，点击跳转对应链接

---

#### 2.2.3 customOfficeMemberCard（会员卡片）

**数据结构：**
```json
{
  "cardSkins": {
    "黑金卡": { "bg": "https://...", "textColor": "#gold" },
    "铂金卡": { "bg": "https://...", "textColor": "#fff" },
    "default": { "bg": "#1a1a2e", "textColor": "#fff" }
  }
}
```

**关键逻辑：**
- 通过 `getUserAndMallCard2()` 获取用户信息（头像/昵称/卡级/积分）
- 通过 `getMyCouponCount()` 获取优惠券数量
- 绿心值从用户信息接口获取（GreenPoint 字段）
- 卡片背景根据 `userInfo.CardTitle` 匹配 `cardSkins` 配置
- 未登录时显示占位态，点击触发 `common.goAuthPage()`
- 点击「探索更多权益」调用 `getPageUrl` 跳转权益页

---

#### 2.2.4 customOfficeServices（办公服务）

**数据结构：**
```json
{
  "services": [
    { "icon": "https://...", "name": "会议室预订", "url": "https://..." },
    { "icon": "https://...", "name": "访客登记",  "url": "https://..." }
  ]
}
```

**关键逻辑：**
- `data.showAll = false` 初始态，只渲染 `services.slice(0, 3)`
- 当 `services.length > 3` 时显示展开按钮（向下箭头）
- 点击展开：`showAll = true`，渲染全量 services，箭头翻转
- 使用 SCSS `max-height` + `transition` 实现展开动画（CSS 嵌套不超过3层）

---

#### 2.2.5 customOfficePrivilege（专属权益）

**数据结构：**
```json
{
  "giftCategoryId": "123",    // 办公积分换礼分类ID
  "couponCategoryId": "456",  // 办公领券分类ID
  "greenCommunityUrl": "https://..."
}
```

**关键逻辑：**
- 三个固定入口各占 1/3 宽度
- 积分兑换：调用礼品列表接口，过滤 `giftCategoryId`，取前2条展示小图预览
- 领券：调用优惠活动接口，过滤 `couponCategoryId`，取前2条封面预览
- 绿心社区：固定图标，点击跳转 `greenCommunityUrl`

---

#### 2.2.6 customOfficeNews（最新资讯）

**数据结构：**
```json
{
  "categoryId": "789",     // 文章分类ID
  "moreUrl": "https://..."
}
```

**关键逻辑：**
- 调用文章列表接口（`extra/apis/article.js`），按 `categoryId` 过滤，取前6条
- 横向 swiper 展示（每项：封面图 + 标题 + 日期）
- 右上角【更多】点击跳转 `moreUrl`；单条点击跳转详情页

---

#### 2.2.7 customOfficeFood（必吃榜单）

**数据结构：**
```json
{
  "categoryId": "food_rank",  // 必吃榜单商户标签/分类
  "moreUrl": "https://..."
}
```

**关键逻辑：**
- 调用商户列表接口，按 `categoryId` 过滤，取前8条
- 横向 scroll-view 展示卡片（封面图 + 名称 + 标签 + 营业时间）
- 卡片点击跳转商户详情页

---

#### 2.2.8 customOfficeGoods（通勤好物）

**数据结构：**
```json
{
  "giftCategoryId": "office_goods",   // 办公好物礼品分类ID
  "moreUrl": "https://..."
}
```

**关键逻辑：**
- 调用积分换礼接口，过滤 `giftCategoryId`，取前6条
- 横向 scroll-view 展示（封面图 + 名称 + 积分价格）
- 点击跳转礼品详情页

---

#### 2.2.9 customOfficeExplore（探索新天地）

**数据结构：**
```json
{
  "tabs": [
    { "label": "活", "sourceType": "activity", "cid": "act_office" },
    { "label": "美食", "sourceType": "shop",     "cid": "food_office" },
    { "label": "品牌", "sourceType": "brand",    "cid": "brand_office" }
  ],
  "moreUrls": {
    "activity": "https://...",
    "shop":     "https://...",
    "brand":    "https://..."
  }
}
```

**关键逻辑：**
- tab 切换使用 `currentTab` 索引，懒加载各 tab 数据
- 每个 tab 下横向卡片展示（图片 + 标题 + 标签）
- 底部【更多】按钮根据当前 tab 跳转对应 `moreUrls[sourceType]`
- 复用 `customActivity` 组件的 `loadTabData`/`handleFetchSuccess` 设计模式

---

### 2.3 Directory Structure Design

```
custom/新天地V3/
├── config/
│   ├── route.js                 # 主路由（目前为空，首页无需路由配置）
│   ├── ext.json
│   └── bin.js
├── extra/
│   ├── _variables.scss          # SCSS 变量（沿用或新建）
│   ├── apis/
│   │   └── config.js         # 已存在，getHomeConfig
│   ├── templates/               # 新建 9 个组件的 template wxml
│   ├── components/              # 新建 9 个定制组件
│   └── page/
│       └── templateMapping_c.js # 新建，注册 9 个组件的 key/value
└── views/
    └── home/
        └── index/               # 新建首页文件
            ├── index.js
            ├── index.wxml
            ├── index.scss
            └── index.json
```

---

## 3. Quality Assurance

### 3.1 编码规范
- CSS 嵌套不超过 3 层
- if/条件嵌套不超过 3 层
- 图片组件使用 `mc-image`，外层必须有 `view` 包裹
- 组件路径使用 `/extra/components/` 前缀（不含项目名）
- 样式文件使用 `.scss`，不使用 `.wxss`

### 3.2 性能优化
- 各组件数据懒加载，`ready()` 中调用接口
- 使用 `isSavePromise: true` 避免重复请求
- swiper/scroll-view 图片使用懒加载 `lazy-load`

### 3.3 降级容错
- 所有接口调用必须有 `.catch()` 处理，接口失败时组件不崩溃，显示空态
- 配置为空时，组件不渲染（`wx:if="{{list.length > 0}}"`）