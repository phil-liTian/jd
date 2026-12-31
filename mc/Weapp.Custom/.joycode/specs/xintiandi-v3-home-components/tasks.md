# Implementation Tasks

## Task Overview
- Total tasks: 5
- Task categories: 组件改造, 页面集成

---

## 组件改造 Tasks

- [/] 1. 改造 homeTabBanner 组件：支持 tabType property 和生活业态顶部背景切换
  - 在 `index.js` 新增 `tabType` property（observer `_onTabTypeChange`），更新 `isLifeTab` + `activeTab`
  - 在 `index.js` 新增 `data: Object` property（含 mainImages/topBannerImg）
  - 在 `index.wxml` 中：黑色背景 `.top-bg` 增加 `wx:if="{{!isLifeTab}}"`；新增生活业态顶部banner图区块 `wx:if="{{isLifeTab}}"`
  - 在 `index.scss` 中新增 `.life-top-banner` 样式（高 176rpx）
  - 确保 triggerEvent('tabChange', {index, type}) 保持不变
  - 预期产出：homeTabBanner 在生活业态下隐藏黑色背景并显示顶部 banner 图
  - _Requirements: 1.1 1.2 1.3 1.4 1.5_

- [ ] 2. 改造 homeMemberCard 及其他业务组件：统一增加 tabType + data properties
  - `homeMemberCard/index.js`：已有 tabType，补全 `data: Object` property，observer 内从 data.userInfo 更新界面数据
  - `homeNewShops/index.js`：新增 `tabType: String` 和 `data: Object` property，从 data.shopList 渲染
  - `homeExplore/index.js`：新增 `tabType: String` 和 `data: Object` property，从 data.cardList/serviceList 渲染
  - `homeFloat/index.js`：新增 `tabType: String` 和 `data: Object` property，从 data.items 渲染
  - `homeResidentServices/index.js`：新增 `tabType: String` 和 `data: Object` property
  - `homePointsConvert/index.js`：新增 `tabType: String` 和 `data: Object` property
  - 预期产出：所有7个组件均支持 tabType + data 两个 property
  - _Requirements: 3.1 3.2 3.3 3.4 3.5_

- [ ] 3. 更新7个 template wxml 文件：传入 tabType 和 data prop，homeTabBanner 绑定事件
  - `extra/templates/homeTabBanner.wxml`：组件增加 `tabType="{{data.tabType}}" data="{{data}}" bindtabChange="onTabChange"`
  - `extra/templates/homeMemberCard.wxml`：增加 `tabType="{{data.tabType}}" data="{{data}}"`
  - `extra/templates/homeResidentServices.wxml`：增加 `tabType="{{data.tabType}}" data="{{data}}"`
  - `extra/templates/homePointsConvert.wxml`：增加 `tabType="{{data.tabType}}" data="{{data}}"`
  - `extra/templates/homeNewShops.wxml`：增加 `tabType="{{data.tabType}}" data="{{data}}"`
  - `extra/templates/homeExplore.wxml`：增加 `tabType="{{data.tabType}}" data="{{data}}"`
  - `extra/templates/homeFloat.wxml`：增加 `tabType="{{data.tabType}}" data="{{data}}"`
  - 预期产出：所有 template 能正确将 tabType 和 data 传给组件
  - _Requirements: 5.1 5.2 6.1_

## 页面集成 Tasks

- [ ] 4. 更新 index.wxml：调整各 template 调用的 data 传参，加入条件渲染
  - homeTabBannerCCode：data 改为 `{{data:{...tabBannerData, tabType:tabType}, isLogin:isLogin}}`
  - homeMemberCardCCode：data 改为 `{{data:{...memberCardData, tabType:tabType}, isLogin:isLogin}}`
  - homeResidentServicesCCode：增加 `wx:if="{{tabType === 'life'}}"` + 同上 data 格式
  - homePointsConvertCCode：增加 `wx:if="{{tabType === 'life'}}"` + 同上 data 格式
  - homeNewShopsCCode / homeExploreCCode / homeFloatCCode：同上 data 格式
  - 确保模板顺序正确：TabBanner → MemberCard → ResidentServices → PointsConvert → NewShops → Explore → Float
  - 预期产出：index.wxml 正确传参，生活特有组件有条件显示
  - _Requirements: 4.2 4.3 4.4 6.2_

- [ ] 5. 更新 index.js：新增 tabType 状态管理、allTabData 静态数据和 onTabChange 处理函数
  - 在 data 中新增 `tabType: 'social'`
  - 在 data 中新增各组件当前数据字段（tabBannerData / memberCardData / residentServicesData / pointsConvertData / newShopsData / exploreData / floatData），用静态 mock 数据初始化
  - 在 data 中新增 `allTabData` 存放三业态数据映射
  - 新增方法 `onTabChange(e)`：根据 e.detail.type 取 allTabData[type]，setData 更新 tabType + 各组件数据
  - 预期产出：切换 tab 时，页面 tabType 变化，各组件收到对应业态数据
  - _Requirements: 2.1 2.2 2.3 2.4 2.5_