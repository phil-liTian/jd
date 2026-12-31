# 前端纠错与问题排查系统 · 设计规格

**日期**：2026-06-29  
**状态**：待实现

---

## 1. 背景与目标

构建一套前端纠错、问题排查系统，服务于开发者、测试和产品人员。核心价值：开发者将排查经验沉淀为结构化知识库，AI 结合实时接口数据自动匹配诊断，帮助团队快速定位和解决前端问题。

**成功标准**：
- 用户打开页面发现问题 → 点击插件 → 在 30 秒内看到诊断结果
- 知识库命中率随条目积累持续提升
- 开发者可在管理后台独立维护知识条目，无需改代码

---

## 2. 用户与场景

| 用户 | 场景 |
|------|------|
| 开发者 | 使用插件诊断接口问题；在管理后台维护知识库 |
| 测试 / 产品 | 发现页面异常后点击插件，用自然语言描述问题，获取诊断报告 |

---

## 3. 系统架构（方案 B）

```
┌─────────────────────┐    ┌─────────────────────┐
│   Chrome 插件        │    │   Web 管理后台        │
│  （诊断 + 对话）      │    │  （知识库维护）        │
└──────────┬──────────┘    └──────────┬──────────┘
           │                          │
           └──────────┬───────────────┘
                      │ REST API（CORS）
           ┌──────────▼──────────────────────┐
           │         FastAPI 后端              │
           │  ┌──────────┬──────────────────┐ │
           │  │ 分析服务  │  知识库服务        │ │
           │  │          │  (RAG 检索)       │ │
           │  └──────────┴────────┬─────────┘ │
           │       对话服务（SSE）  │           │
           └───────────────────┬──┘           │
                               │              │
              ┌────────────────▼──┐  ┌────────▼──────┐
              │ PostgreSQL+pgvector│  │  Claude API   │
              └───────────────────┘  └───────────────┘
```

**诊断数据来源**：仅来自 Chrome 插件抓取，不接入外部日志平台。

**核心诊断流程**：
1. 用户在页面发现问题，点击插件图标
2. 插件自动抓取当前页面最近网络请求（含 URL、状态码、响应体）
3. 用户可选填文字描述
4. 插件将 `{page_url, description, requests}` 发送至后端
5. 后端对症状描述做向量嵌入，在知识库中检索最相关条目（RAG）
6. 将检索结果 + 请求快照 + 描述一并传给 Claude API
7. 返回结构化诊断报告
8. 插件展示诊断报告，下方附对话入口

---

## 4. 数据模型

### `knowledge_entries` — 知识库条目

| 字段 | 类型 | 说明 |
|------|------|------|
| id | UUID | 主键 |
| symptom | TEXT | 症状描述，如「菜单不展示」|
| cause | TEXT | 根本原因 |
| solution | TEXT | 解决方案步骤 |
| tags | TEXT[] | 分类标签 |
| embedding | VECTOR(1536) | symptom 的向量嵌入，用于 RAG 检索 |
| created_by | VARCHAR | 录入人 |
| created_at | TIMESTAMP | |
| updated_at | TIMESTAMP | |

### `diagnosis_sessions` — 诊断会话

| 字段 | 类型 | 说明 |
|------|------|------|
| id | UUID | 主键 |
| page_url | TEXT | 出问题的页面 URL |
| description | TEXT | 用户的文字描述（可选）|
| requests_snapshot | JSONB | 插件抓取的请求/响应快照 |
| matched_entries | UUID[] | RAG 命中的知识条目 ID |
| diagnosis | JSONB | AI 输出的结构化诊断结果 |
| created_at | TIMESTAMP | |

### `chat_messages` — 对话记录

| 字段 | 类型 | 说明 |
|------|------|------|
| id | UUID | 主键 |
| session_id | UUID | 关联诊断会话 |
| role | ENUM | `user` \| `assistant` |
| content | TEXT | |
| created_at | TIMESTAMP | |

---

## 5. API 设计

所有接口使用 JSON，路径参数统一改用 query 参数。

### 分析服务

```
POST /api/analyze
Body: {
  page_url: string,
  description?: string,
  requests: Array<{
    url: string,
    method: string,
    status: number,
    response_body: object
  }>
}
Response: {
  session_id: string,
  matched_entries: Array<{ id, symptom, cause, solution, tags }>,
  diagnosis: string,
  suggestions: string[]
}
```

### 对话服务

```
POST /api/chat
Body: { session_id: string, message: string }
Response: Server-Sent Events（流式输出）
```

### 知识库服务

```
GET    /api/knowledge          # 列表，?tag=&q=&page=&page_size=
POST   /api/knowledge          # 新增条目
PUT    /api/knowledge?id=      # 编辑条目
DELETE /api/knowledge?id=      # 删除条目
GET    /api/knowledge/tags     # 获取所有标签列表
```

### 诊断历史

```
GET /api/sessions              # 列表，?page=&page_size=
GET /api/sessions?id=          # 单条详情（含对话记录）
```

---

## 6. 界面设计

### Chrome 插件（宽度约 400px）

三个核心状态：

1. **待分析**：展示当前页面最近 10 条请求列表（URL + 状态码）；可选填问题描述；「开始分析」按钮
2. **诊断报告**：展示命中的知识库条目（橙色高亮）+ AI 分析文本 + 建议；底部附对话输入框
3. **对话追问**：多轮对话界面，用户消息右对齐橙色气泡，AI 消息左对齐深色气泡；顶部「← 返回报告」

主题色：橙色 `#ff8c42` / `#ff6b1a`，深色背景 `#1a1a1a`。

### Web 管理后台

**布局**：左侧固定深色侧边栏 + 右侧内容区

**左侧菜单**（无系统设置）：
- 📚 知识库
- 🕐 诊断历史
- 📊 数据统计

**知识库页**：搜索栏 + 标签快捷筛选 + 条目卡片列表（显示命中次数）+ 分页；新增/编辑通过侧边抽屉完成，字段为「症状 / 原因 / 解决方案 / 标签」。

**诊断历史页**：展示所有插件发起的诊断会话记录，可查看详情（请求快照 + 诊断结果 + 对话记录）。

**数据统计页**：知识库命中率、各标签诊断频次、近期活跃情况等。

---

## 7. 技术栈

| 层 | 选型 |
|----|------|
| 后端 | Python 3.12 + FastAPI + Uvicorn |
| 数据校验 | Pydantic v2 |
| 数据库 | PostgreSQL + pgvector |
| ORM | SQLAlchemy（async）|
| 依赖管理 | uv |
| AI | Claude API（claude-sonnet-4-6）|
| 向量嵌入 | Claude Embeddings 或 OpenAI text-embedding-3-small |
| 前端（管理后台）| React 18 + TypeScript + Vite + TailwindCSS 4 + shadcn/ui |
| 数据获取 | React Query 5 |
| 浏览器插件 | Chrome Extension Manifest V3 |

---

## 8. 范围边界

**本期包含**：
- Chrome 插件（抓取、分析、对话）
- FastAPI 后端（分析、知识库、对话、历史四个模块）
- Web 管理后台（知识库 CRUD、诊断历史、数据统计）
- PostgreSQL + pgvector 数据层

**本期不包含**：
- 用户认证 / 权限系统
- 多团队 / 多租户支持
- 外部日志平台接入（Sentry、ELK 等）
- 移动端支持
- 其他浏览器插件（Firefox 等）
