# Comet Design Handoff

- Change: rate-limit-and-idempotent
- Phase: design
- Mode: compact
- Context hash: fd05521e7a7b4a5bb0e9da4e417ea6f1a3ab99779e9c566dbc6e78072d6c7d79

Generated-by: comet-handoff.sh

OpenSpec remains the canonical capability spec. This handoff is a deterministic, source-traceable context pack, not an agent-authored summary.

## openspec/changes/rate-limit-and-idempotent/proposal.md

- Source: openspec/changes/rate-limit-and-idempotent/proposal.md
- Lines: 1-31
- SHA256: 3a23be5ba91c62031faa67cd640a594fb233dba762281bee2b18d63993b0f605

```md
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

```

## openspec/changes/rate-limit-and-idempotent/design.md

- Source: openspec/changes/rate-limit-and-idempotent/design.md
- Lines: 1-78
- SHA256: c3f6bd2aa8bb27e6d17fb9929d589057524774c14d150445b61bc64dba546996

```md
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

```

## openspec/changes/rate-limit-and-idempotent/tasks.md

- Source: openspec/changes/rate-limit-and-idempotent/tasks.md
- Lines: 1-48
- SHA256: 52c68d7a8069e3f448a45690d6e6b810d507399551eeb0633770cabe24728dda

```md
## 1. 依赖引入

- [ ] 1.1 在 model-engine-service-core 的 pom.xml 新增 Redisson（redisson-spring-boot-starter，兼容 Spring Boot 3.4.2 + JDK 17 的版本）依赖
- [ ] 1.2 确认 Redisson RRateLimiter API 可用（确认无 release() 方法，令牌消费不可逆），锁定版本号

## 2. 双层令牌桶限流（inference/ratelimiter）

- [ ] 2.1 新增 ModelVersionRateLimiter：acquire(versionId, rateLimit, timeout) 主 Redisson RRateLimiter（key model:rate_limit:{version_id}，trySetRate(rateLimit,1,RateType.OVERALL)）+ 兜底 Guava RateLimiter
- [ ] 2.2 实现 Redis 连接超时 100ms 降级 Guava（记 WARN），恢复自动切回 Redisson
- [ ] 2.3 实现同步排队 3000ms 超时返回 429（tryAcquire(timeout, MILLISECONDS)）
- [ ] 2.4 新增 Guava 本地桶实例缓存（ConcurrentHashMap<Long, RateLimiter>，按 version_id，rate_limit 变更时 replace）
- [ ] 2.5 实现 rate_limit null 不限流直接放行

## 3. 多版本限流协调

- [ ] 3.1 新增 RateLimitCoordinator：按分组后的 version_id 列表逐版本 acquire，任一超时则整体返回 429（已获令牌不归还——RRateLimiter 无 release()，令牌消费不可逆，3s 后自然回收）
- [ ] 3.2 组装 429 响应体 {code:429, message, data:{rate_limited_version_id, rate_limited_version, queue_timeout_ms:3000}}（经 BizException + GlobalExceptionHandler 转 BizResult.fail + HTTP 200）

## 4. 限流响应头

- [ ] 4.1 实现响应头注入（仅成功路径）：X-RateLimit-Limit（QPS 配额）、X-RateLimit-Remaining（剩余令牌近似）、X-RateLimit-Queue-Time-Ms（排队毫秒），经 Controller HttpServletResponse 设置
- [ ] 4.2 在 InferenceController 成功响应中设置上述头（429 走 BizException + GlobalExceptionHandler 路径，不注入响应头，retry 信息在 BizResult 响应体内）

## 5. 幂等去重（inference/idempotent）

- [ ] 5.1 新增 IdempotentService：Redis SETNX `model:idempotent:{orderNo}`，TTL 60s；首次 SETNX 成功置占位标记 `PENDING:{orderNo}`，识别完成后将完整 InferenceResponse JSON 序列化用 SET 覆盖（重设 60s TTL）
- [ ] 5.2 实现重复请求处理：SETNX 失败则 GET 读值——若为已完成结果 JSON 直接反序列化返回（不查 DB、不重复调用模型）；若为占位标记（识别进行中）返回 BizResult code 429 + Retry-After=3s
- [ ] 5.3 实现幂等检查在识别流程前置（路由解析与模型调用前）
- [ ] 5.4 复用 service 模块已有 RedisTemplate<String,Object>（Jackson 序列化器），InferenceResponse 序列化/反序列化无需额外配置

## 6. 限流配额变更联动

- [ ] 6.1 新增 RateLimitConfigSyncService.sync(versionId, newRateLimit)：删 Redis model:rate_limit:{version_id} key + 重建本地 Guava 桶（newRateLimit null 则移除实例）+ 写变更日志
- [ ] 6.2 增强 config-master-data 的 VersionService：rate_limit 变更时调用 RateLimitConfigSyncService.sync

## 7. 接入 InferenceService 主流程

- [ ] 7.1 在 inference-gateway 的 InferenceService.infer() 接入点填充：流程前置幂等检查 → 路由解析后接入 RateLimitCoordinator（模型调用前获取令牌；令牌消费不可逆，调用后或异常时不归还，详见决策3/C1）
- [ ] 7.2 确保 rate_limit null 与幂等未命中的正常流程不受影响

## 8. Redis key 常量

- [ ] 8.1 在 model-engine-common RedisKeyConstant 新增 model:rate_limit: 与 model:idempotent: 前缀常量及 key 构建方法

## 9. 编译验证

- [ ] 9.1 根目录 mvn -T 1C -DskipTests compile 全量编译通过（含 Redisson 依赖解析）
- [ ] 9.2 触碰变更源文件后重编确认无 IDE 缓存假 SUCCESS

```

## openspec/changes/rate-limit-and-idempotent/specs/idempotent-deduplication/spec.md

- Source: openspec/changes/rate-limit-and-idempotent/specs/idempotent-deduplication/spec.md
- Lines: 1-44
- SHA256: 1c7968d72e276a460406051c764091fe28e0ac102177a98a951716630cf7b391

```md
## Purpose

提供按 orderNo 的幂等去重能力，防宿主消息队列重试、网络超时重发、手动重试导致重复识别，重复请求返回已有识别结果。

## ADDED Requirements

### Requirement: 幂等键 SETNX 判重
系统 SHALL 按 orderNo 用 Redis SETNX `model:idempotent:{orderNo}` 判重，TTL 60s；首次请求 SETNX 成功置占位标记 `PENDING:{orderNo}`，识别完成后将**完整 InferenceResponse JSON** 序列化用 SET 覆盖（重设 60s TTL）；重复请求 SETNX 失败则 GET 读值返回。

#### Scenario: 首次请求正常执行
- **WHEN** 首次识别请求进入，SETNX 成功
- **THEN** 置占位标记 `PENDING:{orderNo}`，正常执行识别流程，识别完成后将完整 InferenceResponse JSON 序列化覆盖写入幂等键

#### Scenario: 重复请求返回缓存结果
- **WHEN** 重复识别请求进入，SETNX 失败（键已存在），GET 读值为已完成结果 JSON
- **THEN** 反序列化 InferenceResponse JSON 直接返回，不查 DB、不重复调用模型

### Requirement: 幂等键 TTL 60s
幂等键 SHALL 设置 60s TTL，过期自动删除。

#### Scenario: 键过期自动删除
- **WHEN** 幂等键超过 60s 未访问
- **THEN** 键自动过期删除，后续同 orderNo 请求视为首次

### Requirement: 适用重试场景
幂等去重 SHALL 覆盖宿主消息队列重试、网络超时重发、手动重试场景。

#### Scenario: MQ 重试幂等
- **WHEN** 宿主消息队列重试同一 orderNo 的识别请求（60s 内）
- **THEN** 引擎返回已有结果，不重复识别

### Requirement: 占位期重复请求返回 429
识别进行中（SETNX 成功但未回填结果 JSON）重复请求到达时，GET 读到占位标记 SHALL 返回 BizResult code 429 + Retry-After=3s，不阻塞轮询、不占用请求线程。

#### Scenario: 占位期重复请求
- **WHEN** 识别正在进行（幂等键值为 `PENDING:{orderNo}`），重复请求到达
- **THEN** 返回 BizResult code 429 + Retry-After=3s（"处理中，请稍后重试"），宿主 MQ 重试（通常 >3s）时结果已就绪返回缓存 JSON

### Requirement: 幂等检查在识别流程前置
幂等检查 SHALL 在路由解析与模型调用前执行，重复请求不消耗路由缓存查询与模型调用资源。

#### Scenario: 重复请求不走模型调用
- **WHEN** 重复请求命中幂等
- **THEN** 直接返回已有结果，不发起模型 HTTP 调用

```

## openspec/changes/rate-limit-and-idempotent/specs/model-rate-limiting/spec.md

- Source: openspec/changes/rate-limit-and-idempotent/specs/model-rate-limiting/spec.md
- Lines: 1-60
- SHA256: 1a7533d1e954651b96bac263d13c33f429f8e9bdc31e05ee65b77deaba15f72c

```md
## Purpose

提供按 model_version_id 粒度的双层令牌桶限流能力，防突发流量打满外部模型服务，主 Redisson RRateLimiter 全局共享，兜底 Guava 本地限流，同步排队超时返回 429。

## ADDED Requirements

### Requirement: 双层令牌桶架构
系统 SHALL 实现双层限流：主层 Redisson RRateLimiter（key `model:rate_limit:{version_id}`，trySetRate(rate_limit, 1, RateType.OVERALL) 全局共享），兜底层 Guava RateLimiter（per version_id 实例，按 rate_limit 配额）。Redis 连接超时 100ms 时降级 Guava，Redis 恢复后自动切回 Redisson。

#### Scenario: Redis 可用走 Redisson
- **WHEN** 识别请求需获取某 version_id 令牌，Redis 可用
- **THEN** 用 Redisson RRateLimiter.tryAcquire(timeout) 获取令牌，RateType.OVERALL 保证多实例共享配额

#### Scenario: Redis 不可用降级 Guava
- **WHEN** Redis 连接超时（100ms 内未响应）
- **THEN** 降级到 Guava RateLimiter.tryAcquire(timeout)，记 WARN 日志，按本地 rate_limit 配额限流

#### Scenario: Redis 恢复切回
- **WHEN** Redis 恢复可用
- **THEN** 自动切回 Redisson RRateLimiter

### Requirement: 同步排队+超时返回 BizResult 429
无令牌时 SHALL 不立即拒绝，排队等待最大 3000ms（固定值不通过接口暴露），超时抛 BizException(MODEL_RATE_LIMITED)，经 GlobalExceptionHandler 转为 BizResult code 429 + HTTP 200。

#### Scenario: 排队等待获取令牌
- **WHEN** 请求获取令牌时无可用令牌
- **THEN** 排队等待最多 3000ms，获得令牌继续

#### Scenario: 排队超时返回 BizResult 429
- **WHEN** 3000ms 内未获得令牌
- **THEN** 抛 BizException(MODEL_RATE_LIMITED)，GlobalExceptionHandler 转为 HTTP 200 + 响应体 {"code":429,"message":"模型版本限流，请稍后重试","data":{rate_limited_version_id, rate_limited_version, queue_timeout_ms:3000}}

### Requirement: 限流响应头仅成功路径注入
成功获得令牌的请求 SHALL 经 Controller HttpServletResponse 注入 X-RateLimit-* 响应头；429（BizException 路径）不注入响应头，retry 信息在 BizResult 响应体内。

#### Scenario: 正常请求返回配额头
- **WHEN** 请求正常获得令牌
- **THEN** 响应含 X-RateLimit-Limit（QPS 配额）、X-RateLimit-Remaining（剩余令牌近似值）、X-RateLimit-Queue-Time-Ms（本次排队毫秒数）

#### Scenario: 429 不注入响应头
- **WHEN** 限流超时抛 BizException 返回 BizResult 429
- **THEN** 响应无 X-RateLimit-* 头，retry 提示在响应体 data 内

### Requirement: 多版本逐版本获取令牌（失败不归还）
同一次识别涉及多版本时 SHALL 逐版本获取令牌；任一版本限流超时则整体返回 429。**RRateLimiter 令牌消费后无 release 语义，已获令牌不归还**，3s 排队窗口后自然回收。

#### Scenario: 多版本全部获取成功
- **WHEN** 识别涉及 version 1001 和 1003，均获取令牌成功
- **THEN** 继续执行模型调用

#### Scenario: 部分版本超时不归还
- **WHEN** version 1001 获取成功，version 1003 排队超时
- **THEN** 整体返回 BizResult 429，version 1001 已获令牌不归还（RRateLimiter 无 release），秒内自然回收

### Requirement: rate_limit null 不限流
model_engine_version.rate_limit 为 null 时 SHALL 不限流，直接放行。

#### Scenario: 无配额不限流
- **WHEN** 版本 rate_limit 为 null
- **THEN** 请求直接放行，不进入令牌桶逻辑

```

## openspec/changes/rate-limit-and-idempotent/specs/rate-limit-config-sync/spec.md

- Source: openspec/changes/rate-limit-and-idempotent/specs/rate-limit-config-sync/spec.md
- Lines: 1-33
- SHA256: 7afc9da05a4567d0b013952f7bbd30c252bd620559c6635795438197563d834c

```md
## Purpose

提供限流配额变更联动能力，保证 model_engine_version.rate_limit 变更后限流令牌桶及时重建，避免旧配额残留。

## ADDED Requirements

### Requirement: rate_limit 变更删 Redis 限流 key
版本 rate_limit 变更时 SHALL 删除 Redis key `model:rate_limit:{version_id}`，下次访问时 Redisson trySetRate 重建。

#### Scenario: 变更后删 key
- **WHEN** 版本的 rate_limit 字段被更新
- **THEN** 删除 model:rate_limit:{version_id} key，下次 tryAcquire 时 trySetRate 按新配额重建

### Requirement: 本地 Guava 桶重建
rate_limit 变更时 SHALL 按新配额重建本地 Guava RateLimiter 实例。

#### Scenario: 本地桶重建
- **WHEN** 版本 rate_limit 变更
- **THEN** 本地 Guava RateLimiter 实例按新 rate_limit 重建（RateLimiter.create(newRate)）

### Requirement: 变更联动写日志
rate_limit 变更联动 SHALL 写 model_engine_change_log（change_type=UPDATE，changed_fields 含 rate_limit）。

#### Scenario: 变更日志记录
- **WHEN** rate_limit 变更联动执行
- **THEN** 写变更日志，entity_type=VERSION，change_type=UPDATE，changed_fields 含 rate_limit

### Requirement: rate_limit null 时不重建
版本 rate_limit 变更为 null（不限流）时 SHALL 删除 Redis key 并清除本地桶实例，不重建。

#### Scenario: 设为不限流
- **WHEN** 版本 rate_limit 从 100 改为 null
- **THEN** 删除 model:rate_limit:{version_id} key，移除本地 Guava 桶实例，后续请求不限流放行

```
