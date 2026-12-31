# Design Document

## 1. 技术架构

### 1.1 技术选型
- 小程序框架：微信原（WXML/WXSS/JS）
- 样式：SCSS（编译为 WXSS）
- 组件体系：自定义 Component + Template 映射模式
- 状态管理：页面级 index.js 集中管理 tabType 和各组件数据

### 1.2 组件关系架构

```
index.js（页面状态中枢）
  ├── tabType: 'social' | 'office' | 'life'
  ├── allTabData: { social: {...}, office: {...}, life: {...} }
  └── onTabChange(type) → setData(tabType + 当前组件数)

index.wxml（template 调用层）
  ├── homeTabBannerCCode   → <homeTabBanner tabType bindtabChange="onTabChange" data />
  ├── homeMemberCardCCode  → <homeMemberCard tabType data />
  ├── homeResidentServicesCCode (wx:if life) → <homeResidentServices data />
  ├── homePointsConvertCCode   (wx:if life) → <homePointsConvert data />
  ├── homeNewShopsCCode    → <homeNewShops data />
  ├── homeExploreCCode     → <homeExplore tabType data />
  └── homeFloatCCode       → <homeFloat data />
```

### 1.3 数据流向

```
用户点击 tab
    ↓
homeTabBanner.triggerEvent('tabChange', {type})
    ↓
index.js.onTabChange(e.detail.type)
    ↓
setData({ tabType, ...allTabData[type] 展开到各组件字段 })
    ↓
template data 下发 → 各组件重渲染
```

---

## 2. 详细设计

### 2.1 三业态差异对照表

| 模块 | 社交(social) | 办公(office) | 生活(life) |
|------|-------------|-------------|-----------|
| 顶部背景 | 黑色 320rpx | 黑色 320rpx | 白色，隐藏黑色背景 |
| 顶部banner图 | 隐藏 | 隐藏 | 显示 176rpx |
| 主图轮播 | 各业态独立图片 | 各业态独立图片 | 各业态独立图片 |
| 会员卡背景 | 黑色背景图 | 黑色背景图 | 棕色渐变 |
| 权益按钮 | 金色渐变 | 金色渐变 | 纯棕色 |
| 积分转换 | 隐藏 | 隐藏 | 显示 |
| 业主服务 | 隐藏 | 隐藏 | 显示 |
| 新店推荐 | 显示(社交店铺) | 显示(办公店铺) | 显示(生活店铺) |
| 探索新天地 | 显示(社交内容) | 显示(办公内容) | 显示(生活内容) |

### 2.2 index.js 数据结构设计

```js
data: {
  tabType: 'social',

  // 所有业态的静态数据（后续对接接口时替换）
  allTabData: {
    social: {
      tabBannerData: { mainImages: [...], topBannerImg: '' },
      memberCardData: { userInfo: {name:'', cardLevel:'', points:'', greenHeart:'', coupon:''} },
      newShopsData: { shopList: [] },
      exploreData: { cardList: [], serviceList: [] },
      floatData: { items: [] },
    },
    office: { /* 同结构 */ },
    life: {
      tabBannerData: { mainImages: [...], topBannerImg: '//img...' },
      memberCardData: { userInfo: {...} },
      residentServicesData: { serviceItems: [...] },
      pointsConvertData: {},
      newShopsData: { shopList: [] },
      exploreData: { cardList: [], serviceList: [] },
      floatData: { items: [] },
    },
  },

  // 当前激活的各组件数据（展平，供 template 直接使用）
  tabBannerData: {},
  memberCardData: {},
  residentServicesData: {},
  pointsConvertData: {},
  newShopsData: {},
  exploreData: {},
  floatData: {},
}
```

### 2.3 homeTabBanner 组件设计调整

**Properties 新增：**
```js
properties: {
  tabType: { type: String, value: 'social', observer: '_onTabTypeChange' },
  data: { type: Object, value: {} },  // 含 mainImages / topBannerImg
  isLogin: { type: Boolean, value: false },
}
```

**数据：**
```js
data: {
  tabs: [
    { label: '新·社交', type: 'social' },
    { label: '新·办公', type: 'office' },
    { label: '新·生活', type: 'life' },
  ],
  activeTab: 0,
  isLifeTab: false,   // 控制黑色背景/顶部banner显示
  swiperCurrent: 0,
}
```

**WXML 结构调整（伪代码）：**
```xml
<!-- 黑色背景：非生活业态显示 -->
<view class="top-bg" wx:if="{{!isLifeTab}}"></view>

<!-- 顶部 banner 图：生活业态显示 -->
<view class="life-top-banner" wx:if="{{isLifeTab}}">
  <mc-image src="{{data.topBannerImg}}" />
</view>

<!-- tab 行 + 主图轮播（所有业态） -->
```

### 2.4 template wxml 文件调整

每个 template 组件调用增加传参，以 homeMemberCard 为例：
```xml
<template name="homeMemberCardCCode">
  <homeMemberCard
    tabType="{{data.tabType}}"
    data="{{data}}"
    isLogin="{{isLogin}}"
  />
</template>
```

homeTabBanner 额外绑定事件：
```xml
<template name="homeTabBannerCCode">
  <homeTabBanner
    tabType="{{data.tabType}}"
    data="{{data}}"
    isLogin="{{isLogin}}"
    bindtabChange="onTabChange"
  />
</template>
```

### 2.5 index.wxml template 调用调整

```xml
<template is="homeTabBannerCCode"
  data="{{data:{...tabBannerData, tabType:tabType}, isLogin:isLogin}}" />
<template is="homeMemberCardCCode"
  data="{{data:{...memberCardData, tabType:tabType}, isLogin:isLogin}}" />
<template is="homeResidentServicesCCode" wx:if="{{tabType === 'life'}}"
  data="{{data:{...residentServicesData, tabType:tabType}, isLogin:isLogin}}" />
<template is="homePointsConvertCCode" wx:if="{{tabType === 'life'}}"
  data="{{data:{...pointsConvertData, tabType:tabType}, isLogin:isLogin}}" />
<template is="homeNewShopsCCode"
  data="{{data:{...newShopsData, tabType:tabType}, isLogin:isLogin}}" />
<template is="homeExploreCCode"
  data="{{data:{...exploreData, tabType:tabType}, isLogin:isLogin}}" />
<template is="homeFloatCCode"
  data="{{data:{...floatData, tabType:tabType}, isLogin:isLogin}}" />
```

---

## 3. 各组件 property 改造

### homeMemberCard
- 新增 `tabType: String` property（observer 更新卡片样式类名）
- `data: Object` property 含 userInfo

### homeNewShops / homeExplore / homeFloat / homeResidentServices / homePointsConvert
- 新增 `tabType: String` property
- `data: Object` property 含各自所需字段

### homeTabBanner
- 新增 `tabType: String` property（observer 更新 isLifeTab + activeTab index）
- `data: Object` property 含 mainImages / topBannerImg

---

## 4. 质量保障

- 三业态切换时无闪烁，通过 setData 批量更新避免多次渲染
- 生活业态特有组件用 `wx:if` 而非 `hidden`，避免不必要的组件生命周期
- 所有 property 设置默认值，避免初始化报错
- SCSS 样式按 tabType 用 class 切换，不用 inline style