# Brainstorm Summary

- Change: rate-limit-and-idempotent
- Date: 2026-08-01

## 确认的技术方案

基于代码探查修正 design.md 3 处事实错误，用户确认 4 项修订决策（A1+B1+C1+D1）：

- **限流双层令牌桶**：主 Redisson RRateLimiter（key `model:rate_limit:{version_id}`，RateType.OVERALL）+ 兜底 Guava RateLimiter（per version_id ConcurrentHashMap 实例）；Redis 连接超时 100ms 降级 Guava，恢复切回 Redisson。
- **同步排队**：无令牌 tryAcquire(3000ms) 排队，超时抛 BizException(MODEL_RATE_LIMITED)。
- **429 响应（B1）**：BizException 经 GlobalExceptionHandler 转 BizResult.fail(429) + HTTP 200；X-RateLimit-* 响应头仅在成功路径经 Controller HttpServletResponse 注入。
- **多版本限流（C1）**：逐版本 acquire，任一超时整体 429；RRateLimiter 无 release()，已获令牌不归还，3s 后自然回收。
- **幂等去重（A1）**：SETNX `model:idempotent:{orderNo}` 占位 `PENDING:{orderNo}`，识别完成序列化完整 InferenceResponse JSON 覆盖；重复请求 GET+反序列化直接返回，无 DB 查询。
- **占位期（D1）**：GET 读到占位标记返回 BizResult 429 + Retry-After=3s，不阻塞轮询。
- **配额变更联动**：rate_limit 变更删 Redis key + 重建本地 Guava 桶 + 写变更日志。
- **接入点**：InferenceService.infer() 流程前置幂等检查 → 路由解析后 RateLimitCoordinator（模型调用前 acquire）。
- **依赖**：service-core pom 新增 Redisson（兼容 SB 3.4.2）；复用已有 RedisTemplate<String,Object>（Jackson 序列化器）。

## 关键取舍与风险

- **RRateLimiter 无 release()**：多版本失败令牌不归还，秒内配额略降，低频可接受。
- **缓存完整响应 vs DB 重建**：选 A1 用 Redis 内存换 DB 查询+ID 解析复杂度，单 orderNo 60s 量小。
- **BizResult 429 + HTTP 200 vs HTTP 429 status**：选 B1 与现有 GlobalExceptionHandler 统一模式一致，避免 Controller try/catch BizException。
- **占位期不阻塞轮询**：选 D1 避免占用请求线程，宿主 MQ 重试 >3s 时结果已就绪。
- **Redis 降级瞬间令牌泄漏 + 多实例 Guava 配额不共享**：兜底场景可接受。

## 测试策略

- 限流：构造 rate_limit 配额，并发请求验证排队超时 429 + 响应头；模拟 Redis 超时验证 Guava 降级与切回。
- 多版本：双版本场景验证部分超时整体 429、令牌不归还后秒内回收。
- 幂等：首次 SETNX 占位→回填 JSON→重复请求返回缓存；占位期重复请求返回 429+Retry-After。
- 配额联动：rate_limit 变更验证 Redis key 删除 + 本地桶重建 + 变更日志。
- 编译验证：根目录 mvn -T 1C -DskipTests compile（touch 源文件防 IDE 缓存假 SUCCESS）。

## Spec Patch

- `model-rate-limiting/spec.md`：同步排队 Requirement 改 BizResult 429+HTTP 200（B1）；限流响应头 Requirement 改仅成功路径注入（B1）；多版本 Requirement 移除 release 改不归还（C1）。
- `idempotent-deduplication/spec.md`：SETNX 判重 Requirement 改缓存完整 InferenceResponse JSON（A1）；新增占位期重复请求返回 429 Requirement（D1）。
- `rate-limit-config-sync/spec.md`：无变更。
