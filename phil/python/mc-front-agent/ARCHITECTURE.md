# 项目架构设计

> mc-front-agent：前端问题诊断 Agent（Level 1 ReAct）。
> 浏览器插件抓取页面请求 → 后端 Agent 循环按需补抓 console / 网络 / DOM、重放请求 → 前端管理台展示与对话追问。

## 一、整体架构

```
┌───────────────┐     请求快照 + 工具回执     ┌────────────────┐   HTTP/SSE    ┌──────────────┐
│ Chrome 插件   │ ◀───────────────────────▶  │   后端 API     │ ◀──────────▶  │  管理台前端  │
│ (extension/)  │     SSE __TOOL_CALL__      │ (backend/)     │               │ (frontend/)  │
└───────────────┘                            └────────────────┘               └──────────────┘
                                                    │   ▲
                                    ┌───────────────┘   └───────────────┐
                                    ▼                                    ▼
                             ┌──────────────┐                    ┌──────────────┐
                             │ PostgreSQL   │                    │   GLM LLM    │
                             │ + pgvector   │                    │ (tools API)  │
                             └──────────────┘                    └──────────────┘
                                    │
                                    │ 同步写库 + 异步写 Qdrant
                                    ▼
                           ┌──────────────────┐         ┌──────────────────┐
                           │  Qdrant (本地)   │ ◀─────▶ │  Ollama 嵌入服务 │
                           │  文档/知识库向量  │         │  bge-m3 (1024维) │
                           └──────────────────┘         └──────────────────┘
                                                                  │
                                                                  ▼
                                                         ┌──────────────────┐
                                                         │ bge-reranker-v2  │
                                                         │ (可选，失败回退) │
                                                         └──────────────────┘
```

三端职责：

| 端 | 角色 | 关键能力 |
|---|---|---|
| 插件 | 数据采集器 + 工具执行端 | 注入 content script 拦截 XHR/fetch；hook console.error/warn；接收 `__TOOL_CALL__` SSE 事件，执行 capture_console / capture_network / read_dom 后 POST `/api/tool_result` 回传 |
| 后端 | Agent 循环 + 知识库 + 文档库 + 鉴权 | FastAPI 提供 analyze / chat / tool_result / knowledge / documents / sessions / auth 路由；agent_service 跑 LLM tool-calling 循环，经 tool_bridge 与插件异步通信 |
| 前端 | 管理台 | 登录后浏览知识库、上传/编辑文档、查看历史会话、看统计；`/chat` 页无需登录即可对话 |

## 二、后端分层

```
backend/
├── main.py                  # FastAPI app + CORS + 路由聚合 + 启动建表 + Qdrant 初始化
├── routers/                 # HTTP 入口，只做参数校验与转发
│   ├── analyze.py           # POST /api/analyze              SSE 诊断流（agent_service + asyncio.Queue 合并文本/工具事件）
│   ├── chat.py              # POST /api/chat                 SSE 流式追问（同上结构）
│   ├── tool_result.py       # POST /api/tool_result          插件回传工具结果，解析 tool_bridge 中等待的 Future
│   ├── knowledge.py         # CRUD /api/knowledge            知识库条目
│   ├── documents.py         # CRUD /api/documents            文档上传/编辑/删除
│   ├── sessions.py          # GET/POST/DELETE /api/sessions  历史会话
│   └── auth.py              # POST /auth/login, GET /auth/me
├── services/                # 业务逻辑层
│   ├── agent_service.py     # Agent 主循环：run_agent_analyze / run_agent_chat，MAX_ROUNDS=3，统一 yield (kind, payload)
│   ├── analysis_service.py  # 薄封装：stream_analyze 委托 agent_service.run_agent_analyze
│   ├── chat_service.py      # 薄封装：stream_chat 委托 agent_service.run_agent_chat
│   ├── tool_bridge.py       # 插件 ↔ agent 桥接：(session_id, call_id) → Future，30s 超时 + retry once
│   ├── tools/               # 工具池
│   │   ├── __init__.py      # TOOL_SPECS 注册表 + REMOTE_TOOLS / LOCAL_TOOLS 分组
│   │   ├── capture_console.py   # SCHEMA only（执行在插件）
│   │   ├── capture_network.py   # SCHEMA only（执行在插件）
│   │   ├── read_dom.py          # SCHEMA only（执行在插件）
│   │   └── replay_request.py    # 含 ToolContext + run()（本地执行：URL/method 校验、8KB body 截断、30s 超时）
│   ├── rag.py               # 入口：调 embedding + qdrant 检索知识库
│   ├── document_service.py  # 文档解析（PDF/DOCX/MD/TXT）、Markdown 结构化切分、整文档回填
│   ├── qdrant_service.py    # Qdrant 客户端：两个 collection、upsert/search/rebuild
│   ├── embedding.py         # 调 Ollama /api/embeddings 生成 1024 维向量
│   ├── reranker.py          # 调 Ollama /api/generate 打分（bge-reranker-v2-m3），失败回退向量分数
│   ├── knowledge_service.py # 知识库 CRUD + embedding + qdrant 同步
│   └── auth_service.py      # 用户认证
├── models/                  # Pydantic 请求/响应模型（按路由拆分）
│   └── tool.py              # ToolResultRequest：{session_id, call_id, result}
├── core/                    # 跨切面：JWT 工具、依赖注入（get_current_user / require_roles）
├── db/                      # SQLAlchemy 异步引擎 + ORM 模型
│   ├── engine.py            # create_async_engine + AsyncSessionLocal + create_tables
│   └── models.py            # KnowledgeEntry / DiagnosisSession / ChatMessage / ToolCall / User / Document / DocumentChunk
├── scripts/                 # 独立运行脚本
│   ├── init_db.py / schema.sql / init_users.sql
│   ├── rebuild_doc_index.py # 重新切分并嵌入所有文档
│   ├── rechunk_via_api.py   # 通过 HTTP 接口重切文档
│   ├── gen_password_hash.py
│   └── test_glm_tools.py    # Spike：验证 GLM tools API 稳定性
├── qdrant_data/             # Qdrant 本地存储（启动时自动建）
└── .env / .env.example
```

### 路由 → 服务 → 数据 三层约定

- 路由层只做参数校验、依赖注入、调用转发，不含业务逻辑。
- 服务层封装 Agent 循环、tool_bridge、RAG 检索、Qdrant 写入、ORM 写入；服务函数接收 `AsyncSession` 作为参数，不自行创建 session。
- ORM 模型集中在 `db/models.py`，Pydantic 模型集中在 `models/*.py`，二者不混用。
- 向量数据**双写**：PostgreSQL 存原始内容（`embedding` 字段），Qdrant 存向量 + payload；查询只走 Qdrant。

## 三、数据模型

```
KnowledgeEntry          DiagnosisSession         ChatMessage           User
─────────────           ────────────────         ───────────           ────
id (UUID)               id (UUID)                id (UUID)             id (UUID)
symptom                 page_url                 session_id (FK)       username (uniq)
cause                   description              role (user/assistant) password_hash
solution                requests_snapshot (JSON) content               role (admin/editor/viewer)
tags (text[])           matched_entries (text[]) created_at            is_active
embedding (vector 1024) diagnosis (JSON)                               last_login_at
created_by              created_at                                     ...
created_at              └── messages ──────────▶ messages
updated_at              └── tool_calls ────────▶ tool_calls

ToolCall                Document                DocumentChunk
─────────────           ─────────────           ─────────────
id (UUID)               id (UUID)               id (UUID)
session_id (FK)         filename                doc_id (FK, CASCADE)
seq (int)               mime                    seq
call_id (text)          chunk_count             content
tool_name (text)        status                  embedding (vector 1024)
args (JSON)             error (nullable)
result (JSON)           created_at              └── document ──────────▶ Document
status (ok/error/timeout)
duration_ms (int?)
error (text?)
created_at
```

- 所有 `embedding` 字段统一为 `Vector(1024)`，对应 `bge-m3` 输出维度。
- `KnowledgeEntry.embedding` 与 `DocumentChunk.embedding` 当前**未被查询使用**（查询走 Qdrant），仅作为 PG 侧冗余备份；Qdrant 重建依赖 PG 中的原始 `content`/`symptom`/`cause` 文本。
- `DiagnosisSession` 与 `ChatMessage` 一对多，关系按 `created_at` 排序。
- `DiagnosisSession` 与 `ToolCall` 一对多，按 `seq` 排序；每次 agent 循环调用工具都会留一条记录，便于复盘 LLM 决策链。
- `requests_snapshot` / `diagnosis` / `args` / `result` 用 JSON 列存储，避免频繁迁移。
- `Document` 与 `DocumentChunk` 一对多，`ondelete=CASCADE`，删文档时 chunk 自动级联删除。

## 四、Agent 主流程（POST /api/analyze，SSE）

```
插件 → analyze 请求 (page_url, requests[], description?)
  │
  ▼
analysis_service.stream_analyze
  └── 委托 agent_service.run_agent_analyze
       │
       ▼
  _loop(rounds=1..MAX_ROUNDS=3):
    ├── 1. 构造 system prompt（含工具描述）+ user prompt（含 requests 快照）
    ├── 2. AsyncOpenAI chat.completions.create(tools=TOOL_SPECS, stream=True)
    │       逐 chunk 累积 tool_calls 或 yield 文本 delta
    ├── 3. 若 LLM 没有调用工具 → 流结束，循环退出
    ├── 4. 若 LLM 调用了工具：
    │       ├── 本地工具 (replay_request) → tools.run_local()，同步拿结果
    │       └── 远程工具 (capture_console/network/read_dom)
    │             ├── tool_bridge.call_plugin(session_id, call_id, tool, args)
    │             │     - yield `__TOOL_CALL__{...}` SSE 事件（前端/插件订阅）
    │             │     - await Future，30s 超时 → retry once（新 call_id = f"{old}_retry"）
    │             │     - 仍超时 → 返回 {status: error, error: timeout}
    │             ├── 插件收到 __TOOL_CALL__ → 执行 → POST /api/tool_result
    │             ├── /api/tool_result 路由 → tool_bridge.submit_tool_result() → set Future result
    │             └── yield `__TOOL_RESULT__{...}` SSE 事件
    ├── 5. 把工具结果作为 tool message 拼回 messages，进入下一轮
    └── 6. 持久化：DiagnosisSession 先建（pending），每轮工具调用 _persist_tool_call 写 ToolCall 表
  │
  ▼
路由层 _merged_stream：asyncio.Queue 合并文本 delta 与工具事件，统一 SSE 输出
  │
  ▼
末尾 yield `__SOURCES__<json>`（如有 RAG 命中）+ `[DONE]`
```

SSE 事件协议（统一前缀，前端按前缀分流）：
- `data: <delta>` — 文本增量
- `data: __TOOL_CALL__<json>` — 工具调用开始（call_id, tool_name, args, retry）
- `data: __TOOL_RESULT__<json>` — 工具调用结束（call_id, status, result, duration_ms, error）
- `data: __SOURCES__<json>` — 引用列表（诊断模式可选）
- `data: __ERROR__<json>` — 流错误
- `data: [DONE]` — 结束

## 五、对话追问流程（POST /api/chat，SSE）

```
前端 → POST /api/chat { session_id, message }
  │
  ▼
chat_service.stream_chat
  └── 委托 agent_service.run_agent_chat
       │
       ▼
  _loop（同 analyze，区别只在 system prompt + 初始 messages）：
    ├── 1. 载入 DiagnosisSession + 历史 ChatMessage
    ├── 2. 先写 user 消息（commit）
    ├── 3. _retrieve(message)：向量检索知识库 + 文档 → rerank → top 3
    ├── 4. 构造 prompt：
    │       - CHAT_SYSTEM_PROMPT（有诊断上下文时追加诊断结果作为背景 HumanMessage）
    │       - 追加【知识库相关经验】+ 【上传文档参考】
    │       - 文档命中总长 ≤ 8000 字时回填整篇原文，否则只回填 chunk
    ├── 5. _loop 同 analyze：LLM 可调 capture_console / replay_request 等工具继续诊断
    └── 6. 流结束后落库 assistant ChatMessage
  │
  ▼
末尾 yield `__SOURCES__<json>` + `[DONE]`
```

注：analyze 与 chat 共享同一个 `_loop` 实现，差异只在 system prompt 和是否先建 DiagnosisSession。

## 六、RAG 检索现状

- **Embedding**：`services/embedding.py` 调用本地 Ollama `/api/embeddings`，模型 `bge-m3`，输出 1024 维；并发限制 8。
- **向量库**：Qdrant 本地文件模式（`QDRANT_PATH` 默认 `./qdrant_data`），两个 collection：
  - `document_chunks` — 文档 chunk，payload 含 `content / doc_id / filename / seq`
  - `knowledge_entries` — 知识库条目，payload 含 `symptom / cause / solution / tags`
- **检索**：`services/rag.py` 的 `search_knowledge()` 已切到向量检索；`chat_service._retrieve()` 同时检索两个 collection。
- **Reranker**：`services/reranker.py` 调 Ollama `/api/generate`（`bge-reranker-v2-m3`）打分；当前 ollama 不支持该模型时回退到向量分数排序，`rerank_score` 字段为 0.0。
- **重建**：`main.py` 启动时调 `qdrant_service.rebuild_from_postgres()`，仅当对应 collection 为空时从 PG 拉全量数据重新嵌入并 upsert。
- **文档切分**：`document_service.chunk_text()` 按 Markdown 标题层级切分，围栏代码块整体不切，单 chunk 默认 500 字 / overlap 50。

## 七、前端架构

```
frontend/src/
├── App.tsx              # 路由：/login, /chat 公开；/ 与子路由受保护
├── components/          # Layout / Sidebar / ProtectedRoute / Pagination / TagBadge + ui/
├── features/            # 按功能拆分
│   ├── auth/            # LoginPage
│   ├── knowledge/       # 知识库 CRUD + 文档管理（DocumentList / DocumentCard / DocumentDrawer）
│   ├── sessions/        # 历史会话浏览
│   ├── stats/           # 统计页
│   └── chat/            # ChatPage + ChatInput + ChatMessageList + ChatSidebar + useStreamChat
├── api/                 # 接口请求函数与类型（auth/chat/knowledge/sessions/documents/types）
├── lib/                 # apiFetch 封装（带 JWT）、auth token、utils
└── assets/
```

约定：
- `lib/api.ts` 的 `apiFetch` 自动注入 `Authorization: Bearer`；`BASE_URL` 由 `VITE_API_URL` 控制，默认 `http://localhost:8000`。
- 数据获取用 React Query 5 的 `queryFn`，封装在 `api/` 下；不用 `useEffect + fetch`。
- 路由用 `react-router-dom` v6，`ProtectedRoute` 校验 JWT 后再渲染 `Layout` 子路由。
- 流式对话由 `features/chat/useStreamChat.ts` 处理 SSE 解析与中断；`api/chat.ts` 的 `consumeSSE` 统一识别 `__TOOL_CALL__` / `__TOOL_RESULT__` / `__SOURCES__` / `__ERROR__` / `[DONE]` 前缀。
- `ChatMessageList.tsx` 渲染工具调用卡片（折叠/展开参数与结果）和引用来源卡片。
- UI 组件基于 shadcn/ui + TailwindCSS 4。
- 类型集中在 `api/types.ts`，包含 `Citation`、`ToolCall`、`ToolResult`、`StreamError`、`DocumentOut / DocumentDetail` 等。

## 八、插件架构

```
extension/src/
├── background/
│   ├── background.ts        # MV3 Service Worker：消息总线
│   │                          - REQUEST_CAPTURED: 写 chrome.storage.local（保留最近 20 条）
│   │                          - TOOL_CALL: 转发到 tool_executor.handleToolCall
│   │                          - CONSOLE_ENTRY: 写 console 缓冲（每 tab 200 条）
│   │                          - chrome.tabs.onRemoved: 清理 console 缓冲
│   └── tool_executor.ts     # 工具执行端
│                              - handleToolCall: 执行工具 → POST /api/tool_result 回传
│                              - captureConsole: 读 in-memory 缓冲
│                              - captureNetwork: 读 chrome.storage.local
│                              - readDom: chrome.scripting.executeScript 注入页面读取
├── content/
│   ├── content-main.ts      # 注入页面主世界，劫持 XHR.open/send 与 fetch
│   ├── content.ts           # 监听 __mc_request 自定义事件，转发给 background
│   └── console-capture.ts   # hook console.error/warn，发 CONSOLE_ENTRY 给 background
├── popup/                   # Popup UI（React + Vite）
│   └── Popup.tsx            # 四态：idle/loading/done/chat；loading 态展示工具调用 timeline
├── lib/api.ts               # 与后端通信：streamAnalyze / streamChat / submitToolResult / consumeSSE
└── test/
```

数据流：
```
页面 XHR/fetch
  → content-main.ts 劫持，构造 {url, method, status, response_body}
  → window.dispatchEvent('__mc_request')
  → content.ts 转发 chrome.runtime.sendMessage('REQUEST_CAPTURED')
  → background.ts 写入 chrome.storage.local[`tab_<tabId>`]（最多 20 条）
  → popup 读取 storage，调 /api/analyze（SSE）
  → 后端 agent 循环调工具时通过 SSE 推 __TOOL_CALL__
  → popup 收到 __TOOL_CALL__ → 转发到 background → tool_executor 执行
  → tool_executor POST /api/tool_result → 后端 tool_bridge 解析 Future → 下一轮 LLM
  → 后端 __TOOL_RESULT__ → popup timeline 更新状态（⏳ → ✓/✗）
```

Popup 状态机：`idle`（请求列表 + 描述框）→ `loading`（流式渲染 + 工具 timeline）→ `done`（诊断报告）→ `chat`（流式追问）。

## 九、Agent 工具协议

工具池分两组：

| 工具 | 类型 | 执行端 | 用途 |
|---|---|---|---|
| `capture_console` | remote | 插件 | 抓取页面 console.error/warn（含 JS 错误堆栈） |
| `capture_network` | remote | 插件 | 补抓某 URL 的请求详情（headers、body、响应） |
| `read_dom` | remote | 插件 | 读取页面 DOM 选择器命中的元素结构 |
| `replay_request` | local | 后端 | 重放原始快照里的请求，验证后端响应（URL/method 必须与快照一致） |

桥接流程（remote 工具）：
```
agent_service._loop
  └── tool_bridge.call_plugin(session_id, call_id, tool, args, on_event)
        ├── yield __TOOL_CALL__{call_id, tool_name, args, retry}
        ├── _PENDING[(session_id, call_id)] = Future
        ├── await Future (timeout=30s)
        │     失败 → 用 f"{call_id}_retry" 重试一次
        │     仍失败 → 返回 {status: error, error: timeout}
        └── yield __TOOL_RESULT__{call_id, status, result, duration_ms, error}

插件 / 前端
  └── POST /api/tool_result {session_id, call_id, result}
        └── routers/tool_result.py
              └── tool_bridge.submit_tool_result() → set Future result
              无匹配 Future → 409 Conflict
```

约束：
- `replay_request` 强制 URL + method 必须在原始 `requests_snapshot` 里，防止 LLM 把后端当代理打。
- 响应 body 截断 8KB，避免大响应打爆 LLM 上下文。
- `MAX_ROUNDS = 3`：循环最多 3 轮，防止 LLM 无限调工具。
- 工具结果统一以 `{status: ok|error, result?, error?, duration_ms?}` 结构返回。

## 十、鉴权

- `/auth/login`：校验用户名密码（bcrypt），签发 JWT（HS256，默认 24h）。
- `core/deps.get_current_user`：解析 `Authorization: Bearer`，返回 `User`。
- `core/deps.require_roles(*roles)`：返回依赖，校验角色，不匹配 403。
- `/auth/me`：返回当前用户信息。
- 前端 `ProtectedRoute` 检查本地 token，无则重定向 `/login`；`apiFetch` 自动带 token。
- **未挂 `Depends(get_current_user)` 的接口**：`/api/analyze`、`/api/chat`、`/api/tool_result`、`/api/knowledge`、`/api/documents`、`/api/sessions`，插件与 `/chat` 页可直接访问；如需收敛需手动挂依赖。

## 十一、技术栈速查

| 层 | 选型 |
|---|---|
| 后端 | Python 3.12+ / FastAPI / SQLAlchemy 2 (async) / asyncpg / pgvector / Pydantic v2 / uv |
| 数据库 | PostgreSQL + pgvector（embedding 列冗余备份） |
| 向量库 | Qdrant（本地文件模式，两个 collection） |
| LLM | GLM-5.2（OpenAI 兼容 SDK + tools API） |
| 嵌入 | Ollama `bge-m3`（1024 维，本地 HTTP 服务） |
| Reranker | Ollama `bge-reranker-v2-m3`（可选，失败回退向量分数） |
| 前端 | React 18 / TypeScript (strict) / Vite / TailwindCSS 4 / shadcn/ui / React Query 5 / react-router-dom v6 |
| 插件 | Chrome MV3 / TypeScript / Vite 多入口 |
| 认证 | JWT (PyJWT) + bcrypt |

## 十二、关键约定与缺口

### 约定

- **向量双写**：写入 PG 时同步生成 embedding 并 upsert 到 Qdrant；查询只走 Qdrant。
- **Qdrant 启动自愈**：`main.py` 启动时若 collection 为空，自动从 PG 全量重建。
- **SSE 协议**：`data: <delta>` / `data: __TOOL_CALL__<json>` / `data: __TOOL_RESULT__<json>` / `data: __SOURCES__<json>` / `data: __ERROR__<json>` / `data: [DONE]`，前端按前缀分流。
- **Agent 循环**：`MAX_ROUNDS=3`，本地工具同步执行，远程工具走 tool_bridge 30s 超时 + 1 次重试。
- **工具调用持久化**：每次工具调用写 `ToolCall` 表（含 args/result/status/duration_ms），便于复盘 LLM 决策链。
- **文档切分**：Markdown 优先按标题层级，围栏代码块整体保留，普通文本 500 字 + 50 overlap。
- **整文档回填阈值**：`WHOLE_DOC_CHAR_LIMIT = 8000`，命中文档总长不超过此值时直接回填整篇原文。

### 缺口

- **CORS** `allow_origins=["*"]`，生产需替换为具体域名。
- **插件 BASE_URL** 仍硬编码 `localhost:8000`，`lib/api.ts` 未支持环境变量；`manifest.json` 的 `host_permissions` 同样写死。
- **未鉴权接口**：`/api/analyze`、`/api/chat`、`/api/tool_result`、`/api/knowledge`、`/api/documents`、`/api/sessions`，部署形态决定是否补 `Depends(get_current_user)`。
- **Reranker 不可用**：当前 ollama 不支持 `bge-reranker-v2-m3`，rerank 实际回退到向量分数排序；`rerank_score` 恒为 0.0。
- **PG embedding 字段冗余**：`KnowledgeEntry.embedding` / `DocumentChunk.embedding` 当前未被查询使用，仅作为备份；如确认不再需要可考虑移除以简化模型。
- **`sessions.py` 缺 `response_model`**：列表/详情接口未声明 response_model，前端类型推导与 OpenAPI 文档不完整。
- **无 Alembic 迁移**：schema 变更靠 `create_tables()` 覆盖，生产数据有被破坏风险。
- **无 Dockerfile / CI**：本地环境依赖 PostgreSQL + pgvector + Ollama，需手动搭建。
- **Agent 工具池仍偏小**：当前 4 个工具，`replay_request` 是唯一的本地工具；如要扩到 Level 2（query_backend_logs / search_documents 等），考虑引入 LangGraph 替代手写 `_loop`。
