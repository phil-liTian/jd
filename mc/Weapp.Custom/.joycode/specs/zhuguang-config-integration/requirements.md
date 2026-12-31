# Requirements Document

## Introduction

本规约为珠光集团微信小程序定制项目接入配置管理(V2 configList2)系统。需要将 `switchMall`、`memberCard`、`activity` 三个组件的可配置项**统一聚合到一个配置 key 下,通过两个 Tab 进行分类维护**,实现"配置后台维护数据 → 小程序读取配置 → 渲染" 的闭环。

- **统一配置 Key**: `zhuguangHomeConfig`
- **Tab 划分**:
  - **Tab 1 — 公共组件**:包含 switchMall 的 logoList 与 memberCard 的 bgImage
  - **Tab 2 — 活动组件**:包含 activity 组件的 tabs(动态 Tab 名称 + 取数来源)

实施流程分两步:
1. **后台配置**:调用 `POST /api/customv3/CustomPage/saveConfig` 一次性创建 key=`zhuguangHomeConfig` 的多 Tab 配置结构与默认值。
2. **小程序联调**:使用 `getCustomConfig({ key: 'zhuguangHomeConfig' })` 读取配置,分别应用到三个组件。

## Requirements

### Requirement 1 - switchMall 商场 Logo 列表配置

**User Story:** 作为运营,需要在统一配置后台为珠光集团旗下不同商场分别维护对应的 Logo,以便小程序商场切换面板能展示每个商场专属 Logo。

#### Acceptance Criteria

1. 当后台 key=`zhuguangHomeConfig` 的"公共组件" Tab 中存在 `list` 字段 `logoList`,其子项含 `mallId(input)` 与 `logo(image)`,后台可正常打开维护页面。
2. 小程序 switchMall 组件初始化后,根据 `getApp().globalData.mallInfoList` 的 MallId 在 logoList 中查找匹配项,合并 logo 字段后渲染。
3. 当某商场在配置中未维护 logo 时,该商场使用默认 Logo 兜底,不影响其他商场展示。
4. 当配置接口失败/返回空时,switchMall 继续以原始 mallInfoList 渲染,不报错。

### Requirement 2 - memberCard 会员卡背景配置

**User Story:** 作为运营,需要在后台配置会员卡背景图,以便小程序个人中心会员卡能动态切换背景。

#### Acceptance Criteria

1. 当后台 key=`zhuguangHomeConfig` 的"公共组件" Tab 中存在 `image` 字段 `bgImage`,后台可正常打开维护页面。
2. 当配置中已填入背景图 URL 时,小程序 memberCard 组件初始化后,会员卡背景使用该 URL 渲染。
3. 当配置未填或读取失败时,组件保留原有默认背景样式,不出现破图。
4. 配置读取必须基于 `getCustomConfig` 的标准响应结构(`res.d.data.configValuesJson` JSON.parse 后的对象)。

### Requirement 3 - activity 组件 Tab 与取数来源配置

**User Story:** 作为运营,需要在后台为活动板块的 Tab 维护可显示文字以及每个 Tab 的取数来源(团购/优惠/活动/积分换礼/社群种草),以便小程序活动板块支持灵活配置 Tab 数量与内容来源。

#### Acceptance Criteria

1. 当后台 key=`zhuguangHomeConfig` 的"活动组件" Tab 中存在 `list` 字段 `tabs`,其子项含 `label(input)` 与 `sourceType(select)`,后台可正常打开维护页面。
2. `sourceType` 的选项必须为以下五项:
   - `tuan` — 团购
   - `coupon` — 优惠/领券
   - `activity` — 商圈活动
   - `gift` — 积分换礼
   - `sns` — 社群种草
3. 当小程序 activity 组件加载完成后,根据配置中的 tabs 项动态生成 Tab 列表;每个 Tab 切换时,根据该 Tab 的 sourceType 调用对应取数 API。
4. 取数 API 必须分别复用以下既有实现:
   - **tuan(团购)**: 复用 [`getTuanCategoryList`](custom/和悦广场/extra/apis/tuan.js) — 数据格式参考 [`custom/和悦广场/newPackages/components/customHomeContentCategory/index.js`](custom/和悦广场/newPackages/components/customHomeContentCategory/index.js:340) 中 `getGroupCategory` 实现
   - **coupon(优惠)**: 复用 [`Mall/utils/page/initPageData.js`](Mall/utils/page/initPageData.js:2462) 中的 `getPromotionList`(底层 API: `api/hui/Promotion/GetList`)
   - **activity(商圈活动)**: 复用 [`getActivityList`](custom/和悦广场/extra/apis/activity.js) — 参考 [`custom/和悦广场/newPackages/components/customHomeContentCategory/index.js`](custom/和悦广场/newPackages/components/customHomeContentCategory/index.js:404) 的 `getActivityList`
   - **gift(积分换礼)**: 复用 [`getGiftInfoList`](custom/大仟里/extra/apis/gift.js) — 参考 [`custom/大仟里/extra/components/customGift/index.js`](custom/大仟里/extra/components/customGift/index.js:14)
   - **sns(社群种草)**: 复用 [`getCommunityContentList`](custom/天环广场/extra/apis/sns/content.js) — 参考 [`custom/天环广场/extra/components/custom-home-sns-content/index.js`](custom/天环广场/extra/components/custom-home-sns-content/index.js:42)
5. **UI 复用规则**:
   - **团购(promotion)与积分换礼(gift) 共用同一套小卡片 UI**(三列网格布局,显示图片/标题/积分),仅取数接口不同。
   - 优惠(coupon)、活动(activity)、社群种草(sns) 各自保留对应卡片 UI(参考 activity 组件现有 wxml 结构)。
6. 当配置未读取到或为空时,组件以原始默认 4 个 Tab(促销团购/积分兑换/商圈活动/推荐笔记)与默认 mock 数据兜底。
7. 取数 API 调用失败时,该 Tab 显示空态,不影响其他 Tab。

### Requirement 4 - 后台配置初始化

**User Story:** 作为开发,需要在配置中心一次性写入 `zhuguangHomeConfig` 配置结构与默认值,以便配置后台能直接打开维护页面。

#### Acceptance Criteria

1. 必须通过 HTTP 请求(curl 或脚本)调用 `https://mp-t.mallcoo.cn/api/customv3/CustomPage/saveConfig`,携带用户提供的 Cookie 完成配置写入。
2. 写入的 `configItemsJson` 必须符合 V2 规范: `{ tabs: [{id:1, name:"公共组件", configItems:[logoList(list), bgImage(image)]}, {id:2, name:"活动组件", configItems:[tabs(list)]}], permissions: '' }`。
3. 写入的 `configValuesJson` 必须包含合理的默认值,使配置可立即被小程序读取。
4. 调用接口必须自动注入 MallID(珠光集团对应 mallId,需在 ext.json 或全局配置中确认)。

### Requirement 5 - 容错与降级

**User Story:** 作为用户,在配置后端异常时仍能正常浏览小程序。

#### Acceptance Criteria

1. 当 `getCustomConfig` 接口超时、返回 bizCode 非 0 或 data 为空时,组件必须捕获异常并使用既有默认数据展示。
2. 控制台需要打印必要的错误日志,但不可使用 `wx.showToast` 等用户可感知的报错。
3. 三个组件应共享同一次 `getCustomConfig` 请求结果(基于 `instance.js` 的 isSavePromise 缓存),避免重复请求。