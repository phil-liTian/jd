import pytest
from datetime import datetime
from db.models import User
from core.security import hash_password
from services.auth_service import authenticate


@pytest.mark.asyncio
async def test_authenticate_success(db_session):
    user = User(username="bob", password_hash=hash_password("Secret123"), role="editor")
    db_session.add(user)
    await db_session.commit()
    result = await authenticate(db_session, "bob", "Secret123")
    assert result is not None
    assert result.username == "bob"
    assert result.last_login_at is not None


@pytest.mark.asyncio
async def test_authenticate_wrong_password(db_session):
    user = User(username="bob", password_hash=hash_password("Secret123"), role="editor")
    db_session.add(user)
    await db_session.commit()
    assert await authenticate(db_session, "bob", "wrong") is None


@pytest.mark.asyncio
async def test_authenticate_inactive_user(db_session):
    user = User(username="bob", password_hash=hash_password("Secret123"), role="editor", is_active=False)
    db_session.add(user)
    await db_session.commit()
    assert await authenticate(db_session, "bob", "Secret123") is None


@pytest.mark.asyncio
async def test_authenticate_unknown_user(db_session):
    assert await authenticate(db_session, "nobody", "x") is None
