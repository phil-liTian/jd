"""统一 agent loop。诊断(analyze)和对话(chat)共用同一套 LangGraph + 工具池。

接口:
    run_agent_analyze(req, session, on_event) -> AsyncGenerator[str, None]
    run_agent_chat(diag_session, message, session, on_event) -> AsyncGenerator[str, None]

调用方需提供 on_event 回调,用于把工具调用事件推给前端 SSE 流。
"""
import json
import uuid
import logging
from typing import AsyncGenerator, Awaitable, Callable, Any

from sqlalchemy import select
from sqlalchemy.ext.asyncio import AsyncSession
from langchain_core.messages import HumanMessage, SystemMessage, AIMessage, BaseMessage

from db.models import Session, ChatMessage
from services.agent_deps import AgentDeps
from services.agent_graph import build_graph
from services.agent_llm import build_llm
from services.tools import ToolContext
from services import dify_knowledge
from prompts import ANALYZE_SYSTEM_PROMPT, CHAT_SYSTEM_PROMPT

logger = logging.getLogger(__name__)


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


def _build_tool_context(session_id: str, requests_snapshot: list[dict]) -> ToolContext:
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


async def _stream_graph(
    compiled,
    initial_messages: list[BaseMessage],
    deps: AgentDeps,
) -> AsyncGenerator[str, None]:
    """运行 compiled graph,yield LLM 输出的文本增量。"""
    state = {"messages": initial_messages, "tool_call_seq": 0, "round": 0}
    config = {"configurable": {"deps": deps}, "recursion_limit": 20}

    try:
        async for ev in compiled.astream_events(state, config=config, version="v2"):
            if ev["event"]== "on_chat_model_stream":
                chunk = ev["data"].get("chunk")
                if chunk and getattr(chunk, "content", None):
                    yield chunk.content
    except Exception as e:
        logger.exception("agent graph failed")
        await deps.on_event("__ERROR__", {"code": "agent_error", "message": str(e)})


async def run_agent_analyze(
    req: Any,
    db_session: AsyncSession,
    on_event: Callable[[str, dict], Awaitable[None]],
    user_id: str | None = None,
) -> AsyncGenerator[str, None]:
    """analyze 模式入口。req 是 AnalyzeRequest。"""
    page_url = req.page_url
    description = req.description or ""
    requests_snapshot = [r.model_dump() for r in req.requests]

    query_text = description or page_url
    matched = await dify_knowledge.search(query_text)
    kb_context = _build_kb_context(matched)

    # 创建 Session
    diag_session = Session(
        id=str(uuid.uuid4()),
        user_id=user_id,
        description=description or None,
    )
    db_session.add(diag_session)
    await db_session.commit()
    await db_session.refresh(diag_session)

    ctx = _build_tool_context(diag_session.id, requests_snapshot)

    # 通知 popup session_id,用于回传 tool_result
    await on_event("__SESSION__", {"session_id": str(diag_session.id)})

    user_content = f"页面:{page_url}\n"
    if description:
        user_content += f"描述:{description}\n"
    user_content += f"\n接口请求快照:\n{json.dumps(requests_snapshot, ensure_ascii=False, indent=2)}"
    user_content += kb_context

    initial_messages: list[BaseMessage] = [
        SystemMessage(content=ANALYZE_SYSTEM_PROMPT),
        HumanMessage(content=user_content),
    ]

    llm = build_llm()
    deps = AgentDeps(
        llm=llm,
        db_session=db_session,
        session_id=diag_session.id,
        on_event=on_event,
        ctx=ctx,
        max_rounds=3,
        tool_call_count=0,
    )
    compiled = build_graph()

    async for delta in _stream_graph(compiled, initial_messages, deps):
        yield delta


async def run_agent_chat(
    diag_session: Session,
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

    initial_messages: list[BaseMessage] = [SystemMessage(content=CHAT_SYSTEM_PROMPT)]

    for msg in history:
        if msg.role == "user":
            initial_messages.append(HumanMessage(content=msg.content))
        elif msg.role == "assistant":
            initial_messages.append(AIMessage(content=msg.content))
    initial_messages.append(HumanMessage(content=message))

    user_msg = ChatMessage(
        id=str(uuid.uuid4()),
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

    if top_kb:
        initial_messages[0] = SystemMessage(content=CHAT_SYSTEM_PROMPT + _build_kb_context(top_kb))

    ctx = _build_tool_context(session_id, [])

    llm = build_llm()
    deps = AgentDeps(
        llm=llm,
        db_session=db_session,
        session_id=session_id,
        on_event=on_event,
        ctx=ctx,
        max_rounds=3,
        tool_call_count=0,
    )
    compiled = build_graph()

    full_response = ""
    async for delta in _stream_graph(compiled, initial_messages, deps):
        full_response += delta
        yield delta

    assistant_msg = ChatMessage(
        id=str(uuid.uuid4()),
        session_id=session_id,
        role="assistant",
        content=full_response,
    )
    db_session.add(assistant_msg)
    await db_session.commit()