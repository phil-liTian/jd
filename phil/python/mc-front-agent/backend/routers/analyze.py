"""诊断主流程 SSE 路由。"""
import json
import logging
from fastapi import APIRouter, Depends
from fastapi.responses import StreamingResponse
from sqlalchemy.ext.asyncio import AsyncSession
from db.engine import get_session

from models.analyze import AnalyzeRequest
from services.agent_service import run_agent_analyze
from core.mallcoo_deps import get_mallcoo_user_id

logger = logging.getLogger(__name__)

router = APIRouter(prefix="/api", tags=["analyze"])


@router.post("/analyze")
async def analyze(
    req: AnalyzeRequest,
    session: AsyncSession = Depends(get_session),
    user_id: str = Depends(get_mallcoo_user_id),
):
    """诊断主流程。返回 SSE 流:
    - data: <delta>               文本增量
    - data: __TOOL_CALL__<json>   工具调用请求(前端转发给插件执行)
    - data: __TOOL_RESULT__<json> 工具执行结果
    - data: __ERROR__<json>       错误事件
    - data: [DONE]                流结束
    """
    return StreamingResponse(
        _merged_stream(req, session, user_id),
        media_type="text/event-stream",
        headers={"Cache-Control": "no-cache", "X-Accel-Buffering": "no"},
    )


async def _merged_stream(req, session, user_id):
    """合并文本增量和工具事件,统一 SSE 输出。

    agent 生成器 yield 文本增量,同时通过 on_event 回调推送工具事件。
    二者都写入同一个 queue,主循环从 queue 读并 yield SSE。
    生成器结束后发 [DONE]。
    """
    import asyncio
    queue: asyncio.Queue = asyncio.Queue()

    async def on_event(event: str, data: dict) -> None:
        await queue.put((event, data))

    gen = run_agent_analyze(req, session, on_event, user_id=user_id)

    async def drain_gen():
        try:
            async for delta in gen:
                if delta:
                    await queue.put(("text", delta))
        except Exception as e:
            logger.exception("agent stream failed")
            await queue.put(("__ERROR__", {"code": "stream_error", "message": str(e)}))
        finally:
            await queue.put(("__DONE__", {}))

    task = asyncio.create_task(drain_gen())

    try:
        while True:
            event, data = await queue.get()
            if event == "text":
                yield f"data: {data}\n\n"
            elif event == "__DONE__":
                yield "data: [DONE]\n\n"
                break
            else:
                # event 形如 "__TOOL_CALL__" / "__TOOL_RESULT__" / "__ERROR__"
                payload = json.dumps(data, ensure_ascii=False)
                yield f"data: {event}{payload}\n\n"
    finally:
        if not task.done():
            task.cancel()
        try:
            await task
        except (asyncio.CancelledError, Exception):
            pass
