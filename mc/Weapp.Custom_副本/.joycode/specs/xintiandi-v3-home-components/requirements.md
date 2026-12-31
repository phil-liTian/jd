# Requirements Document

## Introduction

对 custom/新天地V3 首页已创建的7个组件进行架构调整，以精确匹配三个业态设计稿（deco_social.vue / deco_office.vue / deco_life.vue）。

**核心架构思路（用户确认）**：
- tab 切换（homeTabBanner）与页面主体内容分离：homeTabBanner 只负责 tab UI + 顶部banner轮播，点击tab后通知 index.js
- index.js 维护 `tabType` + 每个组件对应的数据（按 tabType 区分），通过 template data 下发到各组件
- 各组件接收 `data` + `tabType`，根据 tabType 渲染不同数据和样式
- 生活业态特有组件（homeResidentServices、homePointsConvert）通过 `wx:if="{{tabType === 'life'}}"` 条件显示

---

## Requirements

### Requirement 1 - homeTabBanner 拆分：tab 切换与顶部 banner 分离

**User Story:** As a 前端开发者，需要将 homeTabBanner 拆分为独立的 tab 切换组件，仅负责渲染三个业态 tab 和顶部 banner 区，tab 点击后向页面触发事件，so that 业态切换逻辑统一由页面层 index.js 管理。

#### Acceptance Criteria

1. homeTabBanner 组件保留 tab UI（新·社交/新·办公/新·生活）和顶部 banner 图/轮播，不持有其他组件的数据。
2. 点击 tab 时通过 `triggerEvent('tabChange', {index, type})` 通知父级页面，其中 type 为 `'social'|'office'|'life'`。
3. 组件接收 property `tabType: String`，用于同步高亮状态（外部切换时组件视图随之更新）。
4. 社交/办公业态顶部显示黑色背景区（height 320rpx），生活业态顶部显示白色背景+顶部 banner 图（176rpx 高）。
5. 主图轮播区（660rpx 高）各业态可展示不同图片列表，数据通过 `data.mainImages` 传入。

---

### Requirement 2 - index.js 管理 tabType 和各组件分业态数据

**User Story:** As a 前端开发者，需要 index.js 维护 `tabType`，并为每个组件按三种业态分别准备数据，在 tab 切换时统一切换数据，so that 同一个组件在不同业态下渲染不同内容。

#### Acceptance Criteria

1. `index.js` data 中新增 `tabType: 'social'`（初始默认社交业态）。
2. `index.js` data 中每个组件的数据按 `{social: {...}, office: {...}, life: {...}}` 结构存储，或存储当前激活态的平铺数据（`currentXxxData`）。
3. 处理函数 `onTabChange(e)` 接收 `e.detail.type`，更新 `tabType`，并更新所有组件的当前数据。
4. 各组件 template data 传入：`data: xxxData, tabType: tabType`。
5. 数据结构阶段暂用静态 mock 数据（不对接接口），只要切换时能切换到对应结构即可。

---

### Requirement 3 - 各组件接收 tabType 和 data，实现皮肤差异

**User Story:** As a 前端开发者，需要各业务组件（homeMemberCard、homeNewShops、homeExplore 等）通过 `tabType` property 控制样式差异，通过 `data` property 渲染对应业态内容，so that 同一组件在三种业态下呈现不同视觉。

#### Acceptance Criteria

1. homeMemberCard：
   - 接收 `tabType` property，observer 内更新卡片背景样式。
   - 社交/办公：卡片黑色背景图 + 金色渐变按钮；生活：棕色渐变背景图 + 纯棕色按钮。
   - 接收 `data` property 渲染 userInfo（name/cardLevel/points/greenHeart/coupon）。
2. homeNewShops：
   - 接收 `data` property 渲染 shopList（不同业态展示不同店铺数据）。
3. homeExplore：
   - 接收 `tabType` property，生活业态 tab active 色使用棕金色，其他业态同样。
   - 接收 `data` property 渲染 cardList/serviceList（不同业态内容不同）。
4. homeFloat：接收 `tabType`，三种业态样式一致（无差异，pass）。
5. homeResidentServices / homePointsConvert：接收 `data` property（生活业态专属内容）。

---

### Requirement 4 - 生活业态特有组件条件显示

**User Story:** As a 前端开发者，需要 homeResidentServices 和 homePointsConvert 仅在生活业态下渲染，so that 社交/办公业态下不显示这两个模块。

#### Acceptance Criteria

1. `index.wxml` 中 `homeResidentServicesCCode` 和 `homePointsConvertCCode` 的 template 调用增加 `wx:if="{{tabType === 'life'}}"`。
2. 模板顺序（从上到下）：homeTabBannerCCode → homeMemberCardCCode → homeResidentServicesCCode(life) → homePointsConvertCCode(life) → homeNewShopsCCode → homeExploreCCode → homeFloatCCode。

---

### Requirement 5 - template 文件更新传参

**User Story:** As a 前端开发者，需要各 template wxml 文件在调用组件时传入 `tabType` 和 `data` 两个 prop，so that 组件内部能接收到完整的渲染参数。

#### Acceptance Criteria

1. 所有 template（homeTabBanner.wxml / homeMemberCard.wxml / homeResidentServices.wxml / homePointsConvert.wxml / homeNewShops.wxml / homeExplore.wxml / homeFloat.wxml）更新组件调用，传入 `tabType="{{data.tabType}}"` 和其他必要数据 prop。
2. index.wxml 中每个 template 调用的 data 包含 `tabType:tabType`。

---

### Requirement 6 - homeTabBanner 组件绑定 bindtabChange 事件

**User Story:** As a 前端开发者，需要 index.wxml 的 homeTabBannerCCode template 中组件绑定 `bindtabChange` 到页面方法 `onTabChange`，so that tab 切换事件能传递到页面层。

#### Acceptance Criteria

1. homeTabBanner.wxml template 文件中，组件标签增加 `bindtabChange="onTabChange"`。
2. index.js 中存在 `onTabChange` 方法，接收 `e.detail.type` 并更新 tabType 和各组件数据。