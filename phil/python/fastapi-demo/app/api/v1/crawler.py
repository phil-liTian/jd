import json

import redis
from fastapi import APIRouter, HTTPException

from app.core.config import settings
from app.schemas.crawler import CrawlResult, CrawlStatusResponse, CrawlTaskResponse
from app.schemas.response import ApiResponse
from app.tasks.celery_app import celery_app
from app.tasks.crawler_tasks import LATEST_RESULT_KEY, crawl_starchase

router = APIRouter(prefix="/crawler", tags=["crawler"])


@router.post("/run", response_model=ApiResponse[CrawlTaskResponse])
async def run_crawler():
    task = crawl_starchase.delay()
    return ApiResponse.ok(
        CrawlTaskResponse(task_id=task.id, status="PENDING"),
        "爬虫任务已提交",
    )


@router.get("/status/{task_id}", response_model=ApiResponse[CrawlStatusResponse])
async def get_task_status(task_id: str):
    result = celery_app.AsyncResult(task_id)
    status = result.status

    if status == "SUCCESS":
        return ApiResponse.ok(
            CrawlStatusResponse(
                task_id=task_id,
                status=status,
                result=CrawlResult(**result.result),
            )
        )
    elif status == "FAILURE":
        return ApiResponse.ok(
            CrawlStatusResponse(
                task_id=task_id,
                status=status,
                error=str(result.result),
            )
        )
    else:
        return ApiResponse.ok(CrawlStatusResponse(task_id=task_id, status=status))


@router.get("/results", response_model=ApiResponse[CrawlResult])
async def get_latest_results():
    r = redis.from_url(settings.REDIS_URL, decode_responses=True)
    raw = r.get(LATEST_RESULT_KEY)
    if not raw:
        raise HTTPException(status_code=404, detail="尚无爬取结果，请先调用 /crawler/run")
    return ApiResponse.ok(CrawlResult(**json.loads(raw)))
