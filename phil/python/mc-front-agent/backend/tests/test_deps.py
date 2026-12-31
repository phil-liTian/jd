import pytest
from db.models import User
from core.security import hash_password, create_access_token


@pytest.mark.asyncio
async def test_get_current_user_ok(client, db_session):
    user = User(username="alice", password_hash=hash_password("pw123"), role="admin")
    db_session.add(user)
    await db_session.commit()
    token = create_access_token("alice", "admin")
    resp = await client.get("/auth/me", headers={"Authorization": f"Bearer {token}"})
    assert resp.status_code == 200
    assert resp.json()["username"] == "alice"


@pytest.mark.asyncio
async def test_get_current_user_missing_token(client):
    resp = await client.get("/auth/me")
    assert resp.status_code == 401


@pytest.mark.asyncio
async def test_get_current_user_invalid_token(client):
    resp = await client.get("/auth/me", headers={"Authorization": "Bearer not-a-jwt"})
    assert resp.status_code == 401
