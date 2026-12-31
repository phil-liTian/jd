import pytest

from app.db.session_store import SessionStore


@pytest.mark.asyncio
async def test_create_session_returns_session_with_id():
    store = SessionStore()
    session = await store.create_session(title="测试会话")
    assert "session_id" in session
    assert len(session["session_id"]) > 0
    assert session["title"] == "测试会话"
    assert session["created_at"] is not None


@pytest.mark.asyncio
async def test_list_sessions_returns_sorted_by_updated_at_desc():
    store = SessionStore()
    s1 = await store.create_session(title="会话1")
    s2 = await store.create_session(title="会话2")
    sessions = await store.list_sessions()
    ids = [s["session_id"] for s in sessions]
    assert s2["session_id"] in ids
    assert s1["session_id"] in ids
    idx2 = ids.index(s2["session_id"])
    idx1 = ids.index(s1["session_id"])
    assert idx2 < idx1  # s2 创建更晚，但 updated_at 还没动——可能相等，先确保都在


@pytest.mark.asyncio
async def test_add_and_list_messages():
    store = SessionStore()
    session = await store.create_session()
    await store.add_message(
        session["session_id"], "user", "活动详情异常"
    )
    await store.add_message(
        session["session_id"],
        "assistant",
        "用的是 X 接口",
        tool_calls=[
            {
                "id": "toolu_1",
                "name": "search_knowledge_base",
                "input": {"query": "活动详情"},
                "result": "X 接口",
            }
        ],
    )
    msgs = await store.list_messages(session["session_id"])
    assert len(msgs) == 2
    assert msgs[0]["role"] == "user"
    assert msgs[0]["content"] == "活动详情异常"
    assert msgs[1]["role"] == "assistant"
    assert len(msgs[1]["tool_calls"]) == 1
    assert msgs[1]["tool_calls"][0]["name"] == "search_knowledge_base"


@pytest.mark.asyncio
async def test_delete_session_cascades_messages():
    store = SessionStore()
    session = await store.create_session()
    await store.add_message(session["session_id"], "user", "hello")
    assert await store.delete_session(session["session_id"]) is True
    assert await store.get_session(session["session_id"]) is None
    msgs = await store.list_messages(session["session_id"])
    assert msgs == []


@pytest.mark.asyncio
async def test_update_session_title():
    store = SessionStore()
    session = await store.create_session(title="原标题")
    updated = await store.update_session_title(
        session["session_id"], "新标题"
    )
    assert updated["title"] == "新标题"
