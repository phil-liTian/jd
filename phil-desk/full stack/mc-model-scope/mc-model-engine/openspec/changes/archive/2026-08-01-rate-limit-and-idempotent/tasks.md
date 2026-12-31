## 1. 依赖引入

- [x]1.1 在 model-engine-service-core 的 pom.xml 新增 Redisson（redisson-spring-boot-starter，兼容 Spring Boot 3.4.2 + JDK 17 的版本）依赖
- [x]1.2 确认 Redisson RRateLimiter API 可用（确认无 release() 方法，令牌消费不可逆），锁定版本号

## 2. 双层令牌桶限流（inference/ratelimiter）

- [x]2.1 新增 ModelVersionRateLimiter：acquire(versionId, rateLimit, timeout) 主 Redisson RRateLimiter（key model:rate_limit:{version_id}，trySetRate(rateLimit,1,RateType.OVERALL)）+ 兜底 Guava RateLimiter
- [x]2.2 实现 Redis 连接超时 100ms 降级 Guava（记 WARN），恢复自动切回 Redisson
- [x]2.3 实现同步排队 3000ms 超时返回 429（tryAcquire(timeout, MILLISECONDS)）
- [x]2.4 新增 Guava 本地桶实例缓存（ConcurrentHashMap<Long, RateLimiter>，按 version_id，rate_limit 变更时 replace）
- [x]2.5 实现 rate_limit null 不限流直接放行

## 3. 多版本限流协调

- [x]3.1 新增 RateLimitCoordinator：按分组后的 version_id 列表逐版本 acquire，任一超时则整体返回 429（已获令牌不归还——RRateLimiter 无 release()，令牌消费不可逆，3s 后自然回收）
- [x]3.2 组装 429 响应体 {code:429, message, data:{rate_limited_version_id, rate_limited_version, queue_timeout_ms:3000}}（经 BizException + GlobalExceptionHandler 转 BizResult.fail + HTTP 200）

## 4. 限流响应头

- [x]4.1 实现响应头注入（仅成功路径）：X-RateLimit-Limit（QPS 配额）、X-RateLimit-Remaining（剩余令牌近似）、X-RateLimit-Queue-Time-Ms（排队毫秒），经 Controller HttpServletResponse 设置
- [x]4.2 在 InferenceController 成功响应中设置上述头（429 走 BizException + GlobalExceptionHandler 路径，不注入响应头，retry 信息在 BizResult 响应体内）

## 5. 幂等去重（inference/idempotent）

- [x]5.1 新增 IdempotentService：Redis SETNX `model:idempotent:{orderNo}`，TTL 60s；首次 SETNX 成功置占位标记 `PENDING:{orderNo}`，识别完成后将完整 InferenceResponse JSON 序列化用 SET 覆盖（重设 60s TTL）
- [x]5.2 实现重复请求处理：SETNX 失败则 GET 读值——若为已完成结果 JSON 直接反序列化返回（不查 DB、不重复调用模型）；若为占位标记（识别进行中）返回 BizResult code 429 + Retry-After=3s
- [x]5.3 实现幂等检查在识别流程前置（路由解析与模型调用前）
- [x]5.4 复用 service 模块已有 RedisTemplate<String,Object>（Jackson 序列化器），InferenceResponse 序列化/反序列化无需额外配置

## 6. 限流配额变更联动

- [x]6.1 新增 RateLimitConfigSyncService.sync(versionId, newRateLimit)：删 Redis model:rate_limit:{version_id} key + 重建本地 Guava 桶（newRateLimit null 则移除实例）+ 写变更日志
- [x]6.2 增强 config-master-data 的 VersionService：rate_limit 变更时调用 RateLimitConfigSyncService.sync

## 7. 接入 InferenceService 主流程

- [x]7.1 在 inference-gateway 的 InferenceService.infer() 接入点填充：流程前置幂等检查 → 路由解析后接入 RateLimitCoordinator（模型调用前获取令牌；令牌消费不可逆，调用后或异常时不归还，详见决策3/C1）
- [x]7.2 确保 rate_limit null 与幂等未命中的正常流程不受影响

## 8. Redis key 常量

- [x]8.1 在 model-engine-common RedisKeyConstant 新增 model:rate_limit: 与 model:idempotent: 前缀常量及 key 构建方法

## 9. 编译验证

- [x]9.1 根目录 mvn -T 1C -DskipTests compile 全量编译通过（含 Redisson 依赖解析）
- [x]9.2 触碰变更源文件后重编确认无 IDE 缓存假 SUCCESS
