from datetime import datetime, timezone, timedelta
from pydantic import BaseModel, field_serializer

BEIJING_TZ = timezone(timedelta(hours=8))


def to_beijing_str(value: datetime) -> str:
    if value.tzinfo is None:
        value = value.replace(tzinfo=timezone.utc)
    return value.astimezone(BEIJING_TZ).strftime("%Y-%m-%d %H:%M:%S")


class ChatMessageOut(BaseModel):
    id: str
    role: str
    content: str
    created_at: datetime

    model_config = {"from_attributes": True}

    @field_serializer("created_at")
    def _serialize_created_at(self, value: datetime) -> str:
        return to_beijing_str(value)


class SessionListItem(BaseModel):
    id: str
    description: str | None
    created_at: datetime

    model_config = {"from_attributes": True}

    @field_serializer("created_at")
    def _serialize_created_at(self, value: datetime) -> str:
        return to_beijing_str(value)


class SessionListResponse(BaseModel):
    items: list[SessionListItem]
    total: int
    page: int
    page_size: int


class SessionDetail(BaseModel):
    id: str
    description: str | None
    created_at: datetime
    messages: list[ChatMessageOut]

    model_config = {"from_attributes": True}

    @field_serializer("created_at")
    def _serialize_created_at(self, value: datetime) -> str:
        return to_beijing_str(value)


class SessionCreateResponse(BaseModel):
    id: str
    created_at: datetime

    model_config = {"from_attributes": True}

    @field_serializer("created_at")
    def _serialize_created_at(self, value: datetime) -> str:
        return to_beijing_str(value)