from datetime import datetime, timezone
from uuid import uuid4

from app.db.mongo import get_database


def _now() -> datetime:
    return datetime.now(timezone.utc)


def _gen_session_id() -> str:
    return str(uuid4())


class SessionStore:
    async def create_session(self, title: str | None = None) -> dict:
        session_id = _gen_session_id()
        now = _now()
        doc = {
            "session_id": session_id,
            "title": title or "新会话",
            "created_at": now,
            "updated_at": now,
            "user_id": None,
            "metadata": {},
        }
        await get_database().sessions.insert_one(doc)
        doc.pop("_id", None)
        return doc

    async def list_sessions(self) -> list[dict]:
        cursor = get_database().sessions.find(
            {}, {"_id": 0}
        ).sort("updated_at", -1)
        return await cursor.to_list(length=None)

    async def get_session(self, session_id: str) -> dict | None:
        doc = await get_database().sessions.find_one(
            {"session_id": session_id}, {"_id": 0}
        )
        return doc

    async def update_session_title(
        self, session_id: str, title: str
    ) -> dict | None:
        await get_database().sessions.update_one(
            {"session_id": session_id},
            {"$set": {"title": title, "updated_at": _now()}},
        )
        return await self.get_session(session_id)

    async def delete_session(self, session_id: str) -> bool:
        await get_database().messages.delete_many(
            {"session_id": session_id}
        )
        result = await get_database().sessions.delete_one(
            {"session_id": session_id}
        )
        return result.deleted_count > 0

    async def add_message(
        self,
        session_id: str,
        role: str,
        content: str,
        tool_calls: list | None = None,
        error: str | None = None,
    ) -> dict:
        doc = {
            "session_id": session_id,
            "role": role,
            "content": content,
            "tool_calls": tool_calls or [],
            "created_at": _now(),
            "error": error,
        }
        await get_database().messages.insert_one(doc)
        doc.pop("_id", None)
        await self.update_session_timestamp(session_id)
        return doc

    async def list_messages(self, session_id: str) -> list[dict]:
        cursor = (
            get_database()
            .messages.find({"session_id": session_id}, {"_id": 0})
            .sort("created_at", 1)
        )
        return await cursor.to_list(length=None)

    async def update_session_timestamp(self, session_id: str) -> None:
        await get_database().sessions.update_one(
            {"session_id": session_id},
            {"$set": {"updated_at": _now()}},
        )


session_store = SessionStore()
