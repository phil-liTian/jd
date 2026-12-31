'''
Author: phil
Date: 2026-08-06 15:09:51
'''
"""agent 运行时依赖,通过 RunnableConfig.configurable 注入到 LangGraph 节点。"""
from dataclasses import dataclass
from typing import Awaitable, Callable

from langchain_core.language_models import BaseChatModel
from sqlalchemy.ext.asyncio import AsyncSession

from services.tools import ToolContext


@dataclass
class AgentDeps:
    """节点函数通过 config['configurable']['deps'] 拿到这个对象。"""
    llm: BaseChatModel
    db_session: AsyncSession
    session_id: str
    on_event: Callable[[str, dict], Awaitable[None]]
    ctx: ToolContext
    max_rounds: int = 3
    tool_call_count: int = 0
