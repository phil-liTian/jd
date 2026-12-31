# Change: yitiport-home-config-components

## Why

北京太古坊（颐堤港）首页已完成头部轮播组件（`mc-home-header`）和 Lottie 弹窗组件（`mc-lottie-popup`），但首页其余模块——导航栏（logo+搜索）、用户信息卡、3 个品牌推荐卡、3 个商品横滑分区、资讯卡、底部 logo、固定菜单——仍缺失。需要按 Figma 设计稿 100% 还原，逐个创建独立自定义组件，并注册到 mp.custom 配置中心后台。

用户明确要求：**所有区块拆为独立组件**，即使结构相同（3 个品牌卡、3 个商品分区）也不复用，各自独立。每个组件均需在 mp-mcp 后台注册（生产 mallId=11944，测试 mallId=10232）。

## What Changes

### 新建 12 个独立自定义组件

均位于 `custom/颐堤港/extra/components/`：

| # | 组件名 | 中文名 | 设计区块 | Figma Node ID |
|---|--------|--------|---------|---------------|
| 1 | `mc-nav-logo` | 太古坊logo | 导航栏 logo | 6022:7752 |
| 2 | `mc-nav-search` | 搜索组件 | 导航栏搜索框 | 6022:7750 |
| 3 | `mc-home-userinfo` | 用户信息 | 用户权益区 | 6022:18848 |
| 4 | `mc-brand-shopping` | 购物精选 | 品牌推荐卡 1 | 6022:18867 |
| 5 | `mc-brand-delicacy` | 珍馐美味 | 品牌推荐卡 2 | 6022:18868 |
| 6 | `mc-brand-exclusive` | 会员臻享礼遇 | 品牌推荐卡 3 | 6022:18869 |
| 7 | `mc-product-food` | 风味美食 | 商品横滑 1 | 6022:18871 |
| 8 | `mc-product-fashion` | 潮流风尚 | 商品横滑 2 | 6022:18883 |
| 9 | `mc-product-tech` | 科技生活 | 商品横滑 3 | 6022:18895 |
| 10 | `mc-news-card` | 更多资讯 | 资讯卡 | 6022:18907 |
| 11 | `mc-footer-logo` | 下logo | 底部太古地产logo | 6022:18860 |
| 12 | `mc-tab-bar` | 固定菜单 | 左固定菜单+右动态菜单 | 6022:18918 |

### 每个组件包含

- 4 个代码文件：`index.js` / `index.wxml` / `index.scss` / `index.json`
- 1 个模板文件：`extra/template/ydg{Xxx}CCode.wxml`
- `templateMapping_c.js` 注册
- 首页 `index.json` usingComponents 注册 + `index.wxml` 模板导入
- mp-mcp 后台注册（生产 11944 + 测试 10232），命名格式：`北京太古坊-小程序-首页-{中文名}`

### 首页重建

从 Mall 子模块最新 `home/index` 拷贝创建 `custom/颐堤港/views/home/index_c/` 四件套（index.js/wxml/scss/json + custom.js），集成所有 12 个组件。

### 动画

使用已有 `mc-lottie-dom` 组件渲染 Lottie 动画（DOM 图层逐帧插值），参照已有的 Lottie JSON 文件包完成动画创建。

### 配置脚本

更新 `temp/init-ydgCustomComponent-config.py`，新增 12 个组件的 config items。

## Impact

- **新建文件**：
  - 12 个组件目录 × 4 文件 = 48 个组件文件
  - 12 个模板文件 `ydg*CCode.wxml`
  - 首页 5 文件（index.js/wxml/scss/json + custom.js）
  - mock 数据文件 `extra/mock/homeMock.js`
- **修改文件**：
  - `extra/page/templateMapping_c.js` — 新增 12 个模板注册
  - `temp/init-ydgCustomComponent-config.py` — 新增配置项
- **mp-mcp 后台**：12 个组件 × 2 环境 = 24 次注册
- **不受影响**：已有 `mc-home-header`、`mc-lottie-dom`、`mc-lottie-popup` 不重构

## 相关文件

- 设计文档: `design.md`
- 规约变更: `specs/yitiport-home-config-components/spec.md`
- 任务列表: `tasks.md`
