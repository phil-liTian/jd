"""单元测试:工具池 + tool_bridge + agent_service 核心循环。

不依赖真实 GLM / Ollama / Qdrant,全部 mock。
"""
import asyncio
import uuid
import pytest
from unittest.mock import AsyncMock, MagicMock, patch

from services.tools import ToolContext, run_local
from services.tools.replay_request import run as replay_run
from services import tool_bridge


@pytest.mark.asyncio
async def test_replay_request_url_not_in_snapshot():
    """URL 不在原始快照里 → 拒绝执行。"""
    ctx = ToolContext(
        session_id=uuid.uuid4(),
        request_urls={"http://api.example.com/users"},
        requests_by_url={"http://api.example.com/users": {"method": "GET"}},
    )
    result = await replay_run(
        {"url": "http://api.example.com/internal", "method": "GET"},
        ctx,
    )
    assert result["status"] == "error"
    assert "not in captured requests" in result["error"]


@pytest.mark.asyncio
async def test_replay_request_method_mismatch():
    """method 与原始快照不一致 → 拒绝执行。"""
    ctx = ToolContext(
        session_id=uuid.uuid4(),
        request_urls={"http://api.example.com/users"},
        requests_by_url={"http://api.example.com/users": {"method": "GET"}},
    )
    result = await replay_run(
        {"url": "http://api.example.com/users", "method": "POST"},
        ctx,
    )
    assert result["status"] == "error"
    assert "method mismatch" in result["error"]


@pytest.mark.asyncio
async def test_replay_request_success_with_body_truncation():
    """成功调用,响应 body 截断到 8KB。"""
    ctx = ToolContext(
        session_id=uuid.uuid4(),
        request_urls={"http://api.example.com/users"},
        requests_by_url={"http://api.example.com/users": {"method": "GET", "headers": {}}},
    )

    fake_resp = MagicMock()
    fake_resp.status_code = 200
    fake_resp.headers = {"content-type": "application/json"}
    fake_resp.text = "x" * 10000  # 10KB,超过 8KB 截断阈值

    fake_client = MagicMock()
    fake_client.request = AsyncMock(return_value=fake_resp)
    fake_client.__aenter__ = AsyncMock(return_value=fake_client)
    fake_client.__aexit__ = AsyncMock(return_value=None)

    with patch("services.tools.replay_request.httpx.AsyncClient", return_value=fake_client):
        result = await replay_run(
            {"url": "http://api.example.com/users", "method": "GET"},
            ctx,
        )
    assert result["status"] == "ok"
    assert len(result["result"]["body"]) == 8192
    assert result["result"]["body_truncated"] is True
    assert result["result"]["duration_ms"] >= 0


@pytest.mark.asyncio
async def test_tool_bridge_submit_resolves_future():
    """submit_tool_result 能解析等待中的 Future。"""
    session_id = uuid.uuid4()
    call_id = "test_call_1"

    fut = asyncio.get_event_loop().create_future()
    tool_bridge._PENDING[(session_id, call_id)] = fut

    ok = await tool_bridge.submit_tool_result(
        session_id, call_id, {"status": "ok", "result": {"entries": []}}
    )
    assert ok is True
    assert fut.result()["status"] == "ok"
    # 注:submit_tool_result 不负责清理 _PENDING,由 call_plugin 的 finally 清理
    # 这里只是验证 Future 已被 set_result


@pytest.mark.asyncio
async def test_tool_bridge_submit_unknown_call_id():
    """未知的 call_id → 返回 False,不抛异常。"""
    ok = await tool_bridge.submit_tool_result(
        uuid.uuid4(), "nonexistent", {"status": "ok"}
    )
    assert ok is False


@pytest.mark.asyncio
async def test_tool_bridge_call_plugin_timeout_retry(monkeypatch):
    """call_plugin 30s 超时后重试 1 次,仍失败则返回 error。

    为加速测试,monkeypatch 超时时间为 0.1s。
    """
    monkeypatch.setattr(tool_bridge, "_TIMEOUT", 0.1)

    session_id = uuid.uuid4()
    events = []

    async def on_event(event, data):
        events.append((event, data))

    # 没有任何 submit_tool_result,两次调用都会超时
    result = await tool_bridge.call_plugin(
        session_id, "call_1", "capture_console", {"level": "error"},
        on_event,
    )
    assert result["status"] == "error"
    assert "timeout" in result["error"]

    # 应该看到 2 次 __TOOL_CALL__ 事件(原始 + retry)
    tool_call_events = [e for e in events if e[0] == "__TOOL_CALL__"]
    assert len(tool_call_events) == 2
    assert tool_call_events[0][1]["retry"] is False
    assert tool_call_events[1][1]["retry"] is True


@pytest.mark.asyncio
async def test_tool_bridge_call_plugin_success_after_retry(monkeypatch):
    """call_plugin 第一次超时,重试时插件回传成功。"""
    monkeypatch.setattr(tool_bridge, "_TIMEOUT", 0.1)

    session_id = uuid.uuid4()
    events = []
    retry_call_id_holder = {"value": None}

    async def on_event(event, data):
        events.append((event, data))
        # 在重试时,异步把结果 submit 回去
        if event == "__TOOL_CALL__" and data.get("retry"):
            retry_call_id_holder["value"] = data["call_id"]
            asyncio.create_task(_delayed_submit(session_id, data["call_id"]))

    async def _delayed_submit(sid, cid):
        await asyncio.sleep(0.05)
        await tool_bridge.submit_tool_result(sid, cid, {"status": "ok", "result": {"entries": []}})

    result = await tool_bridge.call_plugin(
        session_id, "call_2", "capture_console", {"level": "error"},
        on_event,
    )
    assert result["status"] == "ok"
