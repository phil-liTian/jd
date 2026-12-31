---
name: zero-ui-to-code
description: 'Use when fetching Zero/Relay desktop design data to generate mini-program artifacts (pages, components, or style snippets). Triggers include "Zero", "Relay", "zeroUI", "选中节点", "设计稿转代码", "生成页面", "生成组件", "生成样式".'
---

# Zero UI to Code

从 Zero/Relay 桌面端设计稿获取选中节点的 UI 数据，生成微信小程序产物：**页面、组件或样式片段**。

## 🚫 硬性禁令

> **禁止使用 `get_screenshot`。** 本 skill 全程不调用截图工具，所有 UI 信息一律从 `get_design_metadata` 原始数据驱动。截图返回 PNG 占用大量上下文且仅作参考，无助于代码生成。

## Overview

**数据源：Zero Design MCP 工具**，仅用三个，职责清晰：

| 工具 | 职责 | 说明 |
|------|------|------|
| `get_design_metadata` | 获取原始数据 | **首选**，返回轻量 XML（节点类型/名称/尺寸/层级/文本），绝大多数信息由此获得 |
| `get_node_data` | 补充缺失属性 | metadata 看不到精确 fills/strokes/布局时，按需补充单个节点 |
| `export_image` | 导出 2 倍位图 | 节点含位图/图标时导出临时 URL（scale=2，PNG） |
| `mp-mcp uploadimage` | 上传替换正式图床 | export_image 临时 URL → 正式 CDN URL |

**与 `figma-to-component` 的关键区别：**

| 维度 | figma-to-component | zero-ui-to-code（本 skill） |
|------|--------------------|-----------------------------|
| 数据源 | Figma REST API（需 token） | Zero MCP 工具（桌面端直连，无需 token） |
| 速率限制 | 有 429 限流风险，需整份缓存 | **无 token / 无限流**，按需按节点获取 |
| 多节点 | 单次拉整份文件再切片 | **选中多个时分别获取每个节点** |
| 产物 | 仅组件 | **页面 / 组件 / 样式片段** 三选 |
| 验收 | — | **生成代码必须经人工审核后才使用** |

**核心原则：原始数据驱动 + 人工审核把关。** 不用截图、不依赖参考代码生成器；metadata 拿原始结构，缺啥补啥，图片导出后用 uploadimage 上传为正式 URL，最终代码由人审核定稿。

## When to Use

**触发条件：**
- 用户说"获取选中节点""看看这个 UI""zeroUI""设计稿转代码"
- 用户在 Zero/Relay 桌面端选中了节点（一个或多个）
- 关键词：`Zero`、`Relay`、`zeroUI`、`选中节点`、`设计稿`、`生成页面`、`生成组件`、`生成样式`
- 需要把设计稿转为小程序页面 / 组件 / 样式片段

**When NOT to Use:**
- 数据源是 Figma URL → 用 `figma-to-component`
- 数据源是 Deco getCode URL（含 `generateId=`）→ 用 `relay-to-component`
- 用户只要修改现有组件代码（无设计稿）→ 直接编码
- 用户要查设计稿评论 / 文件列表 → 用对应 MCP 工具，不需要本 skill

## Workflow

```
用户请求获取选中节点 UI
        │
        ▼
  探测选中节点数量
  (get_design_metadata 不传 nodeId)
        │
        ├── 单个节点 ──────────────┐
        │                          │
        └── 多个节点 → 逐个处理     │
             (对每个 nodeId 分别    │
              调用工具)             │
                                   ▼
                      ① get_design_metadata 获取原始数据
                         (类型/名称/尺寸/层级/文本)
                                   │
                                   ▼
                      ② 缺失属性？ → get_node_data 补充
                         (精确 fills/strokes/布局)
                                   │
                                   ▼
                      ③ 含图片？ → export_image(scale=2) 导出 → mp-mcp uploadimage 上传正式 URL
                                   │
                                   ▼
                      判定产物类型
                      (页面 / 组件 / 样式片段)
                                   │
                                   ▼
                      按编码规范生成产物
                      (rpx 换算 + WXML/SCSS 规范)
                                   │
                                   ▼
                      交付人工审核
                      (确认无误后再使用/接入)
```

## Step 1: 探测选中节点 & 处理多选

**关键问题：Zero MCP 的 `get_node_data` 在多选时会报错：**

```
请确保只选中一个节点后再试。
```

**处理策略：**

### 1a. 先用 get_design_metadata 探测

不传 `nodeId` 调用 `get_design_metadata`，它会返回当前选中节点的原始结构。从返回的 XML 判断选中了几个根节点：

- 返回单个根 frame → 单选，直接用该 nodeId
- 返回多个并列根 frame → 多选，提取每个根的 `id`

### 1b. 多选时分别获取

拿到每个 nodeId 后，**对每个节点独立调用工具**。多个节点互不依赖时，把对它们的工具调用放在**同一个 assistant response 的多个 tool_use block** 里并行执行：

```
节点 A (54:53011):
  get_design_metadata(nodeId=54:53011)  ← 原始数据首选
  ...

节点 B (54:54000):
  get_design_metadata(nodeId=54:54000)  ← 原始数据首选
  ...
```

### 1c. 从用户消息获取 nodeId

用户消息或之前的交互中常已包含选中节点的 id 列表。优先复用，避免重复探测。

## Step 2: 数据获取（原始数据驱动，缺啥补啥）

**核心原则：`get_design_metadata` 获取原始数据，缺少属性用 `get_node_data` 补充，图片用 `export_image` 导出 + `mp-mcp uploadimage` 上传为正式 CDN。**

### ① get_design_metadata — 获取原始数据（首选·必调）

返回轻量 XML 结构，含：节点类型 / 名称 / 尺寸 / 层级 / 文本内容。**绝大多数信息由此获得**，足以判定产物类型、识别子区块、提取尺寸与文本。

- 用 `maxDepth` 控制展开深度：浅看用 2，完整看用 0（不限制）或较大值。大节点先浅后深。
- 用 `maxNodes` 限制展开节点数，防超大节点撑爆上下文。

### ② get_node_data — 缺失属性补充（按需）

metadata 偏结构概览，**看不到精确的 fills / strokes / 布局细节**。当需要精确颜色、描边、对齐方式等 metadata 缺失的属性时，对**单个具体节点**调用补充：

```
get_node_data(nodeId=54:53053)  → fills: [{color:{r,g,b}}], strokes, layout...
```

- 只对确实需要精确属性的节点调用，不要全量补。
- 多选时会报错，必须传具体 nodeId。

### ③ export_image → mp-mcp 上传 — 图片转正式 CDN（按需）

节点含位图/图标时，先导出再用 `mp-mcp uploadimage` 上传到项目正式图床，拿到可长期使用的 CDN URL。**统一导出 PNG 位图，不使用 SVG。**

**Step A：默认导出 2 倍图（scale=2）**

```
export_image(nodeId=图片节点id, format="png", scale=2)
  → { image_url, width, height, ... }   ← 临时 URL
```

- **scale=2 是默认值**：导出 2 倍图保证清晰度（适配 retina/高清屏），除非用户明确要求其他倍率，否则一律传 `scale=2`。
- `export_image` 返回的 `image_url` 是临时链接，仅供开发期参考，不要直接用于正式代码。

**Step B：用 mp-mcp 上传替换为正式图床 URL**

```javascript
mp_mcp__uploadimage({
  imagePath: ["{export_image返回的临时image_url}"],  // 数组，可一次传多张
  env: "prod"   // 或 "dev"
})
  → 返回正式 CDN URL，用于 mc-image 的 src
```

- `imagePath` 接收数组，支持一次上传多张图片，**把 export_image 返回的临时 URL 放进数组传给 uploadimage**。
- `env` 默认 `production`（正式），开发期可用 `dev`。
- 上传返回的正式 URL 才是写入组件代码的最终值。

**Step C：在组件中用 `<mc-image>` 引用正式 URL**

```xml
<view class="banner-wrap">
  <mc-image src="{uploadimage返回的正式CDN URL}" class="banner-img" />
</view>
```

- **图片节点识别**：从 metadata / node_data 中找 `type: "IMAGE"` 的 fill（含 `imageRef`）、`type: "VECTOR"` / `BOOLEAN_OPERATION`（通常是图标）。
- **不要用截图代替图片导出**：本 skill 不使用截图，实际图片必须用 export_image + uploadimage 拿正式 URL。

### 获取顺序

1. **先 `get_design_metadata`** 拿原始结构 → 判定产物类型、识别子区块、提取尺寸/文本（多数情况下到此即可）
2. **缺精确属性时** → 对具体子节点 `get_node_data` 补充 fills/strokes/布局
3. **含图片时** → `export_image`(scale=2) 导出临时 URL → `mp-mcp uploadimage` 上传为正式 CDN URL → 写入 `<mc-image>`
4. 不要对同一 nodeId 重复调用相同工具

## Step 3: 判定产物类型

根据设计稿节点的特征 + 用户意图，选择产物类型：

### 决策表

| 信号 | 推荐产物 |
|------|---------|
| 节点是整页（≈375 宽，含状态栏/导航栏/页面级背景） | **页面 (Page)** |
| 用户说"生成页面""做一个页面""新增页面" | **页面 (Page)** |
| 节点是可复用模块（卡片、列表项、弹窗、横滑区） | **组件 (Component)** |
| 用户说"生成组件""做个组件""抽成组件" | **组件 (Component)** |
| 节点是局部视觉（按钮、标签、图标组、单行文案） | **样式片段 (Snippet)** |
| 用户说"只要样式""抽样式""样式片段""套到现有组件" | **样式片段 (Snippet)** |
| 用户明确指定类型 | **按用户意图**（最高优先级） |

### 产物 A：页面 (Page)

完整小程序页面四件套 + 路由 + 埋点。**生成页面时联动 `create-page` skill** 做路由/埋点流程，本 skill 负责把设计稿转成页面 WXML/SCSS 内容。

产物路径：`custom/{商场}/views/{featureName}/index.{js,wxml,scss,json}`

### 产物 B：组件 (Component)

可复用组件四件套。**生成组件时联动 `create-custom-component` skill** 做 MCP 注册/模板映射，本 skill 负责设计稿 → 组件 WXML/SCSS/JS 内容。

产物路径：`custom/{商场}/extra/components/{componentName}/index.{js,wxml,scss,json}`

### 产物 C：样式片段 (Style Snippet)

仅 SCSS 片段，不创建新文件，用于应用到现有组件/页面的样式。直接输出代码块，由用户粘贴或由 agent 应用到指定文件。

产物形式：直接输出的 SCSS 代码块（含 rpx 换算后的尺寸），附说明该片段对应设计稿哪个节点。

## Step 4: 样式转换规则

### 尺寸换算（rpx）— ⚠️ 关键，最易出错

**换算公式：**

```
rpx = 设计尺寸(px) × 750 ÷ 设计稿宽度(px)
```

**设计稿宽度 = 根 frame 的 `width`**（从 `get_design_metadata` / `get_node_data` 获取），**不要凭猜测**。Zero/Relay 移动端设计稿通常为 **375**，此时 1px = 2rpx。

| 设计稿宽度 | rpxScale | 换算 | 项目示例（Zero 常见） |
|-----------|----------|------|---------------------|
| **375** | **2.0** | **1px = 2rpx** | **本项目 Zero 设计稿主流，直接 ×2** |
| 750 | 1.0 | 1px = 1rpx | 少见，需核实 |
| 390 | 1.923 | ×1.923 | 部分 Figma 设计稿 |

**常见值速查（375 设计稿，1px=2rpx）：**

| 设计 px | rpx | 对应场景 |
|---------|-----|---------|
| 12 | 24rpx | 小标注/辅助文案 |
| 14 | 28rpx | 正文/列表项 |
| 16 | 32rpx | 卡片标题 |
| 18 | 36rpx | 区块标题 |
| 20 | 40rpx | 大标题 |
| 10 | 20rpx | 常规间距 |
| 15 | 30rpx | 卡片内边距 |
| 20 | 40rpx | 区块间距 |

**换算规则：**
1. 先从根 frame 取 `width`，确认设计稿宽度（通常 375）
2. 按 `rpxScale = 750 ÷ 设计稿宽度` 计算系数（375 → 2.0）
3. 所有尺寸统一 ×rpxScale 换算，**全部用 rpx，不要混 px**
4. rpx 取整数或最多 2 位小数：`23.08rpx` 可保留，`24rpx` 更佳
5. **同一个页面/组件只能用一个设计稿宽度**，不要混用 375 和 750 的尺寸

> ⚠️ **最常见错误**：误把 375 设计稿当 750 处理，导致所有尺寸小一半（12px 写成 12rpx 而非 24rpx）。务必先核实根 frame width。

### 颜色

`get_node_data` 返回的 RGB 值（如 `{r:197,g:177,b:164}`）转 HEX：

```
rgb(197,177,164) → #C5B1A4
```

### 字体

| Figma/Relay | 小程序 |
|-------------|--------|
| fontFamily | `PingFang SC, -apple-system, sans-serif` |
| fontWeight 400/500/600/700 | `normal` / `500` / `600` / `bold` |

### 设计稿元素 → 小程序标签

| 设计稿 | 小程序 WXML |
|--------|------------|
| 矩形/容器 | `<view>` |
| 文本 | `<view>`（⚠️ **禁止 `<text>`**，项目硬规则） |
| 图片/位图 | `<mc-image>`（⚠️ **禁止原生 `<image>`**，项目硬规则） |
| 图标/矢量 | `<mc-image>`（统一用 mc-image，不用 SVG） |

### 布局策略 — 常规内容流式平铺，禁止浮动堆砌

**核心原则：常规内容用流式平铺（flex / block 正常流），只有真正需要脱离文档流的元素才用 `absolute`。**

设计稿中节点往往带绝对坐标（x/y），但转代码时**不要照搬坐标堆 absolute**，要区分「常规内容」与「浮动元素」：

#### 常规内容 → 流式平铺（默认）

页面/组件的主体内容（导航栏、列表、卡片、表单、按钮组、文案区块等）一律用**正常文档流**布局：

- 纵向排列 → `display: flex; flex-direction: column;`（父容器）+ 子元素自然撑高
- 横向排列 → `display: flex; flex-direction: row;` + 子元素 `margin-right` 做间距（⚠️ 禁 `gap`）
- 换行平铺 → `display: flex; flex-wrap: wrap;` + 子元素 `margin-right` / `margin-bottom`
- 纯文本/单块 → block 默认流，不额外定位

```scss
// ✅ 正确：流式平铺
.card-list {
  display: flex;
  flex-direction: column;

  .card-item {
    margin-bottom: 20rpx;  // 用 margin 做间距，不用 gap
  }
}
```

#### 浮动元素 → `absolute`（仅限以下场景）

只有真正需要脱离文档流的元素才用 `absolute`，父容器需 `position: relative`：

| 场景 | 示例 |
|------|------|
| 角标/徽标 | 商品右上角「NEW」、价格标签 |
| 关闭按钮 | 弹窗右上角 × |
| 装饰元素 | 背景花纹、光晕、点缀图形 |
| 遮罩层 | 弹窗半透明背景、loading 遮罩 |
| 悬浮按钮 | 固定在角落的 FAB |
| 吸顶/吸底 | 固定导航栏、底部操作栏（用 `fixed`） |

```scss
// ✅ 正确：仅角标用 absolute
.card-item {
  position: relative;  // 父容器 relative

  .badge {
    position: absolute;
    top: 0;
    right: 0;
  }
}
```

#### 判定流程

```
节点是常规内容（主体区域、列表、表单、文案）？
  → 是：流式平铺（flex/block + margin），不用 absolute
  → 否：是浮动元素（角标/关闭/装饰/遮罩）？
      → 是：absolute / fixed，父容器 relative
      → 否：按正常流处理
```

> ⚠️ **禁止把设计稿的 x/y 坐标直接转成 `position: absolute; left: x; top: y;`**。设计稿坐标是视觉排版结果，代码要用语义化流式布局还原结构，不是照搬坐标。

## Step 5: 应用项目编码规范

生成代码时**必须遵守** `.joycode/rules/` 硬规则（详见规则全文）：

1. **图片一律用 `<mc-image>`**，禁止原生 `<image>`，且用 `<view>` 包裹
2. **WXML 禁止 `<text>`**，统一用 `<view>`
3. **禁止 flex `gap`**，用 `margin` 替代
4. **CSS 嵌套不超过 3 层**
5. **禁止使用标签选择器**：不写 `view { }` / `text { }` / `image { }` 等标签选择器，一律用 class 选择器（`.card-item { }`）。标签选择器作用域不可控、易污染全局样式
6. **样式用 `.scss`**，不生成 `.wxss`
7. **变量/函数小驼峰**，class 样式用 **kebab-case**
8. **WXML `data-*` 与 JS `dataset` 用小驼峰**（区别于 prop 的 kebab-case）
9. **`usingComponents` 用绝对路径**（如 `/extra/components/mc-xxx/index`）
10. **无分号**、2 空格缩进、单引号（eslint `semi: ['error','never']`）
11. **常规内容流式平铺**，禁止浮动堆砌：主体内容用 flex/block 正常流 + margin 间距；仅角标/关闭按钮/装饰/遮罩等真正脱离文档流的元素才用 `absolute`（父容器 `relative`）。**不要照搬设计稿 x/y 坐标堆 absolute**

## Step 6: 人工审核（必经环节）

**生成的代码是"基于原始数据的初稿"，必须经人工审核后才使用/接入项目。**

### 审核要点

| 审核项 | 检查内容 |
|--------|---------|
| 结构还原 | WXML 层级是否准确反映设计稿节点结构 |
| 尺寸换算 | rpx 换算是否正确：根 frame width → rpxScale → 全部统一换算（375 设计稿=×2）；无 px/rpx 混用 |
| 颜色/字体 | HEX 值、字重是否与 node_data 一致 |
| 图片资源 | `<mc-image>` 的正式 CDN URL（经 uploadimage 上传）是否对应正确节点 |
| 布局策略 | 常规内容流式平铺（flex/block+margin），未滥用 absolute；仅浮动元素（角标/关闭/装饰/遮罩）用 absolute 且父容器 relative；未照搬设计稿 x/y 坐标 |
| 选择器规范 | 全部用 class 选择器（`.card-item`），无标签选择器（`view {}` / `text {}`）；无 flex `gap` / `.wxss` / 分号 / `<text>` / 原生 `<image>` |
| 产物完整性 | 页面含路由+埋点；组件含 MCP 注册；样式片段有归属说明 |
| 业务逻辑 | 仅生成了结构与样式骨架，业务逻辑需人工补充 |

### 交付方式

- 生成后**明确标注"待人工审核"**，不要声称为可直接上线的成品
- 列出审核要点 / 待确认项，引导人工 review
- 人工确认无误后再接入项目（写文件 / 联动 skill 注册）

## 多节点产物策略

选中多个节点时，按节点用途组合产物：

| 场景 | 处理 |
|------|------|
| 多个节点是同一页面的不同状态 | 合并成一个页面/组件，用 `wx:if` 切换状态 |
| 多个节点是独立页面 | 分别生成多个页面 |
| 多个节点是独立组件 | 分别生成多个组件 |
| 部分是页面、部分是组件 | 分类处理 |
| 用户说"这些一起做成一个页面" | 合并 |

**先汇总各节点元数据，再向用户确认产物规划**，避免凭猜测批量生成。

## Common Mistakes

| 错误 | 正确做法 |
|------|----------|
| 多选时不传 nodeId 直接调 get_node_data | 报错"请确保只选中一个节点"；要用探测到的 nodeId 逐个调用 |
| 跳过 get_design_metadata 直接拉 get_node_data | metadata 是首选原始数据源，先拿 metadata，缺属性再补 node_data |
| 对所有节点全量调 get_node_data | 只对确实需要精确属性的节点按需补充 |
| 调用 get_screenshot 拉截图 | 🚫 硬禁令：禁止使用 get_screenshot，全程用 metadata 原始数据驱动 |
| 直接用 export_image 的临时 URL | 临时 URL 仅开发期参考，必须用 mp-mcp uploadimage 上传为正式 URL 再写入代码 |
| 用截图代替图片导出 | 图片必须用 export_image + uploadimage 拿正式 URL |
| 直接把生成当代码当成品使用 | 必须经人工审核，是初稿非定稿 |
| 用 `<text>` 标签 | 项目硬规则禁止，统一 `<view>` |
| 用原生 `<image>` | 项目硬规则禁止，用 `<mc-image>` |
| 用 flex `gap` | 用 `margin` 替代 |
| 把 375 设计稿当 750，尺寸全小一半 | 先从根 frame width 核实设计稿宽度；375→×2，750→×1，不能混 |
| 混用 px 和 rpx | 统一换算到 rpx，全部尺寸走同一 rpxScale |
| 用标签选择器（`view {}` / `text {}`） | 一律用 class 选择器（`.card-item {}`），标签选择器作用域不可控易污染全局 |
| 照搬设计稿 x/y 坐标堆 absolute | 常规内容用流式平铺（flex/block+margin），仅浮动元素用 absolute |
| 生成页面时漏掉路由/埋点 | 联动 `create-page` skill 完成全流程 |
| 生成组件时漏掉 MCP 注册 | 联动 `create-custom-component` skill 完成全流程 |
| 把 Zero 数据当 Figma 处理（找 token、缓存完整文件） | Zero 无 token 无限流，按节点按需获取即可 |

## Rationalization Table

| 借口 | 现实 |
|------|------|
| "拉张截图看看再说" | 不使用截图，metadata 原始数据已足够驱动生成 |
| "node_data 一次性全拉更省事" | metadata 是首选，node_data 只补缺失属性，按需调用 |
| "图片资源拿不到就算了" | 位图必须用 export_image(scale=2) 导出 + uploadimage 上传，拿正式 CDN URL 写入组件 |
| "参考代码直接用就行" | 不依赖参考代码生成器，按 metadata 原始数据 + 项目规范手写 |
| "只要样式片段就不用管规范" | 片段也要 rpx 换算 + 禁 gap + 嵌套层级 |
| "节点太小不值得做成组件" | 局部视觉做成样式片段即可，不必建文件 |
| "用户没说生成什么，我猜个组件" | 先看元数据判断 + 问用户，别瞎猜产物类型 |
| "设计稿里是绝对定位，代码也用 absolute" | 常规内容流式平铺，仅浮动元素才 absolute；不照搬坐标 |
| "用 absolute 精确还原位置更简单" | 流式平铺更可维护、自适应；absolute 只用于真正脱离文档流的元素 |
| "生成完就能直接用" | 必须人工审核，初稿非定稿 |

## Red Flags - STOP

- 多选报错后不探测 nodeId，反复重试无参调用
- 跳过 get_design_metadata，直接全量拉 get_node_data
- 🚫 调用 get_screenshot 拉截图（硬禁令，任何情况都不使用）
- 生成代码不经人工审核就声称完成 / 直接接入项目
- 生成含 `<text>` / 原生 `<image>` / flex `gap` 的代码
- 使用标签选择器（`view {}` / `text {}` 等）而非 class 选择器
- 常规内容滥用 `position: absolute` 堆坐标，未用流式平铺
- 混用 px / rpx
- 漏掉 `mc-image` 包裹 `<view>`
- 样式文件写成 `.wxss`
- 生成页面/组件时不联动对应 skill 完成路由/注册全流程
- 对 Zero 数据套用 Figma 的 token/限流/整份缓存逻辑

**遇到以上意味着：停止，按正确流程重新执行。**

## 上下文管理建议

Zero MCP 数据直接进上下文（无脚本管道）。节点很大时注意：

- `get_design_metadata` 先用 `maxDepth=2` 看浅层结构，再决定是否深拉
- `get_node_data` 只对需要的子节点调用，不递归全量（`includeChildrenData` 默认 false）
- 多节点时，先获取所有节点浅层 metadata 做规划，再对要实际生成的节点按需补 node_data
- 若单节点 metadata 极大，用 `maxNodes` 截断，分块处理

---

→ 产物类型判定模糊 / 节点过大 / 图片资源处理：Read `workflows/edge-cases.md`
