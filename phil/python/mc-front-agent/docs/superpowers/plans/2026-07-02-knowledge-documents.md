# 知识库文档上传 + chat 检索增强 实施方案

## Context

当前 `/knowledge` 页面只管理结构化条目（`KnowledgeEntry`：症状/原因/方案 + tags + embedding，但 `services/embedding.py` 直接 `return None`，向量检索链路未接通）。chat (`services/chat_service.py`) 现在走的是 `rag.search_knowledge` 的 `ilike` 关键词匹配。

用户希望支持上传 PDF / Word / Markdown / 纯文本到知识库，作为**全局**知识来源（不绑定 chat session），文档切块向量化后，在所有 chat 对话中检索相关片段注入 LLM 上下文。

文档与 `KnowledgeEntry` 并列，都是全局知识库的一部分，但形态不同：条目可编辑，文档只能删除/重传。`/knowledge` 页面用 Tab 切换两种来源。

## 关键决策

| 决策点 | 选型 | 理由 |
|---|---|---|
| Embedding 提供商 | 暂不接入（`generate_embedding` 返回 None） | 当前 GLM 中转 `codingplan.mallcoo.cn` 不提供 embedding 接口；切到智谱官方或 Voyage 时取消 `services/embedding.py` 中对应分支注释即可 |
| 检索方式 | 关键词 `ilike` 检索 chunk content（复用 `rag._extract_keywords`） | 无可用 embedding 提供商时的兜底方案；后续切向量时只需改 `document_service.search_doc_chunks` 一处 |
| PDF 解析 | `pypdf` | PyPI 下载量最大、纯 Python 无系统依赖，符合"不支持复杂表格/图片"约束 |
| Word 解析 | `python-docx` | 标准选择 |
| Markdown / TXT | 直接读文本 | 不渲染 HTML |
| 切块策略 | 500 字符 + 50 重叠，中文按字符计数 | 简单可靠 |
| 文档归属 | 全局，无 session_id | 与 `KnowledgeEntry` 一致，作为通用知识库 |
| 前端入口 | `/knowledge` 页面加 Tab「经验条目 / 文档」 | 文档形态与条目差异大，混排不直观 |

## 实施步骤

### 后端

#### 1. 依赖 — `backend/pyproject.toml`
`dependencies` 追加 `pypdf>=4.0.0`、`python-docx>=1.1.0`，`uv sync`。

#### 2. 真正接通 embedding — `backend/services/embedding.py`
删 `return None`，改用智谱 embedding-3（指定 dimensions=1536 与现有 `KnowledgeEntry.embedding` 的 `Vector(1536)` 对齐，避免迁移）：
```python
from openai import AsyncOpenAI
import os
_client = AsyncOpenAI(
    api_key=os.getenv("GLM_API_KEY") or "not-set",
    base_url=os.getenv("GLM_BASE_URL") or "https://open.bigmodel.cn/api/paas/v4",
)
async def generate_embedding(text: str) -> list[float]:
    result = await _client.embeddings.create(model="embedding-3", input=text, dimensions=1536)
    return result.data[0].embedding
```
`routers/knowledge.py:14` 创建条目时的 `generate_embedding` 调用一并生效，无需改路由。

#### 3. 新表 — `backend/db/models.py`
在 `User` 类后追加（不绑 session，全局）：
```python
class Document(Base):
    __tablename__ = "documents"
    id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), primary_key=True, default=uuid.uuid4)
    filename: Mapped[str] = mapped_column(String(255), nullable=False)
    mime: Mapped[str] = mapped_column(String(100), nullable=False)
    chunk_count: Mapped[int] = mapped_column(default=0)
    status: Mapped[str] = mapped_column(String(20), default="pending")  # pending/ready/failed
    error: Mapped[str | None] = mapped_column(Text, nullable=True)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)
    chunks: Mapped[list["DocumentChunk"]] = relationship("DocumentChunk", back_populates="document", cascade="all, delete-orphan")

class DocumentChunk(Base):
    __tablename__ = "document_chunks"
    id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), primary_key=True, default=uuid.uuid4)
    doc_id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), ForeignKey("documents.id", ondelete="CASCADE"), nullable=False, index=True)
    seq: Mapped[int] = mapped_column(default=0)
    content: Mapped[str] = mapped_column(Text, nullable=False)
    embedding: Mapped[list[float]] = mapped_column(Vector(1536), nullable=True)
    document: Mapped["Document"] = relationship("Document", back_populates="chunks")
```
`db.engine.create_tables()` 启动自动建表。

#### 4. Pydantic 模型 — `backend/models/document.py`（新文件）
```python
class DocumentResponse(BaseModel):
    id: str
    filename: str
    mime: str
    chunk_count: int
    status: str
    error: str | None
    created_at: datetime
class DocumentListResponse(BaseModel):
    items: list[DocumentResponse]
    total: int
```

#### 5. 解析 + 切块 + 入库 — `backend/services/document_service.py`（新文件）
- `extract_text(filename, mime, content: bytes) -> str`：按 mime 分发 `_extract_pdf` (pypdf) / `_extract_docx` (python-docx) / `_extract_text`（md/txt 直读）。
- `chunk_text(text, size=500, overlap=50) -> list[str]`：字符级滑动窗口。
- `ingest_document(filename, mime, content, db_session) -> Document`：
  1. 建 Document 记录 status=pending
  2. extract → chunk
  3. 每块调 `services.embedding.generate_embedding`
  4. 批量 insert DocumentChunk
  5. 更新 status=ready, chunk_count=N；失败 status=failed, error=str(exc)
- `search_doc_chunks(query, db_session, limit=3) -> list[DocumentChunk]`：用 query embedding 走 cosine_distance 全局检索，复用 `rag.py:search_knowledge_by_vector` 的写法。

#### 6. 路由 — `backend/routers/documents.py`（新文件）
```
POST   /api/documents          multipart/form-data, 字段 file  （同步处理）
GET    /api/documents?page=&page_size=   列表（按 created_at desc）
DELETE /api/documents?id={uuid}          删除（级联 chunks）
```
- mime 校验 ∈ {application/pdf, application/vnd.openxmlformats-officedocument.wordprocessingml.document, text/markdown, text/plain}
- 大小上限 20MB

#### 7. chat 接入检索 — `backend/services/chat_service.py`
`stream_chat` 中紧接现有 `search_knowledge` 后追加：
```python
from services.document_service import search_doc_chunks
doc_chunks = await search_doc_chunks(message, db_session, limit=3)
doc_context = _build_doc_context(doc_chunks)
```
新增 `_build_doc_context`：
```
【上传文档参考】
- 来源：{filename}
  片段：{content}
```
并入 `system_prompt`（在 `kb_context` 之后）。`CHAT_GENERIC_PROMPT` 文案补一句"如果下方有【上传文档参考】，优先依据文档内容作答"。

#### 8. 路由注册 — `backend/main.py`
```python
from routers.documents import router as documents_router
app.include_router(documents_router)
```

### 前端

#### 1. API — `frontend/src/api/documents.ts`（新文件）
- `useDocumentList({page, page_size})`、`useUploadDocument()`、`useDeleteDocument()`
- 上传用 `FormData` + `fetch`，`apiFetch` 不支持 multipart，需直接 fetch（参考 `chat.ts` 直连 fetch 的写法）
- 类型 `DocumentOut` 加到 `frontend/src/api/types.ts`

#### 2. /knowledge 页面加 Tab — `frontend/src/features/knowledge/KnowledgePage.tsx`
- 顶部 header 下方加一个 Tab 切换组件：「经验条目」/「文档」
- Tab「经验条目」保留现有内容
- Tab「文档」展示 `DocumentList`：
  - 顶部按钮「上传文档」（📎 + 文件选择，accept `.pdf,.docx,.md,.txt`），上传中 spinner
  - 文档卡片列表（filename / mime / chunk_count / status / created_at / 删除按钮）
  - 分页
- 不混排：条目和文档形态不同，分开管理更清晰

#### 3. 新组件 — `frontend/src/features/knowledge/DocumentList.tsx`（新文件）
- 文档列表 + 上传按钮 + 删除
- 上传成功后 `invalidateQueries(['documents'])` 刷新

#### 4. 新组件 — `frontend/src/features/knowledge/DocumentCard.tsx`（新文件）
- 单文档信息展示 + 删除按钮（confirm）

## 关键文件清单

| 路径 | 动作 |
|---|---|
| `backend/pyproject.toml` | 加 pypdf / python-docx |
| `backend/services/embedding.py` | 改为真正调智谱 embedding-3 (dimensions=1536) |
| `backend/db/models.py` | 加 Document / DocumentChunk |
| `backend/models/document.py` | 新建 |
| `backend/services/document_service.py` | 新建（解析/切块/入库/检索） |
| `backend/routers/documents.py` | 新建 |
| `backend/main.py` | 注册 documents router |
| `backend/services/chat_service.py` | 接入 doc_chunks 向量检索 + prompt 注入 |
| `frontend/src/api/documents.ts` | 新建 |
| `frontend/src/api/types.ts` | 加 DocumentOut |
| `frontend/src/features/knowledge/KnowledgePage.tsx` | 加 Tab + 文档分支 |
| `frontend/src/features/knowledge/DocumentList.tsx` | 新建 |
| `frontend/src/features/knowledge/DocumentCard.tsx` | 新建 |

## 复用现有件

- `services/embedding.generate_embedding`（接通后 knowledge 条目与文档 chunks 共用）
- `db.engine.get_session` / `create_tables`
- `rag.search_knowledge_by_vector` 的 cosine_distance 写法（`document_service.search_doc_chunks` 同模式）
- `frontend/src/lib/api.BASE_URL` / `apiFetch`
- `frontend/src/components/Pagination`

## 验证

后端：
1. `cd backend && uv sync` 成功
2. `uv run uvicorn main:app --reload` 启动，建表无错误
3. curl 上传 md：`curl -F "file=@test.md" http://127.0.0.1:8000/api/documents`，返回 status=ready, chunk_count>0
4. psql 查 `documents` / `document_chunks` 有数据，`embedding` 列非空
5. 在 chat session 提一个文档内容相关问题，回答体现文档内容（可临时 log doc_context 验证拼接）

前端：
1. `npm run dev` 启动
2. `/knowledge` 页面切到「文档」Tab，点上传 .md / .pdf / .docx，列表刷新，status=ready
3. 删除按钮可用
4. 在 chat 对话提问文档内容，回答引用文档信息
5. `npm run typecheck` 通过

## 不做

- 不引 Voyage AI
- 不做后台异步任务（小文件同步处理；后续需要再上 BackgroundTasks）
- 不做文档内容预览/全文检索 UI
- 不做跨会话共享逻辑（本来就是全局）
- 不做 OCR / 表格 / 图片解析
- 不在 chat 页面上传
