# Indexing Pipeline：从运营文档到可检索向量

## 为什么要讲这个

小哲电商客服 Agent 项目课里，`knowledge_chunks.json` 是预先写好的结构化数据，每个 chunk 都带 `title/section/topic/status/keywords` 五个字段。课程代码直接 `load_knowledge_chunks()` 读进来就能用 `index_cache.py:44`。

生产环境里运营上传的是 PDF、Word、Excel、HTML、Markdown，**没有任何一个会自带 `topic=promotion` 这样的字段**。把非结构化文档加工成可检索向量，靠的是一条数据处理流水线 —— indexing pipeline。生产 RAG 项目约 70% 的工程量在这条流水线上，向量召回和缓存只占 30%。

## 核心概念

indexing pipeline 是一条异步数据处理流水线，把原始文档加工成向量库里的可检索 chunk。它有五个阶段：

```
原始文档 → 解析 → 清洗 → 切块 → 向量化 → 入库
 PDF/Word    提文本   去噪    分片    embed    写向量库
```

| 阶段 | 输入 | 输出 | 关键工具/方法 |
|------|------|------|--------------|
| 解析 | PDF/Word/Excel | 纯文本 + 结构标记 | `unstructured`、`pdfplumber`、`python-docx` |
| 清洗 | 纯文本 | 干净文本 | 去页眉页脚、合并断行、OCR 扫描件 |
| 切块 | 干净文本 | chunk 列表 | 按标题/语义切，每片 200-500 字 |
| 向量化 | chunk 列表 | 向量列表 | embedding 模型（如 Qwen3-Embedding-4B）|
| 入库 | 向量 + 元数据 | 向量库记录 | Milvus/Qdrant/pgvector + PostgreSQL |

## 五个阶段详解

### 1. 解析（Parse）

把不同格式文档统一成纯文本 + 结构标记。

- **PDF**：`pdfplumber` 提取文本和表格；扫描件用 `pymupdf` + OCR（`paddleocr` 或云服务）
- **Word**：`python-docx` 读段落和标题样式，保留 H1/H2 层级
- **Excel**：保留行列结构，每个 sheet 转成"标题 + 表格内容"格式
- **HTML/Markdown**：用 `beautifulsoup` 或 `markdown` 解析，保留标签语义

**难点**：扫描件 PDF 要 OCR，Excel 表格要保留行列结构，跨页段落要合并。

### 2. 清洗（Clean）

去掉对检索无用的噪声：

- 去页眉页脚、水印、目录页、版权声明
- 合并被 PDF 换行打断的句子（"退货\n流程" → "退货流程"）
- 统一全角半角、繁简转换
- 去掉重复文档（运营上传了同一份活动的两个版本）

### 3. 切块（Chunk）

把长文档切成 200-500 字的片段 —— **这步最影响召回质量**。

三种主流策略：

- **固定长度切**：简单但可能切断句子，课程代码偏向这种
- **语义切**：按标题/段落切，保留语义完整。Markdown 按 H1/H2，Word 按标题样式
- **滑动窗口**：相邻 chunk 重叠 50 字，避免边界信息丢失

切块质量差会导致：召回时关键信息被切断、回答拼凑不出完整结论、向量相似度计算不准。

### 4. 向量化（Embed）

每个 chunk 跑 embedding 模型转成向量。

```python
# 课程里这一行就是向量化阶段
embed_texts([chunk_embedding_text(chunk) for chunk in chunks])  # hybrid_retrieval.py:46
```

生产化要点：

- **批量调用**：不要一条一条调，按 100 条一批
- **限流重试**：embedding 服务会限流，需要指数退避
- **缓存已计算 chunk**：相同文本不重复 embed（课程 `EmbeddingClient._cache` 已实现 `embeddings/client.py:32`）
- **向量维度对齐**：换模型时旧向量要重算，不能混用

### 5. 入库（Index）

写入向量库 + 元数据库：

- **向量库**：Milvus / Qdrant / pgvector，存向量 + chunk_id
- **关系库**：PostgreSQL，存 chunk_id → title/section/topic/keywords/text
- 查询时两库联表返回

## 元数据抽取：课程写死的字段，生产靠 LLM

课程里 `chunk.topic`、`chunk.status`、`chunk.keywords` 都是手填的，生产里这些字段靠 LLM 在 pipeline 中抽取：

```
prompt: "从以下片段提取：
  - title: 一句话标题
  - section: 所属章节
  - topic: 促销/商品/售后/物流 之一
  - status: current/expired/reference
  - keywords: 3-5 个检索关键词
片段：{text}"
```

抽取出来后才能做 `chunk.topic in plan.allowed_topics` `hybrid_retrieval.py:84` 这样的主题过滤。课程省了这一步，直接给你抽好的结果。

## 质量校验：分层 review，不是每条都看

pipeline 不是跑完就完事，但全量 review 成本扛不住，全自动又怕脏数据。生产里靠"分层 + 抽样"平衡，通常 70-80% 自动入库，20-30% 进 review 队列。

### 按质量分层（主流做法）

```
全部 chunk 跑 LLM 抽元数据
    ↓
按置信度/长度/规则分三档：
  - 高质量（置信度 > 0.9，长度 200-500 字）→ 直接入库
  - 中质量（置信度 0.6-0.9）→ 抽样 5-10% review
  - 低质量（置信度 < 0.6，或长度异常）→ 必 review
```

### 按文档重要性分层

- **高频/政策类**（活动规则、退换货政策、价格规则）→ **必 review**，错一条影响一堆用户
- **商品描述/FAQ** → 抽样 review
- **长尾参考文档** → 全自动，靠用户反馈纠错

小哲电商的 `knowledge_chunks.json` 里那些"促销规则""售后规则"就属于必 review 这档。

### 按上线阶段分层

- **首次上线新文档类型** → 全量 review（建标准）
- **稳定运营后** → 只 review 低质量档
- **模型/切块策略调整后** → 全量 review 一批验证效果

### 为什么不能全自动

三个真实坑：

1. **切块边界错**：把"退货流程"切成了"退"和"货流程"，向量完全变味
2. **元数据抽错**：把"过期规则"标成 `current`，用户拿到过期答案
3. **重复/冲突 chunk**：同一规则两个版本都进了库，召回互相打架

这些靠规则和模型都兜不住，必须人眼看一眼。

### 为什么不能全量 review

- 运营上传一份 50 页 PDF，切 200 个 chunk，人眼看一遍 30 分钟
- 一天上 10 份文档 → 5 小时 review，运营不干正事了
- 所以必须靠分层把 review 量压到 20% 以下

### 各阶段校验点

- **切块校验**：太短（<50 字）或太长（>1000 字）的打回
- **元数据校验**：LLM 抽取置信度低的进人工审核队列
- **运营后台状态**：显示"已索引/待审核/低质量"三个状态
- **人工抽检**：定期抽样检查召回质量，反向调优切块策略

## Review 卡点设计：review 后才写入向量库

"怎么做到 review 之后再写入向量库，又不阻塞自动化？" —— 靠 chunk 状态机把"自动跑"和"人工卡点"串起来。不是全自动，也不是纯人工，是"自动跑 + 人工卡点"。

### 核心思路：向量化和入库分开

向量化是"自动跑"的部分，入库（写入对外可见的向量库）是"review 后才执行"的部分。两者之间用状态字段隔开。

### chunk 状态机

每个 chunk 在数据库里有一个状态字段：

```
chunk 状态流转：
  pending     → 刚切出来，等向量化
  embedded    → 已向量化，等 review（或自动放行）
  reviewing   → 人工 review 中
  approved    → 已通过，可写入向量库
  rejected    → 被打回，不写入
  published   → 已写入向量库，对外可见
```

### 数据库表设计

```sql
-- chunk 暂存表（pipeline 内部）
CREATE TABLE chunk_staging (
    chunk_id UUID PRIMARY KEY,
    doc_id UUID,
    text TEXT,
    title VARCHAR,
    topic VARCHAR,
    status VARCHAR,  -- pending/embedded/reviewing/approved/rejected/published
    embedding VECTOR(1024),  -- 向量先算好存着
    quality_score FLOAT,     -- LLM 抽取置信度
    review_reason VARCHAR,   -- 进 review 的原因
    reviewed_by VARCHAR,
    reviewed_at TIMESTAMP,
    created_at TIMESTAMP
);

-- 对外向量库（published 的才进这里）
-- Milvus / Qdrant / pgvector
```

### 带卡点的 pipeline 流程

```
运营上传文档
    ↓
[1. 解析+清洗+切块] 自动
    ↓ 写入 chunk_staging，status=pending
[2. 向量化] 自动
    ↓ status=embedded，向量已存好
[3. 质量分流] 自动
    ├─ 高质量 → status=approved（自动放行）
    └─ 低质量 → status=reviewing（进人工队列）
    ↓
[4. 人工 review]  ← 这里是卡点
    运营在后台看 chunk 文本 + 元数据 + 置信度
    ├─ 通过 → status=approved
    └─ 打回 → status=rejected（附打回原因）
    ↓
[5. 入库任务] 定时扫描 approved 的 chunk
    ↓ 写入对外向量库，status=published
    ↓ bump 索引版本号
```

### 为什么不直接 review 原始文档

三个原因：

1. **看不到 chunk 边界**：运营看 PDF 没法判断"这一段会不会被切碎"
2. **元数据是 LLM 抽的**：运营要校验 topic/status/keywords 抽得对不对，原始文档没这些字段
3. **置信度只在 chunk 级有**：LLM 给的是每个 chunk 的抽取置信度，不是文档级的

所以 review 的对象是**已切块 + 已抽取元数据的 chunk**，不是原始文档。

### 跟"全自动"的平衡

review 是卡点，但不能让运营卡住整个 pipeline：

- **高质量 chunk 自动放行**，不进 review 队列
- **review 有 SLA**（如 24 小时不审自动通过 / 自动打回）
- **支持批量操作**：运营全选 → 批量通过
- **支持按文档批量 review**：一次审完一份文档的所有 chunk
- **错过的可回滚**：published 的 chunk 也能下线（status 改成 rejected，从向量库删除）

## 跟课程代码的对应关系

| 课程代码 | 生产对应 |
|---|---|
| `knowledge_chunks.json` 手写 | indexing pipeline 产出 |
| `chunk.keywords` 手填 | LLM 抽取 + 人工校验 |
| `chunk.status` 手填 | 文档生效日期 + 人工标注 |
| `load_knowledge_chunks()` 直接读 | 走完整流水线后才入库 |
| `build_knowledge_index()` 一次性构建 | 增量索引（只处理新/改的文档）|
| `embed_texts()` 一次性算完 | 批量调用 + 限流重试 + 缓存 |

## 为什么是"pipeline"而不是"函数"

它有流水线特征：

- **异步**：运营上传后不阻塞等待，扔队列慢慢跑
- **可重试**：某步失败（如 embed 限流）只重跑该步，不重来整个文档
- **可观测**：每步有日志和状态，运营后台能看"已解析/已切块/已入库"
- **增量**：只处理新上传或修改的文档，不全量重跑

这些特征决定了它不能是个同步函数，得是任务队列 + 状态机。常见实现：

- **Celery**：Python 生态经典选择
- **Temporal**：长任务编排，支持复杂状态机
- **云函数 + 消息队列**：SQS / Kafka 触发 Lambda，按需扩缩容

## 完整链路：运营上传到用户拿到答案

```
[运营后台] 上传/改文档
    ↓ 触发事件（webhook / 消息队列 / CI）
[Indexing Pipeline]
    ├─ 解析 → 清洗 → 切块 → 向量化 → 入库
    └─ bump 索引版本号 idx-2026-07-30-v2
[应用] 下次检索时读新版本号
    ↓
[用户问问题] → 查 Redis（key 含版本号）
    ├─ 命中 → 直接返回检索结果，跳过向量库查询
    └─ 未命中 → 查向量库 → 写入 Redis（key 含新版本号）
```

关键设计：

1. **缓存失效靠版本号**：cache_key 嵌索引版本号（课程已实现 `index_cache.py:69`），文档一变版本号就变，旧 key 自然 miss，不需要主动清 Redis
2. **TTL 兜底**：旧版本 key 不会自动消失，Redis 内存会越堆越多，必须设 TTL（如 24h-7d）
3. **触发靠事件**：AI 应用不感知文档变化，靠运营上传动作触发 pipeline，应用被动读新版本号

## 课程为什么省略这条 pipeline

课程聚焦讲"索引版本 + 缓存失效 + Hybrid RAG 召回"这三个核心概念。如果加上完整的 indexing pipeline，要讲文档解析、切块策略、LLM 抽取、质量校验、任务队列、增量索引，篇幅会超过主课程。

但生产落地时这条 pipeline 不可省。课程代码 `knowledge_chunks.json` 是 pipeline 的**最终产物**，理解这一点才能把课程知识迁移到真实业务。

## 参考实现路径

如果要给小哲电商补一条最小可用的 pipeline：

1. 运营后台加"上传文档"按钮，调用 `/admin/upload` 接口
2. 接口把文档扔进 Celery 队列，立即返回"处理中"
3. Worker 按五阶段跑，每步写状态到 PostgreSQL
4. 跑完后 bump 索引版本号，应用下次检索读新版本
5. 运营后台显示处理状态，失败可重试
6. 低质量 chunk 进人工审核队列

这套实现可以在 `agent-course-versions/lesson-16-index-cache` 基础上扩展，不需要重写 RAG 召回和缓存部分。
