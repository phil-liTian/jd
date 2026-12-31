# config-cache-invalidation Specification

## Purpose
提供配置变更联动 Redis 缓存清理能力，保证订阅变更后路由解析取到最新方案、方案/路由/版本变更后取到最新路由，避免脏缓存导致错误路由。
## Requirements
### Requirement: 订阅变更清 mall_plan 缓存
商场订阅或取消订阅时 SHALL 删除 Redis key `model:mall_plan:{mall_id}`，使下次识别请求回源获取最新生效方案。

#### Scenario: 订阅后清缓存
- **WHEN** 商场 subscribe 或 unsubscribe 完成
- **THEN** 删除该 mall_id 对应的 model:mall_plan:{mall_id} key

### Requirement: 方案与路由变更清 plan_routing 缓存
方案上线/停用/设默认、路由模板上线/停用、版本上线/停用/删除时 SHALL 删除受影响方案的 Redis key `model:plan_routing:{plan_id}`。

#### Scenario: 方案上线清缓存
- **WHEN** 方案上线/停用/设默认完成
- **THEN** 删除该 plan_id 对应的 model:plan_routing:{plan_id} key

#### Scenario: 路由模板变更清关联方案缓存
- **WHEN** 路由模板上线/停用完成
- **THEN** 删除所有引用该路由模板的方案的 model:plan_routing:{plan_id} key

#### Scenario: 版本变更清关联方案缓存
- **WHEN** 版本上线/停用/删除完成
- **THEN** 删除所有路由明细引用该版本的路由模板所属方案的 model:plan_routing:{plan_id} key

### Requirement: Redis key 前缀常量
所有 model_engine 域 Redis key MUST 基于 RedisKeyConstant 中 model: 前缀常量构建，禁止硬编码字符串前缀。

#### Scenario: key 构建走常量
- **WHEN** 代码构建 mall_plan 或 plan_routing key
- **THEN** 使用 RedisKeyConstant 中的前缀常量 + Convert.toStr() 拼接，不出现硬编码 "model:mall_plan:" 字符串

