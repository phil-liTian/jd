# rate-limit-config-sync Specification

## Purpose
提供限流配额变更联动能力，保证 model_engine_version.rate_limit 变更后限流令牌桶及时重建，避免旧配额残留。
## Requirements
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

