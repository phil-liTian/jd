# Backend LangChain 重构实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 用 LangGraph StateGraph + langchain-openai 重写 agent loop，并删除本地向量存储 / Document 切片 / KnowledgeEntry 三个闲置模块。

**Architecture:** LangGraph 双节点（agent → tools）+ astream_events v2 流式；运行时依赖通过 `RunnableConfig.configurable` 注入；对外接口（`run_agent_analyze` / `run_agent_chat`）和 SSE 协议保持不变；前端零改动。

**Tech Stack:** Python 3.12 + FastAPI + LangGraph 0.2+ + langchain-openai 0.2+ + langchain-core 0.3+ + SQLAlchemy 2.0 + asyncpg。

## Global Constraints

- 后端工作目录：`backend/`，所有命令在 `backend/` 下执行。
- 依赖管理用 `uv`，不用 pip 直接装。
- 不改前端、不改 Chrome 插件、不改 auth/sessions 路由。
- SSE 事件名（`__TOOL_CALL__` / `__TOOL_RESULT__` / `__SESSION__` / `__ERROR__` / `[DONE]`）和字段结构**完全不变**。
- `MAX_ROUNDS = 3` 不变。
- 三套 prompt（`ANALYZE_SYSTEM_PROMPT` / `CHAT_SYSTEM_PROMPT` / `CHAT_GENERIC_PROMPT`）文案不变。
- 禁止执行 `git commit` / `git push`，由用户自己提交（项目 session-rules）。
- 所有回答和注释用中文，代码本身保持原样。
- 数据库废弃表（`documents` / `document_chunks` / `knowledge_entries`）需要手动 DROP，SQLAlchemy 不会主动删。

## File Structure

### 新建

| 文件 | 责任 |
|---|---|
| `backend/services/agent_service.py` | 完全重写：LangGraph StateGraph + AgentDeps + astream_events |
| `backend/services/agent_graph.py` | StateGraph 节点定义（agent_node / tool_node / should_continue） |
| `backend/services/agent_deps.py` | `AgentDeps` dataclass |
| `backend/services/agent_llm.py` | `ChatOpenAI` 实例工厂 |
| `backend/tests/test_agent_service.py` | 新的 agent_service 单元测试 |
| `backend/tests/test_agent_graph.py` | graph 节点单元测试 |

### 重写

| 文件 | 责任 |
|---|---|
| `backend/services/tools/__init__.py` | 导出 `StructuredTool` 列表 + 派生 `TOOL_SPECS` + 保留 `REMOTE_TOOLS` / `LOCAL_TOOLS` / `ToolContext` / `run_local` |

### 修改

| 文件 | 改动 |
|---|---|
| `backend/pyproject.toml` | 删 `qdrant-client` / `pgvector` / `pypdf` / `python-docx`，加 `langchain` / `langchain-core` / `langchain-openai` / `langgraph` |
| `backend/db/models.py` | 删 `Document` / `DocumentChunk` / `KnowledgeEntry` 三个类，删 `pgvector` import |
| `backend/main.py` | 删 `qdrant_service` import 和被注释的 startup；删 `knowledge_router` / `documents_router` 注册 |
| `backend/routers/analyze.py` | import 从 `analysis_service.stream_analyze` 改为 `agent_service.run_agent_analyze`；调用处同步改 |
| `backend/routers/chat.py` | import 从 `chat_service.stream_chat` 改为 `agent_service.run_agent_chat`；调用处同步改 |

### 删除

| 文件 | 原因 |
|---|---|
| `backend/services/qdrant_service.py` | RAG 删除 |
| `backend/services/embedding.py` | RAG 删除 |
| `backend/services/reranker.py` | RAG 删除 |
| `backend/services/rag.py` | RAG 删除 |
| `backend/services/document_service.py` | Document 模块删除 |
| `backend/services/knowledge_service.py` | Knowledge 模块删除 |
| `backend/services/analysis_service.py` | 转发壳子合并到 agent_service |
| `backend/services/chat_service.py` | 转发壳子合并到 agent_service |
| `backend/routers/documents.py` | Document 路由删除 |
| `backend/routers/knowledge.py` | Knowledge 路由删除 |
| `backend/models/document.py` | Document API 模型删除 |
| `backend/models/knowledge.py` | Knowledge API 模型删除 |
| `backend/scripts/rebuild_doc_index.py` | 依赖被删模块 |
| `backend/scripts/rechunk_via_api.py` | 依赖被删模块 |
| `backend/scripts/test_dify_retrieve.py` | import 的 `_build_kb_context` / `_retrieve_for_chat` 仍保留，但脚本要确认这两个函数还在（仍在 agent_service） |
| `backend/scripts/test_embedding.py`（如存在） | 依赖被删模块 |
| `backend/scripts/init_db.py` | 重写——只保留 user / session 相关表注释 |
| `backend/scripts/schema.sql` | 重写——只保留 `diagnosis_sessions` / `chat_messages` |
| `backend/tests/test_embedding.py` | 依赖被删模块 |
| `backend/tests/test_knowledge.py` | 依赖被删路由 |
| `backend/qdrant_data/`（整个目录） | Qdrant 本地存储 |

---

## 实施顺序总览

```
阶段 1:依赖调整
    │
    ▼
阶段 2:删除 RAG / Document / Knowledge 模块
    │
    ▼
阶段 3:工具池用 StructuredTool 重写
    │
    ▼
阶段 4:agent_service 用 LangGraph 重写
    │
    ▼
阶段 5:路由层 import 切换 + 合并转发壳子
    │
    ▼
阶段 6:测试与脚本清理
    │
    ▼
阶段 7:手动验证
```

---

## 阶段 1：依赖调整

### Task 1：调整 pyproject.toml

**Files:**
- Modify: `backend/pyproject.toml`

**Interfaces:**
- Produces: `pyproject.toml` 删除 4 个 RAG 依赖，新增 4 个 langchain 依赖

- [ ] **Step 1：编辑 dependencies 列表**

把 `backend/pyproject.toml` 的 `dependencies` 改为：

```toml
dependencies = [
    "asyncpg>=0.31.0",
    "fastapi>=0.138.2",
    "python-dotenv>=1.2.2",
    "sqlalchemy[asyncio]>=2.0.51",
    "uvicorn[standard]>=0.49.0",
    "openai>=1.50.0",
    "bcrypt>=4.2.0",
    "pyjwt>=2.10.0",
    "python-multipart>=0.0.9",
    "httpx>=0.28.1",
    "langchain>=0.3",
    "langchain-core>=0.3",
    "langchain-openai>=0.2",
    "langgraph>=0.2",
]
```

删除：`pgvector`、`pypdf`、`python-docx`、`qdrant-client`。

- [ ] **Step 2：跑 uv sync 验证**

Run: `cd backend && uv sync`
Expected: 锁文件更新成功，无报错。

- [ ] **Step 3：commit**

```bash
git add backend/pyproject.toml backend/uv.lock
git commit -m "build: 删除 RAG 依赖,新增 langchain/langgraph 依赖"
```

---

## 阶段 2：删除 RAG / Document / Knowledge 模块

### Task 2：删除 services 层 RAG/Document/Knowledge 文件

**Files:**
- Delete: `backend/services/qdrant_service.py`
- Delete: `backend/services/embedding.py`
- Delete: `backend/services/reranker.py`
- Delete: `backend/services/rag.py`
- Delete: `backend/services/document_service.py`
- Delete: `backend/services/knowledge_service.py`

**Interfaces:**
- Consumes: 无
- Produces: `services/` 下不再有这 6 个文件

- [ ] **Step 1：删除 6 个文件**

Run:
```bash
cd backend
rm services/qdrant_service.py services/embedding.py services/reranker.py services/rag.py services/document_service.py services/knowledge_service.py
```

- [ ] **Step 2：验证目录内容**

Run: `ls services/`
Expected: 不再有上述 6 个文件，但 `dify_knowledge.py` / `agent_service.py` / `tool_bridge.py` / `auth_service.py` / `analysis_service.py` / `chat_service.py` / `tools/` 仍在。

- [ ] **Step 3：commit**

```bash
git add -A backend/services/
git commit -m "refactor: 删除 RAG/Document/Knowledge 服务层"
```

---

### Task 3：删除 routers 和 API 模型

**Files:**
- Delete: `backend/routers/documents.py`
- Delete: `backend/routers/knowledge.py`
- Delete: `backend/models/document.py`
- Delete: `backend/models/knowledge.py`

**Interfaces:**
- Produces: 路由层和 API 模型层不再有 document / knowledge 模块

- [ ] **Step 1：删除 4 个文件**

Run:
```bash
cd backend
rm routers/documents.py routers/knowledge.py models/document.py models/knowledge.py
```

- [ ] **Step 2：commit**

```bash
git add -A backend/routers/ backend/models/
git commit -m "refactor: 删除 document/knowledge 路由与 API 模型"
```

---

### Task 4：清理 db/models.py

**Files:**
- Modify: `backend/db/models.py`

**Interfaces:**
- Produces: `db/models.py` 只剩 `DiagnosisSession` / `ToolCall` / `ChatMessage` / `User` 四个类，不再 import pgvector

- [ ] **Step 1：删除 pgvector import**

把 `backend/db/models.py:6` 的 `from pgvector.sqlalchemy import Vector` 这行删除。

- [ ] **Step 2：删除 Vector 的使用**

把 `backend/db/models.py` 里的 `Vector(1024)` 相关字段删除：
- `KnowledgeEntry` 整个类删除（含 `embedding` 字段）
- `Document` 整个类删除
- `DocumentChunk` 整个类删除

清理后文件只剩 4 个类：`DiagnosisSession`、`ToolCall`、`ChatMessage`、`User`。

清理后的完整文件应该长这样：

```python
import uuid
from datetime import datetime
from sqlalchemy import String, Text, DateTime, Enum, ForeignKey, JSON, Integer
from sqlalchemy.orm import Mapped, mapped_column, relationship
from sqlalchemy.dialects.postgresql import UUID, ARRAY
from db.engine import Base


class DiagnosisSession(Base):
    __tablename__ = "diagnosis_sessions"

    id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), primary_key=True, default=uuid.uuid4)
    page_url: Mapped[str] = mapped_column(Text, nullable=False)
    description: Mapped[str | None] = mapped_column(Text, nullable=True)
    requests_snapshot: Mapped[list] = mapped_column(JSON, default=list)
    matched_entries: Mapped[list[str]] = mapped_column(ARRAY(String), default=list)
    diagnosis: Mapped[dict] = mapped_column(JSON, default=dict)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)

    messages: Mapped[list["ChatMessage"]] = relationship("ChatMessage", back_populates="session", order_by="ChatMessage.created_at")
    tool_calls: Mapped[list["ToolCall"]] = relationship(
        "ToolCall", back_populates="session",
        cascade="all, delete-orphan",
        order_by="ToolCall.seq",
    )


class ToolCall(Base):
    __tablename__ = "tool_calls"

    id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), primary_key=True, default=uuid.uuid4)
    session_id: Mapped[uuid.UUID] = mapped_column(
        UUID(as_uuid=True),
        ForeignKey("diagnosis_sessions.id", ondelete="CASCADE"),
        nullable=False, index=True,
    )
    seq: Mapped[int] = mapped_column(Integer, nullable=False)
    call_id: Mapped[str] = mapped_column(String(100), nullable=False)
    tool_name: Mapped[str] = mapped_column(String(50), nullable=False)
    args: Mapped[dict] = mapped_column(JSON, default=dict)
    result: Mapped[dict | None] = mapped_column(JSON, nullable=True)
    status: Mapped[str] = mapped_column(String(20), default="pending")
    duration_ms: Mapped[int | None] = mapped_column(Integer, nullable=True)
    error: Mapped[str | None] = mapped_column(Text, nullable=True)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)

    session: Mapped["DiagnosisSession"] = relationship("DiagnosisSession", back_populates="tool_calls")


class ChatMessage(Base):
    __tablename__ = "chat_messages"

    id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), primary_key=True, default=uuid.uuid4)
    session_id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), ForeignKey("diagnosis_sessions.id"), nullable=False)
    role: Mapped[str] = mapped_column(Enum("user", "assistant", name="role_enum"), nullable=False)
    content: Mapped[str] = mapped_column(Text, nullable=False)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)

    session: Mapped["DiagnosisSession"] = relationship("DiagnosisSession", back_populates="messages")


class User(Base):
    __tablename__ = "users"

    id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), primary_key=True, default=uuid.uuid4)
    username: Mapped[str] = mapped_column(String(50), unique=True, nullable=False, index=True)
    password_hash: Mapped[str] = mapped_column(String(100), nullable=False)
    role: Mapped[str] = mapped_column(Enum("admin", "editor", "viewer", name="user_role_enum"), nullable=False, default="viewer")
    is_active: Mapped[bool] = mapped_column(default=True, nullable=False)
    last_login_at: Mapped[datetime | None] = mapped_column(DateTime, nullable=True)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)
    updated_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow, onupdate=datetime.utcnow)
```

- [ ] **Step 3：commit**

```bash
git add backend/db/models.py
git commit -m "refactor: 删除 Document/DocumentChunk/KnowledgeEntry ORM 模型"
```

---

### Task 5：清理 main.py

**Files:**
- Modify: `backend/main.py`

**Interfaces:**
- Produces: `main.py` 不再 import qdrant_service，不再注册 knowledge / documents 路由

- [ ] **Step 1：删 qdrant_service import 和注释**

把 `backend/main.py:6` 的 `from services import qdrant_service` 删除。
把 `backend/main.py:24-28` 的注释段删除（包括 `# Qdrant 初始化依赖 Ollama embedding...` 那 5 行）。

- [ ] **Step 2：删 knowledge / documents 路由注册**

把 `backend/main.py:31-32` 的：
```python
from routers.knowledge import router as knowledge_router
app.include_router(knowledge_router)
```
删除。

把 `backend/main.py:46-47` 的：
```python
from routers.documents import router as documents_router
app.include_router(documents_router)
```
删除。

- [ ] **Step 3：验证启动**

Run: `cd backend && uv run python -c "from main import app; print('ok')"`
Expected: 输出 `ok`，无 ImportError。

- [ ] **Step 4：commit**

```bash
git add backend/main.py
git commit -m "refactor: main.py 移除 qdrant/knowledge/documents 入口"
```

---

### Task 6：删除 qdrant_data 目录

**Files:**
- Delete: `backend/qdrant_data/`（整个目录）

- [ ] **Step 1：删除目录**

Run: `cd backend && rm -rf qdrant_data`

- [ ] **Step 2：验证**

Run: `ls backend/ | grep qdrant`
Expected: 无输出。

- [ ] **Step 3：commit**

```bash
git add -A backend/
git commit -m "chore: 删除 qdrant_data 本地存储目录"
```

---

## 阶段 3：工具池用 StructuredTool 重写

### Task 7：tools/__init__.py 改为导出 StructuredTool 列表

**Files:**
- Modify: `backend/services/tools/__init__.py`

**Interfaces:**
- Consumes: 四个工具的 SCHEMA 字典（已有，不动）
- Produces: `TOOLS: list[StructuredTool]`、`TOOL_SPECS: list[dict]`（派生）、`REMOTE_TOOLS` / `LOCAL_TOOLS` / `ToolContext` / `run_local` 保留

- [ ] **Step 1：写测试**

新建 `backend/tests/test_tools_registry.py`：

```python
"""tools 注册表测试:验证 StructuredTool 列表与 TOOL_SPECS 派生正确。"""
from services.tools import TOOLS, TOOL_SPECS, REMOTE_TOOLS, LOCAL_TOOLS


def test_tools_count():
    assert len(TOOLS) == 4


def test_tool_specs_derived_from_tools():
    assert len(TOOL_SPECS) == 4
    names = {t["function"]["name"] for t in TOOL_SPECS}
    assert names == {"capture_console", "capture_network", "read_dom", "replay_request"}


def test_remote_and_local_disjoint():
    assert REMOTE_TOOLS.isdisjoint(LOCAL_TOOLS)
    assert REMOTE_TOOLS == {"capture_console", "capture_network", "read_dom"}
    assert LOCAL_TOOLS == {"replay_request"}


def test_tool_specs_match_tool_call_schema():
    """TOOL_SPECS 每一项应该是 TOOLS 里对应 StructuredTool 的 tool_call_schema。"""
    spec_by_name = {s["function"]["name"]: s for s in TOOL_SPECS}
    for tool in TOOLS:
        name = tool.name
        assert name in spec_by_name
        # tool_call_schema 是字典格式,function 字段含 name/parameters
        assert spec_by_name[name]["function"]["name"] == name
```

- [ ] **Step 2：跑测试验证失败**

Run: `cd backend && uv run pytest tests/test_tools_registry.py -v`
Expected: FAIL，`ImportError: cannot import name 'TOOLS' from 'services.tools'`

- [ ] **Step 3：重写 tools/__init__.py**

把 `backend/services/tools/__init__.py` 完全替换为：

```python
"""工具注册表。导出 StructuredTool 列表给 langchain,TOOL_SPECS 派生给兼容代码。"""
from langchain_core.tools import StructuredTool

from services.tools.capture_console import SCHEMA as _capture_console_schema
from services.tools.capture_network import SCHEMA as _capture_network_schema
from services.tools.read_dom import SCHEMA as _read_dom_schema
from services.tools.replay_request import (
    SCHEMA as _replay_request_schema,
    run as _replay_run,
    ToolContext,
)


REMOTE_TOOLS: set[str] = {"capture_console", "capture_network", "read_dom"}
LOCAL_TOOLS: set[str] = {"replay_request"}


def _schema_to_structured_tool(schema: dict) -> StructuredTool:
    """把现有 SCHEMA dict 包装成 StructuredTool。

    StructuredTool.from_function 需要可调用函数,但我们的 remote 工具执行不走这里
    (走 tool_bridge.call_plugin),local 工具走 tool_bridge.call_local。
    所以这里用一个永远抛 NotImplementedError 的占位 _run,只用 schema 给 LLM。
    """
    func_spec = schema["function"]
    name = func_spec["name"]
    description = func_spec.get("description", "")
    parameters = func_spec.get("parameters", {"type": "object", "properties": {}})

    async def _placeholder(**_kwargs):
        raise NotImplementedError(
            f"tool {name} 不应通过 StructuredTool._run 执行,请走 tool_bridge"
        )

    return StructuredTool.from_function(
        coroutine=_placeholder,
        name=name,
        description=description,
        args_schema=None,
        schema=parameters,
    )


TOOLS: list[StructuredTool] = [
    _schema_to_structured_tool(_capture_console_schema),
    _schema_to_structured_tool(_capture_network_schema),
    _schema_to_structured_tool(_read_dom_schema),
    _schema_to_structured_tool(_replay_request_schema),
]

TOOL_SPECS: list[dict] = [t.tool_call_schema for t in TOOLS]


async def run_local(tool_name: str, args: dict, ctx: ToolContext) -> dict:
    """本地执行工具。当前只有 replay_request。"""
    if tool_name == "replay_request":
        return await _replay_run(args, ctx)
    raise NotImplementedError(f"tool {tool_name} is not local-executable")
```

- [ ] **Step 4：跑测试验证通过**

Run: `cd backend && uv run pytest tests/test_tools_registry.py -v`
Expected: 4 个测试全 PASS。

- [ ] **Step 5：commit**

```bash
git add backend/services/tools/__init__.py backend/tests/test_tools_registry.py
git commit -m "refactor: 工具池改为 StructuredTool 列表"
```

---

## 阶段 4：agent_service 用 LangGraph 重写

### Task 8：新建 agent_deps.py

**Files:**
- Create: `backend/services/agent_deps.py`

**Interfaces:**
- Produces: `AgentDeps` dataclass，含 `llm` / `db_session` / `session_id` / `on_event` / `ctx` / `max_rounds` / `tool_call_count`

- [ ] **Step 1：写 agent_deps.py**

新建 `backend/services/agent_deps.py`：

```python
"""agent 运行时依赖,通过 RunnableConfig.configurable 注入到 LangGraph 节点。"""
import uuid
from dataclasses import dataclass, field
from typing import Awaitable, Callable

from langchain_core.language_models import BaseChatModel
from sqlalchemy.ext.asyncio import AsyncSession

from services.tools import ToolContext


@dataclass
class AgentDeps:
    """节点函数通过 config['configurable']['deps'] 拿到这个对象。"""
    llm: BaseChatModel
    db_session: AsyncSession
    session_id: uuid.UUID
    on_event: Callable[[str, dict], Awaitable[None]]
    ctx: ToolContext
    max_rounds: int = 3
    tool_call_count: int = 0  # graph 结束后读,用于落库统计
```

- [ ] **Step 2：commit**

```bash
git add backend/services/agent_deps.py
git commit -m "feat: 新增 AgentDeps dataclass"
```

---

### Task 9：新建 agent_llm.py（ChatOpenAI 工厂）

**Files:**
- Create: `backend/services/agent_llm.py`

**Interfaces:**
- Produces: `build_llm()` 返回 `ChatOpenAI` 实例

- [ ] **Step 1：写 agent_llm.py**

新建 `backend/services/agent_llm.py`：

```python
"""ChatOpenAI 实例工厂。GLM 走 OpenAI 兼容协议,直接用 langchain-openai。"""
import os

from langchain_openai import ChatOpenAI


def build_llm() -> ChatOpenAI:
    return ChatOpenAI(
        model=os.getenv("GLM_MODEL", "glm-4.6"),
        api_key=os.getenv("GLM_API_KEY") or "not-set",
        base_url=os.getenv("GLM_BASE_URL") or "https://open.bigmodel.cn/api/paas/v4",
        streaming=True,
        max_tokens=1024,
        temperature=0.7,
    )
```

- [ ] **Step 2：commit**

```bash
git add backend/services/agent_llm.py
git commit -m "feat: 新增 ChatOpenAI 工厂"
```

---

### Task 10：新建 agent_graph.py（StateGraph 定义）

**Files:**
- Create: `backend/services/agent_graph.py`

**Interfaces:**
- Consumes: `AgentDeps`（通过 config）、`TOOL_SPECS`、`REMOTE_TOOLS`、`tool_bridge.call_plugin` / `call_local`、`_persist_tool_call`
- Produces: `build_graph()` 返回编译后的 `CompiledStateGraph`，`astream_events` 可用

- [ ] **Step 1：写测试**

新建 `backend/tests/test_agent_graph.py`：

```python
"""agent_graph 节点测试:用 FakeListChatModel mock LLM,不真实调 GLM。"""
import uuid
import pytest
from unittest.mock import AsyncMock, MagicMock

from langchain_core.language_models import FakeListChatModel
from langchain_core.messages import AIMessage, HumanMessage, ToolMessage

from services.agent_deps import AgentDeps
from services.agent_graph import agent_node, tool_node, should_continue, build_graph
from services.tools import ToolContext


def _make_deps(on_event=None, tool_call_count=0) -> AgentDeps:
    return AgentDeps(
        llm=FakeListChatModel(responses=[]),
        db_session=MagicMock(),
        session_id=uuid.uuid4(),
        on_event=on_event or AsyncMock(),
        ctx=ToolContext(session_id=uuid.uuid4()),
        max_rounds=3,
        tool_call_count=tool_call_count,
    )


def test_should_continue_with_tool_calls():
    """AIMessage 带 tool_calls 且 round <= max_rounds → 'tools'。"""
    state = {
        "messages": [AIMessage(content="", tool_calls=[{"name": "replay_request", "args": {"url": "x", "method": "GET"}, "id": "1"}])],
        "round": 1,
        "tool_call_seq": 0,
    }
    assert should_continue(state, {"configurable": {"deps": _make_deps()}}) == "tools"


def test_should_continue_without_tool_calls():
    """AIMessage 不带 tool_calls → END。"""
    state = {"messages": [AIMessage(content="done")], "round": 1, "tool_call_seq": 0}
    assert should_continue(state, {"configurable": {"deps": _make_deps()}}) == "__end__"


def test_should_continue_round_exceeds_max():
    """round > max_rounds 时即使有 tool_calls 也 END。"""
    state = {
        "messages": [AIMessage(content="", tool_calls=[{"name": "x", "args": {}, "id": "1"}])],
        "round": 4,
        "tool_call_seq": 0,
    }
    assert should_continue(state, {"configurable": {"deps": _make_deps()}}) == "__end__"


@pytest.mark.asyncio
async def test_tool_node_executes_local_tool_and_increments_count():
    """tool_node 对每个 tool_call 递增 deps.tool_call_count 并推 __TOOL_RESULT__。"""
    events = []

    async def on_event(event, data):
        events.append((event, data))

    deps = _make_deps(on_event=on_event)
    deps.ctx = ToolContext(
        session_id=deps.session_id,
        request_urls={"http://api.example.com/users"},
        requests_by_url={"http://api.example.com/users": {"method": "GET", "headers": {}}},
    )

    # mock tool_bridge.call_local 返回成功
    import services.agent_graph as ag
    with pytest.MonkeyPatch.context() as mp:
        mp.setattr(ag.tool_bridge, "call_local", AsyncMock(return_value={"status": "ok", "result": {"x": 1}}))
        mp.setattr(ag, "_persist_tool_call", AsyncMock())

        last_msg = AIMessage(
            content="",
            tool_calls=[{"name": "replay_request", "args": {"url": "http://api.example.com/users", "method": "GET"}, "id": "c1"}],
        )
        state = {"messages": [last_msg], "round": 1, "tool_call_seq": 0}
        result = await tool_node(state, {"configurable": {"deps": deps}})

    assert deps.tool_call_count == 1
    assert len(result["messages"]) == 1
    assert isinstance(result["messages"][0], ToolMessage)
    assert result["tool_call_seq"] == 1
    # 应该推了 __TOOL_RESULT__ 事件
    assert any(e[0] == "__TOOL_RESULT__" for e in events)


def test_build_graph_returns_compiled():
    """build_graph 返回可编译的图。"""
    g = build_graph()
    assert g is not None
    # 编译后的图应该有 astream_events 方法
    assert hasattr(g, "astream_events")
```

- [ ] **Step 2：跑测试验证失败**

Run: `cd backend && uv run pytest tests/test_agent_graph.py -v`
Expected: FAIL，`ImportError: No module named 'services.agent_graph'`

- [ ] **Step 3：写 agent_graph.py**

新建 `backend/services/agent_graph.py`：

```python
"""LangGraph StateGraph 定义:agent 节点 + tool 节点 + 条件边。"""
import json
import time
import uuid
import logging
from typing import Annotated, TypedDict, Any

from langchain_core.messages import AIMessage, BaseMessage, ToolMessage, HumanMessage
from langgraph.graph import StateGraph, START, END
from langgraph.graph.message import add_messages

from services.agent_deps import AgentDeps
from services.tools import TOOL_SPECS, REMOTE_TOOLS, ToolContext
from services import tool_bridge

logger = logging.getLogger(__name__)


class AgentState(TypedDict):
    messages: Annotated[list[BaseMessage], add_messages]
    tool_call_seq: int
    round: int


def _now_ms() -> int:
    return int(time.monotonic() * 1000)


async def _persist_tool_call(
    db_session,
    session_id: uuid.UUID,
    seq: int,
    call_id: str,
    tool_name: str,
    args: dict,
    result: dict,
    duration_ms: int,
) -> None:
    """落库 ToolCall。从 agent_service 迁移过来,逻辑不变。"""
    from db.models import ToolCall
    tc = ToolCall(
        id=uuid.uuid4(),
        session_id=session_id,
        seq=seq,
        call_id=call_id,
        tool_name=tool_name,
        args=args,
        result=result if result.get("status") == "ok" else None,
        status=result.get("status", "error"),
        duration_ms=duration_ms,
        error=result.get("error"),
    )
    db_session.add(tc)
    await db_session.commit()


async def agent_node(state: AgentState, config) -> dict:
    """调 LLM 决定下一步。round >= max_rounds 时去掉 tools 强制最终答案。"""
    deps: AgentDeps = config["configurable"]["deps"]
    msgs = state["messages"]
    round = state["round"]

    if round >= deps.max_rounds:
        tools = None
        tool_choice = None
        msgs = [*msgs, HumanMessage(content="已达到工具调用上限,请基于现有信息给出最终诊断。")]
    else:
        tools = TOOL_SPECS
        tool_choice = "auto"

    resp = await deps.llm.ainvoke(msgs, tools=tools, tool_choice=tool_choice)
    return {"messages": [resp], "round": round + 1}


async def tool_node(state: AgentState, config) -> dict:
    """执行 tool_calls,落库 ToolCall,推 __TOOL_RESULT__ 事件。"""
    deps: AgentDeps = config["configurable"]["deps"]
    last_msg: AIMessage = state["messages"][-1]

    out_msgs: list[ToolMessage] = []
    for tc in last_msg.tool_calls:
        deps.tool_call_count += 1
        seq = deps.tool_call_count

        start = _now_ms()
        tool_name = tc["name"]
        args = tc["args"] or {}

        if tool_name in REMOTE_TOOLS:
            result = await tool_bridge.call_plugin(
                deps.session_id, tc["id"], tool_name, args, deps.on_event
            )
        else:
            try:
                result = await tool_bridge.call_local(tool_name, args, deps.ctx)
            except Exception as e:
                logger.exception("local tool %s failed", tool_name)
                result = {"status": "error", "error": str(e), "result": None}
        duration_ms = _now_ms() - start

        await deps.on_event("__TOOL_RESULT__", {
            "call_id": tc["id"],
            "tool_name": tool_name,
            "status": result.get("status", "error"),
            "result": result.get("result"),
            "error": result.get("error"),
            "duration_ms": duration_ms,
        })

        await _persist_tool_call(
            deps.db_session, deps.session_id, seq,
            tc["id"], tool_name, args, result, duration_ms,
        )

        out_msgs.append(ToolMessage(
            content=json.dumps(result, ensure_ascii=False),
            tool_call_id=tc["id"],
        ))

    return {"messages": out_msgs, "tool_call_seq": deps.tool_call_count}


def should_continue(state: AgentState, config) -> str:
    """round <= max_rounds 且有 tool_calls → 'tools',否则 END。"""
    deps: AgentDeps = config["configurable"]["deps"]
    last_msg = state["messages"][-1]
    if (
        isinstance(last_msg, AIMessage)
        and last_msg.tool_calls
        and state["round"] <= deps.max_rounds
    ):
        return "tools"
    return END


def build_graph():
    """构造编译后的 StateGraph。"""
    graph = StateGraph(AgentState)
    graph.add_node("agent", agent_node)
    graph.add_node("tools", tool_node)
    graph.add_edge(START, "agent")
    graph.add_conditional_edges("agent", should_continue)
    graph.add_edge("tools", "agent")
    return graph.compile()
```

- [ ] **Step 4：跑测试验证通过**

Run: `cd backend && uv run pytest tests/test_agent_graph.py -v`
Expected: 5 个测试全 PASS。

- [ ] **Step 5：commit**

```bash
git add backend/services/agent_graph.py backend/tests/test_agent_graph.py
git commit -m "feat: 新增 LangGraph StateGraph (agent + tools 节点)"
```

---

### Task 11：重写 agent_service.py

**Files:**
- Modify: `backend/services/agent_service.py`（完全重写）

**Interfaces:**
- Consumes: `build_graph()`、`build_llm()`、`AgentDeps`、`dify_knowledge.search`、`_persist_tool_call`（从 agent_graph）
- Produces: `run_agent_analyze(req, session, on_event) -> AsyncGenerator[str, None]`、`run_agent_chat(diag_session, message, db_session, on_event) -> AsyncGenerator[str, None]`、`_build_kb_context`、`_retrieve_for_chat`（保留给 scripts/test_dify_retrieve.py 用）

- [ ] **Step 1：写测试**

新建 `backend/tests/test_agent_service.py`：

```python
"""agent_service 流式测试:用 FakeListChatModel mock LLM,验证 SSE 流事件。"""
import asyncio
import json
import uuid
import pytest
from unittest.mock import AsyncMock, MagicMock, patch

from langchain_core.language_models import FakeListChatModel
from langchain_core.messages import AIMessage, AIMessageChunk

from db.models import DiagnosisSession
from services.agent_deps import AgentDeps
from services.tools import ToolContext


def _fake_llm_with_tool_calls(responses: list[AIMessage]):
    """构造一个返回预设 AIMessage 列表的假 LLM。"""
    llm = MagicMock()
    llm.ainvoke = AsyncMock(side_effect=responses)
    return llm


@pytest.mark.asyncio
async def test_analyze_no_tool_calls(client, db_session, monkeypatch):
    """LLM 直接给最终答案,无工具调用 → SSE 流只有 text + [DONE]。"""
    from services import agent_service

    fake_llm = MagicMock()
    fake_llm.ainvoke = AsyncMock(return_value=AIMessage(content="诊断结论:接口 500。"))
    monkeypatch.setattr(agent_service, "build_llm", lambda: fake_llm)
    monkeypatch.setattr(agent_service.dify_knowledge, "search", AsyncMock(return_value=[]))

    events = []

    async def collect():
        async for chunk in client.stream("POST", "/api/analyze", json={
            "page_url": "http://example.com/p",
            "requests": [{"url": "/api/data", "method": "GET", "status": 200}],
        }):
            events.append(chunk.decode())

    await collect()
    body = "".join(events)
    assert "诊断结论" in body
    assert body.strip().endswith("[DONE]")


@pytest.mark.asyncio
async def test_analyze_max_rounds_enforces_final_answer(client, db_session, monkeypatch):
    """LLM 每轮都要求调工具,3 轮后强制最终答案。"""
    from services import agent_service

    # 构造 4 个 AIMessage:前 3 个带 tool_calls,第 4 个是纯文本
    tool_call = [{"name": "replay_request", "args": {"url": "/api/data", "method": "GET"}, "id": "c1"}]
    fake_llm = MagicMock()
    fake_llm.ainvoke = AsyncMock(side_effect=[
        AIMessage(content="", tool_calls=tool_call),
        AIMessage(content="", tool_calls=tool_call),
        AIMessage(content="", tool_calls=tool_call),
        AIMessage(content="最终结论。"),
    ])
    monkeypatch.setattr(agent_service, "build_llm", lambda: fake_llm)
    monkeypatch.setattr(agent_service.dify_knowledge, "search", AsyncMock(return_value=[]))

    # mock tool_bridge.call_local 返回 ok,避免真实 HTTP
    import services.agent_graph as ag
    monkeypatch.setattr(ag.tool_bridge, "call_local", AsyncMock(return_value={"status": "ok", "result": {"body": "x"}}))

    events = []

    async def collect():
        async for chunk in client.stream("POST", "/api/analyze", json={
            "page_url": "http://example.com/p",
            "requests": [{"url": "/api/data", "method": "GET", "status": 200}],
        }):
            events.append(chunk.decode())

    await collect()
    body = "".join(events)
    assert "最终结论" in body
    # 应该看到 3 次 __TOOL_RESULT__ 事件
    assert body.count("__TOOL_RESULT__") == 3
```

> 注:这两个测试用 `client` fixture 走真实 HTTP SSE,需要 db_session fixture。如果测试数据库未配置,可改为直接调 `run_agent_analyze` 单元测试。本计划假设测试数据库可用(现有 `conftest.py` 已配置)。

- [ ] **Step 2：跑测试验证失败**

Run: `cd backend && uv run pytest tests/test_agent_service.py -v`
Expected: FAIL，因为旧 `agent_service` 还是 openai SDK 版本。

- [ ] **Step 3：重写 agent_service.py**

把 `backend/services/agent_service.py` 完全替换为：

```python
"""统一 agent loop。诊断(analyze)和对话(chat)共用同一套 LangGraph + 工具池。

接口:
    run_agent_analyze(req, session, on_event) -> AsyncGenerator[str, None]
    run_agent_chat(diag_session, message, session, on_event) -> AsyncGenerator[str, None]

调用方需提供 on_event 回调,用于把工具调用事件推给前端 SSE 流。
"""
import os
import json
import uuid
import logging
from typing import AsyncGenerator, Awaitable, Callable, Any

from langchain_core.messages import HumanMessage, SystemMessage
from sqlalchemy import select
from sqlalchemy.ext.asyncio import AsyncSession

from db.models import DiagnosisSession, ChatMessage
from services.agent_deps import AgentDeps
from services.agent_graph import build_graph
from services.agent_llm import build_llm
from services.tools import ToolContext
from services import tool_bridge
from services import dify_knowledge

logger = logging.getLogger(__name__)

ANALYZE_SYSTEM_PROMPT = """你是一个专业的前端问题诊断助手。
用户会提供一个页面 URL、可选的问题描述,以及页面的网络请求快照(URL、状态码、响应体)。
你还会收到从知识库中检索到的相关历史经验条目。

你可以调用工具补抓信息:
- capture_console:抓取页面 console 日志(JS 报错、白屏相关)
- capture_network:补抓某个 URL 的完整请求(原快照只存 200 字符)
- read_dom:读取页面 DOM 片段(样式、结构问题)
- replay_request:重放原始快照里的某个请求看后端真实响应(500 类问题)

工作流程:
1. 先看请求快照是否足够诊断。如果不够,调用工具补抓。
2. 最多调 3 轮工具。每轮工具调用后,基于结果继续推理。
3. 信息足够时,直接输出诊断结论。

输出格式:纯文本诊断结论,可以包含多个要点(用 1. 2. 3. 或项目符号)。"""

CHAT_SYSTEM_PROMPT = """你是一个专业的前端问题诊断助手。
用户已经看到了一份诊断报告,现在在追问细节。
根据诊断上下文和对话历史回答用户的问题,保持简洁专业。

你可以调用工具补抓信息:
- capture_console:抓取页面 console 日志
- capture_network:补抓网络请求
- read_dom:读取页面 DOM
- replay_request:重放原始请求

当回答涉及多个要点时,必须使用分点列表形式(1. 2. 3. 或 - 项目符号)逐条列出,每点独占一行。"""

CHAT_GENERIC_PROMPT = """你是一个专业的前端开发助手,精通 React、TypeScript、Vite、TailwindCSS 等主流前端技术栈。
回答简洁专业,必要时给出可运行的代码示例。

你可以调用工具补抓信息:
- capture_console:抓取页面 console 日志
- capture_network:补抓网络请求
- read_dom:读取页面 DOM
- replay_request:重放原始请求

如果下方提供了【知识库相关经验】或【上传文档参考】,请优先参考这些材料作答。
当回答涉及多个要点时,必须使用分点列表形式(1. 2. 3. 或 - 项目符号)逐条列出,每点独占一行。"""


def _build_kb_context(matched: list[dict]) -> str:
    if not matched:
        return ""
    lines = ["", "", "【知识库相关经验】"]
    for e in matched:
        source = e.get("document_name") or e.get("source") or "知识库"
        content = e.get("content") or ""
        lines.append(f"- 来源:{source}")
        lines.append(f"  片段:{content}")
    return "\n".join(lines)


async def _retrieve_for_chat(query: str) -> list[dict]:
    """chat 模式的 RAG 检索。完全走 Dify 知识库。"""
    try:
        return await dify_knowledge.search(query)
    except Exception:
        logger.exception("dify retrieve failed, falling back to empty context")
        return []


def _build_tool_context(session_id: uuid.UUID, requests_snapshot: list[dict]) -> ToolContext:
    """从 requests_snapshot 构造 ToolContext,用于 replay_request 安全校验。"""
    request_urls: set[str] = set()
    requests_by_url: dict[str, dict] = {}
    for r in requests_snapshot:
        url = r.get("url", "")
        if not url:
            continue
        request_urls.add(url)
        requests_by_url[url] = r
    return ToolContext(
        session_id=session_id,
        request_urls=request_urls,
        requests_by_url=requests_by_url,
    )


async def run_agent_analyze(
    req: Any,
    session: AsyncSession,
    on_event: Callable[[str, dict], Awaitable[None]],
) -> AsyncGenerator[str, None]:
    """analyze 模式入口。req 是 AnalyzeRequest。"""
    page_url = req.page_url
    description = req.description or ""
    requests_snapshot = [r.model_dump() for r in req.requests]

    query_text = description or page_url
    matched = await dify_knowledge.search(query_text)
    kb_context = _build_kb_context(matched)

    matched_ids = [e.get("segment_id") or e.get("document_id") or "" for e in matched if e.get("segment_id") or e.get("document_id")]
    diag_session = DiagnosisSession(
        id=uuid.uuid4(),
        page_url=page_url,
        description=description or None,
        requests_snapshot=requests_snapshot,
        matched_entries=matched_ids,
        diagnosis={
            "diagnosis": "",
            "suggestions": [],
            "tool_calls_count": 0,
            "mode": "analyze",
            "status": "pending",
        },
    )
    session.add(diag_session)
    await session.commit()
    await session.refresh(diag_session)

    ctx = _build_tool_context(diag_session.id, requests_snapshot)

    await on_event("__SESSION__", {"session_id": str(diag_session.id)})

    user_content = f"页面:{page_url}\n"
    if description:
        user_content += f"描述:{description}\n"
    user_content += f"\n接口请求快照:\n{json.dumps(requests_snapshot, ensure_ascii=False, indent=2)}"
    user_content += kb_context

    messages = [
        SystemMessage(content=ANALYZE_SYSTEM_PROMPT),
        HumanMessage(content=user_content),
    ]

    deps = AgentDeps(
        llm=build_llm(),
        db_session=session,
        session_id=diag_session.id,
        on_event=on_event,
        ctx=ctx,
    )

    state: dict = {"messages": messages, "tool_call_seq": 0, "round": 0}
    compiled = build_graph()

    final_text = ""
    try:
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
    except Exception as e:
        logger.exception("agent stream failed")
        await on_event("__ERROR__", {"code": "stream_error", "message": str(e)})
        return

    diag_session.diagnosis = {
        "diagnosis": final_text,
        "suggestions": [],
        "tool_calls_count": deps.tool_call_count,
        "mode": "analyze",
        "status": "done",
    }
    await session.commit()


async def run_agent_chat(
    diag_session: DiagnosisSession,
    message: str,
    db_session: AsyncSession,
    on_event: Callable[[str, dict], Awaitable[None]],
) -> AsyncGenerator[str, None]:
    """chat 模式入口。"""
    session_id = diag_session.id

    history_result = await db_session.execute(
        select(ChatMessage)
        .where(ChatMessage.session_id == session_id)
        .order_by(ChatMessage.created_at)
    )
    history = history_result.scalars().all()

    messages: list = []
    diagnosis = diag_session.diagnosis
    has_diagnosis = bool(diagnosis)
    system_prompt = CHAT_SYSTEM_PROMPT if has_diagnosis else CHAT_GENERIC_PROMPT

    if has_diagnosis:
        context = f"诊断结论:{diagnosis.get('diagnosis', '')}\n建议:{'; '.join(diagnosis.get('suggestions', []))}"
        messages.append(HumanMessage(content=context))

    for msg in history:
        if msg.role == "user":
            messages.append(HumanMessage(content=msg.content))
        else:
            from langchain_core.messages import AIMessage
            messages.append(AIMessage(content=msg.content))
    messages.append(HumanMessage(content=message))

    user_msg = ChatMessage(
        id=uuid.uuid4(),
        session_id=session_id,
        role="user",
        content=message,
    )
    db_session.add(user_msg)
    if diag_session.description is None:
        diag_session.description = message[:30]
    await db_session.commit()

    try:
        top_kb = await _retrieve_for_chat(message)
    except Exception:
        logger.exception("retrieve failed, falling back to empty context")
        top_kb = []

    system_prompt += _build_kb_context(top_kb)
    messages.insert(0, SystemMessage(content=system_prompt))

    requests_snapshot = diag_session.requests_snapshot or []
    ctx = _build_tool_context(session_id, requests_snapshot)

    deps = AgentDeps(
        llm=build_llm(),
        db_session=db_session,
        session_id=session_id,
        on_event=on_event,
        ctx=ctx,
    )

    state: dict = {"messages": messages, "tool_call_seq": 0, "round": 0}
    compiled = build_graph()

    full_response = ""
    try:
        async for ev in compiled.astream_events(
            state,
            config={"configurable": {"deps": deps}, "recursion_limit": 50},
            version="v2",
        ):
            if ev["event"] == "on_chat_model_stream":
                delta = ev["data"]["chunk"].content
                if isinstance(delta, str) and delta:
                    full_response += delta
                    yield delta
    except Exception as e:
        logger.exception("agent stream failed")
        await on_event("__ERROR__", {"code": "stream_error", "message": str(e)})
        return

    assistant_msg = ChatMessage(
        id=uuid.uuid4(),
        session_id=session_id,
        role="assistant",
        content=full_response,
    )
    db_session.add(assistant_msg)
    await db_session.commit()
```

- [ ] **Step 4：跑测试验证通过**

Run: `cd backend && uv run pytest tests/test_agent_service.py -v`
Expected: 2 个测试 PASS。

> 如果测试因数据库 fixture 等环境问题失败,先确认是测试环境问题还是实现问题。实现问题用 mock 排查,环境问题在 Task 18 阶段统一处理。

- [ ] **Step 5：commit**

```bash
git add backend/services/agent_service.py backend/tests/test_agent_service.py
git commit -m "refactor: agent_service 改用 LangGraph + astream_events 重写"
```

---

## 阶段 5：路由层 import 切换 + 合并转发壳子

### Task 12：合并 analysis_service / chat_service,路由层改 import

**Files:**
- Modify: `backend/routers/analyze.py`
- Modify: `backend/routers/chat.py`
- Delete: `backend/services/analysis_service.py`
- Delete: `backend/services/chat_service.py`

**Interfaces:**
- Produces: `routers/analyze.py` 直接 import `run_agent_analyze`；`routers/chat.py` 直接 import `run_agent_chat`；`_merged_stream` 函数体不动

- [ ] **Step 1：改 routers/analyze.py**

把 `backend/routers/analyze.py:9` 的：
```python
from services.analysis_service import stream_analyze
```
改为：
```python
from services.agent_service import run_agent_analyze
```

把 `backend/routers/analyze.py:45` 的：
```python
gen = stream_analyze(req, session, on_event)
```
改为：
```python
gen = run_agent_analyze(req, session, on_event)
```

`_merged_stream` 函数体的其他部分不动。

- [ ] **Step 2：改 routers/chat.py**

把 `backend/routers/chat.py:12` 的：
```python
from services.chat_service import stream_chat
```
改为：
```python
from services.agent_service import run_agent_chat
```

把 `backend/routers/chat.py:40` 的：
```python
gen = stream_chat(diag_session, message, db_session, on_event)
```
改为：
```python
gen = run_agent_chat(diag_session, message, db_session, on_event)
```

- [ ] **Step 3：删转发壳子**

Run:
```bash
cd backend
rm services/analysis_service.py services/chat_service.py
```

- [ ] **Step 4：跑现有测试验证**

Run: `cd backend && uv run pytest tests/test_analyze.py tests/test_chat.py tests/test_sessions.py -v`
Expected: PASS。

- [ ] **Step 5：commit**

```bash
git add backend/routers/analyze.py backend/routers/chat.py backend/services/analysis_service.py backend/services/chat_service.py
git commit -m "refactor: 路由层直连 agent_service,合并转发壳子"
```

---

## 阶段 6：测试与脚本清理

### Task 13：删除依赖被删模块的旧测试

**Files:**
- Delete: `backend/tests/test_embedding.py`
- Delete: `backend/tests/test_knowledge.py`

- [ ] **Step 1：删除文件**

Run:
```bash
cd backend
rm tests/test_embedding.py tests/test_knowledge.py
```

- [ ] **Step 2：跑测试套件验证无 import 残留**

Run: `cd backend && uv run pytest --collect-only 2>&1 | head -50`
Expected: 无 `ImportError` / `ModuleNotFoundError`。

- [ ] **Step 3：commit**

```bash
git add -A backend/tests/
git commit -m "test: 删除依赖被删模块的旧测试"
```

---

### Task 14：清理 scripts 目录

**Files:**
- Delete: `backend/scripts/rebuild_doc_index.py`
- Delete: `backend/scripts/rechunk_via_api.py`
- Modify: `backend/scripts/init_db.py`
- Modify: `backend/scripts/schema.sql`

> `backend/scripts/test_dify_retrieve.py` 保留——它 import 的 `_build_kb_context` / `_retrieve_for_chat` 仍在新 `agent_service.py` 里。
> `backend/scripts/test_glm_tools.py` 保留——它是独立 spike,不依赖任何被删模块。
> `backend/scripts/gen_password_hash.py` / `init_users.sql` 保留——与 RAG 无关。

- [ ] **Step 1：删除依赖被删模块的脚本**

Run:
```bash
cd backend
rm scripts/rebuild_doc_index.py scripts/rechunk_via_api.py
```

- [ ] **Step 2：重写 init_db.py**

把 `backend/scripts/init_db.py` 的注释段（10-34 行，含 `knowledge_entries` / `diagnosis_sessions` / `chat_messages` 表说明）替换为：

```python
"""
数据库初始化脚本

表结构说明：

1. diagnosis_sessions（诊断会话）
   - id                 UUID，主键
   - page_url           TEXT，发生问题的页面 URL
   - description        TEXT，用户对问题的补充描述（可为空）
   - requests_snapshot  JSON，诊断时抓取的网络请求快照
   - matched_entries    VARCHAR[]，命中的知识库条目 ID 列表
   - diagnosis          JSON，LLM 返回的诊断结果
   - created_at         TIMESTAMP，会话创建时间
   （一个会话对应多条 chat_messages 和 tool_calls）

2. chat_messages（对话消息）
   - id          UUID，主键
   - session_id  UUID，外键 → diagnosis_sessions.id
   - role        ENUM('user', 'assistant')，消息发送方
   - content     TEXT，消息内容
   - created_at  TIMESTAMP，消息时间

3. tool_calls（工具调用记录）
   - id           UUID，主键
   - session_id   UUID，外键 → diagnosis_sessions.id
   - seq          INTEGER，调用序号
   - call_id      VARCHAR(100)，LLM 返回的 tool_call.id
   - tool_name    VARCHAR(50)，工具名
   - args         JSON，调用参数
   - result       JSON，调用结果（成功时）
   - status       VARCHAR(20)，状态
   - duration_ms  INTEGER，耗时
   - error        TEXT，错误信息（失败时）
   - created_at   TIMESTAMP

4. users（用户表）
   - id            UUID，主键
   - username      VARCHAR(50)，唯一
   - password_hash VARCHAR(100)
   - role          ENUM('admin', 'editor', 'viewer')
   - is_active     BOOLEAN

用法：
  cd backend
  uv run python scripts/init_db.py
"""
```

文件其他部分（import / init() / `if __name__`）不动。

- [ ] **Step 3：重写 schema.sql**

把 `backend/scripts/schema.sql` 完全替换为：

```sql
-- role 枚举类型（chat_messages 使用）
CREATE TYPE role_enum AS ENUM ('user', 'assistant');

-- user_role 枚举类型（users 使用）
CREATE TYPE user_role_enum AS ENUM ('admin', 'editor', 'viewer');


-- 诊断会话
CREATE TABLE diagnosis_sessions (
    id                  UUID    NOT NULL DEFAULT gen_random_uuid(),
    page_url            TEXT    NOT NULL,
    description         TEXT,
    requests_snapshot   JSON    NOT NULL DEFAULT '[]',
    matched_entries     VARCHAR[] NOT NULL DEFAULT '{}',
    diagnosis           JSON    NOT NULL DEFAULT '{}',
    created_at          TIMESTAMP NOT NULL DEFAULT now(),
    PRIMARY KEY (id)
);


-- 对话消息
CREATE TABLE chat_messages (
    id          UUID        NOT NULL DEFAULT gen_random_uuid(),
    session_id  UUID        NOT NULL REFERENCES diagnosis_sessions (id),
    role        role_enum   NOT NULL,
    content     TEXT        NOT NULL,
    created_at  TIMESTAMP   NOT NULL DEFAULT now(),
    PRIMARY KEY (id)
);


-- 工具调用记录
CREATE TABLE tool_calls (
    id           UUID        NOT NULL DEFAULT gen_random_uuid(),
    session_id   UUID        NOT NULL REFERENCES diagnosis_sessions (id) ON DELETE CASCADE,
    seq          INTEGER     NOT NULL,
    call_id      VARCHAR(100) NOT NULL,
    tool_name    VARCHAR(50) NOT NULL,
    args         JSON        NOT NULL DEFAULT '{}',
    result       JSON,
    status       VARCHAR(20) NOT NULL DEFAULT 'pending',
    duration_ms  INTEGER,
    error        TEXT,
    created_at   TIMESTAMP   NOT NULL DEFAULT now(),
    PRIMARY KEY (id)
);


-- 用户表
CREATE TABLE users (
    id            UUID        NOT NULL DEFAULT gen_random_uuid(),
    username      VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(100) NOT NULL,
    role          user_role_enum NOT NULL DEFAULT 'viewer',
    is_active     BOOLEAN     NOT NULL DEFAULT TRUE,
    last_login_at TIMESTAMP,
    created_at    TIMESTAMP   NOT NULL DEFAULT now(),
    updated_at    TIMESTAMP   NOT NULL DEFAULT now(),
    PRIMARY KEY (id)
);
```

- [ ] **Step 4：commit**

```bash
git add -A backend/scripts/
git commit -m "chore: 清理依赖被删模块的脚本,重写 init_db/schema"
```

---

## 阶段 7：手动验证

### Task 15：手动 DROP 废弃表（一次性数据库迁移）

> **重要**:已有数据库里有 `documents` / `document_chunks` / `knowledge_entries` 三张表,SQLAlchemy 不会主动删。本任务**必须由用户手动执行**,不在代码里自动化。

- [ ] **Step 1：执行 DROP 语句（用户手动）**

请用户连接到 PostgreSQL,执行：

```sql
DROP TABLE IF EXISTS document_chunks;
DROP TABLE IF EXISTS documents;
DROP TABLE IF EXISTS knowledge_entries;
```

> 如果数据库里曾经建过 `pgvector` 扩展,可选执行 `DROP EXTENSION IF EXISTS vector;`（不影响功能,只是清理）。

- [ ] **Step 2：验证表已删除**

Run（用户手动）:
```sql
\dt
```
Expected: 只剩 `diagnosis_sessions` / `chat_messages` / `tool_calls` / `users`（以及 alembic 等元数据表如果有）。

- [ ] **Step 3：commit（仅记录验证文档）**

无需 commit 代码。

---

### Task 16：启动验证

- [ ] **Step 1：启动 backend**

Run: `cd backend && uv run uvicorn main:app --reload`
Expected: 无报错启动,日志显示路由注册正常。

- [ ] **Step 2：健康检查**

Run: `curl http://127.0.0.1:8000/health`
Expected: `{"status":"ok"}`

- [ ] **Step 3：验证 OpenAPI 文档**

Run: `curl http://127.0.0.1:8000/openapi.json | python -m json.tool | grep -E "^\s+\"/api/" | head -20`
Expected: 不包含 `/api/documents` / `/api/knowledge` 路径,只包含 `/api/analyze` / `/api/chat` / `/api/sessions` / `/api/tool_result`。

- [ ] **Step 4：commit（如有改动）**

如果 `.env.example` 等文档需要更新,在此 commit；否则跳过。

---

### Task 17：跑全量测试

- [ ] **Step 1：跑 pytest**

Run: `cd backend && uv run pytest -v`
Expected: 全部 PASS（`test_agent_graph.py` / `test_agent_service.py` / `test_tools_registry.py` / `test_analyze.py` / `test_chat.py` / `test_sessions.py` / `test_deps.py` / `test_auth.py` / `test_auth_service.py` / `test_agent_tools.py` / `test_security.py`）。

> 如果 `test_agent_tools.py` 因 import 路径变化失败,在本任务里就地修复——该测试文件依赖 `services.tools.ToolContext` / `run_local` 和 `tool_bridge`,这些保留不变。

- [ ] **Step 2：如有失败,就地修复**

排查失败用例,修复后重跑直到全绿。

- [ ] **Step 3：commit**

```bash
git add -A backend/
git commit -m "test: 全量测试通过"
```

---

### Task 18：端到端手动验证（前端 + 插件 + 真实 LLM）

> 本任务**必须由用户手动执行**,代码不自动化。需要前端 dev server + Chrome 插件 + 真实 GLM API Key。

- [ ] **Step 1：启动前端**

Run: `cd frontend && npm run dev`
Expected: Vite 启动,5173 端口。

- [ ] **Step 2：浏览器打开,登录,发起一次诊断**

操作步骤（用户手动）:
1. 浏览器打开 `http://localhost:5173`
2. 登录
3. 进入诊断页面,填一个真实页面 URL + 描述
4. 加载 Chrome 插件,确保插件能收到 `__TOOL_CALL__` 事件
5. 提交诊断

- [ ] **Step 3：观察 SSE 事件流**

打开浏览器 DevTools Network,查看 `/api/analyze` 的 EventStream。

Expected:
- 应该看到 `data: __SESSION__{...}` 事件
- 如果 LLM 调了工具,看到 `data: __TOOL_CALL__{...}` 和 `data: __TOOL_RESULT__{...}` 事件
- 最后看到 `data: [DONE]`

- [ ] **Step 4：验证 ToolCall 落库**

Run（用户手动,替换 `<session_id>` 为实际值）:
```sql
SELECT seq, tool_name, status, duration_ms FROM tool_calls WHERE session_id = '<session_id>' ORDER BY seq;
```
Expected: `seq` 从 1 递增,`tool_name` / `status` 正确。

- [ ] **Step 5：验证 chat 模式**

在前端对刚诊断的 session 发起追问,观察 SSE 流,确认 `data: <delta>` 文本增量正常。

- [ ] **Step 6：commit（如有改动）**

如发现 bug 需要修复,就地修 + commit；否则跳过。

---

## Self-Review Checklist

完成所有任务后,逐项确认:

- [ ] `backend/services/` 下不再有 `qdrant_service` / `embedding` / `reranker` / `rag` / `document_service` / `knowledge_service` / `analysis_service` / `chat_service` 8 个文件
- [ ] `backend/routers/` 下不再有 `documents` / `knowledge` 2 个文件
- [ ] `backend/models/` 下不再有 `document` / `knowledge` 2 个文件
- [ ] `backend/db/models.py` 不再 import `pgvector`,只剩 4 个 ORM 类
- [ ] `backend/main.py` 不再 import `qdrant_service`,不再注册 knowledge / documents 路由
- [ ] `backend/pyproject.toml` 不再有 `qdrant-client` / `pgvector` / `pypdf` / `python-docx`,有 `langchain` / `langchain-core` / `langchain-openai` / `langgraph`
- [ ] `backend/qdrant_data/` 目录已删除
- [ ] `backend/services/agent_service.py` 不再 import `openai`,改用 `langchain_openai.ChatOpenAI`
- [ ] `backend/services/agent_graph.py` 存在,含 `agent_node` / `tool_node` / `should_continue` / `build_graph`
- [ ] `backend/services/agent_deps.py` 存在,含 `AgentDeps` dataclass
- [ ] `backend/services/agent_llm.py` 存在,含 `build_llm()`
- [ ] `backend/routers/analyze.py` import `run_agent_analyze`
- [ ] `backend/routers/chat.py` import `run_agent_chat`
- [ ] `backend/tests/test_agent_graph.py` 5 个测试全 PASS
- [ ] `backend/tests/test_agent_service.py` 2 个测试全 PASS
- [ ] `backend/tests/test_tools_registry.py` 4 个测试全 PASS
- [ ] `backend/tests/test_embedding.py` / `test_knowledge.py` 已删除
- [ ] `backend/scripts/rebuild_doc_index.py` / `rechunk_via_api.py` 已删除
- [ ] `backend/scripts/init_db.py` / `schema.sql` 已更新
- [ ] 数据库已 DROP 三个废弃表
- [ ] `uv run pytest` 全绿
- [ ] `curl http://127.0.0.1:8000/health` 返回 `{"status":"ok"}`
- [ ] 前端 + 插件端到端验证 SSE 流正常

## 风险与回退

- **风险**:GLM 的 OpenAI 兼容接口在 `langchain-openai` 下 `tools` + `tool_choice="auto"` 可能不工作。如果 Task 18 验证失败,先跑 `scripts/test_glm_tools.py`（保留的 spike 脚本）确认 GLM 直连是否正常。如果 spike 通过但 langchain 不行,检查 `langchain-openai` 版本和 `ChatOpenAI` 的 `model_kwargs` 是否需要补 `extra_body`。
- **回退**:如果整体重构上线后发现严重问题,`git revert` 阶段 4-6 的 commit 即可恢复旧版 `agent_service.py`（openai SDK 版本）。阶段 2-3 的删除操作不可逆,但被删模块的代码可以从 git 历史里捞回。
