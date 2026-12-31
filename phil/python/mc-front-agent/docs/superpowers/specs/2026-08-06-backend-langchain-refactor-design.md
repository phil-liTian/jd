# Backend LangChain 重构设计

> 日期：2026-08-06
> 范围：`backend/` 目录
> 目标：用 LangGraph + langchain-openai 重写 agent loop，并删除闲置的本地向量存储 / 文档切片 / 知识库模块

## 背景与动机

当前 `backend/services/agent_service.py` 用 `openai` SDK 手写了 agent 工具调用循环（`_loop` 函数）：while 循环最多 3 轮，每轮同步调一次 LLM，处理 tool_calls，落库 ToolCall，超过轮数后用 `stream=True` 拿最终答案。

这套手写循环存在几个问题：

1. **状态隐式**：`messages` 列表、`tool_call_seq`、`rounds` 都是函数局部变量，无法跨节点共享或持久化。
2. **扩展成本高**：加并行工具、条件分支、checkpoint 都要在 `_loop` 里塞 if-else。
3. **流式不纯**：最终答案用 `stream=True` 拿 chunk，但中间轮的 `msg.content` 是整段输出，体验割裂。

同时，本地 RAG 链路（`qdrant_service` + `embedding` + `reranker` + `rag`）和 Document 切片逻辑实际上已被 Dify 知识库取代（`dify_knowledge.search` 是 chat 模式唯一在用的检索入口），分析模式也只是用 `dify_knowledge.search` 拼 system prompt，本地向量存储早已闲置。

本次重构两件事一起做：

1. 用 LangGraph StateGraph 重写 agent loop，保留对外接口（`run_agent_analyze` / `run_agent_chat`）和 SSE 协议不变。
2. 删除本地向量存储、Document 切片、KnowledgeEntry 三个模块，保留 Dify 知识库作为唯一外部 RAG 源。

## 模块去留清单

### 删除

| 类别 | 文件 / 符号 |
|---|---|
| 服务层 | `services/qdrant_service.py`、`services/embedding.py`、`services/reranker.py`、`services/rag.py`、`services/document_service.py`、`services/knowledge_service.py` |
| 路由层 | `routers/documents.py`、`routers/knowledge.py` |
| API 模型 | `models/document.py`、`models/knowledge.py` |
| ORM 模型 | `db/models.py` 里的 `Document`、`DocumentChunk`、`KnowledgeEntry` 三个类；`pgvector` import；`KnowledgeEntry.embedding`、`DocumentChunk.embedding` 两列 |
| 入口 | `main.py` 里 `from services import qdrant_service` 和被注释的 startup 调用；`app.include_router(knowledge_router)`；`app.include_router(documents_router)` |
| 依赖 | `pyproject.toml` 里 `qdrant-client`、`pgvector`、`pypdf`、`python-docx` 四个包 |
| 数据目录 | `backend/qdrant_data/` 整个目录 |
| 转发壳子 | `services/analysis_service.py`、`services/chat_service.py`（合并到 `agent_service.py`） |
| 脚本 | `backend/scripts/` 下与 embedding / qdrant / knowledge / document 重建有关的脚本（实现计划阶段精确清点） |

### 保留

| 类别 | 文件 / 符号 | 说明 |
|---|---|---|
| 服务层 | `services/dify_knowledge.py` | 唯一外部 RAG 源，原样保留 |
| 服务层 | `services/auth_service.py`、`services/tool_bridge.py`、`services/tools/` | 与 RAG 无关 |
| 路由层 | `routers/analyze.py`、`routers/chat.py`、`routers/sessions.py`、`routers/auth.py`、`routers/tool_result.py` | 仅改 import 指向 |
| API 模型 | `models/analyze.py`、`models/chat.py`、`models/session.py`、`models/auth.py`、`models/tool.py` | 不动 |
| ORM 模型 | `DiagnosisSession`、`ChatMessage`、`ToolCall`、`User` | 不动 |
| 横切 | `core/security.py`、`core/deps.py`、`db/engine.py` | 不动 |

### `agent_service.py` 重写边界

对外接口**保持不变**，路由层零改动（除 import 来源）：

```python
async def run_agent_analyze(req, session, on_event) -> AsyncGenerator[str, None]
async def run_agent_chat(diag_session, message, db_session, on_event) -> AsyncGenerator[str, None]
```

`on_event` 回调签名不变：`Callable[[str, dict], Awaitable[None]]`，事件名沿用 `__TOOL_CALL__` / `__TOOL_RESULT__` / `__ERROR__` / `__SESSION__`。

## StateGraph 设计

### State 定义

```python
from typing import Annotated, TypedDict
from langchain_core.messages import BaseMessage
from langgraph.graph.message import add_messages

class AgentState(TypedDict):
    messages: Annotated[list[BaseMessage], add_messages]  # add_messages reducer 自动累加
    tool_call_seq: int        # 跨节点共享的工具调用序号
    round: int                # 当前工具轮数，0 起算
```

只放 LLM 对话状态。运行时依赖（`db_session`、`on_event`、`ctx`、`session_id`、`MAX_ROUNDS`、`tool_call_count`）通过 `RunnableConfig.configurable` 注入，不进 state——避免序列化问题，也避免每个节点都写一遍。

```python
@dataclass
class AgentDeps:
    llm: BaseChatModel
    db_session: AsyncSession
    session_id: uuid.UUID
    on_event: Callable[[str, dict], Awaitable[None]]
    ctx: ToolContext
    max_rounds: int = 3
    tool_call_count: int = 0  # 闭包累加，graph 结束后读
```

### 节点定义

**`agent_node(state, config)`** — 调 LLM 决定下一步

```python
async def agent_node(state, config):
    deps = config["configurable"]["deps"]
    msgs = state["messages"]
    round = state["round"]

    # 达到上限：去掉 tools，模型只能输出文本
    if round >= deps.max_rounds:
        tools = None
        tool_choice = None
        msgs = [*msgs, HumanMessage(content="已达到工具调用上限,请基于现有信息给出最终诊断。")]
    else:
        tools = TOOL_SPECS
        tool_choice = "auto"

    resp = await deps.llm.ainvoke(msgs, tools=tools, tool_choice=tool_choice)
    return {"messages": [resp], "round": round + 1}
```

**`tool_node(state, config)`** — 执行工具调用，落库 ToolCall，推 SSE 事件

```python
async def tool_node(state, config):
    deps = config["configurable"]["deps"]
    last_msg: AIMessage = state["messages"][-1]

    out_msgs: list[ToolMessage] = []
    for tc in last_msg.tool_calls:
        deps.tool_call_count += 1
        seq = deps.tool_call_count

        start = _now_ms()
        if tc["name"] in REMOTE_TOOLS:
            result = await tool_bridge.call_plugin(
                deps.session_id, tc["id"], tc["name"], tc["args"], deps.on_event
            )
        else:
            try:
                result = await tool_bridge.call_local(tc["name"], tc["args"], deps.ctx)
            except Exception as e:
                logger.exception("local tool %s failed", tc["name"])
                result = {"status": "error", "error": str(e), "result": None}
        duration_ms = _now_ms() - start

        await deps.on_event("__TOOL_RESULT__", {
            "call_id": tc["id"],
            "tool_name": tc["name"],
            "status": result.get("status", "error"),
            "result": result.get("result"),
            "error": result.get("error"),
            "duration_ms": duration_ms,
        })

        await _persist_tool_call(
            deps.db_session, deps.session_id, seq,
            tc["id"], tc["name"], tc["args"], result, duration_ms,
        )

        out_msgs.append(ToolMessage(
            content=json.dumps(result, ensure_ascii=False),
            tool_call_id=tc["id"],
        ))

    return {"messages": out_msgs, "tool_call_seq": deps.tool_call_count}
```

> `tool_bridge.call_plugin` 内部已经会推 `__TOOL_CALL__` 事件给前端（等 POST /api/tool_result 回填 Future），所以 `__TOOL_CALL__` 事件的推送保留在 tool_bridge 里，不在 tool_node 里重复推。

### 边与终止条件

```python
def should_continue(state, config):
    deps = config["configurable"]["deps"]
    last_msg = state["messages"][-1]
    # `state["round"] <= deps.max_rounds` 是防 LLM 协议违规的守卫：
    # agent_node 在 round >= max_rounds 时已经去掉 tools，模型按协议不应产生 tool_calls；
    # 但如果模型违规仍吐了 tool_calls，这里直接走 END 避免无限循环。
    if isinstance(last_msg, AIMessage) and last_msg.tool_calls and state["round"] <= deps.max_rounds:
        return "tools"
    return END

graph = StateGraph(AgentState)
graph.add_node("agent", agent_node)
graph.add_node("tools", tool_node)
graph.add_edge(START, "agent")
graph.add_conditional_edges("agent", should_continue)
graph.add_edge("tools", "agent")
compiled = graph.compile()
```

**MAX_ROUNDS 语义对齐**：
- 旧版：`MAX_ROUNDS=3`，while 循环最多 3 轮，每轮可能调多个工具。第 4 次强制最终答案。
- 新版：`round` 从 0 起，`agent_node` 在 `round >= 3` 时去掉 tools 并追加 "已达到上限" 提示，模型只能输出文本，`should_continue` 返回 END。等价于"3 轮工具调用 + 1 轮最终答案"。
- 调用序列：`agent(round=0) → tools → agent(round=1) → tools → agent(round=2) → tools → agent(round=3, 强制最终答案) → END`，共 3 轮工具 + 1 轮最终答案。

### 流式：`astream_events` v2

```python
async for ev in compiled.astream_events(
    state,
    config={"configurable": {"deps": deps}, "recursion_limit": 50},
    version="v2",
):
    if ev["event"] == "on_chat_model_stream":
        delta = ev["data"]["chunk"].content
        if isinstance(delta, str) and delta:
            final_text += delta
            yield delta
```

**行为差异说明**：
- 旧版在"模型决定调工具"的轮次里不 yield `msg.content`（只 yield 最终答案轮的文本）。
- 新版用 `astream_events` 监听 `on_chat_model_stream`，模型吐什么就流什么。
- 实际影响：GLM 决定调工具时通常 `content=""`，差异基本不可见。但如果某次模型在调工具前先吐了点解释文字，新版会让用户看到，旧版会丢弃。
- **采用新版行为**（用户已确认）：更符合 "thinking aloud" 体验，也更接近 LangGraph 原生流式语义。

### `tool_call_count` 计数

`tool_node` 里 `deps.tool_call_count += 1` 对每个 tool_call 递增。graph 结束后直接读 `deps.tool_call_count` 写进 `diag_session.diagnosis["tool_calls_count"]`。

不采用 `await compiled.aget_state(config)` 的方案——闭包变量更直接，避免 state 序列化的边角情况。

### `agent_service.py` 重写后对外签名

```python
async def run_agent_analyze(req, session, on_event) -> AsyncGenerator[str, None]:
    # 1. 调 dify_knowledge.search 拼 system prompt
    # 2. 创建 DiagnosisSession(pending)
    # 3. on_event("__SESSION__", {"session_id": str(diag_session.id)})
    # 4. 构造初始 messages + AgentState
    # 5. compiled.astream_events(state, config={...}, version="v2")
    # 6. for ev in events: yield text deltas
    # 7. graph 结束，diag_session.diagnosis = {final_text, tool_calls_count, ...}
```

`run_agent_chat` 类似，messages 来自历史 + dify_knowledge + 新 message。

### Prompt 与辅助函数

- 三套 prompt（`ANALYZE_SYSTEM_PROMPT` / `CHAT_SYSTEM_PROMPT` / `CHAT_GENERIC_PROMPT`）原样保留。
- `_build_kb_context` / `_build_tool_context` / `_retrieve_for_chat` / `_persist_tool_call` 保留或微调。
- **删除 `_build_doc_context`**：Document 模块整个删除，不再有"上传文档参考"上下文。`run_agent_chat` 里调用 `_build_doc_context(top_doc)` 的代码段（含 `top_doc: list[dict] = []` 这行）一并删除，对应的 `system_prompt += _build_doc_context(top_doc)` 也删除。

### 工具 schema 用 `StructuredTool` 重写

`services/tools/__init__.py` 改为：

```python
from langchain_core.tools import StructuredTool

# 四个工具各导出一个 StructuredTool 实例
TOOLS: list[StructuredTool] = [
    capture_console_tool,
    capture_network_tool,
    read_dom_tool,
    replay_request_tool,
]

# 给 langchain ChatOpenAI 用
TOOL_SPECS: list[dict] = [t.tool_call_schema for t in TOOLS]

REMOTE_TOOLS: set[str] = {"capture_console", "capture_network", "read_dom"}
LOCAL_TOOLS: set[str] = {"replay_request"}
```

执行路径**不变**：
- `replay_request` 同步执行（`tool_bridge.call_local`）。
- 三个 remote 工具仍走 `tool_bridge.call_plugin` 的 Future 桥。
- `run_local` / `ToolContext` 等辅助函数保留，`tool_node` 调 `tool_bridge.call_local(name, args, ctx)`，不直接调 `StructuredTool._run`。

## SSE 事件映射

### SSE 协议（前端可见，不能变）

路由层 `_merged_stream` 把 queue 里的 `(event, data)` 转成 SSE 行：

```
data: <delta>               # event == "text"
data: __TOOL_CALL__<json>   # event == "__TOOL_CALL__"
data: __TOOL_RESULT__<json> # event == "__TOOL_RESULT__"
data: __SESSION__<json>     # event == "__SESSION__"
data: __ERROR__<json>       # event == "__ERROR__"
data: [DONE]                # event == "__DONE__"
```

这套协议**完全不动**，路由层 `_merged_stream` 函数零改动。

### 事件来源映射

| SSE 事件 | 旧版来源 | 新版来源 |
|---|---|---|
| `text` | `_loop` 里 `yield ("text", delta)`，分两种：① 模型无 tool_calls 时 `msg.content` 整段 yield；② 超过 MAX_ROUNDS 后用 `stream=True` 拿最终答案的 chunk | `astream_events` 的 `on_chat_model_stream` 事件 → `ev["data"]["chunk"].content` 转 str → `yield delta` |
| `__TOOL_CALL__` | `tool_bridge._call_once` 里 `on_event("__TOOL_CALL__", {call_id, tool_name, args, retry})` | **不变**，仍在 `tool_bridge._call_once` 里推 |
| `__TOOL_RESULT__` | `_loop` 里工具执行完后 `on_event("__TOOL_RESULT__", {call_id, tool_name, status, result, error, duration_ms})` | `tool_node` 里工具执行完后推，字段完全一致 |
| `__SESSION__` | `run_agent_analyze` 创建 session 后 `on_event("__SESSION__", {session_id})` | **不变**，仍在 `run_agent_analyze` 入口推 |
| `__ERROR__` | `_loop` 里 LLM 调用失败 / 最终 stream 失败时 `on_event("__ERROR__", {code, message})` | `run_agent_analyze` / `run_agent_chat` 的事件循环里 try/except 捕获 `astream_events` 异常，推 `__ERROR__` |
| `__DONE__` | `_merged_stream` 的 `drain_gen` finally 里 `queue.put(("__DONE__", {}))` | **不变**，路由层逻辑 |

### 关键差异：`on_chat_model_stream` 的处理

LangGraph `astream_events` v2 的 `on_chat_model_stream` 事件结构：

```python
Event(
    event="on_chat_model_stream",
    data=AIMessageChunk(content="..."),  # 或 content=[] / content=[{...}]
    name="chat-openai",
    tags=["seq:step:1"],
    ...
)
```

处理逻辑：

```python
if ev["event"] == "on_chat_model_stream":
    delta = ev["data"]["chunk"].content
    if isinstance(delta, str) and delta:
        yield delta
    # tool_calls 增量跳过（不走 SSE text 通道）
```

**注意 `AIMessageChunk.content` 可能是 list**（GLM 的多模态或 tool_calls 增量时），需要 `isinstance(delta, str)` 守卫。

### `__ERROR__` 事件的覆盖

旧版只在两处推 `__ERROR__`：① LLM 同步调用失败；② 最终 stream 失败。

新版用 `astream_events` 后，整个流式过程统一在一个 `async for` 里，try/except 一层就能覆盖：

```python
try:
    async for ev in compiled.astream_events(..., version="v2"):
        ...
except Exception as e:
    logger.exception("agent stream failed")
    await on_event("__ERROR__", {"code": "stream_error", "message": str(e)})
```

**`tool_node` 内部的工具执行失败不推 `__ERROR__`**——工具失败已经被 `tool_bridge.call_local` / `call_plugin` 包装成 `{"status": "error", ...}` 字典，作为 `ToolMessage` 回到 state，模型会基于错误结果继续推理。这跟旧版语义一致（用户已确认）。

### `tool_bridge` 的 Future 桥接保留

`call_plugin` 的 Future 桥不动：

- `tool_bridge._PENDING: dict[(session_id, call_id), Future]` 保留
- `tool_bridge.submit_tool_result` 保留，`POST /api/tool_result` 路由零改动
- 30s 超时 + 1 次重试逻辑保留
- `call_plugin` 内部推 `__TOOL_CALL__` 事件的逻辑保留

唯一变化：`call_plugin` 的调用方从 `_loop` 换成 `tool_node`，但函数签名不变。

### `final_text` 收集

`astream_events` 循环里累加：

```python
final_text = ""
async for ev in compiled.astream_events(...):
    if ev["event"] == "on_chat_model_stream":
        delta = ev["data"]["chunk"].content
        if isinstance(delta, str) and delta:
            final_text += delta
            yield delta

# graph 结束
tool_call_count = deps.tool_call_count  # 闭包变量
```

### 路由层改动汇总

| 文件 | 改动 |
|---|---|
| `routers/analyze.py` | `from services.analysis_service import stream_analyze` → `from services.agent_service import run_agent_analyze`；`_merged_stream` 内部 `gen = stream_analyze(...)` → `gen = run_agent_analyze(req, session, on_event)` |
| `routers/chat.py` | 同上，`stream_chat` → `run_agent_chat` |
| `routers/tool_result.py` | 不动 |
| `routers/sessions.py` / `auth.py` | 不动 |

`_merged_stream` 函数体本身不动（queue + drain_gen 那套保留）。

## 迁移与测试

### 实施步骤（按依赖顺序）

1. **依赖调整**
   - `pyproject.toml` 删 `qdrant-client`、`pgvector`、`pypdf`、`python-docx`，加 `langchain>=0.3`、`langchain-core>=0.3`、`langchain-openai>=0.2`、`langgraph>=0.2`。
   - `uv sync` 验证锁文件更新成功。

2. **删除 RAG / Document / Knowledge 三块模块**
   - 按模块去留清单删文件、删 ORM 类、删路由注册、删 main.py 的 import 和注释。
   - `db/models.py` 删 `pgvector` import 后，`create_tables()` 启动时不再尝试建 vector 列。
   - `backend/qdrant_data/` 目录删除。

3. **合并 analysis_service / chat_service**
   - 删 `services/analysis_service.py` 和 `services/chat_service.py`。
   - `routers/analyze.py` 和 `routers/chat.py` 改 import 指向 `agent_service`。
   - `_merged_stream` 不动。

4. **重写 agent_service.py**
   - 用 LangGraph StateGraph 重写。
   - 三套 prompt 原样保留。
   - `_build_doc_context` 删除。
   - `run_agent_analyze` / `run_agent_chat` 签名不变，内部用 `compiled.astream_events`。

5. **工具 schema 用 `StructuredTool` 重写**
   - `services/tools/__init__.py` 改为导出 `TOOLS: list[StructuredTool]` + `TOOL_SPECS`（派生）。
   - 四个工具文件各自加 `StructuredTool` 实例（schema 复用现有 SCHEMA dict）。
   - 执行路径不变。

6. **入口核对**
   - `main.py` 删 `qdrant_service` import 和被注释的 startup，删 `knowledge_router` / `documents_router` 注册。
   - 启动验证 `curl http://127.0.0.1:8000/health` 返回 `{"status":"ok"}`。

### 数据库手动操作

已有数据库需要**手动 drop** 三个废弃表（SQLAlchemy 不会主动删）：

```sql
DROP TABLE IF EXISTS document_chunks;
DROP TABLE IF EXISTS documents;
DROP TABLE IF EXISTS knowledge_entries;
```

`diagnosis_sessions` / `chat_messages` / `tool_calls` / `users` 不动。

### 关键风险点与验证手段

| 风险 | 验证手段 |
|---|---|
| GLM 的 OpenAI 兼容接口在 `langchain-openai` 下 `tools` + `tool_choice="auto"` 是否正常工作 | 单元测试：构造 mock prompt 让 GLM 必然调工具，断言 `AIMessage.tool_calls` 非空 |
| `astream_events` v2 的事件顺序在多轮工具调用下是否乱序 | 集成测试：mock LLM 返回两次工具调用 + 一次最终答案，断言 SSE 事件序列严格为 `__TOOL_CALL__ → __TOOL_RESULT__ → __TOOL_CALL__ → __TOOL_RESULT__ → text → [DONE]` |
| `tool_call_count` 闭包变量在 graph 多节点间是否正确累加 | 集成测试：mock 2 轮 × 每轮 2 个工具调用 = 4，断言 `diag_session.diagnosis["tool_calls_count"] == 4` |
| LangGraph `recursion_limit` 默认 25 步，3 轮工具可能不够 | 在 `compiled.astream_events(..., config={"recursion_limit": 50})` 提高；或先实测默认值能否撑住 `MAX_ROUNDS=3` |
| 删除 `pgvector` import 后 `db/engine.py` 的 `Base` 是否还能正常 import | 启动时 `create_tables()` 不报错 |
| `ToolMessage` 的 `content` 是 JSON 字符串，GLM 能否正确解析 | 集成测试：mock 工具返回 `{"status":"ok","result":{...}}`，断言下一轮 LLM 推理时没有报 "tool result not parseable" |

### 测试策略

**单元测试**（保留并补强现有 `tests/` 目录）：

- `tests/test_agent_service.py`：
  - `test_analyze_no_tool_calls`：mock LLM 直接给最终答案，断言 SSE 流只有 `text` + `[DONE]`。
  - `test_analyze_with_tool_calls`：mock LLM 调一次 `replay_request`，断言 `__TOOL_CALL__` / `__TOOL_RESULT__` 事件、`ToolCall` 落库、最终 `tool_calls_count == 1`。
  - `test_analyze_max_rounds`：mock LLM 每轮都要求调工具，断言 3 轮后强制最终答案。
  - `test_chat_generic_prompt`：diag_session 无 diagnosis 时走 `CHAT_GENERIC_PROMPT`。

mock LLM 用 `langchain_core.language_models.FakeListChatModel` 或自己实现 `BaseChatModel` 子类，不真实调 GLM。

**集成测试**：

- `tests/test_sse_protocol.py`：用 `httpx.AsyncClient` 起一个真实 app，POST `/api/analyze`，断言 SSE 行格式与协议完全一致。

**手动验证清单**：

1. 启动 backend，`curl /health` 返回 ok。
2. 用浏览器前端发起一次真实诊断（需要插件配合），观察 SSE 事件流。
3. 触发一次 `replay_request` 工具调用，确认 `ToolCall` 落库。
4. 触发一次 remote 工具调用（`capture_console`），确认插件回传 `POST /api/tool_result` 后 Future 解锁。
5. `psql` 查 `tool_calls` 表，确认 `seq` 字段从 1 递增。

### 兼容性说明

- **前端零改动**：SSE 事件名、字段、顺序完全一致。
- **Chrome 插件零改动**：`POST /api/tool_result` 协议、`__TOOL_CALL__` 事件结构不变。
- **数据库需要手动 drop 三个废弃表**：`documents`、`document_chunks`、`knowledge_entries`。

## 不在本次重构范围

- 不改前端。
- 不改 Chrome 插件。
- 不改 auth / sessions 路由。
- 不引入 checkpoint / 持久化 state（LangGraph 的 checkpointer 留给后续按需加）。
- 不引入并行工具调用（保持现有"一轮内串行执行 tool_calls"的语义，避免 `tool_call_seq` 计数乱序）。
- 不改 `MAX_ROUNDS = 3`。
- 不改 prompt 文案。
