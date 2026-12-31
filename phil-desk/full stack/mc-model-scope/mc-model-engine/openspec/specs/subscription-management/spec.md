# subscription-management Specification

## Purpose
提供商场订阅（model_engine_subscription）的配置化管理，每商场仅 1 生效订阅，无订阅走默认方案兜底；订阅切换即灰度切流/扩量/回滚，无需独立灰度表。
## Requirements
### Requirement: 订阅分页查询
系统 SHALL 提供订阅分页查询接口，支持按商场、方案、状态筛选。

#### Scenario: 分页查询订阅
- **WHEN** 管理后台调用订阅分页接口
- **THEN** 返回订阅列表（_id/mall_id/mall_name/plan_id/description/effective_time/status），仅 biz_status=1

### Requirement: 商场订阅方案
系统 SHALL 提供订阅接口；同一商场 MUST 至多 1 条生效(1)订阅；新订阅时自动将该商场旧生效订阅置失效(0)；订阅的方案 MUST 为上线(1)状态。

#### Scenario: 商场首次订阅
- **WHEN** 对无生效订阅的商场调用 subscribe(mall_id, plan_id)
- **THEN** 创建生效订阅（status=1），写变更日志（change_type=SUBSCRIBE），清该商场 mall_plan 缓存

#### Scenario: 商场切换订阅
- **WHEN** 对已有生效订阅的商场调用 subscribe(mall_id, new_plan_id)
- **THEN** 旧生效订阅置失效(0)，新建生效订阅（status=1），写变更日志，清 mall_plan 缓存

#### Scenario: 订阅停用方案拒绝
- **WHEN** subscribe 传入的 plan_id 对应方案非上线(1)状态
- **THEN** 系统返回业务失败

### Requirement: 取消订阅
系统 SHALL 提供取消订阅接口，将商场生效订阅置失效(0)。

#### Scenario: 取消生效订阅
- **WHEN** 对有生效订阅的商场调用 unsubscribe(mall_id)
- **THEN** 该订阅 status 置 0 失效，写变更日志（change_type=UNSUBSCRIBE），清该商场 mall_plan 缓存

#### Scenario: 无生效订阅时取消
- **WHEN** 对无生效订阅的商场调用 unsubscribe
- **THEN** 系统返回业务失败，提示无生效订阅

### Requirement: 默认方案兜底
无生效订阅的商场识别请求 SHALL 命中 type=1 且 is_default=true 的默认方案。

#### Scenario: 无订阅走默认方案
- **WHEN** 商场无生效订阅，识别请求触发路由解析
- **THEN** 兜底取 type=1 且 is_default=true 的默认方案

