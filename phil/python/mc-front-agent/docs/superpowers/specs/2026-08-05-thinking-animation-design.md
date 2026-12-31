# "思考中" 动画设计

## 背景

当前 assistant 气泡在 `streaming && !content` 时显示静态文字 "思考中…"，样式单调。需要加动画提升观感。

## 目标

把气泡内 "思考中…" 占位文案替换为带三点跳动动画的版本。范围仅限 `ChatMessageList.tsx` 中 assistant 气泡的思考态占位，不动其他加载场景。

## 非目标

- 不改工具调用 running 状态的动画。
- 不加打字机光标。
- 不引入动画库（framer-motion 等）。

## 改动文件

- `frontend/src/features/chat/ChatMessageList.tsx` — 修改 `MessageBubble` 中第 61–62 行的占位渲染。
- `frontend/src/index.css` — 末尾追加 keyframes 与 `.thinking-dots__dot` 样式。

## DOM 结构

assistant 气泡在 `streaming && !content` 时渲染：

```html
<span class="thinking-dots">
  思考中
  <span class="thinking-dots__dot" />
  <span class="thinking-dots__dot" />
  <span class="thinking-dots__dot" />
</span>
```

- "思考中" 文字静态显示，三个点轮流跳动。
- 三个 `<span>` 为空占位，纯靠 CSS 渲染圆点 + 动画。
- 现第 62 行空 `<span />` 一并清理。

## CSS

追加到 `index.css` 末尾：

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

## 参数说明

| 参数 | 值 | 理由 |
|---|---|---|
| 周期 | 1.2s | 轻快不焦躁 |
| 错峰 | 0.15s | 三点依次跳起 |
| 点尺寸 | 4×4px | 与气泡文字搭配，不抢戏 |
| 点颜色 | `#999` | 配合气泡 `text-[#1a1a1a]` |
| 跳动幅度 | `translateY(-3px)` | 不与气泡 padding 产生跳行 |
| `nth-child(2/3/4)` | 文字是第 1 个子节点，点从第 2 个开始 | |

## 降级

`prefers-reduced-motion: reduce` 时关闭动画，点变静态 0.6 opacity 灰点。

## 验证

- 启动 `npm run dev`，发起一次对话，观察 assistant 气泡在内容到达前显示 "思考中" + 三点跳动。
- 内容到达后占位消失，正常显示流式文本。
- 系统设置开启"减少动效"后，三点不再跳动，显示为静态灰点。
- `npm run typecheck` 通过。
