# 设计文档: yitiport-home-config-components

## Context

北京太古坊（颐堤港）首页已完成 `mc-home-header`（前后景双层轮播）和 `mc-lottie-popup`（Lottie 弹窗），基于 `getCustomComponentConfig()` 配置通道。现需按 Figma 设计稿（750×6226px）100% 还原首页全部剩余模块，逐个创建独立自定义组件，并注册到 mp.custom 配置中心后台。

用户明确要求：**所有区块拆为独立组件**，即使结构相同（3 个品牌卡、3 个商品分区）也不合并复用，各自独立代码、独立配置。

## Goals / Non-Goals

**Goals:**
- 新建 12 个独立自定义组件，按 Figma 设计稿 100% 视觉还原
- 每个组件注册到 mp-mcp 后台（生产 11944 + 测试 10232）
- 从 Mall 最新 `home/index` 创建首页四件套，集成所有组件
- 统一 mock 文件先行，后续替换真实接口
- 使用 `mc-lottie-dom` 实现动画

**Non-Goals:**
- 不做配置中心后台 schema 开发（mp.custom/mc-custom 已完成）
- 不重构已有 `mc-home-header` / `mc-lottie-dom` / `mc-lottie-popup`
- 不做购物车加购功能（购物车按钮仅展示/跳转）
- 不做真实接口对接（mock 先行）

## Design Constants

| 常量 | 值 | 说明 |
|------|-----|------|
| 设计稿宽度 | 750px | 1px = 1rpx |
| 主题色 | `#c49c83` | 暖棕色/棕褐色 |
| 背景色 | `#f2e7e1` | 浅粉色/奶油色 |
| 生产 mallId | 11944 | 北京太古坊 |
| 测试 mallId | 10232 | 测试环境 |
| 配置 key | `ydgCustomComponentConfig` | 统一配置 key |
| 组件命名 | `北京太古坊-小程序-首页-{中文名}` | mp-mcp 注册名 |

## Decisions

### Decision 1: 12 个独立组件（不合并复用）

用户明确要求每个设计区块为独立组件。即使 3 个品牌卡结构完全相同（仅弧形标题和品牌数据不同），3 个商品分区结构完全相同（仅标题对齐方向和数据不同），也各自独立代码。

- **理由**: 用户要求每个区块独立管理、独立配置、独立动画，不通过 props 复用
- **代价**: 存在代码重复，但用户已确认接受

### Decision 2: 弧形文字用图片

品牌推荐卡片的弧形标题（如"购物精选｜Shopping"）小程序不支持 TEXT_PATH，用 Figma 导出的图片替代。

### Decision 3: 用户信息区液态玻璃背景

用户信息区（6022:18844）是一个 5230px 高的巨型容器，液态玻璃背景从用户权益一直延伸到更多资讯，背景是连续的不可拆分。因此 `mc-home-userinfo` 组件需要包含这个连续背景，后续组件（品牌卡/商品/资讯）叠加在其上方。

### Decision 4: 快捷按钮 4 种类型非对称布局

用户信息区快捷按钮不是统一网格，而是 4 种类型非对称排列：
- type1（活动日历 236×220）: 白底，棕色图标圆圈
- type4（自助积分 376×220）: 半透明底，白色图标圆圈
- type2（积分换礼 248×100）: 半透明底，图标+文字横排
- type3（客服/爱心/限时 100×100）: 半透明底，图标上文字下

### Decision 5: 商品横滑列表起始位置偏移

商品横滑列表宽度 973px，起始位置 x=-40（左侧出血），需在 scroll-view 中处理负 margin。

### Decision 6: 固定菜单左右分区

固定菜单左侧（408×144）3 个圆形按钮用棕色边框 #c49c83，右侧（144×144）动态按钮用棕色填充 #c49c83。白色圆形背景带 blur 模糊效果。右侧按钮可展开显示更多选项。

### Decision 7: 从 Mall 最新 home/index 创建首页

从 `Mall/views/home/index/` 拷贝四件套到 `custom/颐堤港/views/home/index_c/`，基于此定制。

### Decision 8: 动画使用 mc-lottie-dom

已有 `mc-lottie-dom` 组件可将 Lottie JSON 解析为 DOM 图层并逐帧插值。各组件中需要的动画（如品牌卡入场、商品卡轮播指示器等）使用此组件实现，参照已有的 Lottie JSON 文件包。

## Component Architecture

```
首页 index.wxml
├── mc-home-header (已有)
├── mc-nav-logo (新)
├── mc-nav-search (新)
├── mc-home-userinfo (重写)
│   └── 连续液态玻璃背景
├── mc-brand-shopping (新) ─── 叠加在 userinfo 背景上
├── mc-brand-delicacy (新) ─── 叠加在 userinfo 背景上
├── mc-brand-exclusive (新) ── 叠加在 userinfo 背景上
├── mc-product-food (新) ────── 叠加在 userinfo 背景上
├── mc-product-fashion (新) ─── 叠加在 userinfo 背景上
├── mc-product-tech (新) ────── 叠加在 userinfo 背景上
├── mc-news-card (新) ──────── 叠加在 userinfo 背景上
├── mc-footer-logo (新)
├── mc-lottie-popup (已有)
└── mc-tab-bar (新) ────────── fixed 底部
```

## Config Key Pattern

| 组件 | 配置 Key |
|------|---------|
| mc-nav-logo | `homeNavLogo` |
| mc-nav-search | `homeNavSearch` |
| mc-home-userinfo | `homeUserinfo` |
| mc-brand-shopping | `homeBrandShopping` |
| mc-brand-delicacy | `homeBrandDelicacy` |
| mc-brand-exclusive | `homeBrandExclusive` |
| mc-product-food | `homeProductFood` |
| mc-product-fashion | `homeProductFashion` |
| mc-product-tech | `homeProductTech` |
| mc-news-card | `homeNewsCard` |
| mc-footer-logo | `homeFooterLogo` |
| mc-tab-bar | `homeTabBar` |

## Risks / Trade-offs

- **代码重复**: 3 个品牌卡 + 3 个商品分区结构相同但独立代码 → 用户已确认接受
- **液态玻璃背景连续性**: userinfo 背景需覆盖到资讯区，后续组件叠加其上 → 用 z-index 层级处理
- **mock 数据结构**: 需与未来配置中心真实结构对齐 → 参照已有 `mc-home-header` config 模式
- **图片资源**: 所有图片先用 placeholder，后续用 Figma 导出真实图片替换 → 通过 mp_mcp__uploadimage 上传

## Migration Plan

1. 从 Mall 拷贝首页四件套
2. 创建 mock 文件
3. 逐个创建 12 个组件（Figma 获取 → 代码 → 模板注册 → 首页注册）
4. 逐个在 mp-mcp 后台注册（生产 + 测试）
5. 更新配置脚本
6. 告知开发者手工编译验证
7. 替换 placeholder 图片为 Figma 导出真实图片
8. 替换 mock 为真实接口

## Open Questions

- ~~快捷按钮图标是否从 Figma 导出？~~ 是，用 mc-image
- ~~购物车按钮是否需要加购？~~ 否，仅展示/跳转
- 悬浮球（6022:18919）是否包含在 12 个组件中？否，由已有 `mc-moveblock` 处理
