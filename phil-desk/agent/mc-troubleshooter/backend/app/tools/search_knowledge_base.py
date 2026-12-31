from app.agent.schemas import ToolResult
from app.rag.dify_client import dify_client
from app.tools.registry import register_tool

SCHEMA = {
    "name": "search_knowledge_base",
    "description": "检索商场排障业务知识库。当用户问到接口位置、调用链路、商场活动/防刷配置等问题时调用。",
    "input_schema": {
        "type": "object",
        "properties": {
            "query": {
                "type": "string",
                "description": "检索关键词或问题描述",
            }
        },
        "required": ["query"],
    },
}


def format_chunks(chunks) -> str:
    if not chunks:
        return "未检索到相关内容"
    lines = []
    for i, c in enumerate(chunks, 1):
        lines.append(f"【检索结果 {i}】(score: {c.score:.2f})")
        lines.append(c.text)
        if c.metadata.get("document_name"):
            lines.append(f"(来源: {c.metadata['document_name']})")
        lines.append("")
    return "\n".join(lines).strip()


async def execute(input: dict) -> ToolResult:
    query = input.get("query", "")
    if not query:
        return ToolResult(content="query 不能为空", is_error=True)
    try:
        chunks = await dify_client.search(query, top_k=5)
        content = format_chunks(chunks)
        return ToolResult(content=content, is_error=False)
    except Exception as e:
        return ToolResult(
            content=f"知识库检索失败: {e}", is_error=True
        )


register_tool("search_knowledge_base", SCHEMA, execute)
