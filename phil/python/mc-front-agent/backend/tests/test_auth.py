import pytest
from db.models import User
from core.security import hash_password


@pytest.mark.asyncio
async def test_login_success(client, db_session):
    user = User(username="admin", password_hash=hash_password("Admin@123"), role="admin")
    db_session.add(user)
    await db_session.commit()
    resp = await client.post("/auth/login", json={"username": "admin", "password": "Admin@123"})
    assert resp.status_code == 200
    data = resp.json()
    assert data["access_token"]
    assert data["token_type"] == "bearer"
    assert data["username"] == "admin"
    assert data["role"] == "admin"


@pytest.mark.asyncio
async def test_login_wrong_password(client, db_session):
    user = User(username="admin", password_hash=hash_password("Admin@123"), role="admin")
    db_session.add(user)
    await db_session.commit()
    resp = await client.post("/auth/login", json={"username": "admin", "password": "wrong"})
    assert resp.status_code == 401
    assert "用户名或密码错误" in resp.json()["detail"]


@pytest.mark.asyncio
async def test_me_ok(client, db_session):
    user = User(username="admin", password_hash=hash_password("Admin@123"), role="admin")
    db_session.add(user)
    await db_session.commit()
    login_resp = await client.post("/auth/login", json={"username": "admin", "password": "Admin@123"})
    token = login_resp.json()["access_token"]
    resp = await client.get("/auth/me", headers={"Authorization": f"Bearer {token}"})
    assert resp.status_code == 200
    assert resp.json()["username"] == "admin"


@pytest.mark.asyncio
async def test_me_without_token(client):
    resp = await client.get("/auth/me")
    assert resp.status_code == 401
