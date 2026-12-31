---
name: relay-to-component
description: Use when fetching Deco/Relay design code to generate or update mini-program components. Triggers include "Deco", "Relay", "UI2Code", "设计稿", "getCode", or when user provides a URL containing "generateId=".
---

# Relay to Component

从 Deco/Relay 设计稿获取生成代码，缓存结果，并应用到小程序组件。

## When to Use

**触发条件：**
- 用户提供包含 `generateId=` 的 URL（`//UI2Code?generateId=...`）
- 关键词：`Deco`、`Relay`、`UI2Code`、`设计稿`、`getCode`
- 用户说"使用 Deco getCode 工具获取设计稿"

## Workflow

```
解析 URL 参数
    ↓
检查缓存文件是否存在？
  ├─ 是 → 读取缓存，跳过 MCP 调用
  └─ 否 → 调用 mcp__deco_mcp__getCode_2600
              ↓
          保存缓存到 {project}/temp/
              ↓
应用样式到组件（px → rpx，CSS → SCSS，HTML → WXML）
```

## URL 解析

用户提供的 URL 格式：
```
//UI2Code?generateId=2062794092210839553&inspectRatio=1&rect=0_0_706_124&styleUnit=px&type=vue
```

提取参数：
- `generateId`：设计稿图层 ID（必填）
- `inspectRatio`：换算比率，默认 1
- `rect`：节点矩形区域 `x_y_width_height`，可选
- `styleUnit`：样式单位 `px`/`rpx`/`rem`/`vw`，默认 `px`
- `type`：代码类型 `vue`/`weapp`，默认 `vue`

## 缓存机制

**缓存文件路径：** `{project}/temp/relay-{componentName}-{generateId}.json`

**检查缓存：** 在调用 MCP 前，先用 Read 工具检查缓存文件是否存在。如果存在，直接使用缓存，**不重复调用 MCP**。

**缓存格式：**
```json
{
  "metadata": {
    "generateId": "2062794092210839553",
    "rect": "0_0_706_124",
    "styleUnit": "px",
    "type": "vue",
    "componentName": "mc-member-info",
    "fetchedAt": "2026-06-08T10:30:00Z",
    "sourceUrl": "//UI2Code?generateId=xxx..."
  },
  "data": {
    "fileName": "Mod",
    "mainCode": "...",
    "style": "..."
  }
}
```

**保存缓存：** 使用 Write 工具保存（Deco 返回的数据量小，不会导致上下文膨胀）。

## MCP 调用

```javascript
mcp__deco_mcp__getCode_2600({
  reqVO: {
    generateId: "2062794092210839553",   // 必填
    type: "vue",                          // vue / weapp
    inspectRatio: 1,                      // 可选，默认 1
    rect: "0_0_706_124",                  // 可选
    styleUnit: "px",                      // 可选，推荐 px（再手动转 rpx）
  }
})
```

**⚠️ 重要：** 优先使用 `styleUnit=px`，配合用户的 `1px=1rpx` 规则手动转换。
不要用 `styleUnit=rpx` 让 Deco 转换，因为 Deco 的换算可能不准确。

## 样式转换规则

### 1px = 1rpx（用户明确声明时）
```css
/* Deco 输出（px） */       /* 转换后（rpx） */
width: 706px;          →   width: 706rpx;
font-size: 36px;       →   font-size: 36rpx;
border-radius: 10px;   →   border-radius: 10rpx;
```

### CSS → SCSS 转换

```css
/* Deco 输出 - 平铺 CSS */
.mod { display: flex; width: 706px; }
.cnt_col { background: #fff; }
.price { font-size: 36px; color: rgb(158, 112, 109); }
```

```scss
/* 转换后 - 嵌套 SCSS，匹配 WXML class */
.component-name {
  display: flex;
  width: 706rpx;

  .child-element {
    background: #fff;

    .value {
      font-size: 36rpx;
      color: rgb(158, 112, 109);
    }
  }
}
```

**关键：** Deco 输出的 class 名称（`.mod`、`.cnt_col`、`.price`）是生成的占位名，
**不要直接用**，要对应到实际 WXML 的 class 名称。

### Vue → WXML 转换规则

| Vue/HTML | 微信小程序 WXML |
|---------|----------------|
| `<div>` | `<view>` |
| `<span>` | `<view>`（⚠️ 禁止用 `<text>`，统一用 `<view>`）|
| `<img>` | `<image>` |
| `:class="$style.xxx"` | `class="xxx"` |
| `v-if` | `wx:if` |
| `v-for` | `wx:for` |

**⚠️ WXML 禁止规则（来自 CLAUDE.md）：**
- 禁止使用 `<text>` 标签，统一用 `<view>`
- 禁止使用 `gap` 属性，用 `margin` 替代

## 应用到组件的流程

1. 根据 Deco 输出的结构，识别设计中的关键属性（尺寸、颜色、字体、间距）
2. 将这些属性映射到现有组件的 SCSS class 上
3. **不要盲目复制 Deco 的 class 名**，要理解设计意图后应用到实际组件

## 常见错误

| 错误 | 正确做法 |
|------|----------|
| 重复调用 MCP 获取相同设计稿 | 先检查缓存文件 |
| 直接用 Deco 生成的 class 名 | 映射到实际组件的 class 名 |
| 用 `<text>` 标签 | 统一用 `<view>` |
| 用 `gap` 属性 | 用 `margin-right` / `margin-bottom` |
| styleUnit=rpx 让 Deco 转换 | 用 styleUnit=px，配合 1px=1rpx 手动转 |
| 忘记保存缓存 | 每次 MCP 调用后立即写缓存文件 |

## 示例：会员信息组件

```
URL: //UI2Code?generateId=2062794092210839553&inspectRatio=1&rect=0_0_706_124&styleUnit=px&type=vue

缓存文件: custom/天环广场/temp/relay-mc-member-info-2062794092210839553.json

关键设计属性（从 Deco 输出提取）：
- 容器: 706rpx × 124rpx, border-radius: 10rpx, background: rgb(255,255,255)
- 字体: PingFang-SC, font-weight: 500
- 数值: font-size: 36rpx, color: rgb(158, 112, 109), line-height: 1
- 标签: font-size: 22rpx, color: rgb(38, 38, 38), line-height: 1
```
