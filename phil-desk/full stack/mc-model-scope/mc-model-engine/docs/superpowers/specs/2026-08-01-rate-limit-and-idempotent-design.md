---
comet_change: rate-limit-and-idempotent
role: technical-design
canonical_spec: openspec
archived-with: 2026-08-01-rate-limit-and-idempotent
status: final
---

# 限流与幂等去重 — 技术设计

> 本文档是 OpenSpec change `rate-limit-and-idempotent` 的深度技术细化，对 `design.md` 高层方案的实现层展开。canonical spec 为 `openspec/changes/rate-limit-and-idempotent/specs/`，本文不重复需求契约。

## 1. 概述

本变更为识别模型能力引擎填充两个预留接入点：模型调用前的**双层令牌桶限流**与识别流程前置的 **orderNo 幂等去重**，并新增限流配额变更联动。依赖 `config-master-data`（VersionService、变更日志）与 `inference-gateway`（InferenceService 主流程、ModelInvokerService）。

运行环境：Spring Boot 3.4.2 + JDK 17 + Spring AI 1.1.8；service-core 已依赖 spring-boot-data-redis（`RedisTemplate<String,Object>`，Jackson 序列化器），**Redisson 需本变更新增**。

### 用户确认的 4 项决策

| 编号 | 决策 | 要点 |
|------|------|------|
| A1 | 幂等缓存完整 InferenceResponse JSON | SETNX 占位 → 完成后覆盖完整 JSON；重复请求 GET+反序列化直接返回，无 DB 查询 |
| B1 | 429 用 BizResult code 429 + HTTP 200 | 经 GlobalExceptionHandler 统一转换；响应头仅成功路径注入 |
| C1 | 多版本令牌不归还 | RRateLimiter 无 release()，令牌消费不可逆，3s 后自然回收 |
| D1 | 占位期重复请求返回 429 + Retry-After | 不阻塞轮询，不占用请求线程 |

## 2. 架构与数据流

```
InferenceController.receipt(orderNo, req)
  └─ InferenceService.infer(capabilityCode, req)
       │
       ├─ 1. IdempotentService.check(orderNo)        ← 幂等前置
       │     ├─ SETNX 成功 → 占位 PENDING:{orderNo} → 返回 null（继续主流程）
       │     ├─ SETNX 失败 → GET
       │     │     ├─ JSON → 反序列化返回 InferenceResponse（命中去重）
       │     │     └─ PENDING → 抛 BizException(429, Retry-After=3s)
       │
       ├─ 2. 路由解析（inference-gateway 已有）
       │
       ├─ 3. RateLimitCoordinator.acquire(versionIds, rateLimits)
       │     └─ 逐版本 ModelVersionRateLimiter.acquire(versionId, rateLimit, 3000ms)
       │           ├─ Redisson RRateLimiter.tryAcquire（主）
       │           └─ Redis 超时 100ms → Guava RateLimiter（兜底）
       │     └─ 任一超时 → 抛 BizException(MODEL_RATE_LIMITED)
       │
       ├─ 4. ModelInvokerService.invoke（inference-gateway 已有）
       │
       ├─ 5. IdempotentService.complete(orderNo, response)
       │     └─ SET 覆盖占位为完整 InferenceResponse JSON（重设 60s TTL）
       │
       └─ 6. 返回 InferenceResponse
```

**关键约束（项目规则）**：Service 层返回原始对象/抛 `BizException`，不返回 `BizResult`；Controller 仅 `BizResultUtil.success(...)` 包裹；`BizException` 由 `GlobalExceptionHandler` 统一转 `BizResult.fail(code,msg)` + HTTP 200。

## 3. 限流详细设计（inference/ratelimiter）

### 3.1 ModelVersionRateLimiter

单版本限流器，封装 Redisson 主 + Guava 兜底。

```java
// model-engine-service-core: com.jd.mallcoo.service.inference.ratelimiter
public class ModelVersionRateLimiter {
    private static final Logger logger = LoggerFactory.getLogger(ModelVersionRateLimiter.class);
    private static final long REDIS_TIMEOUT_MS = 100L;
    private static final long ACQUIRE_TIMEOUT_MS = 3000L;

    /** Guava 本地桶实例缓存，按 version_id；rate_limit 变更时 replace */
    private final ConcurrentHashMap<Long, RateLimiter> localBuckets = new ConcurrentHashMap<>();

    /** Redis 降级标记，volatile；恢复后切回 Redisson */
    private volatile boolean redisDegraded = false;

    /**
     * 获取令牌：主 Redisson，Redis 超时 100ms 降级 Guava。
     * @return true 获得令牌；false 超时（调用方抛 BizException）
     */
    public boolean acquire(Long versionId, Integer rateLimit) {
        if (rateLimit == null) { return true; }  // rate_limit null 不限流
        if (redisDegraded) { return acquireGuava(versionId, rateLimit); }
        try {
            return acquireRedisson(versionId, rateLimit);
        } catch (Exception e) {
            logger.warn("Redisson 限流降级 Guava, versionId={}", versionId, e);
            redisDegraded = true;
            return acquireGuava(versionId, rateLimit);
        }
    }
}
```

- **Redisson 主**：`RRateLimiter rl = redissonClient.getRateLimiter(buildRateLimitKey(versionId)); rl.trySetRate(RateType.OVERALL, rateLimit, 1, RateInterval.SECONDS); return rl.tryAcquire(ACQUIRE_TIMEOUT_MS, TimeUnit.MILLISECONDS);`
- **Guava 兜底**：`localBuckets.computeIfAbsent(versionId, k -> RateLimiter.create(rateLimit)).tryAcquire(ACQUIRE_TIMEOUT_MS, TimeUnit.MILLISECONDS)`
- **恢复切回**：降级后由后台探活或下次 Redisson 调用成功时 `redisDegraded=false`（build 阶段确定探活策略，可异步周期 ping）。

### 3.2 同步排队（决策2）

无令牌不立即拒绝，`tryAcquire(3000ms)` 排队等待。超时返回 false，由 `RateLimitCoordinator` 抛 `BizException(MODEL_RATE_LIMITED)`。

### 3.3 多版本协调（决策3/C1）

```java
public class RateLimitCoordinator {
    /**
     * 逐版本 acquire，任一超时整体 429。
     * 已获令牌不归还——RRateLimiter 无 release()，令牌消费不可逆，3s 后自然回收。
     */
    public void acquireAll(List<Long> versionIds, Function<Long,Integer> rateLimitFn) {
        for (Long versionId : versionIds) {
            Integer rateLimit = rateLimitFn.apply(versionId);
            if (!rateLimiter.acquire(versionId, rateLimit)) {
                throw new BizException(CodeEnum.MODEL_RATE_LIMITED.getCode(),
                    String.format("限流排队超时, versionId=%d", versionId));
            }
        }
    }
}
```

- 备选 RSemaphore（有 release）语义为"最大并发数"非"QPS 速率"，与 `rate_limit` 字段不符，放弃。
- 失败低频，秒内可用配额略降可接受（Risks 已记录）。

## 4. 幂等去重详细设计（inference/idempotent）

### 4.1 IdempotentService

```java
public class IdempotentService {
    private static final long TTL_SECONDS = 60L;
    private static final String PENDING_PREFIX = "PENDING:";

    @Autowired private RedisTemplate<String, Object> redisTemplate;

    /**
     * 幂等前置检查。
     * @return 命中已完成结果则返回 InferenceResponse；占位中或首次执行返回 null（继续主流程）
     */
    public InferenceResponse check(String orderNo) {
        String key = RedisKeyConstant.buildIdempotentKey(orderNo);
        String placeholder = PENDING_PREFIX + orderNo;
        Boolean acquired = redisTemplate.opsForValue().setIfAbsent(key, placeholder, TTL_SECONDS, TimeUnit.SECONDS);
        if (Boolean.TRUE.equals(acquired)) { return null; }  // 首次，占位成功
        Object cached = redisTemplate.opsForValue().get(key);
        if (cached instanceof String && ((String) cached).startsWith(PENDING_PREFIX)) {
            // 占位期重复请求 → 429 + Retry-After
            throw new BizException(CodeEnum.MODEL_IDEMPOTENT_INFLIGHT.getCode(),
                "识别进行中,请稍后重试");
        }
        // 已完成 → 反序列化返回（不查 DB）
        return parseResponse(cached);
    }

    /** 识别完成后覆盖完整 InferenceResponse JSON */
    public void complete(String orderNo, InferenceResponse response) {
        String key = RedisKeyConstant.buildIdempotentKey(orderNo);
        redisTemplate.opsForValue().set(key, response, TTL_SECONDS, TimeUnit.SECONDS);
    }
}
```

- **A1 缓存完整响应**：避免重复请求查 `m_recognition_metadata` + `m_recognition_metadata_field` 及 routeId→routeVersion、modelVersionId→modelVersion、fieldCode→outField 的 ID→String 解析。代价仅单 orderNo 60s 的 Redis 内存（量小）。
- **D1 占位期 429**：GET 读到 `PENDING:{orderNo}` 抛 `BizException(MODEL_IDEMPOTENT_INFLIGHT)`，由 GlobalExceptionHandler 转 `BizResult.fail(429)`；Retry-After=3s 在响应体或 Header 传递（build 阶段定，暂定响应体 `data.retry_after_ms=3000`）。宿主 MQ 重试通常 >3s，届时结果已就绪返回缓存 JSON。
- **复用 RedisTemplate**：service 模块已有 `RedisTemplate<String,Object>`（Jackson 序列化器），`InferenceResponse` 序列化/反序列化无需额外配置（task 5.4）。

### 4.2 占位期 Retry-After

暂定 3s，与宿主 MQ 重试间隔的对齐可在 build 阶段微调；不影响 spec 行为契约（占位期返回 429+Retry-After，已完成返回缓存结果）。

## 5. 限流响应头（决策7/B1）

**仅成功路径注入**，429 异常路径不注入：

```java
// InferenceController（成功路径）
@PostMapping("receipt")
public BizResult<InferenceResponse> receipt(@RequestBody @Validated InferenceRequest request,
                                             HttpServletResponse response) {
    long start = System.currentTimeMillis();
    InferenceResponse data = inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_RECEIPT, request);
    // 仅成功路径注入响应头
    response.setHeader("X-RateLimit-Limit", ...);       // QPS 配额
    response.setHeader("X-RateLimit-Remaining", ...);   // 剩余令牌近似
    response.setHeader("X-RateLimit-Queue-Time-Ms", String.valueOf(System.currentTimeMillis() - start));
    return BizResultUtil.success(data);
}
```

- 429 走 `BizException` + `GlobalExceptionHandler` 路径，不注入响应头；retry 信息在 BizResult 响应体内（`data.retry_after_ms` / `data.queue_timeout_ms`）。
- Why：GlobalExceptionHandler 统一返回 HTTP 200 + BizResult JSON；若用 HTTP 429 status 需 Controller try/catch BizException（违反"Controller 禁止 try/catch BizException"规则），放弃。

## 6. 配额变更联动

```java
public class RateLimitConfigSyncService {
    /**
     * rate_limit 变更联动：删 Redis key + 重建本地 Guava 桶 + 写变更日志。
     * @param newRateLimit null 则移除本地桶实例（不限流）
     */
    public void sync(Long versionId, Integer newRateLimit) {
        // 1. 删 Redis 限流 key（令牌桶状态重置）
        redisTemplate.delete(RedisKeyConstant.buildRateLimitKey(versionId));
        // 2. 重建本地 Guava 桶
        rateLimiter.refreshLocalBucket(versionId, newRateLimit);
        // 3. 写变更日志（异步 + TryUtil.runQuietly 兜底）
        AsyncUtil.run(() -> TryUtil.runQuietly(() ->
            changeLogService.record(EntityTypeEnum.VERSION.getCode(), versionId,
                ChangeTypeEnum.UPDATE.getCode(), null, null, null)));
    }
}
```

- 增强 `config-master-data` 的 `VersionService.save/状态流转`：rate_limit 变更时调用 `RateLimitConfigSyncService.sync`（决策5，就近触发，避免跨模块事件）。

## 7. 接入 InferenceService

在 `inference-gateway` 的 `InferenceService.infer()` 预留接入点填充（task 7.1）：

1. **幂等前置**（路由解析与模型调用前）：`InferenceResponse cached = idempotentService.check(orderNo); if (cached != null) { return cached; }`
2. **限流**（路由解析后、模型调用前）：`rateLimitCoordinator.acquireAll(versionIds, this::resolveRateLimit);`
3. 令牌消费不可逆，调用后或异常时**不归还**（决策3/C1）。
4. **完成回填**：识别完成后 `idempotentService.complete(orderNo, response);`
5. `rate_limit` null 与幂等未命中的正常流程不受影响（task 7.2）。

## 8. Redis key 规划

在 `model-engine-common` 的 `RedisKeyConstant` 新增（task 8.1）：

| 常量/方法 | 值 | 用途 |
|-----------|-----|------|
| `MODEL_RATE_LIMIT_PREFIX` | `model:rate_limit:` | 限流令牌桶前缀 |
| `MODEL_IDEMPOTENT_PREFIX` | `model:idempotent:` | 幂等去重前缀 |
| `buildRateLimitKey(Long versionId)` | `model:rate_limit:{versionId}` | RRateLimiter key |
| `buildIdempotentKey(String orderNo)` | `model:idempotent:{orderNo}` | SETNX key |

遵循 redis-guidelines：用 `Convert.toStr()` 拼接，禁止硬编码前缀。

## 9. 错误码

在 `CodeEnum` 新增（业务错误码段 1001-4999）：

| 枚举 | code | 场景 |
|------|------|------|
| `MODEL_RATE_LIMITED` | 429 | 限流排队超时 |
| `MODEL_IDEMPOTENT_INFLIGHT` | 429 | 占位期重复请求 |

> 注：429 作为 BizResult code（业务语义"限流/进行中"），HTTP 始终 200。code 值在 build 阶段按 CodeEnum 码段规则最终确定（429 借用 HTTP 语义，落业务码段需确认无冲突）。

## 10. 依赖与版本

- `redisson-spring-boot-starter`：需兼容 Spring Boot 3.4.2 + JDK 17（task 1.1）。build 阶段锁定具体版本并实测 `RRateLimiter` API（确认无 `release()`）。
- 复用 `RedisTemplate<String,Object>`（Jackson 序列化器），无额外 Redis 配置。

## 11. 风险与取舍

| 风险 | 取舍 |
|------|------|
| Redisson 与 SB 3.4.2 兼容性 | 锁定版本 + 实测 RRateLimiter API |
| Redis 降级瞬间令牌泄漏 | 3s 超时后自然回收，影响有限，可接受 |
| 多版本失败令牌不归还（C1） | 失败低频，秒内配额略降可接受 |
| 占位期重复请求（D1） | 返回 429+Retry-After，不阻塞轮询 |
| 多实例 Guava 配额不共享 | 兜底场景降级可接受，恢复切回纠正 |

## 12. 测试策略

- **限流**：构造 rate_limit 配额，并发请求验证排队超时 429 + 成功路径响应头；模拟 Redis 超时验证 Guava 降级与切回。
- **多版本**：双版本场景验证部分超时整体 429、令牌不归还后秒内回收。
- **幂等**：首次 SETNX 占位 → 回填 JSON → 重复请求返回缓存；占位期重复请求返回 429+Retry-After。
- **配额联动**：rate_limit 变更验证 Redis key 删除 + 本地桶重建 + 变更日志。
- **编译验证**：根目录 `mvn -T 1C -DskipTests compile`（touch 源文件防 IDE 缓存假 SUCCESS）。
