# RAG 改造：Qdrant + bge-m3（reranker 暂未启用）

> 日期：2026-07-06
> 状态：已实现，待端到端验证

## Context

当前 `chat_service` 虽然调用了 `search_knowledge` 和 `search_doc_chunks`，但两者都是 PG `ilike` 关键词匹配；`services/embedding.py` 是空壳（`return None`），PG 里的 `Vector(1536)` 字段从不写入。用户已本地部署 ollama（bge-m3 + bge-reranker-v2-m3），希望接入 Qdrant 做向量检索，让 agent 的回答可验证（末尾附引用来源 + 相似度分数）。

用户决策：
- Embedding：ollama `http://localhost:11434/api/embeddings`（bge-m3，1024 维）
- Rerank：ollama `bge-reranker-v2-m3` 经测试**无法通过 `/api/generate` 调用**（bert 架构 + GGML assert 失败，ollama 0.31.1 不支持 rerank API）。**当前 fallback 到向量分数排序**，`rerank_score` 字段保留为 0.0。
- Qdrant：本地路径持久化（`./qdrant_data`，不启 docker）
- 验证方式：回答末尾附引用 + 相似度分数（前端解析后渲染引用卡片）
- 范围：documents + knowledge_entries 都迁移到 Qdrant
- PG 的 `Vector(1536)` 字段保留不写入（不动 schema，可逆）
- 召回：Qdrant top-10 → 按向量分数排序取 top-3

## 架构

```
用户问题
  → embedding (ollama bge-m3)
  → Qdrant 向量召回 top-10（documents_chunks + knowledge_entries 两个集合）
  → 按向量分数排序取 top-3（reranker 暂未启用，fallback）
  → 拼 system prompt 上下文
  → GLM-5.2 流式生成回答
  → SSE 末尾发 __SOURCES__ 元数据
  → 前端渲染引用卡片
```

Qdrant 集合：
- `document_chunks`：points.id = DocumentChunk.id（UUID→str），vector 1024 维，payload = `{content, doc_id, filename, seq}`
- `knowledge_entries`：points.id = KnowledgeEntry.id，vector 1024 维，payload = `{symptom, cause, solution, tags}`

## 文件改动清单

### 后端新增

**`backend/services/embedding.py`**（重写）
- `generate_embedding(text)` → POST ollama `/api/embeddings`，返回 1024 维向量。
- `generate_embeddings(texts, concurrency=8)` → 并发批量。

**`backend/services/reranker.py`**（新增）
- `rerank(query, candidates, top_k=3)`：尝试调 ollama `/api/generate` 对每个 candidate 打分。
- **当前 ollama 0.31.1 + bge-reranker-v2-m3 调不通**（bert 架构 assert 失败），所有 `_score_one` 返回 None，fallback 到向量分数排序。
- 后续若启用其他 reranker 服务（如自写 sentence-transformers / TEI），只需让 `_score_one` 返回有效分数即可。

**`backend/services/qdrant_service.py`**（新增）
- 单例 `QdrantClient(path=QDRANT_PATH)`，本地路径持久化。
- `init_collections()`：创建 `document_chunks` + `knowledge_entries`，1024 维 Cosine。
- `upsert_document_chunks_batch` / `upsert_knowledge_entry` / `search_document_chunks` / `search_knowledge_entries` / `delete_document_chunks_by_doc_id` / `delete_knowledge_entry`。
- `rebuild_from_postgres(session)`：启动时如果集合为空且 PG 有数据，批量 embedding + upsert。

### 后端修改

**`backend/services/document_service.py`**
- `ingest_document`：切片后批量 embedding + Qdrant upsert。
- `delete_document`：删 PG 后同步删 Qdrant。
- `search_doc_chunks`：返回 dict 列表（带 score），不再返回 ORM 对象。

**`backend/services/knowledge_service.py`**
- `create_entry` / `update_entry`：embedding 用 `symptom + cause` 拼起来嵌入，同步 Qdrant。
- `delete_entry`：同步删 Qdrant。
- `list_entries`：仍用 ilike（管理后台搜索用）。

**`backend/services/rag.py`**
- `search_knowledge`：改为向量检索，返回 dict 列表（带 score）。
- 删掉 `_extract_keywords` 和 `search_knowledge_by_vector`。

**`backend/services/analysis_service.py`**
- `run_analysis`：适配 `search_knowledge` 新返回类型（dict 而非 ORM）。
- `_filter_requests`：用 `entry.get("tags", [])` 等访问 dict。

**`backend/routers/knowledge.py`**
- 删掉 router 里的 `generate_embedding` 调用（embedding 下沉到 service 层）。

**`backend/services/chat_service.py`**
- 检索流程：`_retrieve(query)` → embedding 一次 → 并行查 Qdrant 两个集合 → 合并 20 候选 → rerank top-3。
- `_build_kb_context` / `_build_doc_context`：参数从 ORM 对象改为 dict。
- SSE 协议扩展：在 `data: [DONE]` 之前发 `data: __SOURCES__{json}`。

**`backend/main.py`**
- startup：`init_collections()` + `rebuild_from_postgres(session)`。

**`backend/.env`** 新增：
```
QDRANT_PATH=./qdrant_data
OLLAMA_BASE_URL=http://localhost:11434
OLLAMA_EMBED_MODEL=bge-m3
OLLAMA_RERANK_MODEL=bge-reranker-v2-m3
```

**`backend/pyproject.toml`** 新增依赖：
- `qdrant-client>=1.18.0`
- `httpx>=0.28.1`（从 dev 移到主依赖）

### 前端修改

**`frontend/src/api/types.ts`**
- 新增 `Citation` 类型：`{type, source, content, score, rerank_score}`。

**`frontend/src/api/chat.ts`**
- `StreamChatHandlers` 加 `onSources?: (sources: Citation[]) => void`。
- SSE 解析识别 `__SOURCES__` 前缀，JSON.parse 后调 `onSources`。

**`frontend/src/features/chat/ChatMessageList.tsx`**
- `ChatMessageView` 加 `sources?: Citation[]`。
- `MessageBubble` 在正文下方渲染 `SourcesCard`：折叠卡片，展示来源名 + 两个分数 + 内容预览（默认折叠，点开展开）。

**`frontend/src/features/chat/ChatPage.tsx`**
- `send` 的 handlers 加 `onSources`：把 sources 写入 assistantMsg。

## SSE 协议

正常 delta：
```
data: 这是一段回答
```

引用来源（在 `[DONE]` 之前）：
```
data: __SOURCES__[{"type":"document","source":"xxx.pdf","content":"片段...","score":0.85,"rerank_score":0.92}]
```

结束：
```
data: [DONE]
```

前端识别 `__SOURCES__` 前缀，JSON.parse 后调 `onSources`，不作为 delta 拼接。

## 关键文件路径

- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/embedding.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/reranker.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/qdrant_service.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/document_service.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/knowledge_service.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/rag.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/analysis_service.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/services/chat_service.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/routers/knowledge.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/main.py`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/.env`
- `/Users/litian.phil/phil/python/mc-front-agent/backend/pyproject.toml`
- `/Users/litian.phil/phil/python/mc-front-agent/frontend/src/api/chat.ts`
- `/Users/litian.phil/phil/python/mc-front-agent/frontend/src/api/types.ts`
- `/Users/litian.phil/phil/python/mc-front-agent/frontend/src/features/chat/ChatPage.tsx`
- `/Users/litian.phil/phil/python/mc-front-agent/frontend/src/features/chat/ChatMessageList.tsx`

## 验证步骤

1. **启动 ollama 模型**：
   ```bash
   ollama pull bge-m3
   ollama pull bge-reranker-v2-m3
   ollama list  # 确认两个模型存在
   ```

2. **embedding 健康检查**：
   ```bash
   curl -X POST http://localhost:11434/api/embeddings \
     -H 'Content-Type: application/json' \
     -d '{"model":"bge-m3","prompt":"测试"}'
   ```
   返回 1024 维向量。

3. **rerank 健康检查**（当前预期失败）：
   ```bash
   curl -X POST http://localhost:11434/api/generate \
     -H 'Content-Type: application/json' \
     -d '{"model":"bona/bge-reranker-v2-m3:latest","prompt":"query: 测试\ndocument: 测试","stream":false}'
   ```
   预期返回 `{"error":"llama-server process has terminated: GGML_ASSERT..."}`。代码已 fallback 到向量分数排序，不影响主流程。

4. **启动后端**：
   ```bash
   cd backend
   uv run uvicorn main:app --reload
   ```
   观察日志：
   - `created qdrant collection document_chunks` / `knowledge_entries`（首次）
   - `rebuilding document_chunks: N rows from PG`（如果有历史数据）
   - `rebuilding knowledge_entries: N rows from PG`

5. **上传文档**：前端 knowledge 页面上传一个 PDF/MD，状态变 ready，后端日志能看到 embedding + qdrant upsert。

6. **聊天验证**：在 chat 页面提问，观察：
   - 流式回答正常
   - 回答末尾出现「📎 引用来源 (N)」按钮，点开后展示来源名 + 向量分数 + 片段预览
   - rerank_score 字段为 0.0（reranker 未启用）
   - 向量分数 0.5+ 算相关

7. **知识库验证**：在 knowledge 页面新建一条经验条目，提问相关症状，回答引用里出现该条目。

8. **删除验证**：删除一个文档后，再问相关问题，引用里不再出现该文档。

9. **重启验证**：重启后端，Qdrant 本地路径持久化，数据不丢；如果 PG 有新数据而 Qdrant 没有（异常情况），`rebuild_from_postgres` 会从 PG 重建。

## 注意事项

- bge-m3 默认输出 1024 维，Qdrant 集合按 1024 创建。PG 里的 `Vector(1536)` 字段保留但不再写入（用户已确认）。
- ollama 单次 embedding 只处理一个 prompt，批量靠并发（`Semaphore(8)`）。
- **reranker 当前未启用**：ollama 0.31.1 调用 bge-reranker-v2-m3 报 `GGML_ASSERT(n_outputs_max <= cparams.n_outputs_max)` 错误。`services/reranker.py` 已实现 fallback 到向量分数排序。后续若要启用，建议：
  - 自写 `scripts/rerank_server.py`（用 `sentence-transformers` 加载 `BAAI/bge-reranker-v2-m3`，暴露 `/rerank` 接口，端口 8002），主后端改调它。
  - 或升级 ollama 到支持 rerank API 的版本（截至 2026-07 ollama 0.31.1 仍不支持）。
- `rebuild_from_postgres` 是一次性启动任务，数据量大时阻塞 startup；当前实现是同步等待，后续可改后台任务。
- SSE 的 `__SOURCES__` 协议是自定义的，前端必须严格按前缀解析，避免与正常 delta 混淆。
- `analysis_service.py` 里 `MatchedEntry` 的 `id` 字段从 Qdrant payload 来，可能是字符串而非 UUID；如果下游依赖 UUID 类型需注意。

## 已知限制

- **reranker 未启用**：当前 fallback 到向量分数排序，准确度比 rerank 差但够用。`rerank_score` 字段保留为 0.0，前端兼容。后续可启用自写 rerank 服务补上。
- `rebuild_from_postgres` 在 startup 同步执行，PG 数据量大时启动慢。短期可接受，长期建议改异步后台任务 + 状态接口。
- 知识库 `list_entries` 仍用 PG ilike 给管理后台用，不走向量检索（管理后台搜索不需要语义匹配）。
