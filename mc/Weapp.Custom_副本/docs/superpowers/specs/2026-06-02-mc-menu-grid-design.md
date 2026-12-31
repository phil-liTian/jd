# mc-menu-grid 组件设计规格

## 概述

将 `custom/天环广场/extra/template/menuCCode.wxml` 金刚区模板改造为独立 Component，支持多行横滑、滚动条指示器、可配置图标数量。原 template 改为薄包装引用组件。

## 需求

1. 金刚区支持横滑（scroll-view scroll-x）
2. 多行布局（由后端 rows 数据决定）
3. 每行图标数可配置（4/5 列，由 IndexMenuStyle 决定）
4. 一屏内不显示滚动条，超出一屏时显示
5. 滚动条区域包含"向左滑动查看更多"文字 + 进度条
6. 图标的图片、名称、跳转由后端 MenuItemList 数据驱动
7. 样式参考 Deco 设计稿调整

## 文件结构

```
custom/天环广场/extra/components/mc-menu-grid/
├── index.js        # Component 逻辑
├── index.wxml      # 组件模板
├── index.json      # 组件声明
└── index.scss      # 样式

custom/天环广场/extra/template/menuCCode.wxml   # 薄包装（引用组件）
custom/天环广场/views/home/index_c/index.json   # 注册组件
```

## 数据流

```
后端 PageAsse=2 → getData.js → initPageData.js convert()
  → pageJson[n] = { template: "menuCCode", MenuItemList, IndexMenuStyle, RevealEffect, rows, scrollbarWidth, ... }
    → template "menuCCode" → <mc-menu-grid data="{{data}}" />
      → 组件内部渲染
```

数据结构不变，组件通过 `properties.data` 接收现有数据。

## 组件设计

### Properties

```javascript
properties: {
  data: { type: Object, value: {} }
}
// data 字段:
// - MenuItemList: Array<{Name, Photo, Url, TarOption}>
// - IndexMenuStyle: Number (3/4/5 列)
// - RevealEffect: Number (2=横滑模式)
// - rows: Array<{MenuItemList, lastRowWidth, lastRowIconWidth}>
// - scrollbarWidth: Number
// - BgPhoto: String (背景图)
// - BgColor: String (背景色)
// - FontColor: String (字体颜色)
// - showtipnew: Boolean
// - cssCol: String (col-3/col-4/col-5)
```

### 内部 Data

```javascript
data: {
  showScrollbar: false,    // 是否显示滚动条
  scrollProgress: 0        // 滚动进度 0~1
}
```

### 核心方法

| 方法 | 说明 |
|------|------|
| `checkOverflow()` | attached 时通过 SelectorQuery 判断 scroll-view 内容是否超出容器宽度 |
| `onScroll(e)` | scroll-view bindscroll 回调，计算滚动进度百分比 |
| `onTap(e)` | 图标点击，调用 `common.goRoutePage` 跳转 |

### 超屏判断逻辑

```javascript
checkOverflow() {
  const query = this.createSelectorQuery()
  query.select('.scroll-wrap').boundingClientRect()
  query.select('.scroll-content').boundingClientRect()
  query.exec(([container, content]) => {
    this.setData({
      showScrollbar: content.width > container.width
    })
    // 记录用于进度计算
    this._containerWidth = container.width
    this._contentWidth = content.width
  })
}
```

### 滚动进度计算

```javascript
onScroll(e) {
  const { scrollLeft, scrollWidth } = e.detail
  const maxScroll = scrollWidth - this._containerWidth
  if (maxScroll > 0) {
    this.setData({ scrollProgress: scrollLeft / maxScroll })
  }
}
```

## 样式规格

### 金刚区图标

| 属性 | 值 | 说明 |
|------|-----|------|
| icon 图片尺寸 | 90rpx × 90rpx | 正方形 |
| icon 文字大小 | 22rpx | |
| icon 文字颜色 | rgb(89, 89, 89) | 可被 data.FontColor 覆盖 |
| icon 与文字间距 | 24rpx (margin-top) | |
| icon 水平分布 | flex 均分 | 每行按 IndexMenuStyle 列数等分 |

### 滚动条区域

| 属性 | 值 | 说明 |
|------|-----|------|
| 提示文字 | "向左滑动查看更多" | |
| 提示文字大小 | 19rpx | |
| 提示文字颜色 | #808080 | |
| 提示文字 font-weight | 500 | |
| 文字到进度条间距 | 18rpx | |
| 轨道高度 | 4rpx | |
| 轨道颜色 | #FFFFFF | |
| 活跃条高度 | 8rpx | |
| 活跃条颜色 | rgb(138, 112, 72) | 金色 |
| 活跃条圆角 | 4rpx | |
| 活跃条宽度 | 容器宽度 × (可见宽度/内容总宽度) | 动态计算 |
| 活跃条 left | scrollProgress × (轨道宽度 - 活跃条宽度) | 动态计算 |

### 显示规则

- `showScrollbar = false`：隐藏整个滚动条区域（提示文字 + 进度条）
- `showScrollbar = true`：显示滚动条区域

## Template 包装

```xml
<!-- custom/天环广场/extra/template/menuCCode.wxml -->
<template name="menuCCode">
  <mc-menu-grid data="{{data}}" />
</template>
```

## 首页注册

在 `custom/天环广场/views/home/index_c/index.json` 中添加：

```json
{
  "usingComponents": {
    "mc-menu-grid": "/extra/components/mc-menu-grid/index"
  }
}
```

## 兼容性

- 组件仍通过 template 动态渲染机制加载，不改变现有 pageJson 数据流
- 非横滑模式（RevealEffect !== 2）保留原有网格布局，仅样式更新
- 埋点参数（data-eventarg、data-ua_type）保持不变
