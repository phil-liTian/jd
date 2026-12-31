## Context

本变更是识别模型能力引擎的第三期，依赖 config-master-data（版本实体与变更日志）与 inference-gateway（InferenceService 主流程、ModelInvokerService）。inference-gateway 的 InferenceService.infer() 已预留限流与幂等接入点（tasks 8.1 注明"预留限流/幂等接入点供 rate-limit change"），本变更填充这两个接入点并新增限流配额变更联动。

README §12 定义双层令牌桶（Redisson 主 + Guava 兜底），§14.2 定义 orderNo 幂等去重。实际运行环境为 Spring Boot 3.4.2 + JDK 17 + Spring AI 1.1.8；service-core 依赖 mc-mongodb-repository、spring-boot-data-redis，但 **Redisson 尚未引入**，需在本变更新增。

## Goals / Non-Goals

**Goals:**
- 双层令牌桶限流（Redisson RRateLimiter + Guava 兜底），按 model_version_id 粒度，排队 3000ms 超时 429 + 响应头
- 多版本逐版本获取令牌与归还
- orderNo 幂等去重（Redis SETNX 60s TTL）
- 限流配额变更联动（删 Redis key + 重建本地桶 + 变更日志）
- 接入 inference-gateway 的 InferenceService 主流程

**Non-Goals:**
- 配置主数据 CRUD（config-master-data change）
- 识别主链路路由解析/模型调用/元数据落库（inference-gateway change）
- HTTP 连接池（README §15.3 一期暂缓）
- 日志脱敏/内网安全边界（README §13 一期暂缓）
- 评估任务（task 模块）→ 后续 change
- 前端 → 本次后端范围不含

## Decisions

### 决策1：双层限流主 Redisson 兜底 Guava
**选择**：主层 Redisson RRateLimiter（RateType.OVERALL 全局共享），Redis 连接超时 100ms 降级 Guava RateLimiter（per version_id 本地实例），恢复自动切回。
**理由**：README §12.2 明确；Redisson 内置 Lua 令牌桶脚本保证多实例共享配额；Guava 兜底防 Redis 故障导致单节点打满。
**备选**：纯 Redisson 无兜底——Redis 故障时限流全失效，放弃；纯 Guava 本地——多实例配额不共享，放弃。

### 决策2：同步排队而非立即拒绝
**选择**：无令牌时 tryAcquire(timeout=3000ms, MILLISECONDS) 排队等待，超时返回 429，不立即拒绝。
**理由**：README §12.3 明确；立即拒绝对宿主不友好（需宿主自己重试）；排队 3s 内大多数请求能获得令牌。
**备选**：立即拒绝返回 429——宿主重试风暴风险，放弃。

### 决策3：多版本逐版本获取，失败不归还
**选择**：按分组后的 version_id 列表逐版本 acquire，任一超时则整体返回 429；**已获令牌不归还**（RRateLimiter 令牌消费后无 release 语义，不可逆）。
**理由**：代码探查确认 `RRateLimiter` 无 `release()` 方法（令牌桶语义，消费即扣减）；失败请求的令牌自然在 3s 排队窗口后随桶补充回收。多版本失败为低频场景，秒内可用配额略降可接受。
**备选**：改用 RSemaphore（有 acquire/release）——语义为"最大并发数"而非"QPS 速率"，与 rate_limit 字段不符，放弃。

### 决策4：幂等键 SETNX + 缓存完整 InferenceResponse
**选择**：Redis SETNX `model:idempotent:{orderNo}`，TTL 60s；首次执行前 SETNX 占位（value=占位标记），识别完成后将**完整 InferenceResponse JSON** 序列化覆盖写入（SET 覆盖占位，重设 60s TTL）；重复请求 SETNX 失败则 GET 读值：若为已完成结果（JSON）直接反序列化返回，若为占位标记（识别进行中）返回 BizResult code 429 + Retry-After。
**理由**：缓存完整响应避免重复请求查 DB（`m_recognition_metadata` + `m_recognition_metadata_field`）及 routeId→routeVersion、modelVersionId→modelVersion、fieldCode→outField 的 ID→String 解析，代价仅单 orderNo 60s 的 Redis 内存（量小）；与现有 service 模块 `RedisTemplate<String,Object>`（Jackson 序列化器）直接复用。
**备选**：缓存 metadata_id + DB 重建——多查询 + ID 解析复杂度高，放弃。
**实现细节**：首次 SETNX 时识别未完成，value 置占位标记（如字符串 `PENDING:{orderNo}`）；insert 主表得到 metadataId 并 parse 出 InferenceResponse 后，用 SET 覆盖为完整 JSON（重设 60s TTL）。重复请求 SETNX 失败后 GET：JSON 反序列化返回结果；占位标记返回 429 + Retry-After=3s（宿主 MQ 重试通常 >3s，届时结果已就绪）。

### 决策5：限流配额变更联动复用 VersionService
**选择**：rate_limit 变更联动逻辑在 config-master-data 的 VersionService.save/状态流转中触发（本变更增强），调用 RateLimitConfigSyncService.sync(versionId, newRateLimit)。
**理由**：rate_limit 变更入口本就在 VersionService，联动逻辑就近触发；避免跨模块事件。
**备选**：独立监听器——过度设计，放弃。

### 决策6：本地 Guava 桶用 ConcurrentHashMap 缓存实例
**选择**：Guava RateLimiter 实例按 version_id 缓存在 ConcurrentHashMap，rate_limit 变更时 replace。
**理由**：避免每次请求 create 新实例（会丢失令牌桶状态）；ConcurrentHashMap compute 保证并发安全。
**备选**：Caffeine cache 带 TTL——增加依赖，version_id 数量有限（模型版本数），ConcurrentHashMap 足够。

### 决策7：429 响应格式用 BizResult code 429 + HTTP 200
**选择**：限流超时抛 `BizException(MODEL_RATE_LIMITED)`，经 service 模块 `GlobalExceptionHandler` 统一转 `BizResult.fail(429, msg)` + HTTP 200；**X-RateLimit-\* 响应头仅在成功路径注入**（Controller 经 `HttpServletResponse` 设置），429 异常路径不注入响应头。
**理由**：代码探查确认 service 模块 `GlobalExceptionHandler` 统一返回 HTTP 200 + BizResult JSON（BizException→BizResult.fail）；若用 HTTP 429 status 需 Controller 直接 try/catch BizException（违反"Controller 禁止 try/catch BizException"规则）或加 ResponseBodyAdvice，与现有模式不一致。
**备选**：HTTP 429 status + 响应头——破坏统一 HTTP 200 模式且需 Controller 介入异常处理，放弃。

## Risks / Trade-offs

- **[Redisson 与 Spring Boot 3.4.x 兼容性]** → 代码探查确认实际为 Spring Boot **3.4.2**（非 3.2）+ JDK 17 + Spring AI 1.1.8；Redisson 需兼容 SB 3.4.x，锁定 `redisson-spring-boot-starter` 具体版本并实测 RRateLimiter API（确认无 release()）。
- **[Redis 降级切换瞬间令牌泄漏]** → 降级切换时 Redisson 已获令牌不可归还；3s 超时后令牌自然回收，影响有限。可接受。
- **[多版本失败令牌不归还（决策3/C1）]** → `RRateLimiter` 无 release，多版本请求中某版本超时，已消费版本令牌丢失；失败低频，秒内配额略降可接受。
- **[幂等占位期重复请求（决策4/A1+D1）]** → 占位期（SETNX 成功、识别未完成）重复请求读到占位标记，返回 BizResult code 429 + Retry-After=3s；宿主 MQ 重试通常 >3s，届时结果已就绪返回缓存 JSON。不阻塞轮询，不占用请求线程。
- **[多实例 Guava 配额不共享]** → 兜底期间各实例独立按 rate_limit 限流，总量可能超配额；Redis 恢复后切回 Redisson 纠正。可接受（兜底场景本就降级）。

## Open Questions

- 幂等占位期的 Retry-After 值（暂定 3s）与宿主 MQ 重试间隔的对齐，可在 build 阶段据宿主实际重试策略微调；不影响 spec 行为契约（占位期返回 429+Retry-After，已完成返回缓存结果）。

## Migration Plan

- 全新项目，无数据迁移。
- 上线步骤：1) 引入 Redisson 依赖 2) 部署 service 服务（含限流/幂等接入）3) 配置 model_engine_version.rate_limit 4) 验证限流 429 与幂等去重。
- 回滚策略：限流/幂等为增强逻辑，回滚后识别仍可用（退化为无限流无幂等）；rate_limit null 即不限流。
