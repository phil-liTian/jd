"""旧测试:基于 /api/analyze 返回 JSON 的旧契约。

升级到 Level 1 后 /api/analyze 改为 SSE 流,这些测试不再适用。
新测试见 test_agent_tools.py(单元测试)和 E2E 手动验证。
"""
import pytest


@pytest.mark.asyncio
async def test_analyze_now_returns_sse_stream(client):
    """/api/analyze 改为 SSE 流,响应 content-type 应为 text/event-stream。"""
    resp = await client.post("/api/analyze", json={
        "page_url": "http://example.com/page",
        "requests": [{"url": "/api/data", "method": "GET", "status": 200, "response_body": {}}],
    })
    assert resp.status_code == 200
    assert "text/event-stream" in resp.headers.get("content-type", "")
