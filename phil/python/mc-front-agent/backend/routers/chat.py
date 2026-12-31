'''
Author: phil
Date: 2026-08-06 15:19:59
'''
'''
Author: phil
Date: 2026-08-06 15:19:59
'''
"""对话追问 SSE 路由。"""
import asyncio
import json
import logging
from fastapi import APIRouter, Depends, HTTPException
from fastapi.responses import StreamingResponse
from sqlalchemy import select
from sqlalchemy.ext.asyncio import AsyncSession
from db.engine import get_session
from db.models import Session
from models.chat import ChatRequest
from services.agent_service import run_agent_chat
from core.mallcoo_deps import get_mallcoo_user_id

logger = logging.getLogger(__name__)

router = APIRouter(prefix="/api", tags=["chat"])


@router.post("/chat")
async def chat(
    req: ChatRequest,
    session: AsyncSession = Depends(get_session),
    user_id: str = Depends(get_mallcoo_user_id),
):
    result = await session.execute(
        select(Session).where(
            Session.id == req.session_id,
            Session.user_id == user_id,
        )
    )
    diag_session = result.scalar_one_or_none()
    if not diag_session:
        raise HTTPException(status_code=404, detail="Session not found")

    return StreamingResponse(
        _merged_stream(diag_session, req.message, session),
        media_type="text/event-stream",
        headers={"Cache-Control": "no-cache", "X-Accel-Buffering": "no"},
    )


async def _merged_stream(diag_session, message, db_session):
    """合并文本增量和工具事件,统一 SSE 输出。"""
    queue: asyncio.Queue = asyncio.Queue()

    async def on_event(event: str, data: dict) -> None:
        await queue.put((event, data))

    gen = run_agent_chat(diag_session, message, db_session, on_event)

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
                payload = json.dumps(data, ensure_ascii=False)
                yield f"data: {event}{payload}\n\n"
    finally:
        if not task.done():
            task.cancel()
        try:
            await task
        except (asyncio.CancelledError, Exception):
            pass
