# Page Agent 项目结构分析

## 项目概述

Page Agent 是一个运行在网页中的 GUI 智能体，通过自然语言控制网页界面。它支持直接在现有网页中集成使用，无需浏览器扩展或后端服务，也提供可选的 Chrome 扩展支持多页面任务处理。

## 整体架构

项目采用 monorepo 架构，使用 npm workspaces 管理多个包。主要代码都放在 `packages/` 目录下。

```
page-agent/
├── .agents/                # Agent 技能配置
├── .github/               # GitHub 工作流和配置
├── docs/                  # 项目文档
├── packages/              # 核心代码包
├── scripts/               # 构建和发布脚本
└── 根配置文件
```

## 核心包结构说明

### 1. `packages/core/` - 核心逻辑层

**职责**：Page Agent 的核心业务逻辑，包含智能体的决策循环、工具定义和提示词管理。

**主要文件**：
- [`PageAgentCore.ts`](packages/core/src/PageAgentCore.ts) - 核心智能体类，实现主循环和决策逻辑
- [`types.ts`](packages/core/src/types.ts) - 核心类型定义
- [`prompts/system_prompt.md`](packages/core/src/prompts/system_prompt.md) - 系统提示词
- [`tools/index.ts`](packages/core/src/tools/index.ts) - 工具定义集合
- [`utils/autoFixer.ts`](packages/core/src/utils/autoFixer.ts) - 自动错误修复逻辑

### 2. `packages/page-controller/` - 页面控制层

**职责**：直接操作和控制页面 DOM，执行具体的页面交互动作。

**主要模块**：
- [`PageController.ts`](packages/page-controller/src/PageController.ts) - 页面控制器主类
- [`actions.ts`](packages/page-controller/src/actions.ts) - 定义所有可执行的页面动作（点击、输入、滚动等）
- `dom/` - DOM 处理相关代码
  - `getPageInfo.ts` - 获取页面信息
  - `dom_tree/` - DOM 树结构化（压缩表示，用于传给 LLM）
- `mask/` - 交互遮罩相关（高亮元素，显示交互效果）
- `patches/` - 针对特定库的兼容性补丁
- `utils/` - 工具函数

### 3. `packages/llms/` - LLM 客户端层

**职责**：封装不同大语言模型的客户端，提供统一接口。

**主要文件**：
- [`OpenAIClient.ts`](packages/llms/src/OpenAIClient.ts) - 兼容 OpenAI 格式的客户端实现
- [`types.ts`](packages/llms/src/types.ts) - LLM 相关类型定义
- [`errors.ts`](packages/llms/src/errors.ts) - 错误类型定义
- [`utils.ts`](packages/llms/src/utils.ts) - 工具函数

### 4. `packages/page-agent/` - 主入口包

**职责**：整合核心模块，对外暴露统一的 `PageAgent` 接口，发布为 npm 包。

**主要文件**：
- [`PageAgent.ts`](packages/page-agent/src/PageAgent.ts) - 主入口类
- [`demo.ts`](packages/page-agent/src/demo.ts) - Demo 版本实现

这个包是用户通过 `npm install page-agent` 安装的主包。

### 5. `packages/extension/` - Chrome 浏览器扩展

**职责**：提供 Chrome 扩展功能，支持跨标签页、多页面智能体任务。

**主要模块**：
- `agent/` - 扩展端智能体实现
  - `MultiPageAgent.ts` - 多页面智能体
  - `TabsController.ts` - 多标签页控制器
  - `RemotePageController.ts` - 远程页面控制
  - `system_prompt.md` - 多页面场景的系统提示词
- `components/` - React UI 组件（设置面板、历史记录等）
- `entrypoints/` - 不同入口点
  - `background.ts` - 后台脚本
  - `content.ts` - Content script
  - `sidepanel/` - 侧边面板
  - `hub/` - Hub 页面（MCP 桥接）
- `lib/` - 工具库（数据库、历史导出）
- `types/` - 类型定义

使用 [WXT](https://wxt.dev/) 框架开发。

### 6. `packages/mcp/` - MCP 服务器支持

**职责**：实现 Model Context Protocol 服务器，允许外部客户端控制浏览器。

**主要文件**：
- [`index.js`](packages/mcp/src/index.js) - MCP 服务器入口
- [`hub-bridge.js`](packages/mcp/src/hub-bridge.js) - Hub 桥接，连接扩展和 MCP 服务器
- [`launcher.html`](packages/mcp/src/launcher.html) - 启动页面

### 7. `packages/ui/` - UI 组件库

**职责**：提供注入到页面中的 UI 组件（如控制面板、动效等）。

**主要模块**：
- `panel/` - 控制面板实现
- `i18n/` - 国际化支持
- `motion-css/` - 动画样式

### 8. `packages/website/` - 官网和文档网站

**职责**：包含官方网站、Demo 和文档。

## 根目录重要文件

- `package.json` - 项目根配置，定义 workspaces 和脚本
- `tsconfig.base.json` - TypeScript 基础配置
- `eslint.config.js` - ESLint 配置
- `scripts/` - 构建脚本
  - `build.js` - 总体构建
  - `build-libs.js` - 构建库文件
  - `sync-version.js` - 同步版本号
  - `pre-publish.js` / `post-publish.js` - 发布前后处理

## 技术栈

- **语言**: TypeScript
- **构建工具**: Vite
- **浏览器扩展**: WXT
- **UI 组件**: React + Tailwind CSS + shadcn/ui
- **包管理**: npm workspaces

## 数据流

```
用户输入自然语言
    ↓
PageAgentCore (核心决策循环)
    ↓
调用 LLM 生成下一步动作
    ↓
PageController 执行 DOM 操作
    ↓
获取新的页面状态
    ↓
回到 LLM 继续决策，直到任务完成
```

对于多标签页场景（Chrome 扩展）：

```
MultiPageAgent
    ↓
TabsController 管理多个标签页
    ↓
RemotePageController 控制不同标签页
    ↓
MCP Server 允许外部客户端调用
```

## 主要设计特点

1. **纯文本 DOM 表示**：不依赖截图，纯文本压缩表示 DOM 树，不需要多模态 LLM
2. **纯前端运行**：一切都在浏览器中运行，不需要后端服务
3. **模块化设计**：核心、控制器、LLM 分离，易于扩展
4. **Bring Your Own LLM**：用户可以配置自己的 LLM API key
5. **可扩展**：支持 Chrome 扩展实现跨页面，支持 MCP 对接外部客户端