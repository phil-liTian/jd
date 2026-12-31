"""LangGraph StateGraph 定义:agent 节点 + tool 节点 + 条件边。"""
import json
import time
import uuid
import logging
from typing import Annotated, TypedDict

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
