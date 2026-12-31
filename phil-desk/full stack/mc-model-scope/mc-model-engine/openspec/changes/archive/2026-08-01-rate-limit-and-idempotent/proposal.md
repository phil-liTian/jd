## Why

识别网关（inference-gateway change）已实现路由解析、模型调用、元数据落库，但缺少健壮性保障：高并发下外部模型服务易被突发流量打满、宿主重试导致重复识别。本变更为识别链路叠加双层限流（按 model_version_id 粒度令牌桶）与 orderNo 幂等去重，补齐 README §12/§14 定义的性能与健壮性能力，是引擎可生产化的最后一环。

## What Changes

- 新增双层令牌桶限流（model-engine-service-core/inference/ratelimiter）：主 Redisson RRateLimiter（key `model:rate_limit:{version_id}`，RateType.OVERALL 全局共享）+ 兜底 Guava RateLimiter（per version_id 实例）；Redis 不可用（连接超时 100ms）降级 Guava，恢复自动切回 Redisson
- 新增同步排队+超时：无令牌不立即拒绝，排队等待最大 3000ms，超时返回 HTTP 429 + 响应头（X-RateLimit-Limit/Remaining/Queue-Time-Ms/Retry-After）
- 新增多版本限流协调：同一次识别多版本逐版本获取令牌，任一超时整体 429 并归还已获令牌（RRateLimiter.release）
- 新增 orderNo 幂等去重（inference/idempotent）：Redis SETNX `model:idempotent:{orderNo}` → metadata_id，TTL 60s；首次 SETNX 成功正常执行，重复 SETNX 失败按 order_no 查 m_recognition_metadata 最新记录返回已有结果
- 新增限流配额变更联动：model_engine_version.rate_limit 变更时删 Redis `model:rate_limit:{version_id}` key（下次 trySetRate 重建）+ 重建本地 Guava 桶 + 写变更日志
- 新增双层超时增强：版本配置的 connect_timeout/read_timeout 已在 inference-gateway 的 ModelInvokerService 应用，本变更补充限流超时（3000ms）与 Redis 连接超时（100ms）配置点
- 引入 Redisson 依赖到 model-engine-service-core

## Capabilities

### New Capabilities
- `model-rate-limiting`: 双层令牌桶限流（Redisson RRateLimiter + Guava 兜底），按 model_version_id 粒度，同步排队 3000ms 超时返回 429 + 响应头，多版本协调归还令牌
- `idempotent-deduplication`: orderNo 幂等去重（Redis SETNX 60s TTL），重复请求返回已有识别结果
- `rate-limit-config-sync`: 限流配额变更联动（删 Redis key + 重建本地桶 + 变更日志）

### Modified Capabilities
<!-- 无现有 spec，全部为新增。注：本变更会增强 inference-gateway 的 InferenceService 主流程（接入限流与幂等），但作为新增 capability 记录，不修改已有 spec 行为契约 -->

## Impact

- **代码**：model-engine-service-core（新增 inference/ratelimiter/、inference/idempotent/；增强 InferenceService 主流程接入点）；model-engine-mp-core（VersionService 的 rate_limit 变更联动，增强 config-master-data 已有逻辑）
- **API**：识别接口新增 429 限流响应与 X-RateLimit-* 响应头
- **依赖**：model-engine-service-core 新增 Redisson；复用 inference-gateway 的 InferenceService、ModelInvokerService
- **存储**：Redis 新增 `model:rate_limit:{version_id}`（Redisson 令牌桶状态）、`model:idempotent:{orderNo}`（幂等键）
- **前置依赖**：config-master-data（版本实体与变更日志）、inference-gateway（InferenceService 主流程与元数据落库）
