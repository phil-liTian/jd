import pytest
from core.security import hash_password, verify_password, create_access_token, decode_token


def test_hash_and_verify_password():
    hashed = hash_password("Admin@123")
    assert hashed != "Admin@123"
    assert verify_password("Admin@123", hashed) is True
    assert verify_password("wrong", hashed) is False


def test_create_and_decode_token(monkeypatch):
    monkeypatch.setenv("JWT_SECRET", "test-secret")
    monkeypatch.setenv("JWT_ALGORITHM", "HS256")
    monkeypatch.setenv("JWT_EXPIRE_HOURS", "1")
    token = create_access_token("admin", "admin")
    payload = decode_token(token)
    assert payload["sub"] == "admin"
    assert payload["role"] == "admin"
    assert "exp" in payload


def test_decode_invalid_token_raises():
    with pytest.raises(Exception):
        decode_token("not-a-jwt")
