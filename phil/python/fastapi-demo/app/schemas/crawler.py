from pydantic import BaseModel


class ArticleDetail(BaseModel):
    title: str
    url: str
    summary: str | None = None
    published_at: str | None = None
    tags: list[str] = []
    content: str = ""
    author: str | None = None


class CrawlResult(BaseModel):
    total: int
    articles: list[ArticleDetail]
    crawled_at: str


class CrawlTaskResponse(BaseModel):
    task_id: str
    status: str


class CrawlStatusResponse(BaseModel):
    task_id: str
    status: str
    result: CrawlResult | None = None
    error: str | None = None
