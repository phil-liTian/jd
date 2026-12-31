from dataclasses import dataclass
from typing import Awaitable, Callable

from app.agent.schemas import ToolResult


@dataclass
class ToolDef:
    schema: dict
    execute: Callable[[dict], Awaitable[ToolResult]]


TOOL_REGISTRY: dict[str, ToolDef] = {}


def register_tool(name: str, schema: dict, execute):
    TOOL_REGISTRY[name] = ToolDef(schema=schema, execute=execute)


async def get_tool_def(name: str) -> ToolDef | None:
    return TOOL_REGISTRY.get(name)


def list_tool_schemas() -> list[dict]:
    return [t.schema for t in TOOL_REGISTRY.values()]


async def execute_tool(name: str, input: dict) -> ToolResult:
    tool_def = TOOL_REGISTRY.get(name)
    if tool_def is None:
        return ToolResult(
            content=f"未知工具: {name}", is_error=True
        )
    return await tool_def.execute(input)
