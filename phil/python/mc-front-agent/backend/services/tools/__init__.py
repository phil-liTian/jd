"""工具注册表。

导出:
- TOOLS: list[StructuredTool] - 给 LangChain 1.x 的 agent 生态用(可视化、state schemas 等)
- TOOL_SPECS: list[dict] - 原始 OpenAI 兼容 schema,给 ChatOpenAI.bind_tools() 用
- REMOTE_TOOLS / LOCAL_TOOLS - 工具分类
- ToolContext / run_local - 本地执行入口
"""
from langchain_core.tools import StructuredTool

from services.tools.capture_console import SCHEMA as _capture_console_schema
from services.tools.capture_network import SCHEMA as _capture_network_schema
from services.tools.read_dom import SCHEMA as _read_dom_schema
from services.tools.replay_request import (
    SCHEMA as _replay_request_schema,
    run as _replay_run,
    ToolContext,
)


REMOTE_TOOLS: set[str] = {"capture_console", "capture_network", "read_dom"}
LOCAL_TOOLS: set[str] = {"replay_request"}

# 原始 OpenAI 兼容 schema dict,直接喂给 ChatOpenAI.bind_tools()
TOOL_SPECS: list[dict] = [
    _capture_console_schema,
    _capture_network_schema,
    _read_dom_schema,
    _replay_request_schema,
]


def _schema_to_structured_tool(schema: dict) -> StructuredTool:
    """把现有 SCHEMA dict 包装成 StructuredTool。

    实际执行不走 StructuredTool._run:
    - remote 工具走 tool_bridge.call_plugin(等插件 POST /api/tool_result 回填 Future)
    - local 工具走 tool_bridge.call_local
    StructuredTool 在这里只是给 LangChain 生态一个"工具元数据"的统一句柄。
    """
    func_spec = schema["function"]
    name = func_spec["name"]
    description = func_spec.get("description", "")

    async def _placeholder(**_kwargs):
        raise NotImplementedError(
            f"tool {name} 不应通过 StructuredTool._run 执行,请走 tool_bridge"
        )

    return StructuredTool.from_function(
        coroutine=_placeholder,
        name=name,
        description=description,
    )


TOOLS: list[StructuredTool] = [
    _schema_to_structured_tool(s) for s in TOOL_SPECS
]


async def run_local(tool_name: str, args: dict, ctx: ToolContext) -> dict:
    """本地执行工具。当前只有 replay_request。"""
    if tool_name == "replay_request":
        return await _replay_run(args, ctx)
    raise NotImplementedError(f"tool {tool_name} is not local-executable")
