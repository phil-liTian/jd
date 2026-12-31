"""POST /api/tool_result: 插件执行完工具后回传结果。"""
import logging
from fastapi import APIRouter, Depends, HTTPException
from sqlalchemy.ext.asyncio import AsyncSession
from db.engine import get_session
from models.tool import ToolResultRequest
from services import tool_bridge

logger = logging.getLogger(__name__)

router = APIRouter(prefix="/api", tags=["tool"])


@router.post("/tool_result")
async def submit_tool_result(
    req: ToolResultRequest,
    session: AsyncSession = Depends(get_session),
):
    ok = await tool_bridge.submit_tool_result(req.session_id, req.call_id, req.result)
    if not ok:
        # 没有等待中的 Future(可能超时已取消,或 call_id 不匹配)
        logger.warning(
            "tool_result no pending future: session=%s call_id=%s",
            req.session_id, req.call_id,
        )
        raise HTTPException(status_code=409, detail="no pending tool call for this call_id")
    return {"ok": True}
