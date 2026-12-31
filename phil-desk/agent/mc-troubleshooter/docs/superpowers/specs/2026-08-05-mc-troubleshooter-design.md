# mc-troubleshooter 设计文档

- **创建日期**：2026-08-05
- **状态**：已通过设计评审，待写实施计划
- **项目名**：mc-troubleshooter（商场排障助手）
- **MVP 范围**：单工具（RAG 检索）的对话型 agent

---

## 1. 项目背景与目标

### 1.1 背景

商场开发和运维在排查线上问题时，常需要查询业务知识（接口位置、调用链路、商场活动/防刷配置等）。这些信息散落在文档和系统中，排查效率低。

本项目构建一个对话型 agent，用户用自然语言描述问题，agent 自主调用工具查询业务知识库，给出排查建议。

### 1.2 MVP 目标用户与场景

- **用户**：商场开发、运维
- **场景一**：开发发现"活动详情异常"，需要知道用的是哪个接口、调用链路是什么
- **场景二**：运维发现"活动防刷功能异常"，需要查询商场活动设置或商场信息

### 1.3 MVP 范围与非目标

**MVP 范围**：
- 对话型 agent（聊天界面）
- 一个工具：`search_knowledge_base`（检索 Dify 知识库）
- 会话历史持久化（MongoDB）
- 流式输出（SSE）

**非目标（后续扩充）**：
- 多工具（接口查询、调用链路、商场信息等——后续按需加）
- 用户认证与审计
- 跨设备会话同步（MVP 用 DB 已支持，但前端不做缓存优化）
- 历史案例检索

---

## 2. 技术栈

### 2.1 后端
- **语言/框架**：Python 3.11+ / FastAPI
- **LLM SDK**：Anthropic Python SDK（通过兼容代理调 glm-5.2）
- **LLM 模型**：glm-5.2
- **RAG**：Dify 知识库 API
- **数据库**：MongoDB（本地 `localhost:27017`，库名 `mc-troubleshooter`）
- **MongoDB 驱动**：Motor（async）
- **SSE**：sse-starlette
- **HTTP 客户端**：httpx

### 2.2 前端
- **框架**：React 18 + TypeScript
- **构建工具**：Vite
- **状态管理**：Zustand
- **样式**：Tailwind CSS
- **Markdown 渲染**：react-markdown
- **HTTP**：axios + 原生 fetch（SSE 流式用）

### 2.3 关键配置（环境变量，存 `.env`，不入库）

```
ANTHROPIC_AUTH_TOKEN=sk-...
ANTHROPIC_BASE_URL=https://codingplan.mallcoo.cn
LLM_MODEL=glm-5.2

DIFY_BASE_URL=http://dify-new-t.mallcoo.cn/v1
DIFY_API_KEY=dataset-...
DIFY_DATASET_ID=fe86e2c1-5773-4d86-a4f7-e2b451c7ddfa

MONGO_URL=mongodb://localhost:27017
MONGO_DB=mc-troubleshooter
```

---

## 3. 总体架构

```
┌─────────────────────────────────────────────────────────┐
│  浏览器（React 前端）                                    │
│  └─ 聊天 UI / 会话列表 / 消息流                          │
└──────────────────────┬──────────────────────────────────┘
                       │ HTTP（REST + SSE 流式）
┌──────────────────────▼──────────────────────────────────┐
│  FastAPI 后端（单进程）                                  │
│  ├─ API 层：/chat（SSE 流式）、/sessions（CRUD）         │
│  ├─ Agent 层：Anthropic SDK tool-use 循环               │
│  │   └─ 模型：glm-5.2（走 ANTHROPIC_BASE_URL 代理）     │
│  ├─ Tools 层：search_knowledge_base                     │
│  │   └─ Dify 知识库 API                                 │
│  └─ DB 层：MongoDB（会话 + 消息历史）                   │
└─────────────────────────────────────────────────────────┘
```

### 3.1 关键架构决策

- **单进程单体**：FastAPI 一个进程跑全部逻辑，MVP 最简
- **SSE 流式**：用 SSE（Server-Sent Events）而非 WebSocket——单向推送够用，FastAPI 原生支持
- **Agent loop 在后端**：前端只管发用户消息 + 渲染流式响应，工具调用循环全在后端
- **会话隔离**：每个会话独立 MongoDB 文档，按 session_id 索引
- **RAG 作为工具**：通过 Anthropic SDK tool use 机制暴露给模型，模型自主决定何时调

---

## 4. 后端模块划分

```
backend/
├── app/
│   ├── __init__.py
│   ├── main.py                 # FastAPI 入口、路由挂载、CORS、生命周期
│   ├── core/
│   │   ├── __init__.py
│   │   ├── config.py           # 配置加载（pydantic-settings，读 .env）
│   │   └── logging.py          # 日志配置
│   ├── api/
│   │   ├── __init__.py
│   │   ├── chat.py             # POST /chat（SSE 流式）
│   │   └── sessions.py         # GET/POST/DELETE /sessions
│   ├── agent/
│   │   ├── __init__.py
│   │   ├── loop.py             # tool-use 循环（核心）
│   │   ├── prompts.py          # system prompt
│   │   └── schemas.py          # 消息/工具定义的 pydantic 模型
│   ├── tools/
│   │   ├── __init__.py
│   │   ├── registry.py         # 工具注册表（名称→callable+schema）
│   │   └── search_knowledge_base.py
│   ├── rag/
│   │   ├── __init__.py
│   │   └── dify_client.py      # Dify 知识库检索 API 封装
│   ├── db/
│   │   ├── __init__.py
│   │   ├── mongo.py            # Motor 客户端单例
│   │   └── session_store.py    # 会话/消息 CRUD
│   └── auth/
│       ├── __init__.py
│       └── middleware.py       # TODO: 认证中间件占位
├── tests/
│   ├── conftest.py
│   ├── unit/
│   └── integration/
├── requirements.txt
├── .env.example
└── .env                        # 实际凭证（gitignore）
```

### 4.1 职责边界

- **api/**：只接 HTTP——校验入参、调 agent/db、流式返回，不含业务逻辑
- **agent/**：只管推理循环——拿历史消息 + 用户输入 → 调模型 → 解析 tool_use → 委托 tools/ 执行 → 结果回灌 → 流式吐 token
- **tools/**：工具实现层——每个工具一个文件，注册到 registry，agent 通过名称调用。MVP 只有一个 `search_knowledge_base`，registry 抽象保留供后续扩充
- **rag/**：Dify 客户端，被 tools/search_knowledge_base.py 调用
- **db/**：用 Motor（async MongoDB 驱动）
- **auth/**：TODO 占位

### 4.2 关键依赖

```
fastapi>=0.115
uvicorn[standard]>=0.30
anthropic>=0.40
motor>=3.5
pydantic-settings>=2.5
httpx>=0.27
sse-starlette>=2.1
pytest>=8.0
pytest-asyncio>=0.23
```

---

## 5. 前端模块划分

```
frontend/
├── src/
│   ├── main.tsx
│   ├── App.tsx                 # 路由 + 全局布局
│   ├── pages/
│   │   └── ChatPage.tsx        # 主聊天页（左侧会话列表 + 右侧对话区）
│   ├── components/
│   │   ├── chat/
│   │   │   ├── ChatWindow.tsx       # 消息流容器
│   │   │   ├── MessageBubble.tsx    # 单条消息（用户/assistant）
│   │   │   ├── ToolCallCard.tsx     # 工具调用展示卡片（折叠/展开）
│   │   │   └── ChatInput.tsx        # 输入框 + 发送
│   │   ├── sidebar/
│   │   │   ├── SessionList.tsx      # 会话列表（新建/切换/删除）
│   │   │   └── SidebarToggle.tsx    # 折叠/展开控制
│   │   └── common/
│   │       └── MarkdownRenderer.tsx # Markdown 渲染
│   ├── hooks/
│   │   ├── useChat.ts          # 管理消息流、SSE 接收、发送
│   │   └── useSessions.ts      # 会话列表 CRUD
│   ├── services/
│   │   ├── api.ts              # axios 实例 + 拦截器
│   │   ├── chatService.ts      # SSE 流式请求封装
│   │   └── sessionService.ts   # 会话 REST API
│   ├── stores/
│   │   └── chatStore.ts        # zustand 状态管理（当前会话、消息列表）
│   ├── types/
│   │   └── chat.ts             # 消息/会话/工具调用 TS 类型
│   └── utils/
│       └── sse.ts              # fetch+ReadableStream SSE 解析封装
├── index.html
├── vite.config.ts
├── tsconfig.json
└── package.json
```

### 5.1 关键决策

- **SSE 实现**：用 `fetch + ReadableStream` 而非 `EventSource`——后者不支持 POST 请求体。手写一个 SSE 解析器（按 `\n\n` 分块）
- **消息流模型**：每条 assistant 消息有 `content`（文本）和 `tool_calls`（工具调用数组）两个字段。tool_calls 渲染成可折叠卡片
- **状态管理**：Zustand 单 store，存 `currentSessionId` + `messages[]` + `sessions[]` + `sidebarCollapsed`。SSE 流式更新 messages 最后一项的 content
- **会话切换**：切换会话时从后端拉历史消息，替换 store
- **侧栏折叠**：左侧栏可折叠为 56px 窄条（会话变首字图标），展开 240px。折叠状态存 localStorage，刷新保持。width 0.2s 过渡动画

### 5.2 前端依赖

```
react@18
react-dom@18
typescript@5
vite@5
@vitejs/plugin-react
zustand@4
axios@1
react-markdown@9
tailwindcss@3
postcss
autoprefixer
```

---

## 6. 数据流（核心交互）

### 6.1 用户发送消息 → 流式响应

```
用户输入 "活动详情异常了，查一下用了哪个接口"
   │
   ▼
[前端] useChat.send(text)
   │  POST /chat  body: { session_id, user_message }
   │  用 fetch + ReadableStream 接 SSE
   ▼
[后端 /chat]
   1. 校验 session_id 存在；若不存在则创建
   2. 从 MongoDB 拉历史消息
   3. 拼成 Anthropic messages 格式
   4. 进入 agent loop（异步生成器，逐 token yield）
   ▼
[agent loop]
   循环：
     a. 调 glm-5.2（走 ANTHROPIC_BASE_URL 代理），带 tools=[search_knowledge_base]
     b. 流式接收模型输出：
        - 文本 token → yield {type: "text", delta}
        - tool_use → 解析工具入参
     c. 若有 tool_use：
        - yield {type: "tool_call", name, input}
        - 调 dify_client.search(input.query)
        - yield {type: "tool_result", result}
        - 把 tool_result 塞回 messages，继续下一轮循环
     d. 若无 tool_use（模型给最终答复）→ break
   ▼
[后端] 全部 yield 的内容用 sse-starlette 推给前端
       每个 yield 一条 SSE event: data: {type, ...}
   ▼
[前端] useChat 逐 chunk 解析：
       - text → 追加到 messages[最后一条].content
       - tool_call → 在 messages[最后一条].tool_calls 加一项
       - tool_result → 更新对应 tool_call 的 result 字段
   ▼
[后端] loop 结束后，把完整 user_message + assistant_message（含 tool_calls）写入 MongoDB
```

### 6.2 数据持久化时序

- **写时机**：一轮对话**完全结束后**才落库（不是流式过程中边吐边写）——避免半截消息因崩溃落库
- **会话创建**：用户点"新建会话"时前端先 `POST /sessions` 拿到 session_id，再发首条消息
- **历史拉取**：切换会话时 `GET /sessions/{id}/messages` 一次性拉全量（MVP 不分页）

### 6.3 错误处理

- **模型 API 超时/报错**：loop 中 catch，yield `{type: "error", message}` 给前端，前端在消息气泡里显示错误提示，不写入 DB
- **Dify API 失败**：工具执行 catch，把错误作为 tool_result 回灌给模型（`is_error: true`），让模型自己决定下一步
- **SSE 连接中断**：前端检测到流提前关闭且未收到 `done` 事件，标记消息为"已中断"，提供"重试"按钮

---

## 7. MongoDB 数据模型

两个集合：`sessions` 和 `messages`。

### 7.1 sessions 集合

```js
{
  _id: ObjectId("..."),
  session_id: "uuid-字符串",          // 业务 ID，前端用这个
  title: "活动详情异常排查",           // 首条用户消息后由后端自动生成（截断前 30 字），可由 PATCH 修改
  created_at: ISODate("..."),
  updated_at: ISODate("..."),         // 每次新增消息时更新
  user_id: null,                      // TODO: 认证后填充
  metadata: {}                        // 预留扩展字段
}
```

**索引**：
- `session_id` 唯一索引
- `updated_at` 降序索引（会话列表按时间排）

### 7.2 messages 集合

```js
{
  _id: ObjectId("..."),
  session_id: "uuid-字符串",          // 关联会话
  role: "user" | "assistant",
  content: "活动详情用的是 X 接口...", // 文本内容
  tool_calls: [                        // 仅 assistant 消息有，可为空数组
    {
      id: "toolu_...",
      name: "search_knowledge_base",
      input: { query: "活动详情 接口" },
      result: "..."                    // 工具返回，流式过程中填充
    }
  ],
  created_at: ISODate("..."),
  error: null                          // 非空表示该消息出错
}
```

**索引**：`session_id` + `created_at` 升序复合索引（拉历史消息按时间正序）

### 7.3 设计说明

- **会话与消息分两个集合**：1:N 关系，消息量可能大，分开存便于分页/清理
- **tool_calls 内嵌在 assistant 消息里**：不单独建集合——工具调用是消息的组成部分，单独查询需求低，内嵌读取一次拿全
- **不存原始 Anthropic 响应**：只存结构化字段，省存储、读出来直接能用
- **soft delete 不做**：MVP 删会话就真删，连 messages 一起删（按 session_id 删）

---

## 8. API 设计

### 8.1 会话管理

```
POST   /api/sessions
  body: { title?: string }
  resp: { session_id, title, created_at }

GET    /api/sessions
  resp: [{ session_id, title, updated_at }, ...]   # 按 updated_at 降序

GET    /api/sessions/{session_id}
  resp: { session_id, title, created_at, updated_at }

DELETE /api/sessions/{session_id}
  resp: 204  # 连带删除该会话所有 messages

PATCH  /api/sessions/{session_id}
  body: { title: string }
  resp: { session_id, title }
```

### 8.2 消息历史

```
GET    /api/sessions/{session_id}/messages
  resp: [{ role, content, tool_calls, created_at }, ...]  # 按 created_at 升序
```

### 8.3 对话（核心，SSE 流式）

```
POST   /api/chat
  body: { session_id: string, user_message: string }
  resp: text/event-stream

  SSE 事件（每行 data: {...}\n\n）：
    data: {"type": "text", "delta": "活动"}
    data: {"type": "text", "delta": "详情"}
    data: {"type": "tool_call", "id": "toolu_xxx", "name": "search_knowledge_base", "input": {"query": "..."}}
    data: {"type": "tool_result", "id": "toolu_xxx", "result": "..."}
    data: {"type": "text", "delta": "根据知识库..."}
    data: {"type": "done"}
    data: {"type": "error", "message": "..."}
```

**说明**：
- `tool_call` 和 `tool_result` 用同一个 `id` 关联（取 Anthropic 返回的 tool_use_id）
- 一个 assistant 回复可以有多次 tool_call（模型多轮推理）
- `done` 事件表示这轮对话正常结束；`error` 表示异常中断
- 后端在 `done`/`error` 后关闭 SSE 连接

### 8.4 健康检查

```
GET    /api/health
  resp: { status: "ok", version: "0.1.0" }
```

---

## 9. Agent Loop 核心逻辑

### 9.1 伪代码

```python
# app/agent/loop.py

async def run_agent_loop(
    session_id: str,
    user_message: str,
    history: list[Message],
) -> AsyncGenerator[StreamEvent, None]:
    """agent 推理循环，逐事件 yield 给 SSE 层。"""

    # 1. 拼初始 messages：system + 历史 + 新用户消息
    messages = build_messages(history, user_message)

    # 2. 工具定义（MVP 只有一个）
    tools = list_tool_schemas()

    rounds = 0
    while rounds < MAX_ROUNDS:  # 防止无限循环
        rounds += 1

        # 3. 调 glm-5.2（流式）
        response = anthropic_client.messages.create(
            model="glm-5.2",
            system=SYSTEM_PROMPT,
            messages=messages,
            tools=tools,
            max_tokens=4096,
            stream=True,
        )

        # 4. 流式接收 + 累积完整 assistant 消息
        accumulated = await consume_stream(response, yield_text=True)
        # consume_stream 边收边 yield {type: "text", delta}
        # 收完后 accumulated 含完整 content + tool_use blocks

        messages.append(accumulated.to_message())

        # 5. 没有 tool_use → 模型给最终答复，结束
        if not accumulated.has_tool_use:
            break

        # 6. 有 tool_use → 执行工具，yield 工具事件，回灌结果
        for tool_use in accumulated.tool_uses:
            yield {"type": "tool_call", "id": tool_use.id, "name": tool_use.name, "input": tool_use.input}

            result = await execute_tool(tool_use.name, tool_use.input)
            # execute_tool 查 registry 调对应实现，catch 异常返回 is_error

            yield {"type": "tool_result", "id": tool_use.id, "result": result.content}

            messages.append({
                "role": "user",
                "content": [{
                    "type": "tool_result",
                    "tool_use_id": tool_use.id,
                    "content": result.content,
                    "is_error": result.is_error,
                }],
            })
        # 继续 while 循环，让模型基于工具结果再推理

    # 7. 循环结束（正常 break 或达到上限）
    if rounds >= MAX_ROUNDS and accumulated.has_tool_use:
        yield {"type": "error", "message": "达到最大推理轮数"}

    yield {"type": "done"}
```

### 9.2 关键设计点

**System Prompt**（`prompts.py`）：
```
你是商场排障助手，帮助开发和运维排查问题。
- 用户描述问题时，先用 search_knowledge_base 工具检索业务知识库，确认接口位置、调用关系、配置项等
- 基于检索结果给出排查建议
- 不要编造，找不到就明确说"知识库中未找到"
```

**MAX_ROUNDS = 5**：MVP 限制最多 5 轮工具调用，防止模型陷入无限检索循环。一般 1-2 轮就够

**流式 token 直接透传**：模型输出的文本 token 不在后端缓冲，直接 yield 给前端——用户看到逐字输出

**工具结果不流式**：Dify 检索结果一次性返回，作为完整 `tool_result` 事件 yield。前端用 `tool_call` 的 id 关联，从"调用中"状态切到"已完成"

**累积消息用于回灌**：每轮模型流式输出同时累积成完整 message（含 tool_use blocks），下一轮作为历史回灌给模型——Anthropic SDK 的标准 tool use 模式

---

## 10. 工具实现与 RAG 客户端

### 10.1 search_knowledge_base 工具

```python
# app/tools/search_knowledge_base.py

SCHEMA = {
    "name": "search_knowledge_base",
    "description": "检索商场排障业务知识库。当用户问到接口位置、调用链路、商场活动/防刷配置等问题时调用。",
    "input_schema": {
        "type": "object",
        "properties": {
            "query": {
                "type": "string",
                "description": "检索关键词或问题描述",
            }
        },
        "required": ["query"],
    },
}

async def execute(query: str) -> ToolResult:
    """调用 Dify 知识库检索。"""
    try:
        chunks = await dify_client.search(query, top_k=5)
        if not chunks:
            return ToolResult(content="未检索到相关内容", is_error=False)

        content = format_chunks(chunks)
        return ToolResult(content=content, is_error=False)
    except Exception as e:
        return ToolResult(content=f"知识库检索失败: {e}", is_error=True)
```

### 10.2 Dify 客户端

```python
# app/rag/dify_client.py

class DifyClient:
    def __init__(self, base_url: str, api_key: str, dataset_id: str):
        self.base_url = base_url           # http://dify-new-t.mallcoo.cn/v1
        self.api_key = api_key             # dataset-...
        self.dataset_id = dataset_id       # fe86e2c1-5773-4d86-a4f7-e2b451c7ddfa
        self.client = httpx.AsyncClient(timeout=10.0)

    async def search(self, query: str, top_k: int = 5) -> list[Chunk]:
        """检索知识库，返回 top_k 相关切片。"""
        # POST {base_url}/datasets/{dataset_id}/retrieve
        # body: { query, retrieve_strategy, top_k }
        # header: Authorization: Bearer {api_key}
        ...
        return [Chunk(text=c.text, score=c.score, metadata=c.metadata) for c in raw]
```

### 10.3 结果格式化

`format_chunks` 把检索到的切片拼成模型易消化的文本：

```
【检索结果 1】(score: 0.89)
活动详情页对应的接口是 /api/v1/activity/{id}/detail，调用链路：
  H5 → 网关 → activity-service → activity-detail

【检索结果 2】(score: 0.72)
活动防刷配置位于 mall-service 的 activity_config 表...

【检索结果 3】(score: 0.65)
...
```

### 10.4 工具注册表

```python
# app/tools/registry.py

TOOL_REGISTRY = {
    "search_knowledge_base": ToolDef(schema=SCHEMA, execute=execute),
}

async def get_tool_def(name: str) -> ToolDef | None:
    return TOOL_REGISTRY.get(name)

def list_tool_schemas() -> list[dict]:
    """供 agent loop 拼 tools 参数。"""
    return [t.schema for t in TOOL_REGISTRY.values()]
```

### 10.5 关键点

- **`is_error` 回灌**：Dify 失败时不抛异常，把错误信息作为 tool_result 返回给模型（`is_error: true`），让模型决定下一步
- **超时 10s**：Dify API 调用设 10s 超时，避免 agent loop 卡死
- **score 阈值不做**：MVP 不卡 score，所有 top_k 结果都给模型
- **重试不在工具层做**：Dify 偶发失败，模型若认为必要会自己再调一次工具

---

## 11. 测试策略

MVP 阶段测试从简，重点测核心链路。

### 11.1 后端测试

```
tests/
├── unit/
│   ├── test_agent_loop.py      # agent loop 逻辑（mock Anthropic 客户端）
│   ├── test_dify_client.py     # Dify 客户端（mock httpx）
│   └── test_session_store.py   # MongoDB CRUD（用测试库）
├── integration/
│   └── test_chat_api.py        # /chat 端到端（mock 模型 + Dify，验 SSE 流）
└── conftest.py                 # fixtures：测试 DB、mock 客户端
```

**优先级**：
1. **必测**：`test_dify_client`——验 URL/header/body 拼装正确，错误处理
2. **必测**：`test_agent_loop`——验 tool_use 触发工具、tool_result 回灌、多轮循环、MAX_ROUNDS 截断
3. **选测**：`test_chat_api`——端到端跑通 SSE 流

**不测**：`main.py`、`config.py` 等纯装配代码；API 层 CRUD 薄逻辑

### 11.2 前端测试

MVP 阶段**不写单测**——靠手动验证。

**唯一要测的**：`utils/sse.ts` 的 SSE 解析器——纯函数，易测，且错了整个聊天就废了。

### 11.3 手动验收清单

- [ ] 新建会话 → 发"活动详情用的是哪个接口" → 看到模型调 search_knowledge_base → 流式输出结论
- [ ] 切换会话 → 历史消息正确加载
- [ ] 删除会话 → 列表更新 + DB 中消息也删
- [ ] 模型 API 报错时 → 前端显示错误提示，不崩
- [ ] Dify 报错时 → 模型收到 is_error，回复用户"检索失败"
- [ ] 关闭浏览器重开 → 会话列表和历史还在

---

## 12. 项目目录与开发顺序

### 12.1 完整目录结构

```
mc-troubleshooter/
├── backend/
│   ├── app/
│   │   ├── __init__.py
│   │   ├── main.py
│   │   ├── core/
│   │   │   ├── __init__.py
│   │   │   ├── config.py
│   │   │   └── logging.py
│   │   ├── api/
│   │   │   ├── __init__.py
│   │   │   ├── chat.py
│   │   │   └── sessions.py
│   │   ├── agent/
│   │   │   ├── __init__.py
│   │   │   ├── loop.py
│   │   │   ├── prompts.py
│   │   │   └── schemas.py
│   │   ├── tools/
│   │   │   ├── __init__.py
│   │   │   ├── registry.py
│   │   │   └── search_knowledge_base.py
│   │   ├── rag/
│   │   │   ├── __init__.py
│   │   │   └── dify_client.py
│   │   ├── db/
│   │   │   ├── __init__.py
│   │   │   ├── mongo.py
│   │   │   └── session_store.py
│   │   └── auth/
│   │       ├── __init__.py
│   │       └── middleware.py       # TODO 占位
│   ├── tests/
│   │   ├── conftest.py
│   │   ├── unit/
│   │   └── integration/
│   ├── requirements.txt
│   ├── .env.example
│   ├── .env                         # gitignore
│   └── .gitignore
├── frontend/
│   ├── src/
│   │   ├── main.tsx
│   │   ├── App.tsx
│   │   ├── pages/
│   │   ├── components/
│   │   │   ├── chat/
│   │   │   ├── sidebar/
│   │   │   └── common/
│   │   ├── hooks/
│   │   ├── services/
│   │   ├── stores/
│   │   ├── types/
│   │   └── utils/
│   ├── index.html
│   ├── vite.config.ts
│   ├── tsconfig.json
│   ├── package.json
│   └── .gitignore
├── docs/
│   └── superpowers/
│       └── specs/
│           └── 2026-08-05-mc-troubleshooter-design.md
├── .gitignore
└── README.md
```

### 12.2 开发顺序（MVP）

按依赖自底向上，每步可独立验证：

1. **项目骨架**：建目录、初始化 git、写根 `.gitignore`、`README.md`
2. **后端基础**：`requirements.txt`、`config.py`、`main.py`、`/api/health` 跑通
3. **DB 层**：`mongo.py` + `session_store.py`，手动测会话 CRUD
4. **RAG 层**：`dify_client.py`，手动调一次检索验通
5. **工具层**：`search_knowledge_base.py` + `registry.py`
6. **Agent 层**：`loop.py` + `prompts.py`，单元测试（mock 模型）
7. **API 层**：`/chat` SSE + `/sessions` CRUD
8. **后端联调**：用 curl 或 Postman 验完整 SSE 流
9. **前端骨架**：Vite + React + Tailwind + Zustand 装好
10. **前端实现**：`services` → `hooks` → `components` → `pages`
11. **端到端验收**：按 11.3 清单过一遍

---

## 13. 后续扩充方向（非 MVP）

- **多工具**：接口查询、调用链路查询、商场信息查询等
- **认证**：账号密码登录，记录"谁在排查什么"
- **审计**：操作日志、工具调用历史
- **跨设备同步**：前端缓存 + DB source of truth
- **历史案例检索**：把过往排查记录做成第二个 RAG 知识库
- **会话标题自动生成**：首条消息后让模型自动生成标题
- **消息分页**：单会话消息量大时分页加载
