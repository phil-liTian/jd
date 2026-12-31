"""sessions 路由测试。

通过直接创建 DiagnosisSession 测 session 列表/详情/404。
"""
import pytest
import uuid
from datetime import datetime
from db.models import DiagnosisSession


@pytest.mark.asyncio
async def test_list_sessions(client, db_session):
    """直接插入一条 session,测列表接口。"""
    diag = DiagnosisSession(
        id=uuid.uuid4(),
        page_url="http://example.com/sessions-test",
        description="测试",
        requests_snapshot=[],
        matched_entries=[],
        diagnosis={"diagnosis": "测试", "suggestions": []},
    )
    db_session.add(diag)
    await db_session.commit()

    resp = await client.get("/api/sessions")
    assert resp.status_code == 200
    data = resp.json()
    assert "items" in data
    assert data["total"] >= 1


@pytest.mark.asyncio
async def test_get_session_detail(client, db_session):
    diag = DiagnosisSession(
        id=uuid.uuid4(),
        page_url="http://example.com/detail",
        description="详情测试",
        requests_snapshot=[],
        matched_entries=[],
        diagnosis={"diagnosis": "详情测试", "suggestions": ["s1"]},
    )
    db_session.add(diag)
    await db_session.commit()

    resp = await client.get(f"/api/sessions?id={diag.id}")
    assert resp.status_code == 200
    data = resp.json()
    assert data["id"] == str(diag.id)
    assert data["page_url"] == "http://example.com/detail"
    assert "messages" in data


@pytest.mark.asyncio
async def test_get_session_not_found(client):
    resp = await client.get(f"/api/sessions?id={uuid.uuid4()}")
    assert resp.status_code == 404
