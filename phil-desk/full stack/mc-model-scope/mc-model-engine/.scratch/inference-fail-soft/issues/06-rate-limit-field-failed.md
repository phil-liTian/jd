# 06 — 限流失败翻译为字段 FAILED

**What to build:** 限流超时不再整笔 429 + 归还令牌，改为该版本字段 `FAILED`+`MODEL_RATE_LIMITED`（fail-soft），其他版本继续调用，整笔始终 HTTP 200。同步修订进行中 `rate-limit-and-idempotent` 变更的两份 openspec spec。

接入 rate-limit-and-idempotent 变更的 ratelimiter 模块（双层令牌桶 Redisson + Guava 兜底）。版本限流排队超时（默认 3000ms）时，`ModelInvokerService` 将该版本标记为限流失败（非整笔 429），翻译为该版本承载字段的 `status=FAILED`+`errorCode=MODEL_RATE_LIMITED`。其他版本正常执行，整笔按字段 status 聚合为 PARTIAL（有成功）或 FAILED（全限流/全失败）。宿主按 `errorCode=MODEL_RATE_LIMITED` 判断该字段可立即重试。

**修订进行中变更的 spec**（`openspec/changes/rate-limit-and-idempotent/specs/`）：
- `model-rate-limiting`：删除"排队超时整笔 429 + 归还令牌"与 `X-RateLimit-*`/`Retry-After` 429 响应头契约；改为限流超时→该版本字段 `FAILED+MODEL_RATE_LIMITED`（fail-soft），不整笔 429、不归还令牌整体失败，整笔始终 HTTP 200。
- `idempotent-deduplication`：幂等键写入条件由"识别完成后写入"改为"仅整笔 `status=SUCCESS` 写入"（与 05 对齐）。

> 本切片依赖 03 的 fail-soft 并发框架与外部 rate-limit-and-idempotent 变更的 ratelimiter 模块就绪。

**Blocked by:** 03（fail-soft 并发框架） + rate-limit-and-idempotent 变更的 ratelimiter 模块

**Status:** ready-for-agent

- [ ] `ModelInvokerService` 接入 ratelimiter：版本调用前获取令牌，排队超时标记该版本限流失败（非整笔失败）
- [ ] 限流失败字段翻译为 `status=FAILED`+`errorCode=MODEL_RATE_LIMITED`
- [ ] 限流版本不中断其他版本调用；整笔按字段 status 聚合（有成功→PARTIAL / 全失败→FAILED）
- [ ] 整笔始终 HTTP 200（无 429 路径）
- [ ] 修订 `model-rate-limiting` openspec spec：去 429/归还令牌，改字段级 FAILED
- [ ] 修订 `idempotent-deduplication` openspec spec：仅 SUCCESS 写键
- [ ] 版本限流超时端到端 → 该字段 `status=3+MODEL_RATE_LIMITED`，其他版本正常，整笔 PARTIAL/FAILED，HTTP 200
- [ ] `InferenceServiceTest` 覆盖限流字段 FAILED 路径
- [ ] 根目录 `mvn -T 1C -DskipTests compile` 通过
