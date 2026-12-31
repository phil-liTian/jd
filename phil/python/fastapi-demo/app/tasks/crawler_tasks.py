import json

import redis

from app.core.config import settings
from app.services import crawler_service
from app.tasks.celery_app import celery_app

LATEST_RESULT_KEY = "crawler:latest_result"


@celery_app.task(bind=True, name="crawl_starchase")
def crawl_starchase(self) -> dict:
    result = crawler_service.run_crawl()
    result_dict = result.model_dump()

    # 将最新结果缓存到 Redis，供 /results 端点直接读取
    r = redis.from_url(settings.REDIS_URL, decode_responses=True)
    r.set(LATEST_RESULT_KEY, json.dumps(result_dict))

    return result_dict
