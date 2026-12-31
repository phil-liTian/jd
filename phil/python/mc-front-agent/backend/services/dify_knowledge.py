"""Dify 知识库检索客户端。

通过 Dify dataset retrieve API 检索指定知识库,作为 RAG 的唯一来源。
"""
import os
import logging
from typing import Any

import httpx

logger = logging.getLogger(__name__)

_BASE_URL = os.getenv("DIFY_BASE_URL", "").rstrip("/")
_API_KEY = os.getenv("DIFY_API_KEY", "")
_DATASET_ID = os.getenv("DIFY_DATASET_ID", "")
_DEFAULT_STRATEGY = os.getenv("DIFY_RETRIEVE_STRATEGY", "hybrid")
_DEFAULT_TOP_K = int(os.getenv("DIFY_TOP_K", "5"))
_TIMEOUT = 30.0


def _is_configured() -> bool:
    return bool(_BASE_URL and _API_KEY and _DATASET_ID)


async def search(
    query: str,
    top_k: int = _DEFAULT_TOP_K,
    retrieve_strategy: str = _DEFAULT_STRATEGY,
) -> list[dict]:
    """检索 Dify 知识库,返回标准化条目列表。

    返回字段:content, document_name, document_id, segment_id, score。
    未配置或出错时返回空列表,不抛异常。
    """
    if not _is_configured():
        logger.warning("dify knowledge not configured, skip retrieval")
        return []

    url = f"{_BASE_URL}/datasets/{_DATASET_ID}/retrieve"
    payload: dict[str, Any] = {
        "query": query,
        "retrieve_strategy": retrieve_strategy,
        "top_k": top_k,
        "score_threshold_enabled": False,
    }
    try:
        async with httpx.AsyncClient(timeout=_TIMEOUT) as client:
            resp = await client.post(
                url,
                headers={
                    "Authorization": f"Bearer {_API_KEY}",
                    "Content-Type": "application/json",
                },
                json=payload,
            )
            resp.raise_for_status()
    except httpx.HTTPError as exc:
        logger.exception("dify retrieve failed: %s", exc)
        return []

    data = resp.json()
    records = data.get("records", [])
    results: list[dict] = []
    for rec in records:
        seg = rec.get("segment") or {}
        doc = seg.get("document") or {}
        results.append({
            "content": seg.get("content", ""),
            "document_name": doc.get("name", "未知文档"),
            "document_id": doc.get("id"),
            "segment_id": seg.get("id"),
            "score": rec.get("score", 0.0),
        })
    return results
