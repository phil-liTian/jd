"""replay_request: 后端本地执行,重放原始请求快照里的某个请求。

安全限制:
- URL 必须在 ToolContext.request_urls 里(原始快照中出现过的 URL)
- method 必须与原始快照一致
- 响应 body 截断到 8KB,避免 LLM 上下文爆炸
"""
from __future__ import annotations
import time
import logging
from dataclasses import dataclass, field
import uuid
import httpx

logger = logging.getLogger(__name__)

_MAX_BODY = 8192
_TIMEOUT = 30.0


@dataclass
class ToolContext:
    """工具执行所需的上下文。"""
    session_id: uuid.UUID
    request_urls: set[str] = field(default_factory=set)
    requests_by_url: dict[str, dict] = field(default_factory=dict)


SCHEMA = {
    "type": "function",
    "function": {
        "name": "replay_request",
        "description": "重放某个原始请求快照里的请求,获取后端真实响应。当怀疑后端 500 / 数据错误时使用。",
        "parameters": {
            "type": "object",
            "properties": {
                "url": {"type": "string"},
                "method": {"type": "string", "description": "HTTP method, 必须与原快照一致"},
            },
            "required": ["url", "method"],
        },
    },
}


async def run(args: dict, ctx: ToolContext) -> dict:
    url = args.get("url", "")
    method = str(args.get("method", "")).upper()
    start = time.monotonic()

    if not url or not method:
        return {"status": "error", "error": "missing url or method", "duration_ms": 0}
    if url not in ctx.request_urls:
        return {"status": "error", "error": "URL not in captured requests", "duration_ms": 0}
    original = ctx.requests_by_url.get(url, {})
    if original.get("method", "").upper() != method:
        return {
            "status": "error",
            "error": f"method mismatch (original={original.get('method')})",
            "duration_ms": 0,
        }

    headers = original.get("headers") or {}
    body = original.get("body")
    try:
        async with httpx.AsyncClient(timeout=_TIMEOUT) as client:
            resp = await client.request(method, url, headers=headers, content=body)
    except httpx.HTTPError as e:
        logger.warning("replay_request failed: %s %s -> %s", method, url, e)
        return {
            "status": "error",
            "error": f"httpx error: {type(e).__name__}: {e}",
            "duration_ms": int((time.monotonic() - start) * 1000),
        }

    resp_body = resp.text[:_MAX_BODY]
    return {
        "status": "ok",
        "result": {
            "status": resp.status_code,
            "headers": dict(resp.headers),
            "body": resp_body,
            "body_truncated": len(resp.text) > _MAX_BODY,
            "duration_ms": int((time.monotonic() - start) * 1000),
        },
    }
