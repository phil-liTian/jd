---
name: weapp-developer-tools
description: 微信小程序商场定制开发总索引。按任务类型导航到对应 skill。包含：创建定制组件、新增功能页面、初始化新商场、复用已有功能、发布小程序版本。
---

# WeChat Mini-Program Developer Tools

## 决策树

```
需要做什么？
├─ 创建配置中心驱动的定制组件？  → 使用 skill: create-custom-component
├─ 新增功能页面 + 路由 + 埋点？  → 使用 skill: create-page
├─ 初始化新商场项目？            → 使用 skill: create-project
├─ 从其他商场复用功能？          → 使用 skill: feature-reuse
└─ 发布版本 + 创建模板？         → 使用 skill: publish-miniprogram
```

> 各分支详细步骤见对应独立 skill；`workflows/` 为详细参考（与独立 skill 内容一致，优先用独立 skill）。已接入 `wxa` 工具：开工先 `node bin/wxa.js status` 取真实结构，scaffold 生成骨架，audit 校验。

## 通用规则

- **先读 `.env.local`**：任何操作前确认 `MALL` 值
- **样式用 `.scss`**，不是 `.wxss`
- **组件路径用** `/extra/components/{name}/index`，不写完整项目路径
- **禁止在 `custom/` 下创建** `app.json` 或 `project.config.json`
- **复用功能前先检查** `custom/定制通用文件夹/`，避免重复文件
