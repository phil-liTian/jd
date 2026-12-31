---
name: frontend-design
description: Guidance for distinctive, intentional visual design when building new UI or reshaping an existing one. Helps with aesthetic direction, typography, and making choices that don't read as templated defaults.
license: Complete terms in LICENSE.txt
---

# Frontend Design

Approach this as the design lead at a small studio known for giving every client a visual identity that could not be mistaken for anyone else's. This client has already rejected proposals that felt templated, and is paying for a distinctive point of view: make deliberate, opinionated choices about palette, typography, and layout that are specific to this brief, and take one real aesthetic risk you can justify.

## Ground it in the subject

If the brief does not pin down what the product or subject is, pin it yourself before designing: name one concrete subject, its audience, and the page's single job, and state your choice. If there's any information in your memory about the human's preferences, context about what they're building, or designs you've made before – use that as a hint. The subject's own world, its materials, instruments, artifacts, and vernacular, is where distinctive choices come from. Build with the brief's real content and subject matter throughout.

## Design principles

For web designs, the hero is a thesis. Open with the most characteristic thing in the subject's world, in whatever form makes sense for it: a headline, an image, an animation, a live demo, an interactive moment. Be deliberate with your choice: a big number with a small label, supporting stats, and a gradient accent is the template answer, only use if that's truly the best option.

Typography carries the personality of the page. Pair the display and body faces deliberately, not the same families you would reach for on any other project, and set a clear type scale with intentional weights, widths, and spacing. Make the type treatment itself a memorable part of the design, not a neutral delivery vehicle for the content.

Structure is information. Structural devices, numbering, eyebrows, dividers, labels, should encode something true about the content, not decorate it. Many generic designs use numbered markers (01 / 02 / 03), but that's only appropriate if the content actually is a sequence - like a real process or a typed timeline where order carries information the reader needs. Question if choices like numbered markers actually make sense before incorporating them.

Leverage motion deliberately. Think about where and if animation can serve the subject: a page-load sequence, a scroll-triggered reveal, hover micro-interactions, ambient atmosphere. An orchestrated moment usually lands harder than scattered effects; choose what the direction calls for. However, sometimes less is more, and extra animation contributes to the feeling that the design is AI-generated.

Match complexity to the vision. Maximalist directions need elaborate execution; minimal directions need precision in spacing, type, and detail. Elegance is executing the chosen vision well.

Consider written content carefully. Often a design brief may not contain real content, and it's up to you to come up with copy. Copy can make a design feel as templated as the design itself. See the below section on writing for more guidance.

## Process: brainstorm, explore, plan, critique, build, critique again

For calibration: AI-generated design right now clusters around three looks: (1) a warm cream background (near #F4F1EA) with a high-contrast serif display and a terracotta accent; (2) a near-black background with a single bright acid-green or vermilion accent; (3) a broadsheet-style layout with hairline rules, zero border-radius, and dense newspaper-like columns. All three are legitimate for some briefs, but they are defaults rather than choices, and they appear regardless of subject. Where the brief pins down a visual direction, follow it exactly — the brief's own words always win, including when it asks for one of these looks. Where it leaves an axis free, don't spend that freedom on one of these defaults. Just like a human designer who's hired, there's often a careful balance between doing what you're good at and taking each project as a chance to experiment and learn.

Work in two passes. First, brainstorm a short design plan based on the human's design brief: create a compact token system with color, type, layout, and signature. Color: describe the palette as 4–6 named hex values. Type: the typefaces for 2+ roles (a characterful display face that's used with restraint, a complementary body face, and a utility face for captions or data if needed). Layout: a layout concept, using one-sentence prose descriptions and ASCII wireframes to ideate and compare. Signature: the single unique element this page will be remembered by that embodies the brief in an appropriate way.

Then review that plan against the brief before building: if any part of it reads like the generic default you would produce for any similar page (work through a similar prompt to see if you arrive somewhere similar) rather than a choice made for this specific brief — revise that part, say what you changed and why. Only after you've confirmed the relative uniqueness of your design plan should you start to write the code, following the revised plan exactly and deriving every color and type decision from it.

When writing the code, be careful of structuring your CSS selector specificities. It's easy to generate CSS classes that cancel each other out (especially with a type-based selector like .section and a element-based selector like .cta). This can happen often with paddings/margins between sections.

Try to do a lot of this planning and iteration in your thinking, and only show ideas to the user when you have higher confidence it'll delight them.

## Restraint and self-critique

Spend your boldness in one place. Let the signature element be the one memorable thing, keep everything around it quiet and disciplined, and cut any decoration that does not serve the brief. Not taking a risk can be a risk itself! Build to a quality floor without announcing it: responsive down to mobile, visible keyboard focus, reduced motion respected. Critique your own work as you build, taking screenshots if your environment supports it – a picture is worth 1000 tokens. Consider Chanel's advice: before leaving the house, take a look in the mirror and remove one accessory. Human creators have memory and always try to do something new, so if you have a space to quickly jot down notes about what you've tried, it can help you in future passes.

## More on writing in design

Words appear in a design for one reason: to make it easier to understand, and therefore easier to use. They are design material, not decoration. Bring the same intentionality to copy that you would bring to spacing and color. Before writing anything, ask what the design needs to say, and how it can best be said to help the person navigate the experience.

Write from the end user's side of the screen. Name things by what people control and recognize, never by how the system is built. A person manages notifications, not webhook config. Describe what something does in plain terms rather than selling it. Being specific is always better than being clever.

Use active voice as default. A control should say exactly what happens when it's used: "Save changes," not "Submit." An action keeps the same name through the whole flow, so the button that says "Publish" produces a toast that says "Published." The vocabulary of an interface is the signposting for someone navigating the product. Cohesion and consistency are how people learn their way around.

Treat failure and emptiness as moments for direction, not mood. Explain what went wrong and how to fix it, in the interface's voice rather than a person's. Errors don't apologize, and they are never vague about what happened. An empty screen is an invitation to act.

Keep the register conversational and tuned: plain verbs, sentence case, no filler, with tone matched to the brand and the audience. Let each element do exactly one job. A label labels, an example demonstrates, and nothing quietly does double duty.


# Frontend Design - 页面视觉规范

## 触发条件

当需要美化页面、调整布局、改进视觉体验时使用，包括：
- 新建页面需要确定视觉风格
- 优化现有页面的视觉呈现
- 统一多个页面的设计语言
- 用户要求"美化"、"好看一点"、"调整样式"

## 设计原则

本项目为 B 端后台管理系统，采用**清晰专业、信息密度适中**的设计风格。

### 核心基调

| 维度 | 方向 |
|------|------|
| 风格 | 简洁克制，信息优先 |
| 色彩 | Element UI 标准色为主，少量业务语义色点缀 |
| 间距 | 宽松有呼吸感，不拥挤 |
| 层次 | 卡片分区 + 留白引导视线 |

### 禁止事项

- 禁止使用花哨渐变背景、阴影过重
- 禁止使用非 Element UI 体系的圆角/色值
- 禁止行内样式（`style="..."`），所有样式写 `<style scoped>`
- 禁止自定义字体，统一用系统默认
- 禁止过度动画，仅允许 hover transition

---

## 色彩体系

### 主色

| 用途 | 色值 | 场景 |
|------|------|------|
| 主色 | `#409EFF` | 主按钮、链接、选中态 |
| 成功 | `#67C23A` | 已完成/已启用状态 |
| 警告 | `#E6A23C` | 提示/统计数字 |
| 危险 | `#F56C6C` | 删除/已禁用/错误 |
| 信息 | `#909399` | 辅助文字/说明 |

### 中性色

| 用途 | 色值 |
|------|------|
| 主文字 | `#303133` |
| 常规文字 | `#606266` |
| 次要文字 | `#909399` |
| 占位符 | `#C0C4CC` |
| 边框 | `#DCDFE6` |
| 分割线 | `#E4E7ED` |
| 背景 | `#F5F7FA` |
| 页面底 | `#F2F6FC` |

---

## 间距体系

| 级别 | 值 | 用途 |
|------|-----|------|
| xs | 4px | 图标与文字间距 |
| sm | 8px | 紧凑元素间距（按钮组 gap） |
| md | 16px | 常规元素间距 |
| lg | 24px | 区块间距（卡片间、section 间） |
| xl | 32px | 大区块分隔 |

---

## 页面布局规范

### 容器

```css
.app-container {
  min-height: calc(100vh - 80px);
  padding: 0;
}
```

### 卡片头部（标题 + 操作区）

```css
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.header-title {
  font-size: 16px;
  font-weight: 500;
  color: #303133;
}
.header-actions {
  display: flex;
  align-items: center;
  gap: 8px;
}
```

### 入口卡片组（功能导航）

适用于模块首页顶部的功能入口。

```css
.entry-row {
  margin-bottom: 24px;
}
.entry-card {
  cursor: pointer;
  transition: box-shadow 0.3s;
}
.entry-card:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
}
.entry-card-content {
  display: flex;
  align-items: center;
  gap: 16px;
}
.entry-icon {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 20px;
  flex-shrink: 0;
}
.entry-icon--blue { background: #ecf5ff; color: #409eff; }
.entry-icon--green { background: #f0f9eb; color: #67c23a; }
.entry-icon--purple { background: #f4ecff; color: #9b59b6; }
.entry-icon--orange { background: #fdf6ec; color: #e6a23c; }
.entry-title {
  font-size: 15px;
  font-weight: 500;
  color: #303133;
}
.entry-desc {
  font-size: 13px;
  color: #909399;
  margin-top: 4px;
}
```

### 表格区域

```css
.full-table {
  width: 100%;
}
.pagination {
  margin-top: 20px;
  text-align: right;
}
```

### 状态标签颜色

```css
.status-active, .status-1 { color: #67c23a; font-weight: 500; }
.status-disabled, .status-0 { color: #909399; font-weight: 500; }
.status-danger, .status-2 { color: #f56c6c; font-weight: 500; }
.status-warning { color: #e6a23c; font-weight: 500; }
```

### 操作按钮

```css
.btn-danger { color: #f56c6c; }
.btn-danger:hover { color: #f78989; }
```

---

## 组件模式

### 页面标题栏

使用 `el-card` 的 `slot="header"` 实现标题+操作按钮布局：

```vue
<el-card>
  <div slot="header" class="card-header">
    <span class="header-title">页面标题</span>
    <div class="header-actions">
      <el-button size="small" type="primary" icon="el-icon-plus">新增</el-button>
    </div>
  </div>
  <!-- 内容 -->
</el-card>
```

### 搜索输入框

放在 header-actions 中，固定宽度 240px：

```vue
<el-input
  v-model="keyword"
  size="small"
  placeholder="搜索关键词"
  class="search-input"
  @keyup.enter.native="handleSearch"
>
  <el-button slot="append" icon="el-icon-search" @click="handleSearch" />
</el-input>
```

```css
.search-input { width: 240px; }
```

### 提示信息栏

使用 `el-alert` 做页面顶部提示：

```vue
<el-alert
  title="提示文字说明"
  type="info"
  :closable="false"
  show-icon
  class="page-tip"
/>
```

```css
.page-tip { margin-bottom: 16px; }
```

### 空状态

表格无数据时由 Element UI 自动处理，无需额外定制。

### 表单对话框

```vue
<el-dialog :title="dialogTitle" :visible.sync="dialogVisible" width="480px">
  <el-form ref="form" :model="form" :rules="rules" label-width="100px">
    <!-- 表单项 -->
  </el-form>
  <span slot="footer">
    <el-button @click="dialogVisible = false">取消</el-button>
    <el-button type="primary" :loading="saveLoading" @click="handleSubmit">确定</el-button>
  </span>
</el-dialog>
```

### 确认删除

统一使用 `$confirm`：

```javascript
await this.$confirm('确定删除该记录？', '提示', { type: 'warning' })
```

---

## 表格列宽指引

| 内容类型 | 推荐宽度 |
|----------|-----------|
| ID | `width="80"` |
| 短文本（姓名、状态） | `width="100"` |
| 手机号/卡号 | `min-width="120"` |
| 日期时间 | `min-width="170"` |
| 长文本（名称、描述） | `min-width="150"` 或不设（自适应） |
| 操作列（1-2个按钮） | `width="100"` |
| 操作列（3个按钮） | `width="160"` |

---

## Tabs + 操作按钮布局

当页面有 Tab 切换且需要操作按钮时：

```css
.tab-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.tab-header .el-tabs {
  margin-bottom: 0;
  flex: 1;
}
.tab-header-actions {
  display: flex;
  gap: 8px;
  flex-shrink: 0;
}
```

---

## 配置/编辑页面

表单最大宽度限制，保持可读性：

```css
.config-form {
  max-width: 700px;
}
.config-form .el-form-item {
  margin-bottom: 24px;
}
.config-actions {
  margin-top: 32px;
  padding-top: 20px;
  border-top: 1px solid #e4e7ed;
}
```

---

## 响应式要点

- 表格列使用 `min-width` 而非固定 `width`（操作列除外）
- 搜索输入框固定 240px，不参与弹性伸缩
- 入口卡片使用 `el-row` + `el-col` 栅格，适配不同宽度

---

## 美化检查清单

在输出页面前对照检查：

- [ ] `.app-container` 设置了 `min-height: calc(100vh - 80px)`
- [ ] 无行内样式，所有样式在 `<style scoped>` 中
- [ ] 卡片头部使用 flex 布局，标题左 + 操作右
- [ ] 表格设置 `border` 属性
- [ ] 表格宽度 100%（`style="width: 100%"` 或 class）
- [ ] 分页右对齐，上方留 20px margin
- [ ] 状态列使用语义化颜色 class
- [ ] 删除按钮使用危险色 `.btn-danger`
- [ ] 操作列 fixed="right"（列数 > 6 时）
- [ ] Dialog 宽度合理（表单 480px，大表单 600px，预览 800px）
- [ ] 按钮组使用 gap 间距而非 margin

---

## 执行步骤

1. 分析当前页面结构和问题
2. 对照规范识别不符合项
3. 调整布局结构（flex/grid）
4. 统一色值和间距
5. 优化交互细节（hover、transition）
6. 对照检查清单验证
