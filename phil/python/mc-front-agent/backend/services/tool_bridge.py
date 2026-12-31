"""工具调用桥接层。

职责:
- 对 REMOTE_TOOLS (capture_console / capture_network / read_dom):注册 session_id+call_id → Future,
  等 SSE 把 __TOOL_CALL__ 推给前端,前端转发给插件执行,插件 POST /api/tool_result 回传结果。
- 对 LOCAL_TOOLS (replay_request):直接调 tools.run_local,不走 Future。
- 30s 超时,失败重试 1 次(新 call_id,重新推 __TOOL_CALL__)。
"""
import uuid
import asyncio
import logging
from typing import Awaitable, Callable

from services.tools import run_local, ToolContext

logger = logging.getLogger(__name__)

_TIMEOUT = 30.0


async def call_plugin(
    session_id: uuid.UUID,
    tool_call_id: str,
    tool_name: str,
    args: dict,
    on_event: Callable[[str, dict], Awaitable[None]],
) -> dict:
    """等插件回传结果。30s 超时,失败重试 1 次。

    call_id 复用 LLM 返回的 tool_call.id,保证 messages 里 tool_call_id 对得上。
    重试时用 f"{call_id}_retry" 作为新 call_id(旧 Future 已 done,不能复用),
    但 messages 列表只 append 一条 tool 消息(用原始 id),重试只是传输层补救。
    """
    result = await _call_once(session_id, tool_call_id, tool_name, args, on_event)
    if result["status"] == "ok":
        return result

    retry_call_id = f"{tool_call_id}_retry"
    logger.info("tool %s timeout, retrying with call_id=%s", tool_name, retry_call_id)
    result = await _call_once(session_id, retry_call_id, tool_name, args, on_event, is_retry=True)
    if result["status"] == "ok":
        return result

    return {"status": "error", "error": "tool timeout after retry", "result": None}


async def _call_once(
    session_id: uuid.UUID,
    call_id: str,
    tool_name: str,
    args: dict,
    on_event: Callable[[str, dict], Awaitable[None]],
    is_retry: bool = False,
) -> dict:
    fut: asyncio.Future = asyncio.get_event_loop().create_future()
    _PENDING[(session_id, call_id)] = fut

    await on_event("__TOOL_CALL__", {
        "call_id": call_id,
        "tool_name": tool_name,
        "args": args,
        "retry": is_retry,
    })

    try:
        result = await asyncio.wait_for(fut, timeout=_TIMEOUT)
        return result
    except asyncio.TimeoutError:
        return {"status": "error", "error": "tool timeout", "result": None}
    finally:
        _PENDING.pop((session_id, call_id), None)


async def submit_tool_result(session_id: uuid.UUID, call_id: str, result: dict) -> bool:
    """POST /api/tool_result 的处理函数调用。返回是否成功解析到等待中的 Future。"""
    fut = _PENDING.get((session_id, call_id))
    if fut is None or fut.done():
        return False
    fut.set_result(result)
    return True


async def call_local(tool_name: str, args: dict, ctx: ToolContext) -> dict:
    """本地执行 replay_request。"""
    return await run_local(tool_name, args, ctx)


# 内存映射: (session_id, call_id) → Future
_PENDING: dict[tuple[uuid.UUID, str], asyncio.Future] = {}
