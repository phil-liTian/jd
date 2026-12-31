# 头脑风暴摘要 — rate-limit-and-idempotent

> 阶段：design brainstorming checkpoint（非最终 Design Doc）
> 日期：2026-08-01

## 代码探查发现

### 已确认事实

| # | 发现 | 影响 |
|---|------|------|
| 1 | Spring Boot **3.4.2**（非 design.md 所写 3.2），JDK 17，Spring AI 1.1.8 | Redisson 版本须兼容 SB 3.4.x |
| 2 | `RRateLimiter` **无 `release()` 方法**——令牌消费后不可归还（令牌桶语义） | design.md 决策3 / task 3.1 "已获令牌 release" **事实错误**，须修正 |
| 3 | `MRecognitionMetadataField` 存 `routeId`/`modelVersionId`/`fieldCode`（Long/Integer），但 `InferenceResponse`/`FieldResult` 需 `routeVersion`/`modelVersion`（String）+ `outField`（String key） | 从 DB 重建 InferenceResponse 需额外版本查询，代价高 |
| 4 | `InferenceService.infer()` L69 **未捕获** `metadataPersistenceService.save()` 返回值（`Long metadataId`） | 幂等回填需改为 `Long metadataId = save(...)` |
| 5 | `GlobalExceptionHandler` 统一返回 **HTTP 200 + BizResult JSON**（含 BizException → BizResult.fail） | "HTTP 429 status" 与现有模式不一致 |
| 6 | service 模块已有 `RedisTemplate<String, Object>` Bean（Jackson 序列化器） | 幂等 SETNX 可直接复用，无需额外配置 |
| 7 | `ModelInvokerService.invoke()` 按 version_id 分组后 **顺序 for 循环**调用模型（L79-101） | 多版本限流接入点：循环内逐版本 acquire，或循环前批量 acquire |
| 8 | `RedisKeyConstant` 已有 `MODEL_KEY_PREFIX="model:"` + 3 个前缀 + build 方法 | 需新增 `model:rate_limit:` 和 `model:idempotent:` 前缀 |
| 9 | service 模块 pom **无 Redisson**，有 `spring-boot-starter-data-redis` | 需新增 Redisson 依赖 |
| 10 | `ModelEngineVersion.rateLimit` 为 `Integer`（nullable，null = 不限流） | acquire 前判 null 放行 |

### 接入点定位（InferenceService.infer）

```
L48  infer(capabilityCode, request):
L50    1. validate(request)
L52    2. capabilityId = resolveId(capabilityCode)
L53    // [幂等接入点] ← SETNX 占位
L56    3. planId = resolvePlanId(mallId)
L58    4. planRouting = resolvePlanRouting(planId)
L60    5. planRouting = filterByCapability(planRouting, capabilityId)
L61    // [限流接入点] ← acquire 多版本令牌
L64    6. invokeContents = modelInvokerService.invoke(...)   // 模型调用
L66    7. response = responseParserService.parse(...)
L68    8. fields = response.getFields()
L69       metadataPersistenceService.save(...)  // ← return 未捕获，需改为 metadataId = save(...)
L71    9. return response                          // ← 幂等回填：SET 覆盖占位为已完成结果
```

## 待确认设计决策

### 决策 A：幂等重放策略

- **方案 A1（推荐）：Redis 缓存完整 InferenceResponse JSON**
  - 完成时序列化 `InferenceResponse` 写入 SETNX key（覆盖占位），重复请求 GET+反序列化直接返回。
  - 优点：无 DB 查询、无版本 ID→String 解析、快。
  - 代价：Redis 内存（单 orderNo 60s，量小）。
- **方案 A2（原 design.md）：缓存 metadataId，DB 重建**
  - 重复请求查 `m_recognition_metadata` + `m_recognition_metadata_field`，需额外解析 routeId→routeVersion、modelVersionId→modelVersion、fieldCode→outField。
  - 优点：Redis evict 后仍可从 DB 恢复。
  - 代价：多查询 + ID 解析复杂度高。

### 决策 B：429 响应格式

- **方案 B1（推荐）：BizResult code 429 + HTTP 200**
  - 与现有 `GlobalExceptionHandler` 模式一致，`BizException(MODEL_RATE_LIMITED)` 经 handler 转 `BizResult.fail(429, msg)`。
  - X-RateLimit-* 响应头仅成功路径注入（Controller 经 HttpServletResponse）。
- **方案 B2（原 proposal）：HTTP 429 status + 响应头**
  - 需 Controller 直接处理（违反"Controller 禁止 try/catch BizException"规则），或加 ResponseBodyAdvice。
  - 与现有全 HTTP 200 模式不一致。

### 决策 C：多版本限流失败后的令牌处理

- **方案 C1（推荐）：接受消费，不归还**
  - `RRateLimiter` 令牌消费后不可逆；多版本请求中某版本超时，已消费版本令牌丢失。
  - 影响：失败秒内可用配额略降；多版本失败低频，可接受。
- **方案 C2：改用 RSemaphore（并发限制器）**
  - 有 acquire/release，但语义为"最大并发数"而非"QPS 速率"，与 rate_limit 字段语义不符。

### 决策 D：占位竞态（重复请求在处理窗口内到达）

- **方案 D1（推荐）：返回"处理中，稍后重试"（BizResult code 429 + Retry-After）**
  - SETNX 失败 → GET 读到占位标记 → 返回 429 + Retry-After=3s。
  - 宿主 MQ 重试时（通常 > 3s）结果已就绪，返回缓存结果。
- **方案 D2：阻塞轮询等待结果**
  - 重复请求轮询 Redis key 直到已完成（最长 5s），返回结果。
  - 代价：占用请求线程、增加延迟、实现复杂。
