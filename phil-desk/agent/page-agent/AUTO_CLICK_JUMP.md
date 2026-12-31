# Page Agent 自动点击页面元素实现跳转原理

## 整体架构

Page Agent 采用分层架构实现自动点击跳转功能：

1. **PageAgentCore** - 核心的 Agent 执行循环，协调 LLM 决策和工具调用
2. **PageController** - DOM 状态管理和元素操作封装
3. **actions** - 具体的 DOM 操作实现（点击、输入等）

## 工作流程

### 1. 整体执行循环

Page Agent 使用 ReAct 模式循环执行任务：

```
observe → think → action → act → loop
```

**关键代码位置**: [PageAgentCore](packages/core/src/PageAgentCore.ts)

### 2. 点击跳转完整流程

#### 步骤 1: DOM 树提取与索引

在每个步骤开始，Agent 都会调用 `pageController.updateTree()` 来提取当前页面所有可交互元素：

```typescript
// 在 PageController.updateTree() 中
this.flatTree = dom.getFlatTree({ ...this.config, interactiveBlacklist: blacklist })
this.simplifiedHTML = dom.flatTreeToString(this.flatTree, ...)
this.selectorMap = dom.getSelectorMap(this.flatTree)  // 建立索引映射
```

- **可交互元素识别**: 通过 `isInteractiveCandidate` 函数识别可交互元素（按钮、链接、输入框等）
- **索引建立**: 每个可交互元素被分配一个唯一的数字索引，LLM 通过索引选择要点击的元素
- **简化 HTML**: 将 DOM 树转换为简洁的文本格式供 LLM 理解

**关键代码**: [dom_tree/index.js](packages/page-controller/src/dom/dom_tree/index.js)

#### 步骤 2: LLM 决策

LLM 根据当前页面状态（URL、标题、简化 HTML）决定下一步动作，调用工具 `click_element_by_index` 并传入元素索引。

**工具定义**: [tools/index.ts](packages/core/src/tools/index.ts#L60-L75)

```typescript
tools.set('click_element_by_index', tool({
  description: 'Click element by index',
  inputSchema: z.object({ index: z.int().min(0) }),
  execute: async function (this: PageAgentCore, input) {
    const result = await this.pageController.clickElement(input.index)
    return result.message
  },
}))
```

#### 步骤 3: PageController 处理点击请求

`pageController.clickElement()` 接收索引参数，通过索引映射获取真实 DOM 元素：

```typescript
// PageController.ts 中的 clickElement 方法
async clickElement(index: number): Promise<ActionResult> {
  this.assertIndexed()
  const element = getElementByIndex(this.selectorMap, index)
  const elemText = this.elementTextMap.get(index)
  await clickElement(element)
  
  // 检测是否是新标签页打开的链接
  if (isAnchorElement(element) && element.target === '_blank') {
    return {
      success: true,
      message: `✅ Clicked element (${elemText ?? index}). ⚠️ Link opened in a new tab.`,
    }
  }

  return {
    success: true,
    message: `✅ Clicked element (${elemText ?? index}).`,
  }
}
```

**关键代码**: [PageController.ts](packages/page-controller/src/PageController.ts#L241-L269)

#### 步骤 4: 合成点击事件模拟真实用户行为

`clickElement()` 函数按照 W3C 规范顺序触发完整的事件序列，确保浏览器正常处理跳转：

```typescript
export async function clickElement(element: HTMLElement) {
  // 1. 滚动到可见区域
  await scrollIntoViewIfNeeded(element)
  
  // 2. 计算点击坐标（元素中心）
  const rect = element.getBoundingClientRect()
  const x = rect.left + rect.width / 2
  const y = rect.top + rect.height / 2
  
  // 3. 移动指针到元素
  await movePointerToElement(element, x, y)
  await clickPointer()
  await waitFor(0.1)
  
  // 4. Hit-test 找到最深层的目标元素
  const hitTarget = doc.elementFromPoint(x, y)
  const target = hitTarget instanceof HTMLElement && element.contains(hitTarget) ? hitTarget : element
  
  // 5. 按照 W3C 规范顺序触发事件
  // Hover 阶段
  target.dispatchEvent(new PointerEvent('pointerover', pointerOpts))
  target.dispatchEvent(new PointerEvent('pointerenter', { ...pointerOpts, bubbles: false }))
  target.dispatchEvent(new MouseEvent('mouseover', mouseOpts))
  target.dispatchEvent(new MouseEvent('mouseenter', { ...mouseOpts, bubbles: false }))
  
  // 按下阶段
  target.dispatchEvent(new PointerEvent('pointerdown', pointerOpts))
  target.dispatchEvent(new MouseEvent('mousedown', mouseOpts))
  
  // 聚焦
  element.focus({ preventScroll: true })
  
  // 释放阶段
  target.dispatchEvent(new PointerEvent('pointerup', pointerOpts))
  target.dispatchEvent(new MouseEvent('mouseup', mouseOpts))
  
  // 最终点击 - 触发默认行为（导航跳转、表单提交等）
  target.click()
  
  await waitFor(0.2)
}
```

**关键代码**: [actions.ts](packages/page-controller/src/actions.ts#L64-L126)

### 3. 跳转触发机制

通过 `target.click()` 触发浏览器原生点击行为：

- **普通链接 (`<a href="...">`)**: 如果是同域名跳转，浏览器会自动加载新页面
- **`target="_blank"` 链接**: 浏览器会在新标签页打开，Agent 会返回提示信息
- **按钮点击触发跳转**: JS 框架（React/Vue）绑定的点击事件处理函数会被正常触发，由框架处理路由跳转
- **表单提交**: 点击提交按钮触发表单提交，导致页面跳转

## 关键实现细节

### 事件顺序保证

为什么需要手动触发这么多事件？因为直接调用 `element.click()` 在某些框架下可能不工作。按照真实用户交互顺序触发所有事件：

1. pointerover/pointerenter → mouseover/mouseenter
2. pointerdown → mousedown
3. focus
4. pointerup → mouseup
5. click

这保证了现代前端框架（React、Vue、Angular）的事件监听都能正常工作。

### 命中测试 (Hit-testing)

```typescript
const hitTarget = doc.elementFromPoint(x, y)
const target = hitTarget instanceof HTMLElement && element.contains(hitTarget) ? hitTarget : element
```

这个步骤确保点击嵌套元素时，能命中最内层的实际元素，符合真实用户点击行为。

### 等待机制

点击后等待 200ms 让页面跳转/渲染开始，在下一轮循环中获取新页面状态：

```typescript
await waitFor(0.2)
```

### 索引机制

- 每次更新 DOM 树都会重新建立索引
- LLM 只需要记住数字索引，无需处理复杂 CSS 选择器
- `selectorMap` 维护了索引 → DOM 元素的映射关系

## 跨标签页处理

对于在新标签页打开的链接，`MultiPageAgent` 会自动切到新标签页继续任务：

**关键代码**: [MultiPageAgent](packages/extension/src/agent/MultiPageAgent.ts)

## 使用示例

```typescript
import { PageAgent } from '@page-agent/core'

const agent = new PageAgent({
  // LLM 配置
  baseURL: 'https://api.openai.com/v1',
  apiKey: 'your-api-key',
  model: 'gpt-4o',
  // PageController 配置
  enableMask: true,
})

// 执行任务：点击导航栏的文档链接进入文档页
const result = await agent.execute('从导航栏中进入文档页')
console.log(result)
```

## 架构优势

1. **分离关注点**: LLM 决策和 DOM 操作分离，易于测试和维护
2. **标准兼容**: 严格遵循 W3C 事件规范，兼容绝大多数网页
3. **框架无关**: 不依赖特定前端框架，对 React/Vue/Angular 等都适用
4. **可扩展**: 通过自定义工具可以支持更多交互方式

## 相关文件

| 文件 | 功能 |
|------|------|
| [`PageAgentCore.ts`](packages/core/src/PageAgentCore.ts) | Agent 核心执行循环 |
| [`tools/index.ts`](packages/core/src/tools/index.ts) | 工具定义，包括 `click_element_by_index` |
| [`PageController.ts`](packages/page-controller/src/PageController.ts) | DOM 状态管理和元素操作封装 |
| [`actions.ts`](packages/page-controller/src/actions.ts) | 具体点击事件实现 |
| [`dom_tree/index.js`](packages/page-controller/src/dom/dom_tree/index.js) | DOM 树提取和可交互元素识别 |