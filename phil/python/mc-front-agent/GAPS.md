# 离生产级还有哪些差距

## 一、功能缺失（核心）

| 问题 | 位置 | 影响 |
|---|---|---|
| **Embedding 未实现**，`generate_embedding()` 直接 `return None` | `services/embedding.py` | 向量检索完全不可用，只能用关键词匹配 |
| **向量检索未接入**，`search_knowledge_by_vector()` 已写但从未被调用 | `services/rag.py` | RAG 检索质量低 |
| **统计页命中率永远显示"—"**，后端 `SessionListItem` 未暴露 `matched_entries` 字段 | `routers/sessions.py` + `StatsPage.tsx` | 核心指标不可用 |

---

## 二、代码 Bug / 不一致

| 问题 | 位置 |
|---|---|
| `chat_service.py` 初始化 Anthropic 客户端时**未读 `ANTHROPIC_BASE_URL`**，和 `analysis_service.py` 行为不一致 | `services/chat_service.py` |
| 插件 `BASE_URL` **硬编码** `http://localhost:8000`，无法通过环境变量或 storage 配置 | `extension/src/lib/api.ts` |
| `sessions.py` router **缺少 `response_model`**，OpenAPI 文档不准确，前端类型推导失去保障 | `routers/sessions.py` |

---

## 三、测试失效

| 问题 | 位置 |
|---|---|
| `test_embedding.py` 期望已删除的 `openai_client`，**必然失败** | `backend/tests/test_embedding.py` |
| `content.test.ts` 导入 `content-main.ts` 的私有函数 `extractBody`，**无法运行** | `extension/src/test/content.test.ts` |

---

## 四、安全与生产配置

| 问题 | 位置 |
|---|---|
| **CORS `allow_origins=["*"]`**，生产环境暴露所有来源 | `backend/main.py` |
| 插件 `host_permissions` 写死 `localhost:8000`，**生产部署需手动改 manifest 并重新打包** | `extension/public/manifest.json` |
| `DATABASE_URL` 无默认值，**未配置环境变量时后端直接报错**，没有友好提示 | `db/engine.py` |

---

## 五、工程化缺失

| 问题 |
|---|
| 没有 **Dockerfile / docker-compose**，本地环境依赖 PostgreSQL + pgvector 需手动搭建 |
| 没有 **CI 配置**（GitHub Actions 等），测试未自动化 |
| 没有 **数据库迁移工具**（Alembic），schema 变更靠 `create_tables()` 覆盖，生产数据会被破坏 |
| 前端没有 **`.env.example`**（后端有，前端没有 `VITE_API_URL` 示例） |

---

## 优先级建议

```
P0（影响核心流程）
  → 修复 chat_service 的 ANTHROPIC_BASE_URL 一致性
  → 修复 sessions router 的 matched_entries 暴露，让命中率可用

P1（功能完整性）
  → 接入 Embedding（Voyage AI），启用向量检索
  → 插件 BASE_URL 改为可配置

P2（工程质量）
  → 删除 test_embedding.py 或同步修复
  → 修复 content.test.ts 的 extractBody 导入
  → 添加 Alembic 迁移
  → 收紧 CORS origins

P3（部署就绪）
  → Dockerfile + docker-compose
  → CI 配置
  → 前端 .env.example
```
