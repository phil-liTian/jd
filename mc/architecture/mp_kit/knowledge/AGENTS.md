# mp_kit 知识库操作手册（AGENTS.md）

> 本文件是 AI 操作知识库的行为准则。在处理任何知识库维护任务前，必须先读取本文件。

## 知识库结构

```
knowledge/
├── AGENTS.md              # 本文件：AI 操作手册
├── _master_index.md       # 主索引（总纲）
└── wiki/
    ├── architecture/      # 技术架构
    │   ├── index.md       # 本主题索引
    │   └── *.md           # 各词条页
    ├── routing/           # 文件系统路由
    │   ├── index.md
    │   └── *.md
    ├── permissions/       # 权限控制
    │   ├── index.md
    │   └── *.md
    ├── constants/         # 常量与枚举管理
    │   ├── index.md
    │   └── *.md
    └── config/            # 构建与配置规范
        ├── index.md
        └── *.md
```

## 核心规则

1. **只读区**：`knowledge/` 以外的所有项目文件（`src/`、`vite.config.ts` 等）仅供 AI 读取分析，禁止通过知识库维护流程修改。
2. **索引同步**：每次新增或删除词条页后，必须同步更新所在主题的 `index.md` 和 `_master_index.md`。
3. **无冲突原则**：当新知识与已有词条矛盾时，并列呈现两种说法并标注发现日期，不直接覆盖旧内容。
4. **来源引用**：每个词条的 `source` 字段必须填写，指向 `readme.md` 章节或项目具体文件路径。
5. **版本感知**：词条中涉及具体版本号（如 `unplugin-vue-router ^0.13.0`）时，需在 `package.json` 中确认后再写入。

## 词条标准格式

每个 wiki 词条 `.md` 文件必须包含以下 YAML 前言和正文结构：

```markdown
---
name: 词条名称
description: 一句话描述（用于 AI 决策是否读取本词条）
type: concept | pattern | decision | config
status: confirmed | draft
updated: YYYY-MM-DD
source: readme.md#章节 | src/path/to/file.ts
tags: [tag1, tag2]
---

## 定义

一句话核心定义。

## 核心要点

- 要点 1
- 要点 2

## 代码示例

（可选）关键代码片段，避免复制完整文件内容

## 相关词条

- [[词条A]]
- [[词条B]]
```

## 文档规范

编写任何新词条或修改已有词条前，必须先读取并遵循 `knowledge/DOCS_GUIDE.md`。该文件定义了：
- YAML 前言必填字段
- 正文章节标准结构
- 禁止事项清单
- 索引同步规则

## 工作流程

| 指令示例 | AI 应执行的操作 |
|---------|----------------|
| "更新知识库" | 读取 `readme.md`，对比 `_master_index.md`，对有变化的主题更新对应词条，同步索引 |
| "查询 definePage 用法" | 读取 `_master_index.md` → `wiki/routing/index.md` → `wiki/routing/define-page.md` |
| "知识库中有哪些主题" | 直接读取 `_master_index.md` 返回 |
| "新增词条 XXX" | 按标准格式创建词条文件，更新主题 `index.md` 和 `_master_index.md` |

## 禁止行为

- 不得修改 `src/` 下的任何文件
- 不得删除已有词条，只能标记 `status: deprecated`
- 不得在词条正文中存储敏感信息（Token、密钥等）