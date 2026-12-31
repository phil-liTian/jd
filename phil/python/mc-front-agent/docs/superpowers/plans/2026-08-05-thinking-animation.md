# "思考中" 动画 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 把 assistant 气泡在 streaming 且无内容时的 "思考中…" 占位文案替换为带三点跳动动画的版本。

**Architecture:** 在 `ChatMessageList.tsx` 的 `MessageBubble` 中把静态文案改为 `<span class="thinking-dots">思考中 + 3 个 dot span</span>`，在 `index.css` 追加 keyframes 与 `.thinking-dots__dot` 样式。DOM 结构通过 vitest + RTL 测试覆盖；动画本身是纯视觉，靠手动验证。

**Tech Stack:** React 19 + TypeScript、Tailwind 4、Vitest + @testing-library/react、原生 CSS keyframes（不引入动画库）。

## Global Constraints

- 项目根目录：`/Users/litian.phil/phil/python/mc-front-agent`，前端目录：`frontend/`。所有前端命令在 `frontend/` 下执行。
- **不自动 commit**：本会话规则禁止 agent 执行 `git commit`/`git push`。每个任务的 commit 步骤需暂停并请用户手动执行后再继续下一任务。
- 测试框架：vitest + jsdom + @testing-library/react + @testing-library/jest-dom。setup 文件 `frontend/src/test/setup.ts`。测试文件统一放 `frontend/src/test/` 下，命名 `*.test.tsx`。
- typecheck 命令：`npm run typecheck`（`tsc --noEmit`）。lint 命令：`npm run lint`（`oxlint src`）。
- 不引入新依赖。不修改其他加载场景（工具调用 running、SessionsPage 等）。
- CSS 写在 `frontend/src/index.css` 末尾，不创建新 CSS 文件。
- 颜色 `#999`、点尺寸 4×4px、周期 1.2s、错峰 0.15s、`translateY(-3px)`——这些值来自 spec，不要改。

---

## File Structure

| 文件 | 责任 | 动作 |
|---|---|---|
| `frontend/src/features/chat/ChatMessageList.tsx` | `MessageBubble` 中思考态占位的 DOM | 修改第 61–62 行 |
| `frontend/src/index.css` | `.thinking-dots__dot` 样式与 keyframes | 末尾追加 |
| `frontend/src/test/chat-message-list.test.tsx` | 覆盖思考态渲染的 DOM 断言 | 新建 |

---

## Task 1: 用 TDD 实现 thinking-dots DOM 结构

**Files:**
- Create: `frontend/src/test/chat-message-list.test.tsx`
- Modify: `frontend/src/features/chat/ChatMessageList.tsx:61-62`

**Interfaces:**
- Consumes: `ChatMessageView` 类型（来自 `ChatMessageList.tsx`，含 `streaming?: boolean`、`content: string`、`role: 'user' | 'assistant'`）
- Produces: assistant 气泡在 `streaming && !content` 时渲染 `<span class="thinking-dots">思考中<span class="thinking-dots__dot"/>×3</span>`

- [ ] **Step 1: 写失败的测试**

创建 `frontend/src/test/chat-message-list.test.tsx`：

```tsx
import { describe, it, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import ChatMessageList from '../features/chat/ChatMessageList'
import type { ChatMessageView } from '../features/chat/ChatMessageList'

describe('ChatMessageList', () => {
  it('assistant 流式且无内容时显示思考中 + 三个跳动点', () => {
    const messages: ChatMessageView[] = [
      {
        id: 'm1',
        role: 'assistant',
        content: '',
        streaming: true,
        created_at: '2026-08-05T00:00:00Z',
      },
    ]
    render(<ChatMessageList messages={messages} />)
    expect(screen.getByText('思考中')).toBeInTheDocument()
    expect(document.querySelectorAll('.thinking-dots__dot')).toHaveLength(3)
  })

  it('assistant 有内容时不显示思考中占位', () => {
    const messages: ChatMessageView[] = [
      {
        id: 'm2',
        role: 'assistant',
        content: '你好',
        streaming: true,
        created_at: '2026-08-05T00:00:00Z',
      },
    ]
    render(<ChatMessageList messages={messages} />)
    expect(screen.queryByText('思考中')).not.toBeInTheDocument()
    expect(document.querySelectorAll('.thinking-dots__dot')).toHaveLength(0)
  })

  it('user 消息不显示思考中', () => {
    const messages: ChatMessageView[] = [
      {
        id: 'm3',
        role: 'user',
        content: '',
        streaming: true,
        created_at: '2026-08-05T00:00:00Z',
      },
    ]
    render(<ChatMessageList messages={messages} />)
    expect(screen.queryByText('思考中')).not.toBeInTheDocument()
  })
})
```

- [ ] **Step 2: 运行测试确认失败**

```bash
cd frontend && npm run test -- chat-message-list
```

预期：FAIL。原因——当前实现渲染 "思考中…"（带省略号），`getByText('思考中')` 匹配不到（'思考中…' ≠ '思考中'）；且没有 `.thinking-dots__dot` 元素。

- [ ] **Step 3: 修改 ChatMessageList.tsx 让测试通过**

把 `frontend/src/features/chat/ChatMessageList.tsx` 第 61–62 行：

```tsx
        {message.content || (message.streaming ? '思考中…' : '')}
        {message.streaming && <span />}
```

替换为：

```tsx
        {message.content
          ? message.content
          : (!isUser && message.streaming ? (
              <span className="thinking-dots">
                思考中
                <span className="thinking-dots__dot" />
                <span className="thinking-dots__dot" />
                <span className="thinking-dots__dot" />
              </span>
            ) : null)}
```

说明：
- 用户消息 `streaming` 时不应显示思考占位（user 消息本是本地立即显示，正常不会进 streaming，但加 `!isUser` 防御）。
- 删掉原来那个空 `<span />`（无用）。

- [ ] **Step 4: 运行测试确认通过**

```bash
cd frontend && npm run test -- chat-message-list
```

预期：3 个测试全 PASS。

- [ ] **Step 5: typecheck**

```bash
cd frontend && npm run typecheck
```

预期：无错误。

- [ ] **Step 6: 提示用户 commit（不要自动执行）**

向用户输出：

> Task 1 完成，DOM 结构与测试已就绪。请手动执行：
> ```bash
> cd /Users/litian.phil/phil/python/mc-front-agent
> git add frontend/src/features/chat/ChatMessageList.tsx frontend/src/test/chat-message-list.test.tsx
> git commit -m "feat(chat): 替换思考中占位为 thinking-dots DOM 结构"
> ```

确认 commit 完成后再进入 Task 2。

---

## Task 2: 追加 CSS 动画样式

**Files:**
- Modify: `frontend/src/index.css`（末尾追加）

**Interfaces:**
- Consumes: Task 1 产出的 `.thinking-dots` 与 `.thinking-dots__dot` 类名
- Produces: 三点跳动视觉效果

- [ ] **Step 1: 在 `frontend/src/index.css` 末尾追加**

```css
@keyframes thinking-bounce {
  0%, 80%, 100% { transform: translateY(0); opacity: 0.4; }
  40%           { transform: translateY(-3px); opacity: 1; }
}

.thinking-dots__dot {
  display: inline-block;
  width: 4px;
  height: 4px;
  margin-left: 2px;
  border-radius: 9999px;
  background-color: #999;
  vertical-align: middle;
  animation: thinking-bounce 1.2s infinite ease-in-out;
}

.thinking-dots__dot:nth-child(2) { animation-delay: 0.15s; }
.thinking-dots__dot:nth-child(3) { animation-delay: 0.30s; }
.thinking-dots__dot:nth-child(4) { animation-delay: 0.45s; }

@media (prefers-reduced-motion: reduce) {
  .thinking-dots__dot { animation: none; opacity: 0.6; }
}
```

说明：
- `nth-child(2/3/4)` 是因为 "思考中" 文字是 `.thinking-dots` 的第 1 个子节点，三个点 span 从第 2 个开始。
- 不要改 spec 已锁定的参数（颜色、尺寸、周期、幅度）。

- [ ] **Step 2: 跑测试确认未破坏 Task 1**

```bash
cd frontend && npm run test -- chat-message-list
```

预期：3 个测试全 PASS（CSS 不影响 jsdom DOM 断言，但跑一次防意外）。

- [ ] **Step 3: typecheck + lint**

```bash
cd frontend && npm run typecheck && npm run lint
```

预期：无错误。

- [ ] **Step 4: 启动 dev server 手动视觉验证**

```bash
cd frontend && npm run dev
```

打开浏览器到 `http://localhost:5173`，发起一次对话，观察：
1. assistant 气泡在内容到达前显示 "思考中" + 三个灰点轮流上下跳动。
2. 内容开始流式输出后，思考占位消失，正常显示文本。
3. 三点节奏轻快、幅度适中，不与气泡 border 产生跳行。

如果发不起对话或后端没起，至少在浏览器 DevTools 里手动给一个 assistant 气泡加 `streaming` 类验证视觉——但优先走真实流程。

- [ ] **Step 5: 验证 prefers-reduced-motion 降级（可选）**

系统设置开启"减少动效"（macOS：系统设置 → 辅助功能 → 显示 → 减少动效），刷新页面，确认三点不再跳动，显示为静态半透明灰点。

- [ ] **Step 6: 提示用户 commit（不要自动执行）**

向用户输出：

> Task 2 完成，动画样式已加。请手动执行：
> ```bash
> cd /Users/litian.phil/phil/python/mc-front-agent
> git add frontend/src/index.css
> git commit -m "feat(chat): 思考中三点跳动动画"
> ```

确认 commit 完成后任务全部结束。

---

## Self-Review 结果

- **Spec 覆盖**：DOM 结构（Task 1）、CSS 与 keyframes（Task 2）、降级 `prefers-reduced-motion`（Task 2 Step 5 + CSS）、验证（Task 2 Step 4）——均覆盖。
- **占位符扫描**：无 TBD/TODO，所有步骤都有可执行命令或代码。
- **类型一致性**：`ChatMessageView`、`.thinking-dots`、`.thinking-dots__dot` 在两个任务间一致；`!isUser && message.streaming` 与测试用例的 `role: 'user'` 防御对应。
- **范围**：单一 spec，2 个任务，无需拆分。
