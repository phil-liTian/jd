# 生产级 RAG Embedding 实现方案：Voyage AI + Qdrant

## 目录

1. [整体架构](#整体架构)
2. [技术选型理由](#技术选型理由)
3. [环境准备](#环境准备)
4. [Voyage AI Embedding 层](#voyage-ai-embedding-层)
5. [Qdrant 向量数据库层](#qdrant-向量数据库层)
6. [数据摄入 Pipeline](#数据摄入-pipeline)
7. [查询检索 Pipeline](#查询检索-pipeline)
8. [与现有 FastAPI 集成](#与现有-fastapi-集成)
9. [生产运维](#生产运维)
10. [成本估算](#成本估算)

---

## 整体架构

```
┌─────────────────────────────────────────────────────────────────┐
│                        数据摄入流                                │
│                                                                  │
│  原始文档 → 分块(Chunking) → Voyage AI Embed → Qdrant 存储       │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                        查询检索流                                │
│                                                                  │
│  用户查询 → Voyage AI Embed → Qdrant ANN 检索 → 重排序(可选)     │
│          → 上下文注入 → Claude LLM → 最终回答                    │
└─────────────────────────────────────────────────────────────────┘
```

---

## 技术选型理由

| 组件 | 选择 | 理由 |
|------|------|------|
| Embedding 模型 | Voyage AI `voyage-3` | MTEB 排名顶级，专为检索优化，支持 code/multilingual |
| 向量数据库 | Qdrant | Rust 原生高性能，支持 payload 过滤，云托管+自托管双选 |
| 分块策略 | 递归字符分块 | 在语义完整性和 token 成本间平衡最优 |
| 重排序 | Voyage AI `rerank-2` | 与 embedding 同源，检索精度提升 15-30% |

---

## 环境准备

### 依赖安装

```bash
cd backend
uv add voyageai qdrant-client "qdrant-client[fastembed]" tiktoken langchain-text-splitters
```

### 环境变量

```bash
# .env
VOYAGE_API_KEY=pa-xxxxxxxxxxxxxxxxxxxxxxxx
QDRANT_URL=https://your-cluster.qdrant.io   # 云托管；自托管用 http://localhost:6333
QDRANT_API_KEY=your-qdrant-api-key          # 云托管必填；本地留空
QDRANT_COLLECTION=mc_agent_docs
```

### 本地开发用 Docker 启动 Qdrant

```bash
docker run -d \
  --name qdrant \
  -p 6333:6333 \
  -p 6334:6334 \
  -v $(pwd)/qdrant_storage:/qdrant/storage \
  qdrant/qdrant:latest
```

---

## Voyage AI Embedding 层

### 模型选型

| 模型 | 维度 | 上下文长度 | 适用场景 |
|------|------|-----------|---------|
| `voyage-3` | 1024 | 32K tokens | 通用检索（推荐） |
| `voyage-3-lite` | 512 | 32K tokens | 成本敏感场景 |
| `voyage-code-3` | 1024 | 32K tokens | 代码检索 |
| `voyage-3-large` | 1024 | 32K tokens | 最高精度 |

### Embedding 服务封装

```python
# backend/services/embedding_service.py
from __future__ import annotations

import asyncio
from typing import Sequence
import voyageai
from functools import lru_cache

from backend.config import settings

BATCH_SIZE = 128  # Voyage AI 单次最大 128 条


class EmbeddingService:
    def __init__(self) -> None:
        self._client = voyageai.AsyncClient(api_key=settings.VOYAGE_API_KEY)
        self._model = "voyage-3"

    async def embed_documents(self, texts: list[str]) -> list[list[float]]:
        """摄入阶段：文档 embedding，input_type="document" 提升检索精度。"""
        all_embeddings: list[list[float]] = []
        for i in range(0, len(texts), BATCH_SIZE):
            batch = texts[i : i + BATCH_SIZE]
            result = await self._client.embed(
                batch,
                model=self._model,
                input_type="document",
            )
            all_embeddings.extend(result.embeddings)
        return all_embeddings

    async def embed_query(self, text: str) -> list[float]:
        """查询阶段：单条 query embedding，input_type="query"。"""
        result = await self._client.embed(
            [text],
            model=self._model,
            input_type="query",
        )
        return result.embeddings[0]

    async def rerank(
        self,
        query: str,
        documents: list[str],
        top_k: int = 5,
    ) -> list[dict]:
        """使用 Voyage rerank-2 对召回结果二次排序。"""
        result = await self._client.rerank(
            query=query,
            documents=documents,
            model="rerank-2",
            top_k=top_k,
        )
        return [
            {"index": r.index, "relevance_score": r.relevance_score}
            for r in result.results
        ]


@lru_cache(maxsize=1)
def get_embedding_service() -> EmbeddingService:
    return EmbeddingService()
```

---

## Qdrant 向量数据库层

### Collection 初始化

```python
# backend/services/vector_store.py
from __future__ import annotations

from qdrant_client import AsyncQdrantClient
from qdrant_client.models import (
    Distance,
    VectorParams,
    HnswConfigDiff,
    OptimizersConfigDiff,
    PayloadSchemaType,
)
from functools import lru_cache

from backend.config import settings

COLLECTION_NAME = settings.QDRANT_COLLECTION
VECTOR_DIM = 1024  # voyage-3 维度


class VectorStore:
    def __init__(self) -> None:
        self._client = AsyncQdrantClient(
            url=settings.QDRANT_URL,
            api_key=settings.QDRANT_API_KEY or None,
            timeout=30,
        )

    async def ensure_collection(self) -> None:
        """幂等创建 collection，生产参数调优。"""
        exists = await self._client.collection_exists(COLLECTION_NAME)
        if exists:
            return

        await self._client.create_collection(
            collection_name=COLLECTION_NAME,
            vectors_config=VectorParams(
                size=VECTOR_DIM,
                distance=Distance.COSINE,
            ),
            hnsw_config=HnswConfigDiff(
                m=16,               # 连通度，越高精度越好但内存更大
                ef_construct=200,   # 构建时搜索宽度，提升索引质量
                full_scan_threshold=10_000,
            ),
            optimizers_config=OptimizersConfigDiff(
                indexing_threshold=20_000,  # 超过此数量才建 HNSW 索引
            ),
        )

        # 为常用过滤字段创建 payload 索引，加速过滤查询
        await self._client.create_payload_index(
            collection_name=COLLECTION_NAME,
            field_name="source",
            field_schema=PayloadSchemaType.KEYWORD,
        )
        await self._client.create_payload_index(
            collection_name=COLLECTION_NAME,
            field_name="doc_type",
            field_schema=PayloadSchemaType.KEYWORD,
        )

    async def upsert_points(
        self,
        ids: list[str],
        vectors: list[list[float]],
        payloads: list[dict],
    ) -> None:
        """批量写入向量点。"""
        from qdrant_client.models import PointStruct

        points = [
            PointStruct(id=id_, vector=vec, payload=payload)
            for id_, vec, payload in zip(ids, vectors, payloads)
        ]
        await self._client.upsert(
            collection_name=COLLECTION_NAME,
            points=points,
            wait=True,  # 生产环境等待写入确认
        )

    async def search(
        self,
        query_vector: list[float],
        top_k: int = 20,
        filter_: dict | None = None,
        score_threshold: float = 0.6,
    ) -> list[dict]:
        """ANN 向量检索，支持 payload 过滤。"""
        from qdrant_client.models import Filter, FieldCondition, MatchValue

        qdrant_filter = None
        if filter_:
            conditions = [
                FieldCondition(key=k, match=MatchValue(value=v))
                for k, v in filter_.items()
            ]
            qdrant_filter = Filter(must=conditions)

        results = await self._client.search(
            collection_name=COLLECTION_NAME,
            query_vector=query_vector,
            limit=top_k,
            query_filter=qdrant_filter,
            score_threshold=score_threshold,
            with_payload=True,
        )
        return [
            {
                "id": r.id,
                "score": r.score,
                "payload": r.payload,
            }
            for r in results
        ]


@lru_cache(maxsize=1)
def get_vector_store() -> VectorStore:
    return VectorStore()
```

---

## 数据摄入 Pipeline

### 文档分块策略

```python
# backend/services/ingestion_service.py
from __future__ import annotations

import hashlib
import uuid
from typing import Any

from langchain_text_splitters import RecursiveCharacterTextSplitter

from backend.services.embedding_service import get_embedding_service
from backend.services.vector_store import get_vector_store

# 分块参数：根据 voyage-3 32K 上下文和实际检索精度调优
CHUNK_SIZE = 512        # tokens（约 1500-2000 字符）
CHUNK_OVERLAP = 64      # 前后重叠保留上下文连续性


class IngestionService:
    def __init__(self) -> None:
        self._splitter = RecursiveCharacterTextSplitter(
            chunk_size=CHUNK_SIZE * 4,  # 字符数近似，非 token 数
            chunk_overlap=CHUNK_OVERLAP * 4,
            separators=["\n\n", "\n", "。", ".", " ", ""],
        )
        self._embedder = get_embedding_service()
        self._store = get_vector_store()

    async def ingest_documents(
        self,
        documents: list[dict[str, Any]],
        doc_type: str = "general",
    ) -> dict[str, int]:
        """
        documents 格式：
        [{"content": "...", "source": "file.py", "metadata": {...}}, ...]
        """
        await self._store.ensure_collection()

        chunks: list[str] = []
        payloads: list[dict] = []
        ids: list[str] = []

        for doc in documents:
            splits = self._splitter.split_text(doc["content"])
            for i, chunk in enumerate(splits):
                chunk_id = self._stable_id(doc["source"], i)
                ids.append(chunk_id)
                chunks.append(chunk)
                payloads.append({
                    "text": chunk,
                    "source": doc["source"],
                    "doc_type": doc_type,
                    "chunk_index": i,
                    "total_chunks": len(splits),
                    **(doc.get("metadata") or {}),
                })

        # 批量 embedding
        vectors = await self._embedder.embed_documents(chunks)

        # 批量写入
        WRITE_BATCH = 200
        for i in range(0, len(ids), WRITE_BATCH):
            await self._store.upsert_points(
                ids=ids[i : i + WRITE_BATCH],
                vectors=vectors[i : i + WRITE_BATCH],
                payloads=payloads[i : i + WRITE_BATCH],
            )

        return {"total_chunks": len(chunks), "total_docs": len(documents)}

    @staticmethod
    def _stable_id(source: str, chunk_index: int) -> str:
        """基于来源和分块索引生成稳定 UUID，支持幂等 upsert。"""
        key = f"{source}::{chunk_index}"
        return str(uuid.UUID(hashlib.md5(key.encode()).hexdigest()))
```

### 摄入 API 端点

```python
# backend/routers/ingest.py
from fastapi import APIRouter, Depends
from pydantic import BaseModel
from typing import Any

from backend.services.ingestion_service import IngestionService

router = APIRouter(prefix="/ingest", tags=["ingest"])


class IngestRequest(BaseModel):
    documents: list[dict[str, Any]]  # [{content, source, metadata?}]
    doc_type: str = "general"


class IngestResponse(BaseModel):
    total_chunks: int
    total_docs: int


@router.post("/", response_model=IngestResponse)
async def ingest_documents(body: IngestRequest) -> IngestResponse:
    service = IngestionService()
    result = await service.ingest_documents(body.documents, body.doc_type)
    return IngestResponse(**result)
```

---

## 查询检索 Pipeline

```python
# backend/services/retrieval_service.py
from __future__ import annotations

from backend.services.embedding_service import get_embedding_service
from backend.services.vector_store import get_vector_store


class RetrievalService:
    def __init__(self) -> None:
        self._embedder = get_embedding_service()
        self._store = get_vector_store()

    async def retrieve(
        self,
        query: str,
        top_k: int = 5,
        filter_: dict | None = None,
        use_rerank: bool = True,
    ) -> list[dict]:
        """
        完整检索流：ANN 初召回 → (可选) Voyage rerank → 返回 top_k 结果。
        """
        # 1. 查询 embedding
        query_vector = await self._embedder.embed_query(query)

        # 2. ANN 初召回（rerank 时多取候选）
        candidate_k = top_k * 4 if use_rerank else top_k
        candidates = await self._store.search(
            query_vector=query_vector,
            top_k=candidate_k,
            filter_=filter_,
            score_threshold=0.55,
        )

        if not candidates:
            return []

        if not use_rerank or len(candidates) <= top_k:
            return candidates[:top_k]

        # 3. Voyage rerank 精排
        texts = [c["payload"]["text"] for c in candidates]
        rerank_results = await self._embedder.rerank(query, texts, top_k=top_k)

        return [
            {
                **candidates[r["index"]],
                "rerank_score": r["relevance_score"],
            }
            for r in rerank_results
        ]

    def format_context(self, retrieved: list[dict], max_chars: int = 4000) -> str:
        """将检索结果格式化为 LLM prompt 上下文。"""
        parts = []
        total = 0
        for i, item in enumerate(retrieved):
            text = item["payload"]["text"]
            source = item["payload"].get("source", "unknown")
            chunk = f"[{i+1}] 来源: {source}\n{text}"
            if total + len(chunk) > max_chars:
                break
            parts.append(chunk)
            total += len(chunk)
        return "\n\n---\n\n".join(parts)
```

---

## 与现有 FastAPI 集成

在 `backend/main.py` 中注册路由，并在 `analyze` 端点中注入 RAG 上下文：

```python
# backend/main.py（片段）
from backend.routers import ingest, analyze
from backend.services.vector_store import get_vector_store

app = FastAPI(title="mc-front-agent")

app.include_router(ingest.router)
app.include_router(analyze.router)


@app.on_event("startup")
async def startup() -> None:
    # 启动时确保 collection 存在
    await get_vector_store().ensure_collection()
```

```python
# backend/services/analyze_service.py（片段，展示 RAG 注入）
from backend.services.retrieval_service import RetrievalService
import anthropic

client = anthropic.AsyncAnthropic()

async def analyze_with_rag(code: str, error: str) -> str:
    retriever = RetrievalService()

    # 从知识库检索相关上下文
    query = f"前端错误: {error}\n代码片段: {code[:200]}"
    retrieved = await retriever.retrieve(query, top_k=5, use_rerank=True)
    context = retriever.format_context(retrieved)

    prompt = f"""你是一个前端纠错助手。以下是相关知识库内容：

{context}

---
请分析以下代码和错误，给出修复建议：

错误信息：{error}
代码：
```
{code}
```"""

    message = await client.messages.create(
        model="claude-sonnet-4-6",
        max_tokens=2048,
        messages=[{"role": "user", "content": prompt}],
    )
    return message.content[0].text
```

---

## 生产运维

### 监控指标

```python
# backend/services/metrics.py
import time
from contextlib import asynccontextmanager

class RAGMetrics:
    """关键指标，接入 Prometheus / Datadog。"""

    async def track_retrieval(self, query: str, latency_ms: float, hit_count: int):
        # embedding 延迟 P50/P95
        # 检索召回数量
        # rerank 得分分布
        pass

# 在 RetrievalService.retrieve 中包裹计时：
# start = time.perf_counter()
# results = await self.store.search(...)
# latency = (time.perf_counter() - start) * 1000
```

### 关键生产配置

```python
# backend/config.py
from pydantic_settings import BaseSettings

class Settings(BaseSettings):
    VOYAGE_API_KEY: str
    QDRANT_URL: str = "http://localhost:6333"
    QDRANT_API_KEY: str = ""
    QDRANT_COLLECTION: str = "mc_agent_docs"

    # 检索调优
    RETRIEVAL_TOP_K: int = 5
    RETRIEVAL_SCORE_THRESHOLD: float = 0.6
    USE_RERANK: bool = True

    # 连接池
    QDRANT_TIMEOUT: int = 30

    class Config:
        env_file = ".env"

settings = Settings()
```

### Qdrant 云托管 vs 自托管

| 场景 | 推荐 | 理由 |
|------|------|------|
| MVP / 小团队 | Qdrant Cloud Free Tier | 1GB 免费，零运维 |
| 生产 < 10M 向量 | Qdrant Cloud Starter | SLA 保障，自动备份 |
| 数据合规要求 | 自托管 + 持久化卷 | 数据不出境 |
| 超大规模 | Qdrant + 分布式模式 | 水平扩展 |

---

## 成本估算

### Voyage AI 定价（截至 2025 年）

| 操作 | 模型 | 价格 |
|------|------|------|
| Embedding（摄入） | voyage-3 | $0.06 / 1M tokens |
| Embedding（查询） | voyage-3 | $0.06 / 1M tokens |
| Rerank | rerank-2 | $0.05 / 1M tokens |

**示例：** 10万个文档（每文档约500 token）摄入成本 ≈ **$3**

### 每次查询成本

```
查询 embedding：~100 tokens × $0.06/1M = $0.000006
rerank（20候选 × 平均200 token）= ~4000 tokens × $0.05/1M = $0.0002
单次查询总计 ≈ $0.0002（不含 LLM 成本）
```

---

## 快速启动 Checklist

```bash
# 1. 安装依赖
cd backend && uv add voyageai qdrant-client langchain-text-splitters

# 2. 配置 .env
echo "VOYAGE_API_KEY=your_key" >> .env
echo "QDRANT_URL=http://localhost:6333" >> .env

# 3. 启动 Qdrant
docker run -d -p 6333:6333 qdrant/qdrant

# 4. 启动后端（collection 自动创建）
uv run uvicorn main:app --reload

# 5. 测试摄入
curl -X POST http://localhost:8000/ingest/ \
  -H "Content-Type: application/json" \
  -d '{"documents": [{"content": "React hooks 规则...", "source": "react-docs.md"}]}'

# 6. 测试检索（在 analyze 端点中自动触发）
curl -X POST http://localhost:8000/analyze \
  -H "Content-Type: application/json" \
  -d '{"code": "...", "error": "Cannot read properties of undefined"}'
```
