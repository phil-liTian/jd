from unittest.mock import AsyncMock, patch

import pytest

from app.rag.dify_client import Chunk
from app.tools import search_knowledge_base
from app.tools.registry import (
    execute_tool,
    get_tool_def,
    list_tool_schemas,
)


@pytest.mark.asyncio
async def test_schema_registered():
    tool_def = await get_tool_def("search_knowledge_base")
    assert tool_def is not None
    assert tool_def.schema["name"] == "search_knowledge_base"
    assert "query" in tool_def.schema["input_schema"]["properties"]


def test_list_tool_schemas_includes_search():
    schemas = list_tool_schemas()
    names = [s["name"] for s in schemas]
    assert "search_knowledge_base" in names


@pytest.mark.asyncio
async def test_execute_returns_formatted_chunks():
    fake_chunks = [
        Chunk(text="活动详情接口是 X", score=0.89, metadata={"document_name": "doc1.md"}),
        Chunk(text="防刷配置在 Y", score=0.72, metadata={"document_name": "doc2.md"}),
    ]
    with patch.object(
        search_knowledge_base.dify_client,
        "search",
        new=AsyncMock(return_value=fake_chunks),
    ):
        result = await execute_tool(
            "search_knowledge_base", {"query": "活动详情"}
        )
    assert result.is_error is False
    assert "活动详情接口是 X" in result.content
    assert "防刷配置在 Y" in result.content
    assert "score: 0.89" in result.content


@pytest.mark.asyncio
async def test_execute_returns_empty_message_when_no_chunks():
    with patch.object(
        search_knowledge_base.dify_client,
        "search",
        new=AsyncMock(return_value=[]),
    ):
        result = await execute_tool(
            "search_knowledge_base", {"query": "不存在的"}
        )
    assert result.is_error is False
    assert "未检索到相关内容" in result.content


@pytest.mark.asyncio
async def test_execute_returns_error_on_dify_failure():
    with patch.object(
        search_knowledge_base.dify_client,
        "search",
        new=AsyncMock(side_effect=Exception("连接超时")),
    ):
        result = await execute_tool(
            "search_knowledge_base", {"query": "anything"}
        )
    assert result.is_error is True
    assert "知识库检索失败" in result.content
    assert "连接超时" in result.content


@pytest.mark.asyncio
async def test_execute_returns_error_for_empty_query():
    result = await execute_tool(
        "search_knowledge_base", {"query": ""}
    )
    assert result.is_error is True
    assert "query 不能为空" in result.content


@pytest.mark.asyncio
async def test_execute_tool_unknown_name():
    result = await execute_tool("nonexistent_tool", {})
    assert result.is_error is True
    assert "未知工具" in result.content
