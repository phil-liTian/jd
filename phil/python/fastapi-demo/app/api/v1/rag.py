import json

import redis
from fastapi import APIRouter, HTTPException

from app.core.config import settings
from app.schemas.crawler import ArticleDetail, CrawlResult
from app.schemas.rag import IngestResponse, QueryRequest, QueryResponse
from app.schemas.response import ApiResponse
from app.services import rag_service
from app.tasks.crawler_tasks import LATEST_RESULT_KEY

router = APIRouter(prefix="/rag", tags=["rag"])


@router.post("/ingest", response_model=ApiResponse[IngestResponse])
async def ingest_from_redis():
    """从 Redis 读取最新爬取结果，分块向量化后写入 Qdrant。"""
    r = redis.from_url(settings.REDIS_URL, decode_responses=True)
    raw = r.get(LATEST_RESULT_KEY)
    if not raw:
        raise HTTPException(status_code=404, detail="尚无爬取结果，请先调用 /crawler/run")

    crawl_result = CrawlResult(**json.loads(raw))
    chunks_written = rag_service.ingest(crawl_result.articles)
    return ApiResponse.ok(IngestResponse(chunks_written=chunks_written), "入库完成")


@router.post("/query", response_model=ApiResponse[QueryResponse])
async def query(body: QueryRequest):
    """向量检索 + Claude 回答。"""
    if not settings.ANTHROPIC_API_KEY:
        raise HTTPException(status_code=503, detail="ANTHROPIC_API_KEY 未配置")
    answer = rag_service.query(body.question, body.top_k)
    return ApiResponse.ok(QueryResponse(answer=answer))
