# Backend 执行流程

> 适用范围：`backend/` 目录。梳理「一个 HTTP 请求从进来到响应出去」在代码层经历了哪些层、每层干什么。

## 总体分层

```
main.py              应用入口：创建 FastAPI app、注册 CORS、注册路由、启动建表
├── routers/         路由层：声明接口、参数校验、调用 service、返回响应
├── services/        业务层：真正处理逻辑（LLM 调用、RAG 检索、DB 读写、文本抽取）
├── models/          API 模型层：Pydantic BaseModel，定义请求/响应结构
├── db/              数据访问层：SQLAlchemy 引擎 + ORM 表模型
│   ├── engine.py    AsyncEngine、AsyncSession 工厂、Base、get_session
│   └── models.py    ORM 表模型（KnowledgeEntry / DiagnosisSession / ... ）
├── core/            横切关注点：JWT 安全、依赖注入（get_current_user / require_roles）
└── scripts/         离线脚本：init_db、gen_password_hash
```

## 一次请求的完整链路

以 `POST /api/analyze` 为例：

```
HTTP 请求
  │
  ① main.py：FastAPI 根据注册的路由分发到 routers/analyze.py:analyze
  │
  ② routers/analyze.py：
  │   - 用 models/analyze.py 的 AnalyzeRequest 做 body 校验（Pydantic）
  │   - 通过 Depends(get_session) 注入 AsyncSession
  │   - 调用 services/analysis_service.run_analysis(req, session)
  │
  ③ services/analysis_service.py：真正的业务逻辑
  │   - 调用 services/rag.search_knowledge(...) → 用 db/models.KnowledgeEntry 检索
  │   - 调用 LLM（glm）生成诊断
  │   - 用 db/models.DiagnosisSession 持久化会话快照
  │   - 构造 models/analyze.AnalyzeResponse（Pydantic）返回
  │
  ④ routers/analyze.py：FastAPI 按 response_model=AnalyzeResponse 序列化为 JSON
  │
HTTP 响应
```

## 各层职责与约定

### 1. `main.py` — 应用入口
- 创建 `FastAPI` 实例
- 注册 `CORSMiddleware`（生产环境需收紧 `allow_origins`）
- `@startup` 钩子调用 `db.engine.create_tables()` 建表
- 通过 `app.include_router(...)` 注册所有路由模块
- 暴露 `/health` 健康检查

### 2. `routers/` — 路由层
- 一个功能一个文件：`analyze.py` / `chat.py` / `sessions.py` / `knowledge.py` / `documents.py` / `auth.py`
- 只做三件事：**参数校验 → 调 service → 返回结果**
- 不写业务逻辑；不直接操作 ORM
- 通用依赖：`Depends(get_session)` 拿数据库会话，`Depends(get_current_user)` / `Depends(require_roles(...))` 做鉴权
- 路由前缀按功能划分：`/api/...` 为业务接口，`/auth/...` 为认证接口

### 3. `services/` — 业务层
- 真正处理逻辑的地方：LLM 调用、RAG 检索、文本抽取/分块、ORM 读写
- service 之间可以互相调用（如 `analysis_service` 调 `rag.search_knowledge`；`chat_service` 调 `rag` 和 `document_service`）
- 输入输出尽量用 `models/` 里的 Pydantic 模型，便于路由层直接转发
- 持久化用 `db/models.py` 的 ORM 对象 + 注入进来的 `AsyncSession`

### 4. `models/` — API 模型层（Pydantic）
- 全部继承 `pydantic.BaseModel`
- 一个功能一个文件，与 `routers/` 对应：`analyze.py` / `chat.py` / `session.py` / `knowledge.py` / `document.py` / `auth.py`
- 用途：
  - **请求模型**：路由函数签名里作为 body 类型，FastAPI 自动校验
  - **响应模型**：路由 `response_model=XXX` 声明，FastAPI 自动序列化并过滤多余字段
- 需要从 ORM 对象转换时，使用 `model_config = {"from_attributes": True}`（如 `MeResponse`、`SessionDetail`），用 `Model.model_validate(orm_obj)` 构造

### 5. `db/` — 数据访问层
- `engine.py`：
  - `engine` / `AsyncSessionLocal`：异步引擎与会话工厂
  - `Base`：所有 ORM 模型的基类（继承 `DeclarativeBase`）
  - `get_session()`：FastAPI 依赖，每次请求 yield 一个 `AsyncSession`
  - `create_tables()`：启动时建表
- `models.py`：ORM 表模型
  - `KnowledgeEntry`（知识库条目，含 `pgvector` 向量字段）
  - `DiagnosisSession`（诊断会话快照）
  - `ChatMessage`（对话消息，与 Session 一对多）
  - `User`（用户与角色）
  - `Document` / `DocumentChunk`（上传文档与分块）

### 6. `core/` — 横切关注点
- `security.py`：密码哈希校验、JWT 签发/解析
- `deps.py`：
  - `get_current_user`：从 `Authorization: Bearer <token>` 解析 JWT → 返回 `User`
  - `require_roles(*roles)`：基于角色的访问控制工厂

## 两种 models 的对照

| 维度 | `models/*.py`（API 层） | `db/models.py`（ORM 层） |
|---|---|---|
| 基类 | `pydantic.BaseModel` | `db.engine.Base`（`DeclarativeBase`） |
| 职责 | 请求/响应的**结构与校验** | 数据库表的**映射与持久化** |
| 使用方 | `routers/` 签名、`services/` 返回值 | `services/` 内部读写数据库 |
| 典型例子 | `AnalyzeRequest`、`AnalyzeResponse` | `DiagnosisSession`、`KnowledgeEntry` |
| 转换方式 | `Model.model_validate(orm_obj)`（需 `from_attributes=True`） | 直接 `session.add(orm_obj)` |

> 一句话记忆：**Pydantic 管 API 边界，SQLAlchemy 管数据库边界，service 在中间翻译。**

## 数据流图（全模块视角）

```
                ┌──────────────────────────────────────────────┐
                │                  FastAPI app (main.py)        │
                └──────────────────────────────────────────────┘
                                       │
            ┌──────────────┬───────────┴───────────┬──────────────┐
            ▼              ▼                       ▼              ▼
       routers/auth   routers/analyze      routers/chat   routers/knowledge ...
            │              │                       │              │
            ▼              ▼                       ▼              ▼
       auth_service   analysis_service       chat_service    knowledge_service
            │              │                       │              │
            │              ├──→ rag.search_knowledge ◄────────────┘
            │              ├──→ document_service.search_doc_chunks
            │              ├──→ LLM (glm)
            │              ▼
            │         db/models.* (ORM)  ←─── 所有 service 共用
            │              │
            ▼              ▼
       core/security   db/engine (AsyncSession)
```

## 约定速查

- 新增接口：在 `routers/` 加路由函数 → 在 `services/` 加业务函数 → 在 `models/` 加请求/响应模型 → 在 `main.py` 注册路由
- 新增表：在 `db/models.py` 加 ORM 类（继承 `Base`），`create_tables()` 启动时自动建表
- 鉴权：路由参数加 `current_user: User = Depends(get_current_user)` 或 `Depends(require_roles("admin"))`
- 数据库会话：路由参数加 `session: AsyncSession = Depends(get_session)`，**不要在路由里 new session**
- 流式响应：`chat` 路由用 `StreamingResponse` 包装 `services.chat_service.stream_chat` 的异步生成器，`media_type="text/event-stream"`
