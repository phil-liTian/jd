# @page-agent/mcp 中文文档

## 它解决什么问题？

`@page-agent/mcp` 是一个 **MCP（Model Context Protocol）服务器**，它让外部 AI 智能体客户端（如 Claude Desktop、Cursor、Copilot 等）能够**通过自然语言控制你的浏览器**。

### 核心痛点

传统的浏览器自动化方案（Puppeteer、Playwright、Selenium 等）运行在服务端，需要无头浏览器环境，无法直接操作用户当前正在使用的浏览器。而很多实际场景需要在**用户真实的浏览器会话**中执行任务——比如已登录的后台系统、带有特定 Cookie 的页面等。

`@page-agent/mcp` 通过以下方式解决这个问题：

1. **桥接 MCP 协议与浏览器扩展**：将 AI 客户端的 MCP 调用转化为浏览器内的 Page Agent 操作
2. **在真实浏览器中运行**：不需要无头浏览器，直接操控用户当前的 Chrome 浏览器
3. **自然语言驱动**：只需用一句话描述任务，AI 客户端即可自动完成浏览器操作
4. **零后端改造**：不需要修改目标网站的任何代码

### 典型使用场景

- 在 Claude Desktop 中说"帮我打开淘宝搜索 iPhone 16"，自动完成浏览器操作
- 在 Cursor 中让 AI 助手帮你在后台管理系统中批量填表
- 让你的 AI 工作流能够读取和操作网页内容

---

## 前置条件

- Node.js >= 20
- Chrome 浏览器中已安装 [Page Agent 扩展](https://chromewebstore.google.com/detail/page-agent-ext/akldabonmimlicnjlflnapfeklbfemhj)
- 一个兼容 OpenAI 格式的 LLM API Key

---

## 安装配置

### Claude Desktop

编辑配置文件 `~/Library/Application Support/Claude/claude_desktop_config.json`：

```json
{
    "mcpServers": {
        "page-agent": {
            "command": "npx",
            "args": ["-y", "@page-agent/mcp"],
            "env": {
                "LLM_BASE_URL": "https://dashscope.aliyuncs.com/compatible-mode/v1",
                "LLM_API_KEY": "sk-xxx",
                "LLM_MODEL_NAME": "qwen3.5-plus"
            }
        }
    }
}
```

### Cursor / Copilot

格式相同，将配置添加到对应客户端的 MCP 设置中即可。

---

## MCP 工具列表

| 工具名         | 输入参数           | 说明                                     |
| -------------- | ------------------ | ---------------------------------------- |
| `execute_task` | `{ task: string }` | 用自然语言执行浏览器任务，阻塞式等待结果 |
| `get_status`   | 无                 | 返回当前状态 `{ connected, busy }`       |
| `stop_task`    | 无                 | 停止当前正在运行的任务                   |

---

## 环境变量

| 变量名           | 默认值  | 说明              |
| ---------------- | ------- | ----------------- |
| `LLM_BASE_URL`   | 无      | LLM API 基础 URL  |
| `LLM_API_KEY`    | 无      | LLM API Key       |
| `LLM_MODEL_NAME` | 无      | 模型名称          |
| `PORT`           | `38401` | HTTP + WebSocket 端口 |

---

## 工作原理

```
┌──────────────┐  stdio   ┌──────────────────┐  WebSocket   ┌──────────────┐
│ Claude /     │◄────────►│ @page-agent/mcp  │◄────────────►│ Hub 标签页   │
│ Copilot      │  (MCP)   │ (Node.js)        │  (localhost) │ (浏览器扩展) │
└──────────────┘          └──────────────────┘              └──────┬───────┘
                                   │                               │
                                   │ HTTP                          │ useAgent
                                   ▼                               ▼
                          ┌──────────────────┐              ┌──────────────┐
                          │ 启动页面         │              │ 多页面       │
                          │ (localhost:PORT)  │              │ 智能体       │
                          └──────────────────┘              └──────────────┘
```

### 启动流程

1. AI 客户端通过 stdio 启动 MCP 服务器（`npx @page-agent/mcp`）
2. 服务器在 `localhost:PORT` 上启动 HTTP + WebSocket 服务，并自动在浏览器中打开启动页面
3. 启动页面检测到 Page Agent 扩展后，触发扩展打开一个 **Hub 标签页**（`hub.html?ws=PORT`）
4. Hub 标签页通过 WebSocket 连接到 MCP 服务器，连接建立后 MCP 工具即可将任务代理到 Hub 执行

### 通信链路

- **AI 客户端 ↔ MCP 服务器**：通过 stdio 使用 MCP 协议通信
- **MCP 服务器 ↔ Hub 标签页**：通过 WebSocket 传递执行/停止命令和结果
- **Hub 标签页 ↔ 目标页面**：通过浏览器扩展的 Page Agent 进行 DOM 操作

---

## 项目结构

纯 JS ESM 实现，无需构建步骤。源文件即发布产物。

```
src/
├── index.js        # CLI 入口：MCP 服务器（stdio）+ 打开启动页面
├── hub-bridge.js   # HTTP 服务器 + WebSocket 桥接 Hub 标签页
└── launcher.html   # 启动页面：检测扩展，触发 Hub 打开
```

### 各文件职责

| 文件             | 职责                                                                 |
| ---------------- | -------------------------------------------------------------------- |
| `index.js`       | 启动 HubBridge，注册 3 个 MCP 工具，通过 stdio 连接 AI 客户端       |
| `hub-bridge.js`  | 管理 HTTP 服务和 WebSocket 连接，代理任务到 Hub，处理结果/错误回调   |
| `launcher.html`  | 浏览器端启动页，检测扩展是否安装，调用扩展 API 打开 Hub，支持中英文  |

---

## 本地开发

```bash
# 先启动浏览器扩展开发模式
npm run dev:ext

# 用 MCP Inspector 调试 MCP 服务器
npx @modelcontextprotocol/inspector node packages/mcp/src/index.js
```

---

## 常见问题

### Hub 无法连接？

- 确认 Chrome 中已安装最新版 [Page Agent 扩展](https://chromewebstore.google.com/detail/page-agent-ext/akldabonmimlicnjlflnapfeklbfemhj)
- 确认端口 `38401`（或自定义端口）未被其他进程占用
- 如果扩展不在当前浏览器中，请用安装了扩展的浏览器打开启动页面

### 如何使用国内模型？

配置阿里云通义千问（DashScope）：

```json
{
    "env": {
        "LLM_BASE_URL": "https://dashscope.aliyuncs.com/compatible-mode/v1",
        "LLM_API_KEY": "sk-xxx",
        "LLM_MODEL_NAME": "qwen3.5-plus"
    }
}
```

### 如何使用本地 Ollama？

```json
{
    "env": {
        "LLM_BASE_URL": "http://localhost:11434/v1",
        "LLM_API_KEY": "NA",
        "LLM_MODEL_NAME": "qwen3:14b"
    }
}
```
