from uuid import UUID
from pydantic import BaseModel


class ToolResultRequest(BaseModel):
    """插件执行完工具后,POST 回传结果。"""
    session_id: UUID
    call_id: str
    result: dict  # {status: "ok"|"error", result?: ..., error?: ...}
