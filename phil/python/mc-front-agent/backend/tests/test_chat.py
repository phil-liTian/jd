"""chat 路由层基础测试。

chat 已收敛到 agent_service.run_agent_chat(Level 1 LangGraph 实现)。
本文件只测 /api/chat 路由层的基本 404 行为。
"""
import pytest
import uuid


@pytest.mark.asyncio
async def test_chat_requires_valid_session(client):
    resp = await client.post("/api/chat", json={
        "session_id": str(uuid.uuid4()),
        "message": "这是什么问题？",
    })
    assert resp.status_code == 404
