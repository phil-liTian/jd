from unittest.mock import AsyncMock, patch

import httpx
import pytest

from app.rag.dify_client import Chunk, DifyClient


def _make_response(status: int = 200, payload: dict | None = None) -> httpx.Response:
    """构造带 request 的 httpx.Response，避免 raise_for_status 缺失 request 报错"""
    request = httpx.Request(
        "POST",
        "http://test.local/v1/datasets/test-ds/retrieve",
    )
    return httpx.Response(status, json=payload or {}, request=request)


@pytest.mark.asyncio
async def test_search_returns_chunks_from_response():
    fake_response = _make_response(
        200,
        payload={
            "records": [
                {
                    "segment": {"content": "活动详情接口是 X", "id": "s1"},
                    "score": 0.89,
                    "document": {"name": "活动接口文档.md"},
                },
                {
                    "segment": {"content": "防刷配置在 Y", "id": "s2"},
                    "score": 0.72,
                    "document": {"name": "防刷配置.md"},
                },
            ]
        },
    )
    client = DifyClient(
        base_url="http://test.local/v1",
        api_key="test-key",
        dataset_id="test-ds",
    )
    with patch.object(
        client.client, "post", new=AsyncMock(return_value=fake_response)
    ):
        chunks = await client.search("活动详情", top_k=5)

    assert len(chunks) == 2
    assert isinstance(chunks[0], Chunk)
    assert chunks[0].text == "活动详情接口是 X"
    assert chunks[0].score == 0.89
    assert chunks[0].metadata["document_name"] == "活动接口文档.md"


@pytest.mark.asyncio
async def test_search_returns_empty_when_no_records():
    fake_response = _make_response(200, payload={"records": []})
    client = DifyClient(
        base_url="http://test.local/v1",
        api_key="test-key",
        dataset_id="test-ds",
    )
    with patch.object(
        client.client, "post", new=AsyncMock(return_value=fake_response)
    ):
        chunks = await client.search("不存在的查询")
    assert chunks == []


@pytest.mark.asyncio
async def test_search_raises_on_http_error():
    fake_response = _make_response(500, payload={"error": "server error"})
    client = DifyClient(
        base_url="http://test.local/v1",
        api_key="test-key",
        dataset_id="test-ds",
    )
    with patch.object(
        client.client, "post", new=AsyncMock(return_value=fake_response)
    ):
        with pytest.raises(httpx.HTTPStatusError):
            await client.search("任何查询")


@pytest.mark.asyncio
async def test_search_sends_correct_request():
    fake_response = _make_response(200, payload={"records": []})
    client = DifyClient(
        base_url="http://test.local/v1",
        api_key="test-key",
        dataset_id="test-ds",
    )
    mock_post = AsyncMock(return_value=fake_response)
    with patch.object(client.client, "post", new=mock_post):
        await client.search("活动详情", top_k=3)

    mock_post.assert_awaited_once()
    args, kwargs = mock_post.call_args
    assert args[0] == "http://test.local/v1/datasets/test-ds/retrieve"
    assert kwargs["headers"] == {"Authorization": "Bearer test-key"}
    assert kwargs["json"] == {
        "query": "活动详情",
        "retrieve_strategy": "semantic_search",
        "top_k": 3,
    }
