# 边界情况处理

> 🚫 **硬禁令：禁止使用 `get_screenshot`。** 任何边界情况下都不调用截图工具，全程用 `get_design_metadata` 原始数据驱动。

## 1. 产物类型判定模糊

当节点特征不明确时，按以下顺序判定：

### 1a. 看节点尺寸

```
get_node_data → width / height
```

- width ≈ 375 且含页面级元素（状态栏、导航栏、整屏背景）→ **页面**
- width < 375 的独立模块 → **组件**
- width 很小（按钮、标签、图标）→ **样式片段**

### 1b. 看节点名称

```
get_design_metadata → name 属性
```

- 名称含"页""page""认证""详情""列表"等页面语义词 → 倾向**页面**
- 名称含"卡""card""弹窗""modal""模块""module" → 倾向**组件**
- 名称是具体元素（"按钮""标签""图标""button"）→ 倾向**样式片段**

### 1c. 问用户

仍无法判定时，**不要瞎猜**，向用户展示元数据摘要（节点名称/尺寸/子节点）并问：

> 这个节点（{name}，{width}×{height}）看起来是 [页面/组件/局部样式]，你希望生成什么？
> - A. 完整页面（含路由+埋点）
> - B. 可复用组件
> - C. 仅样式片段

> 本 skill 不使用截图，全程用元数据文本驱动判断与生成。

---

## 2. 节点数据过大（上下文溢出）

### 症状

`get_design_metadata` 返回的 XML 极长，撑爆上下文。

### 处理

1. **分而治之**：用 `get_design_metadata(maxDepth=2)` 看浅层结构，识别主要子区块
2. **逐块处理**：对每个子区块分别 `get_design_metadata(maxDepth=较大值)` 拿原始数据
3. **限制 maxNodes**：`get_design_metadata(maxNodes=200)` 截断展开节点数
4. **中转落盘**：把超大 metadata XML 写入中转文件，再分批读取：

```bash
# agent 用 write 工具把 XML 存到 temp
# 路径：{project}/temp/zero-{name}-{nodeId}.txt
```

---

## 2b. rpx 换算核实（关键）

节点数据过大时容易忽略设计稿宽度，导致 rpx 换算出错。处理前务必核实：

1. **先取根 frame width**：从 `get_design_metadata` 顶层节点的 `width` 属性确认设计稿宽度
2. **本项目主流是 375**：Zero/Relay 移动端设计稿通常 375 → rpxScale = 2.0（1px = 2rpx）
3. **子节点尺寸同根**：所有子节点尺寸共用根 frame 的 rpxScale，不要为不同子节点算不同系数
4. **核实示例**：根 width=375，子节点 font-size=16px → 16×2 = 32rpx（标准正文）✓；若写成 16rpx 则是误当 750 ✗

---

## 3. 图片资源处理

### 位图图片（照片、复杂渐变图）

1. 用 `export_image(nodeId=图片节点id, format="png", scale=2)` 导出 2 倍图，返回临时 URL
2. 用 `mp-mcp uploadimage` 上传为正式图床 URL：

```javascript
mp_mcp__uploadimage({
  imagePath: ["{export_image临时URL}"],
  env: "prod"
})
```

3. 在组件中用 `<mc-image>` 引用正式 URL：

```xml
<view class="banner-wrap">
  <mc-image src="{uploadimage返回的正式CDN URL}" class="banner-img" />
</view>
```

> export_image 返回的临时 URL 仅供开发期参考，不要直接写入正式代码；必须经 uploadimage 上传为正式 URL。

### 矢量图标

1. 用 `export_image(nodeId=图标节点id, format="png", scale=2)` 导出 2 倍 PNG 位图，返回临时 URL
2. 用 `mp-mcp uploadimage` 上传为正式图床 URL（同位图流程）
3. 在组件中用 `<mc-image>` 引用正式 URL（**不使用 SVG**，与项目规范保持一致）

### 图片节点识别

从 `get_design_metadata` 或 `get_node_data` 中找：
- `type: "IMAGE"` 的 fill（含 `imageRef`）
- `type: "VECTOR"` / `type: "BOOLEAN_OPERATION"`（通常是图标）

> **图片必须用 export_image 导出 + uploadimage 上传**：export_image(scale=2) 拿临时 URL → uploadimage 上传为正式 CDN URL，不依赖截图，不猜测图片内容。

---

## 4. 多节点合并策略

选中多个节点时的合并决策：

### 合并成一个产物的情况

| 情况 | 合并方式 |
|------|---------|
| 同一页面的多个状态（默认态/选中态/空态） | 一个组件，`wx:if` 切换 |
| 同一卡片的正面/背面 | 一个组件，状态切换 |
| 列表项的不同变体 | 一个组件，props 控制变体 |

### 分别生成的情况

| 情况 | 处理 |
|------|------|
| 多个独立页面 | 分别生成多个页面 |
| 页面 + 其中的弹窗 | 页面归页面，弹窗归组件 |
| 多个不相关组件 | 分别生成 |

### 确认流程

1. 获取所有节点元数据（名称/尺寸/层级）做概览
2. 向用户说明："检测到 N 个节点，看起来是 [描述关系]，建议 [合并/分别] 生成 [产物类型]，是否同意？"
3. 用户确认后再开始生成

---

## 5. rpx 换算核查清单

生成代码后、交付人工审核前，逐项核查 rpx 换算：

- [ ] 根 frame width 已确认（375 / 750 / 其他）
- [ ] rpxScale 已计算（375→2.0，750→1.0）
- [ ] 所有尺寸统一用同一 rpxScale，无混用
- [ ] 全部用 rpx 单位，无残留 px
- [ ] 字号合理：正文 28~32rpx，标题 36~40rpx（375 设计稿）
- [ ] 间距合理：内边距 20~40rpx，区块间距 40rpx+（375 设计稿）
- [ ] 同一页面/组件未出现两套 rpxScale

> 换算出错是最常见的生成缺陷，人工审核重点查此项。

---

## 6. 布局策略核查清单

生成代码后、交付人工审核前，逐项核查布局是否正确区分「流式平铺」与「浮动」：

- [ ] 主体内容（列表/卡片/表单/文案/按钮组）用 flex/block 正常流，未用 absolute
- [ ] 子元素间距用 margin（非 gap），末项 margin 已清除（`:last-child`）
- [ ] 仅角标/关闭按钮/装饰/遮罩/悬浮按钮等用 absolute
- [ ] absolute 元素的父容器有 `position: relative`
- [ ] 未照搬设计稿 x/y 坐标堆 `position: absolute; left/top`
- [ ] 纵向排列用 `flex-direction: column`，横向用 `row`，换行用 `flex-wrap: wrap`
- [ ] 无滥用 fixed（仅吸顶/吸底/全屏遮罩用 fixed）
- [ ] 全部用 class 选择器，无标签选择器（`view {}` / `text {}` / `image {}`）

> 布局乱用 absolute 是第二大生成缺陷，常规内容必须流式平铺。
