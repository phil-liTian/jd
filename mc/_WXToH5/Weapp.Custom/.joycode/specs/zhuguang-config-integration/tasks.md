# Implementation Tasks

## Task Overview
- 总任务数:7
- 任务分类:配置后台初始化、API 工具补齐、组件改造、联调验证

## 配置后台初始化任务

- [x] 1. 编写并执行配置初始化脚本
  - 新增 `custom/珠光集团/scripts/init-config.js`,使用 Node `https` 模块调用 `https://mp.mallcoo.cn/api/customv3/CustomPage/saveConfig`
  - 脚本顶部硬编码:`COOKIE`(正式环境)、`MALL_ID = 11916`、`KEY = 'zhuguangHomeConfig'`
  - 请求体严格按 design 中 §2.1 的 `configItemsJson`(2 个 Tab、3 个 configItems)与 `configValuesJson`(默认值)
  - 显式传 `MallID: 11916` 覆盖自动注入
  - 运行 `node custom/珠光集团/scripts/init-config.js` 成功后,在浏览器打开 `https://custom.mp.mallcoo.cn/a/custom/common/ConfigDetail2/zhuguangHomeConfig?MallID=11916` 验证 2 个 Tab 与字段都能正常展示
  - 交付:脚本文件 + 接口返回截图/日志确认
  - _Requirements: 4.1 4.2 4.3 4.4_

## API 工具补齐任务

- [x] 2. 在珠光集团目录下补齐取数 API
  - 新增 `custom/珠光集团/extra/apis/config.js` — 封装 `getZhuguangHomeConfig`,内部调用 `getCustomConfig({ key: 'zhuguangHomeConfig' })` 并 JSON.parse `configValuesJson`,异常时返回 `{}`
  - 新增 `custom/珠光集团/extra/apis/tuan.js` — `getTuanCategoryList`,参考 `custom/和悦广场/extra/apis/tuan.js` 写法,接口路径 `api/tuan/Common/GetCategoryList`(以参考实现为准)
  - 新增 `custom/珠光集团/extra/apis/promotion.js` — `getPromotionList`,接口路径 `api/hui/Promotion/GetList`(参考 [`Mall/utils/page/initPageData.js`](Mall/utils/page/initPageData.js:2462))
  - 新增 `custom/珠光集团/extra/apis/activity.js` — `getActivityList`,参考 `custom/和悦广场/extra/apis/activity.js`
  - 新增 `custom/珠光集团/extra/apis/gift.js` — `getGiftInfoList`,参考 `custom/大仟里/extra/apis/gift.js`
  - 新增 `custom/珠光集团/extra/apis/sns.js` — `getCommunityContentList`,参考 `custom/天环广场/extra/apis/sns/content.js`
  - 全部基于现有 `instance.js` 封装,保持 mallId 自动注入
  - 交付:6 个 API 文件,首页可成功 import 不报错
  - _Requirements: 1.2 2.2 3.3 3.4 5.3_

## 组件改造任务

- [ ] 3. 改造 switchMall 组件接入 logoList 配置
  - 修改 [`custom/珠光集团/extra/components/switchMall/index.js`](custom/珠光集团/extra/components/switchMall/index.js:48) 中的 `_getMallInfoList` 方法
  - 调用 `getZhuguangHomeConfig()`,把 `公共组件_logoList` 中的 `{mallId, logo}` 按 `mallId` 与 `mallInfoList[*].MallId` 匹配,合并 `logo` 字段
  - 同步修改 wxml(`custom/珠光集团/extra/components/switchMall/index.wxml`)使用 `{{item.logo || item.MallLogo}}` 渲染
  - 异常 / 配置缺失走默认 Logo 兜底(用 item.MallLogo 或常量 url)
  - 交付:打开切换商场弹窗时,各商场展示对应 Logo
  - _Requirements: 1.1 1.2 1.3 1.4 5.1 5.2_

- [x] 4. 改造 memberCard 组件接入 bgImage 配置
  - 修改 [`custom/珠光集团/extra/components/memberCard/index.js`](custom/珠光集团/extra/components/memberCard/index.js:1):在 `lifetimes.attached` 中调用 `getZhuguangHomeConfig()`,读取 `公共组件_bgImage` 后 `setData({bgImage})`
  - 修改 wxml(`custom/珠光集团/extra/components/memberCard/index.wxml`)与 scss:卡片根元素绑定 `style="background-image: url({{bgImage}})"`,默认值在 data 中保留
  - 异常或字段为空 → 保留 scss 中原默认背景样式
  - 交付:个人中心会员卡背景按配置切换,fallback 时不破图
  - _Requirements: 2.1 2.2 2.3 2.4 5.1 5.2_

- [x] 5. 改造 activity 组件接入 tabs 配置(逻辑层)
  - 修改 [`custom/珠光集团/extra/components/activity/index.js`](custom/珠光集团/extra/components/activity/index.js:1):
    - import 5 个取数 API 与 `getZhuguangHomeConfig`
    - 在 `attached` 中读取 `活动组件_tabs`,有则覆盖 `data.tabs` 为 `[{label, key:sourceType}]`,无则保留默认 4 个 Tab
    - 新增方法 `loadTabData(index)`:按 `tab.key` 路由到 promotion/coupon/activity/gift/sns 对应 fetcher
    - 数据按 `listMap[sourceType]` 缓存,Tab 切换时若已缓存则不重新请求
    - 修改 `onTabChange` 触发 `loadTabData`;`loadMore` 同样按 sourceType 分发分页
    - 所有取数失败 → 该 Tab 显示空态,不调用 wx.showToast
  - 交付:Tab 名称按配置展示,切换 Tab 时正确加载对应来源数据
  - _Requirements: 3.1 3.2 3.3 3.4 3.6 3.7 5.1 5.2_

- [x] 6. 改造 activity 组件 UI 层(共享小卡片样式)
  - 修改 [`custom/珠光集团/extra/components/activity/index.wxml`](custom/珠光集团/extra/components/activity/index.wxml:1) 与 [`index.scss`](custom/珠光集团/extra/components/activity/index.scss:1):
    - 按 `currentTab` 对应 `tab.key` 渲染:
      - `promotion` 与 `gift` → 共用同一个 wxml 区块(三列小卡片,字段映射:`imageUrl=item.MainPic||item.imageUrl`、`title=item.Title||item.title`、`points=item.Price||item.points`)
      - `coupon` → 优惠券卡片样式(单列或双列,展示券名称/有效期)
      - `activity` → 单列大卡片(原 businessActivities 区块)
      - `sns` → 双列种草卡(原 notes 区块)
    - 用 `wx:if` 切换不同卡片区块,数据源统一为 `listMap[currentSourceType]`
  - 交付:5 种来源 UI 显示正确,团购/积分换礼共用同一布局
  - _Requirements: 3.5_

## 联调验证任务

- [x] 7. 端到端联调与降级验证
  - 步骤 1:微信开发者工具切换珠光集团构建,小程序登录后进入首页,核对:
    - switchMall 切换面板:logo 与配置一致,未配置的商场使用默认 logo
    - memberCard:背景图来自配置
    - activity:Tab 标签与默认值一致;切换 Tab 后内容正确
  - 步骤 2:在配置后台修改 `bgImage` 与 tabs[0].label,重新进入小程序首页验证更新生效
  - 步骤 3:断网/Mock `getCustomConfig` 失败,确认三个组件全部回退到默认数据,无 toast、无白屏、无 console error 报红
  - 步骤 4:整理一份联调记录(配置截图 + 小程序截图 + 异常截图)交付
  - _Requirements: 1.1 1.4 2.2 2.3 3.1 3.6 5.1 5.2_