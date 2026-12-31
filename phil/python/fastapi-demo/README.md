# FastAPI Demo

生产级 FastAPI 后台服务，承载用户认证、RAG 问答和爬虫调度三类业务。

## 技术栈

| 层面 | 选型 |
|---|---|
| Web 框架 | FastAPI 0.115+ |
| ASGI 服务器 | uvicorn |
| ORM | SQLAlchemy 2.x (async) |
| 数据库迁移 | alembic |
| 关系数据库 | PostgreSQL 16 |
| 向量数据库 | Qdrant |
| 爬虫 | httpx + BeautifulSoup |
| 任务队列 | Celery + Redis |
| 认证 | python-jose + passlib (JWT / bcrypt) |
| 配置管理 | pydantic-settings |
| 包管理 | uv |
| 测试 | pytest + httpx.AsyncClient |

## 快速开始

```bash
# 安装依赖
uv sync

# 复制并填写环境变量
cp .env.example .env

# 启动开发服务器（热重载）
uv run uvicorn app.main:app --reload --port 8000
```

## API 文档

服务启动后可通过以下地址访问文档：

| 地址 | 说明 |
|---|---|
| http://localhost:8000/docs | Swagger UI（内置，支持在线调试） |
| http://localhost:8000/redoc | ReDoc（内置，阅读体验更佳） |
| http://localhost:8000/scalar | Scalar（需安装 `scalar-fastapi`，UI 更现代） |
| http://localhost:8000/openapi.json | 原始 OpenAPI Schema |

**安装 Scalar（可选）：**

```bash
uv add scalar-fastapi
```

在 `app/main.py` 中挂载：

```python
from scalar_fastapi import get_scalar_api_reference

@app.get("/scalar", include_in_schema=False)
async def scalar_html():
    return get_scalar_api_reference(
        openapi_url=app.openapi_url,
        title=app.title,
    )
```

## 项目结构

```
app/
├── api/v1/          # 路由层（auth / rag / crawler）
├── core/            # 配置、JWT、公共依赖
├── models/          # SQLAlchemy ORM 模型
├── schemas/         # Pydantic 请求 / 响应 schema
├── services/        # 业务逻辑
├── db/              # 数据库会话与基类
├── tasks/           # Celery 异步任务
└── main.py          # 应用工厂
examples/            # Python 语法示例（学习用）
tests/               # pytest 集成测试
alembic/             # 数据库迁移脚本
scripts/sql/         # 手写 SQL 脚本（查询、数据修复、统计分析等）
```

## 常用命令

```bash
# 数据库迁移
uv run alembic revision --autogenerate -m "描述"
uv run alembic upgrade head

# 运行测试
uv run pytest -v

# 启动 Celery worker
uv run celery -A app.tasks worker --loglevel=info

# 代码格式化 & 检查
uv run ruff format .
uv run ruff check .
uv run mypy app/
```

## 环境变量

参考 `.env.example`，主要配置项：

```bash
DATABASE_URL=postgresql+asyncpg://user:pass@localhost:5432/dbname
REDIS_URL=redis://localhost:6379/0
SECRET_KEY=your-secret-key-here
QDRANT_URL=http://localhost:6333
OPENAI_API_KEY=sk-...          # 或 ANTHROPIC_API_KEY
```

## API 响应格式

所有接口统一返回：

```json
{
  "code": 0,
  "message": "success",
  "data": {}
}
```

错误时 `code` 为业务错误码（非 0），HTTP 状态码遵循语义（4xx / 5xx）。
