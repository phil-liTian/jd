# Implementation Tasks

## Task Overview
- Total tasks: 5
- Task categories: 开发, 配置注册

## 开发任务

- [/] 1. 创建 extra/apis/config.js 和 extra/page/templateMapping_c.js
  - 在 `custom/新天地V3/extra/apis/config.js` 中封装配置中心读取：import instance from `/extra/apis/instance`，实现 `getCustomConfig`、`parseConfigValues`、`getAppConfig` 私有函数，导出 `getHomeConfig = () => getAppConfig('xintiandiV3HomeConfig')`
  - 在 `custom/新天地V3/extra/page/templateMapping_c.js` 中配置两个组件的 key/value 映射：`新天地V3-小程序-首页-业态Banner组件` → `customHomeHeader`，`新天地V3-小程序-个人中心-会员信息组件` → `customUserCenter`
  - 交付物：`extra/apis/config.js`、`extra/page/templateMapping_c.js` 两个文件
  - _Requirements: 1.1 2.1 3.2_

- [/] 2. 创建首页业态Banner组件 customHomeHeader（4 文件）
  - `index.json`：usingComponents 注册 `mc-image`（路径 `/extra/components/mc-image/index`）
  - `index.js`：behaviors 引用 `/extra/components/commonBehavior`；properties 含 `industryType`（String，默认 `social`，observer 中按类型从缓存数据过滤 list）；lifetimes.attached 调用 `getHomeConfig()` 缓存三个列表，按 industryType 初始化 list；methods 含 `swiperChange`（更新 current）
  - `index.wxml`：整体用 `wx:if="{{list.length}}"` 控制；swiper 绑定 `swiperChange`，swiper-item 中用 `<view><mc-image /></view>` 结构；下方 dots 指示条循环渲染，active 类名高亮当前
  - `index.scss`：`.home-header` 容器，`.dots` 指示条行，`.dot` 默认样式，`.dot--active` 高亮，SCSS 嵌套不超过 3 层
  - 交付物：`extra/components/customHomeHeader/` 目录下 4 个文件
  - _Requirements: 1.1 1.2 1.3 1.4 1.5 1.6_

- [x] 3. 创建个人中心会员信息组件 customUserCenter（4 文件）
  - `index.json`：usingComponents 注册 `mc-image`
  - `index.js`：behaviors 引用 commonBehavior；properties 含 `isLogin`（Boolean，observer 中登录后调用 `getUserAndMallCard` 和 `getMyCouponCount`）；data 含 `userInfo`、`couponCount`；data 中用 `getPageUrl` 生成 `pointListUrl`（`user/Point/List`）和 `couponListUrl`（`coupon/`）；methods 含 `getUserAndMallCard`（调用 `/extra/apis/common` 的 `getUserAndMallCard`）、`getMyCouponCount`（调用 `/extra/apis/userApi` 的 `getMyCouponCount`）、`gotoLogin`（调用 `common.goAuthPage()`）
  - `index.wxml`：未登录态显示「注册/登录」按钮；登录态显示头像（view 包裹 mc-image）、昵称、卡级标签；积分和卡券区域 bindtap 跳转；数据兜底用 `|| '-'`
  - `index.scss`：`.user-center` 容器，登录/未登录态样式，积分卡券行 flex 布局，SCSS 嵌套不超过 3 层
  - 交付物：`extra/components/customUserCenter/` 目录下 4 个文件
  - _Requirements: 2.1 2.2 2.3 2.4 2.5 2.6_

- [ ] 4. 创建 template wxml 文件
  - `custom/新天地V3/extra/templates/customHomeHeader.wxml`：template name=`customHomeHeaderCCode`，内含 `<customHomeHeader industryType="{{data.industryType || 'social'}}" />`
  - `custom/新天地V3/extra/templates/customUserCenter.wxml`：template name=`customUserCenterCCode`，内含 `<customUserCenter-index isLogin="{{isLogin}}" />`
  - 交付物：`extra/templates/` 目录下 2 个 wxml 文件
  - _Requirements: 1.1 2.1_

## 配置注册任务

- [ ] 5. 编写并执行配置中心初始化脚本，注册 MCP 组件
  - 在 `custom/新天地V3/temp/center/init-all.py` 中编写初始化脚本：HOST=`mp-t.mallcoo.cn`，MALL_ID=`10232`，KEY=`xintiandiV3HomeConfig`，configItems 含 socialList/officeList/lifeList 三个 list 字段，每个 list 子项含 photo（image）和 link（input）；填入提供的 Cookie；执行脚本验证返回 bizCode=1
  - 调用 mp-mcp customComponent 注册首页组件（name=`新天地V3-小程序-首页-业态Banner组件`，usedForType=1，env=dev，mallName=新天地V3）
  - 调用 mp-mcp customComponent 注册个人中心组件（name=`新天地V3-小程序-个人中心-会员信息组件`，usedForType=2，env=dev，mallName=新天地V3）
  - 交付物：`temp/center/init-all.py` 脚本文件 + 两个 MCP 注册完成
  - _Requirements: 3.1 3.2 3.3 3.4 4.1 4.2 4.3_