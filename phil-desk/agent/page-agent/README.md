# Page Agent

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="https://img.alicdn.com/imgextra/i4/O1CN01qKig1P1FnhpFKNdi6_!!6000000000532-2-tps-1280-256.png">
  <img alt="Page Agent Banner" src="https://img.alicdn.com/imgextra/i1/O1CN01NCMKXj1Gn4tkFTsxf_!!6000000000666-2-tps-1280-256.png">
</picture>

[![License: MIT](https://img.shields.io/badge/License-MIT-auto.svg)](https://opensource.org/licenses/MIT) [![TypeScript](https://img.shields.io/badge/%3C%2F%3E-TypeScript-%230074c1.svg)](http://www.typescriptlang.org/) [![Bundle Size](https://img.shields.io/bundlephobia/minzip/page-agent)](https://bundlephobia.com/package/page-agent) [![Downloads](https://img.shields.io/npm/dt/page-agent.svg)](https://www.npmjs.com/package/page-agent) [![GitHub stars](https://img.shields.io/github/stars/alibaba/page-agent.svg)](https://github.com/alibaba/page-agent)

**栖息在网页中的 GUI 智能体。用自然语言控制网页界面。**

🌐 [English](./README.md) | **中文**

<a href="https://alibaba.github.io/page-agent/" target="_blank"><b>🚀 在线演示</b></a> | <a href="https://alibaba.github.io/page-agent/docs/introduction/overview" target="_blank"><b>📖 文档</b></a> | <a href="https://news.ycombinator.com/item?id=47264138" target="_blank"><b>📢 HN 讨论</b></a> | <a href="https://x.com/simonluvramen" target="_blank"><b>𝕏 关注</b></a>

<video id="demo-video" src="https://github.com/user-attachments/assets/a1f2eae2-13fb-4aae-98cf-a3fc1620a6c2" controls crossorigin muted></video>

---

## ✨ 特性

- **🎯 易于集成**
    - 不需要 `浏览器扩展` / `python` / `无头浏览器`
    - 只需要在页面中引入 JavaScript，一切都在你的网页中运行
- **📖 基于文本的 DOM 操作**
    - 不需要截图，不需要多模态 LLM 或特殊权限
- **🧠 自带 LLM，也可自带**
    - 支持配置任意兼容 OpenAI 格式的 LLM API
- **🐙 可选 Chrome 扩展，支持多页面任务**
    - 还提供 [MCP 服务器（Beta）] 允许外部客户端控制浏览器

## 💡 应用场景

- **SaaS AI 助手** - 只需几行代码，就能在你的产品中集成 AI 助手，不需要重写后端
- **智能表单填充** - 将 20 次点击的工作流变成一句话，特别适合 ERP、CRM 和后台管理系统
- **无障碍访问** - 通过自然语言让任何 Web 应用更易访问，支持语音命令、屏幕阅读器
- **多页面智能体** - 通过 Chrome 扩展扩展智能体能力到多个浏览器标签页
- **MCP** - 允许你的智能体客户端控制浏览器

## 🚀 快速开始

### 一行代码集成

使用我们的免费 Demo LLM 最快体验 PageAgent：

```html
<script src="{URL}" crossorigin="true"></script>
```

> **⚠️ 仅用于技术评估。** 这个 Demo CDN 使用我们免费的[测试 LLM API](https://alibaba.github.io/page-agent/docs/features/models#free-testing-api)。使用即代表你同意[条款](https://github.com/alibaba/page-agent/blob/main/docs/terms-and-privacy.md)。

| 镜像 | URL                                                                                |
| ---- | ---------------------------------------------------------------------------------- |
| 全球 | https://cdn.jsdelivr.net/npm/page-agent@1.8.2/dist/iife/page-agent.demo.js         |
| 中国 | https://registry.npmmirror.com/page-agent/1.8.2/files/dist/iife/page-agent.demo.js |

添加 `?autoInit=false` 可以禁止自动创建智能体，加载后你可以通过 `new window.PageAgent(...)` 实例化。

### NPM 安装

```bash
npm install page-agent
```

```javascript
import { PageAgent } from 'page-agent'

const agent = new PageAgent({
    model: 'qwen3.5-plus',
    baseURL: 'https://dashscope.aliyuncs.com/compatible-mode/v1',
    apiKey: 'YOUR_API_KEY',
    language: 'zh-CN',
})

await agent.execute('点击登录按钮')
```

更多编程使用方式请参阅 [📖 文档](https://alibaba.github.io/page-agent/docs/introduction/overview)。

## 🛠️ 本地开发运行

### 环境要求

- `macOS` / `Linux` / `WSL`
- `node.js ^22.13 || >=24`
- `npm >= 11`
- 支持 `ts/eslint/prettier` 的编辑器

### 快速启动

```bash
# 安装依赖
npm i

# 配置你的 LLM API（可选）
# 创建 .env 文件，内容如下：
# LLM_MODEL_NAME=gpt-4o
# LLM_API_KEY=your-api-key
# LLM_BASE_URL=https://api.openai.com/v1

# 启动官网和 Demo 开发服务器
npm start

# 构建所有项目
npm run build
```

### Ollama 本地示例

如果你想使用本地 Ollama：

```env
# .env 文件
LLM_BASE_URL="http://localhost:11434/v1"
LLM_API_KEY="NA"
LLM_MODEL_NAME="qwen3:14b"
```

重启开发服务器即可加载配置。

### 开发浏览器扩展

```bash
npm run dev:ext
```

使用 WXT 开发，加载到 Chrome 浏览器即可测试。

### 在任意网站测试本地构建

```bash
# 启动本地 IIFE 构建服务
npm run dev:demo
# 服务运行在 http://localhost:5174/page-agent.demo.js

# 添加新书签，内容为：
javascript:(function(){var s=document.createElement('script');s.src=`http://localhost:5174/page-agent.demo.js?t=${Math.random()}`;s.onload=()=>console.log('PageAgent ready!');document.head.appendChild(s);})();

# 在任意页面点击书签即可加载 PageAgent
```

> ⚠️ 警告：你的 .env 中的 API Key 会被内联到 IIFE 脚本中，分发脚本时请务必小心。

### 更多开发细节

查看 [docs/developer-guide.md](docs/developer-guide.md)。

## 🌟 优秀项目

用 PageAgent 做出了有趣的项目？添加到这里！开放 PR 分享你的项目。

> 这些是社区项目，不由我们维护和认可。请自行评估使用风险。

| 项目 | 描述 |
| ---- | ---- |
| 你的项目？ | [开放 PR](https://github.com/alibaba/page-agent/pulls) 🙌 |

## 🤝 贡献

我们欢迎社区贡献！查看 [CONTRIBUTING.md](CONTRIBUTING.md) 获取指南，[docs/developer-guide.md](docs/developer-guide.md) 了解本地开发工作流。

请阅读维护者说明 [maintainer's note](https://github.com/alibaba/page-agent/issues/349) 了解项目原则和现状。

完全由**机器人或 AI** 生成且没有实质性人类参与的贡献**不会被接受**。

## ⚖️ 许可证

[MIT License](LICENSE)

## 👏 致谢

本项目基于 **[`browser-use`](https://github.com/browser-use/browser-use)** 的优秀工作构建。

`PageAgent` 设计用于**客户端网页增强**，而非服务端自动化。

```
DOM 处理组件和提示词源自 browser-use：

Browser Use <https://github.com/browser-use/browser-use>
Copyright (c) 2024 Gregor Zunic
基于 MIT 许可证

我们衷心感谢 browser-use 项目及其贡献者，他们在网页自动化和 DOM 交互模式上的出色工作帮助了本项目的实现。
```

---

**⭐ 如果这个项目对你有帮助，请给我们点亮 Star！**