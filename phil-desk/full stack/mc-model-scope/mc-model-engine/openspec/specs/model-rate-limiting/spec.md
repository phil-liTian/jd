# model-rate-limiting Specification

## Purpose
提供按 model_version_id 粒度的双层令牌桶限流能力，防突发流量打满外部模型服务，主 Redisson RRateLimiter 全局共享，兜底 Guava 本地限流，同步排队超时返回 429。
## Requirements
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

