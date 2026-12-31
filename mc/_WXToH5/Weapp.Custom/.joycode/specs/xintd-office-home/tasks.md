# Implementation Tasks

## Task Overview
- Total tasks: 11
- Task categories: 框架搭建, 组件开发, 集成注册

---

## 框架搭建

- [x] 1. 搭建首页基础框架
  - 创建 `custom/新天地V3/views/home/index/` 四件套（index.js/index.wxml/index.scss/index.json）
  - `index.js`：`master.build({})` 基础继承，`ua_page: 'home'`
  - `index.wxml`：含 `<include src="/utils/page/templates.wxml" />`，globalTpl/globalLayout template，pageJson wx:for 渲染循环（含 `isLogin:isLogin` 透传），mc-popad/mc-floatad/mc-statistics 等标准组件
  - `index.json`：注册 mc-confirm/mc-alert/mc-popad/mc-floatad/mc-official-account/mc-addmini 等标准组件，预留9个定制组件位
  - `index.scss`：引入 `@import "../../../extra/_variables"`，最小化页面样式
  - 更新 `custom/新天地V3/config/bin.js`，在 `act()` 中新增 `copy('views/home')`
  - 预期交付：首页可正常加载，无定制组件时与标准首页行为一致
  - _Requirements: 1_

- [x] 2. 创建 templateMapping_c.js 和所有 template 占位文件
  - 创建 `custom/新天地V3/extra/page/templateMapping_c.js`，注册9个组件的 key/value 映射：
    - `新天地V3-小程序-首页-头部Banner` → `customOfficeBanner`
    - `新天地V3-小程序-首页-浮标` → `customOfficeFloat`
    - `新天地V3-小程序-首页-会员卡片` → `customOfficeMemberCard`
    - `新天地V3-小程序-首页-办公服务` → `customOfficeServices`
    - `新天地V3-小程序-首页-专属权益` → `customOfficePrivilege`
    - `新天地V3-小程序-首页-最新资讯` → `customOfficeNews`
    - `新天地V3-小程序-首页-必吃榜单` → `customOfficeFood`
    - `新天地V3-小程序-首页-通勤好物` → `customOfficeGoods`
    - `新天地V3-小程序-首页-探索新天地` → `customOfficeExplore`
  - 在 `custom/新天地V3/extra/templates/` 下创建9个 `.wxml` template 文件
  - 在 `index.wxml` 中 import 所有9个 template 文件
  - 在 `index.json` 中注册所有9个组件路径（`/extra/components/customOffice*/index`）
  - 预期交付：templateMapping_c.js 含9条映射；9个 template wxml 文件就位；index.wxml import 完整
  - _Requirements: 1_

---

## 组件开发

- [x] 3. 开发 customOfficeBanner（头部Banner组件）
  - `index.json`：注册 `mc-image`
  - `index.wxml`：满屏背景容器（绑定 `bgStyle`），swiper 轮播（`wx:for banners`），指示条（动态数量），点击跳转
  - `index.js`：`ready()` 调用 `getHomeConfig()` 获取 `bgImages/banners`；`isLogin` observer 调用 `getUserAndMallCard2()` 获取卡级，根据卡级计算 `bgStyle`
  - `index.scss`：满屏背景，swiper 高度，指示条样式（CSS ≤ 3层）
  - 预期交付：黑金卡/其他卡级背景切换正常，banner 轮播，点击跳转正常
  - _Requirements: 2_

- [x] 4. 开发 customOfficeFloat（浮标组件）
  - `index.wxml`：`fixed` 定位容器，`wx:for floats`（最多3个），view 包裹 mc-image + 文字，catchtap 跳转
  - `index.js`：`ready()` 调用 `getHomeConfig()` 读取 `floats` 配置
  - `index.scss`：`position: fixed; right: 32rpx; bottom: 300rpx;`，浮标圆形样式（CSS ≤ 3层）
  - 预期交付：1~3个浮标展示，点击跳转正确链接
  - _Requirements: 3_

- [x] 5. 开发 customOfficeMemberCard（会员卡片组件）
  - `index.json`：注册 `mc-image`
  - `index.wxml`：卡片容器（绑定 `bgStyle`），头像/昵称/卡级，积分/绿心值/优惠券三列数据，底部「探索更多权益」按钮，未登录占位态
  - `index.js`：`isLogin` observer 调用 `getUserAndMallCard2()` + `getMyCouponCount()`；根据 CardTitle 匹配后台 `cardSkins` 配置生成 `bgStyle`；未登录态 `goAuthPage()`
  - `index.scss`：卡片圆角/内边距，三列 flex 布局，按钮样式（CSS ≤ 3层）
  - 预期交付：登录/未登录态正确，卡级背景切换，数据展示完整，跳转权益页正常
  - _Requirements: 4_

- [x] 6. 开发 customOfficeServices（办公服务组件）
  - `index.wxml`：section 标题，`wx:for services`（`showAll` 控制显示数量），展开/收起按钮（`services.length > 3` 时显示），箭头随 `showAll` 旋转
  - `index.js`：`ready()` 调用 `getHomeConfig()` 读取 `services`；`toggleServices()` 切换 `showAll`
  - `index.scss`：4列宫格，展开动画（`max-height transition`），箭头旋转（CSS ≤ 3层）
  - 预期交付：默认展示3个，展开/收起动画正常，全量展示，点击跳转正常
  - _Requirements: 5_

- [ ] 7. 开发 customOfficePrivilege（专属权益组件）
  - `index.wxml`：三列入口（积分兑换/会员领券/绿心社区），每列含2张小预览图+标题
  - `index.js`：`ready()` 并行请求礼品列表（`giftCategoryId` 取前2条）、优惠活动（`couponCategoryId` 取前2条）
  - `index.scss`：三列等宽 flex 布局（CSS ≤ 3层）
  - 预期交付：三个入口展示，积分兑换/领券预览加载，绿心社区跳转正常
  - _Requirements: 6_

- [ ] 8. 开发 customOfficeNews（最新资讯组件）
  - `index.wxml`：section 标题 + 【更多】，swiper 横向（露出下一条边），view>mc-image 封面 + 标题 + 日期
  - `index.js`：`ready()` 调用文章列表接口（`categoryId` 过滤），`goMore()` / `goDetail()`
  - `index.scss`：section 标题行 flex，swiper 卡片圆角阴影（CSS ≤ 3层）
  - 预期交付：资讯横向滚动，【更多】和单条跳转正常
  - _Requirements: 7_

- [ ] 9. 开发 customOfficeFood + customOfficeGoods
  - **customOfficeFood**：横向 scroll-view，卡片含 view>mc-image + 名称 + 标签 + 营业时间；调用商户列表接口按 `categoryId` 过滤取前8条
  - **customOfficeGoods**：横向 scroll-view，卡片含 view>mc-image + 商品名 + 积分价格；调用积分换礼接口按 `giftCategoryId` 过滤取前6条
  - 两组件各自独立4件套（共8个文件）
  - 预期交付：两组件均可加载数据，横向滚动，点击跳转正确
  - _Requirements: 8, 9_

- [ ] 10. 开发 customOfficeExplore（探索新天地组件）
  - `index.wxml`：tab 行（`currentTab` 高亮），当前 tab 下横向卡片列表，底部【更多】
  - `index.js`：`ready()` 读取 `tabs/moreUrls`；`onTabChange()` 懒加载；`loadTabData(index)` 按 sourceType/cid 请求数据（有缓存则跳过）
  - `index.scss`：tab 行 flex，选中项高亮，卡片横向滚动（CSS ≤ 3层）
  - 预期交付：tab 切换，各 tab 懒加载，卡片展示，【更多】跳转正常
  - _Requirements: 10_

---

## 集成注册

- [ ] 11. MCP 注册9个组件并完成集成验证
  - 调用 `mp-mcp customComponent` 逐一注册9个组件（usedForType=1，env=production）
  - MCP name 与 templateMapping_c.js key 完全一致
  - 验证 index.wxml import 完整，index.json 路径正确
  - 预期交付：9个组件在管理后台可见，首页配置中心可选择各组件
  - _Requirements: 1~10_