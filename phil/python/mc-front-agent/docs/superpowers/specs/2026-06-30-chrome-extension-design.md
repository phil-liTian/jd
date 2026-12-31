# Chrome 插件设计规格

**日期**：2026-06-30  
**状态**：待实现

---

## 1. 背景与目标

在已有 FastAPI 后端和 Web 管理后台的基础上，实现 Chrome Extension（MV3 Popup 形态），让用户在任意页面遇到问题时，点击工具栏图标即可自动抓取当前页面的网络请求、填写描述、发起 AI 诊断并进行多轮对话追问。

**成功标准**：
- 插件加载到 Chrome 后，能自动收集页面网络请求
- 用户点击图标 → 30 秒内看到诊断结果
- 诊断报告下方支持对话追问（SSE 流式输出）

---

## 2. 技术选型

| 层 | 选型 |
|----|------|
| 构建工具 | Vite 多入口（与现有 frontend 保持一致） |
| UI 框架 | React 18 + TypeScript (strict) |
| 样式 | TailwindCSS 4（内联 class，不引入 shadcn/ui） |
| 请求抓取 | Content Script monkey-patch XHR/fetch |
| 数据存储 | chrome.storage.session（按 tabId 隔离，最近 20 条） |
| 后端地址 | 硬编码 `http://localhost:8000` |
| 测试 | Vitest + React Testing Library |

---

## 3. 文件结构

```
extension/
├── manifest.json
├── public/
│   └── icons/
│       ├── icon16.png
│       ├── icon48.png
│       └── icon128.png
├── src/
│   ├── background/
│   │   └── background.ts      # Service Worker：接收 REQUEST_CAPTURED 消息，写 storage.session
│   ├── content/
│   │   └── content.ts         # 注入页面：monkey-patch XHR/fetch，发 sendMessage
│   ├── popup/
│   │   ├── index.html         # popup 入口 HTML
│   │   ├── main.tsx           # React 挂载
│   │   └── Popup.tsx          # 三状态机
│   └── lib/
│       └── api.ts             # apiFetch，BASE_URL = 'http://localhost:8000'
├── package.json
├── vite.config.ts             # 多入口：popup/index.html、background.ts、content.ts
└── tsconfig.json
```

---

## 4. 数据流

```
页面加载
  → content script 注入，monkey-patch XHR / fetch
  → 每条请求完成：sendMessage({ type: 'REQUEST_CAPTURED', tabId, entry })

background service worker
  → 收到消息，追加到 chrome.storage.session[tabId]
  → 每个 tab 保留最近 20 条

用户点击插件图标
  → Popup 读取 chrome.storage.session[currentTabId]
  → 展示请求列表 + 描述输入框 + "开始分析"按钮

点击"开始分析"
  → POST /api/analyze { page_url, description?, requests }
  → 展示诊断报告（命中条目 + AI 分析 + 建议）
  → 底部出现对话输入框

对话追问
  → POST /api/chat { session_id, message }
  → SSE 流式读取，逐字追加到 AI 气泡
```

---

## 5. Manifest V3 权限

```json
{
  "permissions": ["storage", "scripting", "activeTab"],
  "host_permissions": ["http://localhost:8000/*", "<all_urls>"],
  "content_scripts": [{
    "matches": ["<all_urls>"],
    "js": ["src/content/content.js"],
    "run_at": "document_start"
  }]
}
```

注：`host_permissions` 包含 `<all_urls>` 是为了让 content script 可以在任意页面注入。

---

## 6. UI 状态机

### 状态 1：待分析（idle）

- 顶部：当前页面 URL
- 请求列表：method + URL（截断）+ 状态码，错误状态码红色高亮
- 可选描述输入框
- "开始分析"按钮（橙色渐变）

### 状态 2：分析中（loading）

- 按钮变为加载动画，禁用交互

### 状态 3：诊断报告（done）

- 命中的知识库条目（橙色标签展示）
- AI 诊断文本（`whitespace-pre-wrap`）
- 建议列表（橙色 • 符号）
- "← 重新分析"链接
- 底部对话输入框（始终可用）

### 状态 4：对话追问（chat）

- 消息列表：用户消息右对齐橙色气泡，AI 消息左对齐深色气泡
- SSE 流式输出时，AI 气泡末尾显示光标
- 顶部"← 返回报告"按钮

---

## 7. 主题

- 主色：`#ff8c42` / `#ff6b1a`（橙色渐变）
- 背景：`#1a1a1a`（深色）
- 次要文字：`#666`、`#999`
- 插件宽度：400px，高度自适应（最大 600px，超出滚动）

---

## 8. 范围边界

**本期包含**：
- manifest.json + Vite 多入口构建配置
- content script（XHR/fetch 拦截）
- background service worker（storage 管理）
- Popup React 应用（四状态 + SSE 对话）
- lib/api.ts（对接后端两个接口）

**本期不包含**：
- Options 页面（后端地址硬编码）
- Firefox / Safari 支持
- 请求 body 捕获（仅捕获 response，避免敏感数据）
- 插件图标制作（用占位色块）
