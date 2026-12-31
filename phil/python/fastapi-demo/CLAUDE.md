# FastAPI Demo — 项目说明

## 项目概述

生产级 FastAPI 后台服务，承载三类业务：
- **核心 API**：用户认证、通用业务接口，供前端消费
- **RAG 服务**：文档入库、向量检索、对话增强，通过 REST 接口暴露给前端
- **爬虫引擎**：按需/定时抓取，结果写入数据库或直接触发 RAG 入库流程

---

## 目录结构

```
fastapi-demo/
├── app/
│   ├── api/                  # 路由层，按版本隔离
│   │   └── v1/
│   │       ├── __init__.py
│   │       ├── auth.py       # 登录、注册、token 刷新
│   │       ├── rag.py        # 文档上传、检索问答
│   │       └── crawler.py    # 爬虫触发、任务状态查询
│   ├── core/                 # 框架基础设施
│   │   ├── config.py         # pydantic-settings 管理所有环境变量
│   │   ├── security.py       # JWT 签发/验证、密码哈希
│   │   └── deps.py           # 公共 Depends（get_db、get_current_user 等）
│   ├── models/               # SQLAlchemy 2.x ORM 模型（mapped_column 风格）
│   ├── schemas/              # Pydantic v2 请求/响应 schema
│   ├── services/             # 纯业务逻辑，不含 FastAPI 细节
│   │   ├── auth_service.py
│   │   ├── rag_service.py    # embedding、向量检索、LLM 调用
│   │   └── crawler_service.py
│   ├── db/
│   │   ├── session.py        # async_engine、AsyncSessionLocal
│   │   └── base.py           # DeclarativeBase
│   ├── tasks/                # Celery 任务（爬虫、RAG 入库等异步作业）
│   └── main.py               # FastAPI app 工厂，注册路由、中间件
├── examples/                 # Python 语法示例（学习用，不含业务代码）
│   ├── 01_type_hints.py
│   ├── 02_async_await.py
│   ├── 03_pydantic_models.py
│   ├── 04_decorators.py
│   ├── 05_context_managers.py
│   ├── 06_generators.py
│   ├── 07_dataclasses.py
│   └── 08_comprehensions.py
├── tests/
│   ├── conftest.py           # pytest fixtures（async client、test db）
│   ├── test_auth.py
│   ├── test_rag.py
│   └── test_crawler.py
├── alembic/                  # 数据库迁移
│   └── versions/
├── scripts/
│   └── sql/                  # 手写 SQL 脚本（查询、数据修复、统计分析等）
├── .env.example              # 环境变量模板（不含真实值）
├── pyproject.toml            # 依赖管理（uv）
└── CLAUDE.md
```

---

## 技术栈

| 层面 | 选型 | 说明 |
|---|---|---|
| Web 框架 | FastAPI 0.115+ | 异步优先 |
| ASGI 服务器 | uvicorn | 生产用 gunicorn + uvicorn workers |
| ORM | SQLAlchemy 2.x (async) | 使用 `mapped_column` 新风格 |
| 数据库迁移 | alembic | autogenerate 生成迁移脚本 |
| 关系数据库 | PostgreSQL 16 | asyncpg 驱动 |
| 向量数据库 | Qdrant | 本地开发可用 Chroma |
| RAG 框架 | LangChain | 或 LlamaIndex，按需选择 |
| 爬虫 | httpx + BeautifulSoup | 动态页面用 playwright |
| 任务队列 | Celery + Redis | 爬虫调度、异步入库 |
| 认证 | python-jose + passlib | JWT，bcrypt 哈希 |
| 配置管理 | pydantic-settings | 读取 .env，类型安全 |
| 包管理 | uv | 替代 pip/poetry，速度更快 |
| 测试 | pytest + httpx.AsyncClient | 集成测试优先 |

---

## 开发命令

```bash
# 安装依赖
uv sync

# 启动开发服务器（热重载）
uv run uvicorn app.main:app --reload --port 8000

# 数据库迁移
uv run alembic revision --autogenerate -m "描述"
uv run alembic upgrade head

# 运行测试
uv run pytest -v

# 启动 Celery worker（爬虫/异步任务）
uv run celery -A app.tasks worker --loglevel=info

# 代码格式化 & 检查
uv run ruff format .
uv run ruff check .
uv run mypy app/
```

---

## 代码分层约定

```
Router（api/）
  → 只做参数校验、调用 Service、返回响应
  → 不含任何业务逻辑

Service（services/）
  → 业务逻辑入口，可调用其他 Service 或 Repository
  → 不直接依赖 FastAPI Request/Response 对象

Model（models/）
  → 纯 ORM 定义，不含业务逻辑

Schema（schemas/）
  → 只做数据结构定义和验证
  → Request schema 与 Response schema 分开定义
```

**禁止跨层调用**：Router 不得直接操作 ORM；Service 不得引入 `fastapi` 模块。

---

## 统一响应结构

所有接口返回以下格式：

```json
{
  "code": 0,
  "message": "success",
  "data": { ... }
}
```

错误时 `code` 为业务错误码（非 0），HTTP 状态码仍遵循语义（4xx/5xx）。

---

## 环境变量（.env）

```bash
# 数据库
DATABASE_URL=postgresql+asyncpg://user:pass@localhost:5432/dbname

# Redis
REDIS_URL=redis://localhost:6379/0

# JWT
SECRET_KEY=your-secret-key-here
ACCESS_TOKEN_EXPIRE_MINUTES=30

# 向量数据库
QDRANT_URL=http://localhost:6333
QDRANT_COLLECTION=documents

# LLM
OPENAI_API_KEY=sk-...
# 或
ANTHROPIC_API_KEY=sk-ant-...

# 爬虫
CRAWLER_RATE_LIMIT=1   # 每秒最多请求数
```

---

## RAG 业务约定

- Embedding 模型版本需写入文档元数据，便于重建索引时对齐
- Chunk 策略：默认 512 token，overlap 64 token，特殊场景在 `rag_service.py` 注释说明
- 检索结果必须附带 `source`（文档来源）和 `score`（相关性分数）再传给 LLM
- LLM 调用统一走 `services/llm_client.py`，不在 service 里直接实例化 client

---

## 爬虫业务约定

- 所有抓取任务必须经过 Celery 异步调度，不得在 HTTP 请求生命周期内同步执行
- 遵守 `robots.txt`；默认 rate limit 1 req/s，可按域名配置
- 抓取结果原文存入数据库，再由独立任务触发 RAG 入库，两步解耦
- 使用 `httpx.AsyncClient` 并设置合理超时（connect=5s, read=30s）

## 启动worker
uv run celery -A app.tasks.celery_app worker --loglevel=info
