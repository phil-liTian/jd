from pydantic import BaseModel


class IngestRequest(BaseModel):
    articles: list[dict]


class IngestResponse(BaseModel):
    chunks_written: int


class QueryRequest(BaseModel):
    question: str
    top_k: int = 5


class QueryResponse(BaseModel):
    answer: str
