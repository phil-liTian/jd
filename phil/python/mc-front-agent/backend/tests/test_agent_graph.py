"""agent_graph 节点测试:用 mock 验证节点逻辑,不真实调 LLM。"""
import uuid
import pytest
from unittest.mock import AsyncMock, MagicMock

from langchain_core.messages import AIMessage

from services.agent_deps import AgentDeps
from services.agent_graph import agent_node, tool_node, should_continue, build_graph
from services.tools import ToolContext


def _make_deps(on_event=None) -> AgentDeps:
    return AgentDeps(
        llm=MagicMock(),
        db_session=MagicMock(),
        session_id=uuid.uuid4(),
        on_event=on_event or AsyncMock(),
        ctx=ToolContext(session_id=uuid.uuid4()),
        max_rounds=3,
        tool_call_count=0,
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
    assert should_continue(state, {"configurable": {"deps": _make_deps()}}) == END


def test_should_continue_round_exceeds_max():
    """round > max_rounds 时即使有 tool_calls 也 END。"""
    state = {
        "messages": [AIMessage(content="", tool_calls=[{"name": "x", "args": {}, "id": "1"}])],
        "round": 4,
        "tool_call_seq": 0,
    }
    assert should_continue(state, {"configurable": {"deps": _make_deps()}}) == END


from langgraph.graph import END


@pytest.mark.asyncio
async def test_tool_node_executes_local_tool_and_increments_count(monkeypatch):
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

    import services.agent_graph as ag
    monkeypatch.setattr(ag.tool_bridge, "call_local", AsyncMock(return_value={"status": "ok", "result": {"x": 1}}))
    monkeypatch.setattr(ag, "_persist_tool_call", AsyncMock())

    last_msg = AIMessage(
        content="",
        tool_calls=[{"name": "replay_request", "args": {"url": "http://api.example.com/users", "method": "GET"}, "id": "c1"}],
    )
    state = {"messages": [last_msg], "round": 1, "tool_call_seq": 0}
    result = await tool_node(state, {"configurable": {"deps": deps}})

    assert deps.tool_call_count == 1
    assert len(result["messages"]) == 1
    assert result["tool_call_seq"] == 1
    # 应该推了 __TOOL_RESULT__ 事件
    assert any(e[0] == "__TOOL_RESULT__" for e in events)


def test_build_graph_returns_compiled():
    """build_graph 返回可编译的图,有 astream_events 方法。"""
    g = build_graph()
    assert g is not None
    assert hasattr(g, "astream_events")
