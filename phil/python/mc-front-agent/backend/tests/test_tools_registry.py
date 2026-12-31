"""tools 注册表测试:验证 StructuredTool 列表与 TOOL_SPECS 一致。"""
from services.tools import TOOLS, TOOL_SPECS, REMOTE_TOOLS, LOCAL_TOOLS


def test_tools_count():
    assert len(TOOLS) == 4


def test_tool_specs_count_and_names():
    assert len(TOOL_SPECS) == 4
    names = {t["function"]["name"] for t in TOOL_SPECS}
    assert names == {"capture_console", "capture_network", "read_dom", "replay_request"}


def test_remote_and_local_disjoint():
    assert REMOTE_TOOLS.isdisjoint(LOCAL_TOOLS)
    assert REMOTE_TOOLS == {"capture_console", "capture_network", "read_dom"}
    assert LOCAL_TOOLS == {"replay_request"}


def test_tools_match_tool_specs():
    """TOOLS 里每个 StructuredTool 的 name/description 与 TOOL_SPECS 对应。"""
    spec_by_name = {s["function"]["name"]: s for s in TOOL_SPECS}
    for tool in TOOLS:
        assert tool.name in spec_by_name
        spec = spec_by_name[tool.name]
        assert tool.description == spec["function"].get("description", "")
