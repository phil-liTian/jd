# 任务：颐堤港个人中心 V2 配置化组件

## 准备阶段

- [x] 0.1: 确认 `.env.local` 的 `MALL` 为「颐堤港」
- [x] 0.2: Figma 10 个画板 node ID 已确认并导出概览截图
- [x] 0.3: 对照 `extra/apis/user.js` 确认卡级 key / 保级状态 / 升级与保级进度字段映射
- [x] 0.4: 从 Figma `6022:21766` 补全「电子会员」卡面主色与竖排英文名
- [ ] 0.5: 比对 `center_c` 的非组件化业务逻辑，列出需平移到 `center_v2` 的清单（未逐条比对，见 design.md Open Questions）

## 实施阶段

### 第一阶段: 配置读取层与页面渲染通道

- [x] 1.1: 新建 `extra/apis/centerConfig.js`——`PAGE_KEY = 'bjtgfcenterconfig'`、`CENTER_KEYS` 六项、`getCenterConfig()` 模块级 Promise 缓存、`clearCenterConfig()`、失败返回 `{}`
- [x] 1.2: 新建 `views/user/center_v2/center.js`——`initPageData.setPage(this)` + `loadPageData({ PageType: 2, Platform: 11, AppId })`，产出 `pageJson`
- [x] 1.3: 新建 `views/user/center_v2/center.wxml`——`pageJson` 循环 `<template is="{{item.template}}">`，结构对照 `views/home/index_c/index.wxml`
- [x] 1.4: 新建 `views/user/center_v2/center.json` 与 `center.scss`（页面渐变背景）
- [x] 1.5: 改 `config/route.js`——用户中心规则 `path` 由 `/center_c/center` 改为 `/center_v2/center`

### 第二阶段: 会员卡级信息组件（最大头，10 状态）

- [x] 2.1: 从 Figma 拉取会员卡 / 会员号条 / 积分券包行详细节点（尺寸、色值、字号、间距）
- [x] 2.2: 创建 `mc-center-card` 四件套——卡面 650×362 圆角 30rpx、头像/昵称/编辑图标/卡级徽章/认证徽章/竖排英文级名，前缀 `cc-`
- [x] 2.3: 实现卡级主题常量表（银 `#a0a0a0` / 金 `#624536` / 铂金 `#a08e7a` / 钻石 `#1b1b1b` / 电子会员待补），未知卡级回落基础级，拆到 `card.config.js`
- [x] 2.4: 实现未登录态——头像占位 + 「加入太古坊会员 / 领取新人专享礼」+ 「登录/注册」按钮，点击走授权页回跳
- [x] 2.5: 实现会员号条（深色条 + 会员号 + 二维码图标）与积分券包行（650×86，千分位格式化 + 「查看积分明细 >」）
- [x] 2.6: 实现折叠态——321rpx 区域 + 「查看我的升级里程」+ 56rpx 圆形 `+` 按钮（`#c49c83`）
- [x] 2.7: 实现展开态骨架——867rpx 区域、液态玻璃卡 650×560 圆角 30rpx、`×` 收起按钮
- [x] 2.8: 实现级别标签行 580×38——五级标签，当前级圆角 19rpx 填充 `#a08e7a` 白字，其余 `#a08e7a` 24rpx
- [x] 2.9: 实现卡级进度条 580×8 圆角 4rpx + 下一级门槛金额
- [x] 2.10: 实现已保级 / 待升级斜角角标（94×94）
- [x] 2.11: 实现双环形进度 200×200——升级环（百分比 + 差额 + 「今日升级还需消费」）与保级环（+「卡级有效期内保级再消费」），百分比夹取 `[0,100]`，环形绘制逻辑拆到 `card.util.js`
- [x] 2.12: 实现有效期文案 + 「升级攻略 >」/「升级详情 >」按钮（114×28 圆角 14rpx 白 60%）及跳转
- [x] 2.13: 实现 `pageLifetimes.show` 登录态变化刷新
- [x] 2.14: 新建模板壳 `extra/template/ydgCenterCardCCode.wxml`

### 第三阶段: 功能导航组件

- [x] 3.1: 从 Figma 拉取功能位节点（650×164、圆角 30rpx、白 15% 填充 + 白描边、上下内边距 34rpx）
- [x] 3.2: 创建 `mc-center-nav` 四件套——4 等分项 + 竖分隔线 + 数字角标（`#8e1f42`），前缀 `cn-`
- [x] 3.3: 角标为 0 或未配置时不渲染；无配置项时组件整体不渲染
- [x] 3.4: 新建模板壳 `ydgCenterNavCCode.wxml`

### 第四阶段: Banner 与品牌视频组件

- [x] 4.1: 从 Figma 拉取 banner（700×314）与视频卡（650×402）节点
- [x] 4.2: 创建 `mc-center-banner` 四件套——按配置类型渲染图片卡或视频卡封面，前缀 `cb-`
- [x] 4.3: 实现轮播与指示点（当前屏长条、其余圆点；单屏不渲染指示点）
- [x] 4.4: 实现视频播放交互（播放按钮 + 「点击并播放品牌视频」）
- [x] 4.5: 按上下架时间与资源地址过滤无效项，过滤后为空则不渲染
- [x] 4.6: 新建模板壳 `ydgCenterBannerCCode.wxml`

### 第五阶段: 积分清零提醒组件

- [x] 5.1: 从 Figma 拉取胶囊提示条与叠加 `+` 按钮节点
- [x] 5.2: 创建 `mc-center-points-expire` 四件套——「{积分}积分将于{日期}过期」，千分位格式化，前缀 `cp-`
- [x] 5.3: 待过期积分为 0 或缺失时整体不渲染
- [x] 5.4: 新建模板壳 `ydgCenterPointsExpireCCode.wxml`

### 第六阶段: 会员攻略组件

- [x] 6.1: 从 Figma 拉取「会员攻略」标题与四宫格卡片节点（含四色背景与线稿插画）
- [x] 6.2: 创建 `mc-center-guide` 四件套——2×2 网格、圆形描边图标 + 名称、背景插画用 `mc-image` + `noLazyLoad`，前缀 `cg-`
- [x] 6.3: 卡片数量不等于 4 时按实际数量 2 列换行，无配置则不渲染
- [x] 6.4: 新建模板壳 `ydgCenterGuideCCode.wxml`

### 第七阶段: 更多服务组件

- [x] 7.1: 从 Figma 拉取折叠态（700×168）与展开态（700×408）节点
- [x] 7.2: 创建 `mc-center-services` 四件套——折叠「点击查看更多服务」+ `+`，展开 3 列网格 6 项 + `×`，前缀 `cs-`
- [x] 7.3: 实现「退出账号」二次确认；未登录时该项不渲染
- [x] 7.4: 新建模板壳 `ydgCenterServicesCCode.wxml`

### 第八阶段: 注册与页面集成

- [x] 8.1: `extra/page/templateMapping_c.js` 追加 6 条个人中心条目（`value` 不带 `CCode`，保持纯 CommonJS，现有 14 条首页项不动）
- [x] 8.2: `views/user/center_v2/center.json` 的 `usingComponents` 登记 6 个新组件 + `mc-footer-logo` + `mc-tab-bar`（绝对路径 `/extra/components/homeV2/...`）
- [x] 8.3: `views/user/center_v2/center.wxml` 顶部 `<import>` 6 个新模板壳 + 首页既有 `ydgFooterLogoCCode.wxml` / `ydgTabBarCCode.wxml`
- [x] 8.4: 核对注册四元组对照表——目录名 / `value` / 模板壳 `name` / 后台 `key` 四者一致

### 第九阶段: 图片资源

- [x] 9.1: 从 Figma 导出所需图标与背景图（卡面纹理、四宫格插画、导航与服务图标、视频封面、二维码图标等）
- [x] 9.2: 上传 CDN 取得正式地址
- [x] 9.3: 替换组件内占位图地址

### 第十阶段: 后台注册与编排

- [x] 10.1: mp-mcp `customComponent` 注册 6 个组件（`usedForType=2`、`mallId=[10232]`、`env=dev`），每个只调一次
- [x] 10.2: 记录每个组件返回的 `CustomPageItem ID`
- [x] 10.3: 调 `PageV2/PageDoEdit` 写入页面 `15274` 的 `PageItemList`，顺序：会员卡级信息 → 功能导航 → banner → 积分清零提醒 → 会员攻略 → 更多服务 → 底部logo(1377) → 固定菜单(1382)
- [x] 10.4: 确认 `pageData` 的 `ID`/`DraftID` 均为 `15274`、`PageType=2`、`PlatForm=11`、`MallID=10232`，未新建页面
- [x] 10.5: 确认凭据未写入仓库任何文件

## 验证阶段

- [x] V1: `node bin/wxa.js audit --path custom/颐堤港/extra/components/homeV2/mc-center-*` 逐个 exit 0（本次新增代码零违规；历史违规按 `audit-history-tolerance` 标记放行）
- [x] V2: `npx eslint custom/颐堤港/extra/components/homeV2/mc-center-*`（不带 `--fix`）
- [x] V3: `npx tsc --noEmit` 无新增报错
- [x] V4: 逐条核对 import 相对路径层数（`../../commonBehavior` / `../../../apis/centerConfig` / `../../../../utils/common.js`）
- [x] V5: 人工核对编码规范——`mc-image` 由 `view` 包裹、无原生 `<image>`、无 `<text>`、无 flex `gap`、无 `.wxss`、嵌套 ≤3 层、类名前缀无冲突
- [x] V6: 人工核对 rpx 换算（750 设计稿，1px = 1rpx）
- [x] V7: 人工核对注册三连完整性（`templateMapping_c.js` / 模板壳 / 页面 json + wxml）
- [ ] V8: 告知开发者手工编译（`npm run gulp`），停下等反馈
- [ ] V9（需开发者编译后真机）: 真机逐一核对 10 种设计状态（未登录 / 电子会员 / 银级 / 金级 / 铂金级 / 钻石级 / 折叠 / 展开已保级 / 未保级 / 业态切换弹窗）
- [ ] V10（需开发者编译后真机）: 真机核对后台拖拽改顺序后页面顺序同步变化

## 文档阶段

- [x] D1: 更新 `design.md` 的 Open Questions（卡级字段映射、电子会员主题、`center_c` 平移清单）
- [x] D2: 确认 joyspec 文档完整（proposal / specs / design / tasks）
- [ ] D3: 归档 joyspec change

---
*完成后使用 `joyspec archive add-yitiport-center-v2-components` 归档此变更*
