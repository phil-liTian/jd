---
name: figma-to-component
description: Use when fetching Figma design data to generate mini-program components. Triggers include "Figma", "figma", "设计稿", "获取数据", "生成组件", or when user provides Figma node IDs or URLs.
---

# Figma to Component

从 Figma 设计稿获取数据并保存为中转文件，用于后续生成小程序组件。

## Overview

**核心原则：所有 Figma 原始数据必须先保存到 `{project}/temp/` 目录作为中转文件。**

中转文件是设计数据的唯一真实来源，支持版本控制和设计追溯。

## ⚠️ 最重要原则：单次请求 + 完整�据缓存（避免 Token 限流）

**Figma API（尤其 Viewer/Starter 席位）有严格的速率限制，一旦触发 429 限流可能需要等待数天。因此：**

1. **一个文件只请求一次**：优先拉取「整份文件」或「所需的最大父节点」，一次性获取完整数据并落盘为 `{project}/temp/完整UI.json`（或 `figma-full-{fileKey}.json`）。
2. **禁止对同一文件反复调用 API**：后续所有组件/节点的数据，都从本地完整缓存中「离线提取」，绝不再次请求 Figma。
3. **先查本地缓存，再决定是否请求**：调用 API 前先检查 `temp/` 是否已有该 fileKey 的完整缓存；已有则直接复用。
4. **需要子节点时从完整缓存里切片**：用脚本从 `完整UI.json` 中按 nodeId 提取子树，生成 `figma-{componentName}-{nodeId}.json`，不发起新请求。

**限流/过期应对：**
- `429 rate limit`：不要重试，改用本地已有的完整缓存；无缓存时提示用户稍后再试或升级席位。
- `403 Token expired`：token 已失效，向用户索要新的有效 token，切勿反复重试消耗配额。

**缓存命中判定：** `temp/` 下存在 `完整UI.json` 且其 `metadata.fileKey` 与目标一致 → 视为命中，直接离线提取。

**请求缓存索引（figma-cache-index.json）：** 每次请求落盘后，都在 `{project}/temp/figma-cache-index.json` 登记一条记录，包含：
- `key`：缓存键，整份文件为 `fileKey`，子节点为 `fileKey#nodeId`
- `url`：来源 Figma URL
- `cachePath`：本地缓存文件地址

请求前用 `get` 按 key 或 url 查询；命中整份文件缓存时子节点也视为命中（可从整份切片），彻底避免对同一 fileKey 的重复请求。

## When to Use

**触发条件：**
- 用户提供 Figma URL 或节点 ID
- 需要从设计稿生成组件代码
- 关键词：`Figma`、`figma`、`设计稿`、`获取数据`、`生成组件`

**When NOT to Use:**
- 用户要修改现有组件（非设计稿转换）
- 用户要查看已保存的中转文件（直接读取即可）

## Workflow

```dot
digraph workflow {
    rankdir=TB;

    "用户提供URL" -> "解析fileKey和nodeId" -> "本地是否已有完整缓存?";
    "本地是否已有完整缓存?" -> "从缓存离线提取节点" [label="是"];
    "本地是否已有完整缓存?" -> "调用Figma MCP拉整份文件" [label="否"];
    "调用Figma MCP拉整份文件" -> "获取成功?";
    "获取成功?" -> "保存完整UI.json" [label="是"];
    "获取成功?" -> "429限流:用缓存/403过期:换token" [label="否"];
    "保存完整UI.json" -> "从缓存离线提取节点";
    "从缓存离线提取节点" -> "生成组件代码?";
    "生成组件代码?" -> "生成组件" [label="是"];
    "生成组件代码?" -> "结束" [label="否"];
}
```

## URL Parsing

从 Figma URL 提取参数：

```
https://www.figma.com/design/{fileKey}/{fileName}?node-id={nodeId}&t={timestamp}
```

**示例：**
```
URL: https://www.figma.com/design/p6lrJW8iNWB5egnM9kKcED/横琴项目?node-id=2072-6383&t=CYhLGwIQuH386yhb-0

提取结果：
- fileKey: p6lrJW8iNWB5egnM9kKcED
- nodeId: 2072-6383
```

## MCP Call & Cache Save

**核心原则：使用脚本保存缓存文件，避免 Figma 原始数据进入对话上下文。**

### 步骤 0：先查本地完整缓存（避免重复请求）

调用 API 前，先用请求缓存索引按 key 或 url 查询：

```bash
node .joycode/skills/figma-to-component/figma-cache-index.js get \
  "{project}/temp/figma-cache-index.json" \
  "{fileKey}#{nodeId}"   # 或直接传 Figma URL
```

- 输出 `HIT` 且缓存文件存在 → 跳过 API，直接进入「步骤 3：离线提取节点」（子节点也可命中整份文件缓存）。
- 输出 `MISS` → 进入步骤 1 拉取。

### 步骤 1：一次性拉取整份文件（仅在无缓存时）

优先拉取整份文件（不带 nodeId），一次落盘，后续不再请求：

```bash
# 通过 REST API 拉整份文件，流式写入，token 只走 argv 不落盘
node .joycode/skills/figma-to-component/fetch-figma.js \
  "{fileKey}" "{FIGMA_TOKEN}" "{project}/temp/完整UI.json"
```

或通过 MCP（同样只调用一次，取最大父节点）：

```javascript
mcp_execute_tool({
  server_name: "Figma",
  tool_name: "get_figma_data",
  arguments: { fileKey: "{fileKey}" }  // 不带 nodeId = 整份文件
})
```

### 步骤 2：保存完整数据（关键！）

**不要用 `write_file` 将 MCP 返回的大 JSON 写入文件**，会导致上下文爆炸。
用脚本/管道直接落盘为 `完整UI.json`：

```bash
echo '<MCP返回的JSON>' | node .joycode/skills/figma-to-component/figma-cache.js \
  "{project}/temp/完整UI.json" "{fileKey}" "root" "full"
```

保存成功后，**立即登记到请求缓存索引**（记录 key / url / cachePath），供下次命中：

```bash
node .joycode/skills/figma-to-component/figma-cache-index.js set \
  "{project}/temp/figma-cache-index.json" \
  "{fileKey}" "root" "{figmaUrl}" "{project}/temp/完整UI.json"
```

### 步骤 3：从完整缓存离线提取节点（不再请求）

后续每个组件都从本地 `完整UI.json` 按 nodeId 切片，生成小缓存文件：

```bash
# 从完整缓存离线提取指定节点子树（无网络请求）
node .joycode/skills/figma-to-component/figma-cache.js \
  "{project}/temp/figma-{componentName}-{nodeId}.json" \
  "{fileKey}" "{nodeId}" "{componentName}"
# 提示：extract 逻辑应优先读取本地 完整UI.json，命中则不发起 API
```

### 脚本输出

脚本执行后会输出摘要信息（不输出原始 JSON）：
```
[figma-cache] 缓存文件已保存: custom/珠光集团/temp/figma-activity-2043-1839.json
[figma-cache] 文件大小: 12.5 KB
[figma-cache] 组件名称: activity
[figma-cache] 设计宽度: 390px
[figma-cache] rpx系数: 1.923
```

### 为什么必须用脚本？

| 方式 | 上下文占用 | 说明 |
|------|-----------|------|
| ❌ write_file | 巨大 | MCP 返回的完整 JSON 进入上下文，再写入文件 |
| ✅ 脚本管道 | 极小 | JSON 通过管道直接写入文件，上下文仅保留摘要 |

## Saving Intermediate Files

**缓存文件保存到 `{project}/temp/` 目录：**

### 文件命名规则
```
figma-{componentName}-{nodeId}.json
```

### JSON 格式（由脚本自动生成）
```json
{
  "metadata": {
    "name": "项目名称",
    "source": "Figma",
    "url": "完整URL",
    "fileKey": "xxx",
    "nodeId": "xxx-xxx",
    "fetchedAt": "2026-05-22T10:30:00Z"
  },
  "nodes": [...],
  "globalVars": {
    "styles": {...},
    "designWidth": 390
  },
  "componentConfig": {
    "targetPath": "组件目标路径",
    "componentName": "组件名称",
    "description": "组件描述",
    "rpxScale": 1.923
  }
}
```

**重要字段说明：**
- `designWidth`: 设计稿宽度（从根节点 dimensions.width 获取）
- `rpxScale`: rpx 换算系数 = 750 / designWidth

**JSON 格式优势：**
- 程序易于解析和处理
- 支持嵌套数据结构
- 可直接用于后续代码生成
- 标准化格式，工具支持广泛

## Component Generation (Optional)

如果用户明确要求生成组件代码：

### 文件结构
```
{project}/extra/components/{componentName}/
  ├── index.wxml
  ├── index.scss
  ├── index.js
  ├── index.json
  └── README.md
```

### 样式转换规则

**尺寸换算（关键）：**
```
设计稿宽度 = 750px → 1:1 直接转换（px → rpx）
设计稿宽度 ≠ 750px → 换算公式：rpx = 尺寸 * 750 / 设计稿宽度
```

**示例：**
```
设计稿宽度 390px：
- Figma 尺寸 12px → 12 * 750 / 390 = 23.08rpx
- Figma 尺寸 48px → 48 * 750 / 390 = 92.31rpx

设计稿宽度 750px：
- Figma 尺寸 12px → 12rpx
- Figma 尺寸 48px → 48rpx
```

**其他样式：**
| Figma | 小程序 |
|-------|--------|
| fontFamily | PingFang SC, -apple-system, sans-serif |
| #HEX | 保持原值 |
| borderRadius | 应用尺寸换算规则 |

### README 必须包含
- Figma 来源（URL、节点ID）
- 设计规格（尺寸、颜色、字体）
- 使用示例

## Common Mistakes

| 错误 | 正确做法 |
|------|----------|
| 用 write_file 保存缓存文件 | 用 figma-cache.js 脚本保存，避免上下文爆炸 |
| 直接生成组件代码 | 先保存中转文件到 temp/ |
| 忽略图片资源 | 记录 imageRef 到中转文件 |
| 过度实现组件逻辑 | 仅生成基础结构，用户可扩展 |
| 每个组件/节点都单独请求 Figma | 整份文件只请求一次，其余节点从本地完整缓存离线提取 |
| 触发 429 后继续重试 | 立即停止重试，改用本地完整缓存 |
| 遇到 403 过期反复重试 | 停止重试，向用户索要新 token，避免消耗有限配额 |

## Rationalization Table

| 借口 | 现实 |
|------|------|
| "用 write_file 更方便" | write_file 让整个 JSON 进入上下文，脚本只输出摘要 |
| "用户没说保存位置" | 默认保存到 `{project}/temp/`，无需用户指定 |
| "先写代码，中转文件后面补" | 中转文件是唯一真实来源，必须在代码之前 |
| "图片下载失败就算了" | 记录 imageRef 到中转文件，后续可手动下载 |
| "组件逻辑要完整" | 用户只要获取数据，不要过度实现 |
| "再请求一次就好了" | Starter 席位配额有限，429 后可能锁数天，务必用缓存 |
| "重试几次 token 也许能恢复" | 403 是 token 已失效，重试无用且浪费配额，直接换新 token |
| "这个子节点缓存里没有" | 完整 UI.json 已含全部子树，从缓存切片而非重新请求 |

## Red Flags - STOP

- 用 write_file 保存 Figma 原始数据（必须用脚本）
- 跳过中转文件直接生成代码
- 保存到非 temp 目录
- 未记录 Figma URL 来源
- 生成用户未要求的功能
- 对同一 fileKey 发起第二次 API 请求（应先查本地缓存）
- 收到 429/403 后继续调用 Figma API 重试

**所有这些意味着：停止并按正确流程重新执行。**

## Real-World Impact

**实际案例：珠光集团切换商场组件**
- Figma 节点：2072-6383
- 中转文件：`custom/珠光集团/temp/figma-switchMall-2072-6383.json`
- 组件路径：`custom/珠光集团/extra/components/switchMall/`
- 结果：设计数据完整保存为 JSON，支持后续更新和追溯

---

→ 遇到 404 / 空缓存 / 设计宽度错 / 阴影被裁等问题：Read `workflows/red-flags.md`