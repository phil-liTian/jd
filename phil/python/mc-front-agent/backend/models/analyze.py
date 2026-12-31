from uuid import UUID
from pydantic import BaseModel


class RequestSnapshot(BaseModel):
    url: str
    method: str
    status: int
    response_body: dict | list | str | None = None


class AnalyzeRequest(BaseModel):
    page_url: str
    description: str | None = None
    requests: list[RequestSnapshot]


class MatchedEntry(BaseModel):
    id: UUID
    symptom: str
    cause: str
    solution: str
    tags: list[str]


class AnalyzeResponse(BaseModel):
    session_id: UUID
    matched_entries: list[MatchedEntry]
    diagnosis: str
    suggestions: list[str]
