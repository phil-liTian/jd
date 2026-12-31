import pytest


@pytest.fixture(autouse=True)
def reset_mongo_client():
    """每个测试前重置 motor 客户端，避免跨测试复用已关闭 event loop 的客户端"""
    from app.db import mongo
    mongo._client = None
    yield
    mongo._client = None


@pytest.fixture
def session_store():
    from app.db.session_store import session_store as ss
    return ss
