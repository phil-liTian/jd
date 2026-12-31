import pytest
import pytest_asyncio
from httpx import AsyncClient, ASGITransport
from sqlalchemy import text
from sqlalchemy.ext.asyncio import create_async_engine, async_sessionmaker
from db.engine import Base, get_session
from main import app

TEST_DATABASE_URL = "postgresql+asyncpg://litian.phil@localhost:5432/diagnosis_test"

_test_engine = create_async_engine(TEST_DATABASE_URL, echo=False)
_TestSessionLocal = async_sessionmaker(_test_engine, expire_on_commit=False)


async def _truncate_all(session) -> None:
    # 测试代码可能调用 session.commit()，使得 begin/rollback 失效。
    # 用 TRUNCATE CASCADE 在每个测试前后清表，保证数据隔离。
    table_names = ", ".join(f'"{t.name}"' for t in reversed(Base.metadata.sorted_tables))
    await session.execute(text(f"TRUNCATE TABLE {table_names} RESTART IDENTITY CASCADE"))
    await session.commit()


@pytest_asyncio.fixture(loop_scope="session", scope="session", autouse=True)
async def setup_test_db():
    async with _test_engine.begin() as conn:
        await conn.run_sync(Base.metadata.drop_all)
        await conn.run_sync(Base.metadata.create_all)
    yield
    async with _test_engine.begin() as conn:
        await conn.run_sync(Base.metadata.drop_all)
    await _test_engine.dispose()


@pytest_asyncio.fixture(loop_scope="session")
async def db_session():
    async with _TestSessionLocal() as session:
        await _truncate_all(session)
        try:
            yield session
        finally:
            await _truncate_all(session)


@pytest_asyncio.fixture(loop_scope="session")
async def client(db_session):
    async def override_get_session():
        yield db_session
    app.dependency_overrides[get_session] = override_get_session
    async with AsyncClient(transport=ASGITransport(app=app), base_url="http://test") as c:
        yield c
    app.dependency_overrides.clear()
