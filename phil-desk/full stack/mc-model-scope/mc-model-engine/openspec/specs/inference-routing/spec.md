# inference-routing Specification

## Purpose
提供识别路由解析能力——商场→生效方案→路由模板→字段级模型版本映射的端到端解析，Redis 缓存加速 + MongoDB 回源 + 无订阅默认方案兜底，是识别网关调用模型前的路由决策核心。
## Requirements
### Requirement: 商场生效方案解析
系统 SHALL 按 mall_id 解析生效方案：先查 Redis `model:mall_plan:{mall_id}`（5min TTL），未命中查 MongoDB model_engine_subscription（status=1），无生效订阅则兜底取 type=1 且 is_default=true 的默认方案。

#### Scenario: 缓存命中生效方案
- **WHEN** 识别请求传入 mall_id，Redis mall_plan 缓存命中
- **THEN** 直接取 plan_id，不查 MongoDB

#### Scenario: 缓存未命中回源
- **WHEN** Redis mall_plan 缓存未命中
- **THEN** 查 MongoDB model_engine_subscription，取生效订阅的 plan_id，回填 Redis（5min TTL）

#### Scenario: 无订阅走默认方案
- **WHEN** 商场无生效订阅（缓存与 MongoDB 均无）
- **THEN** 兜底取 type=1 且 is_default=true 且 status=1 的默认方案 plan_id

#### Scenario: 测试方案不可兜底
- **WHEN** 兜底逻辑选取默认方案
- **THEN** 只从 type=1 的方案中选，不命中 type=2 测试方案

### Requirement: 方案全量路由解析
系统 SHALL 按 plan_id 解析全量路由：查 Redis `model:plan_routing:{plan_id}`（5min TTL），未命中查 MongoDB 展开方案 routes + 各路由模板 fields + 各版本 api 配置，组装为路由结果结构后回填 Redis。

#### Scenario: 缓存命中路由
- **WHEN** Redis plan_routing 缓存命中
- **THEN** 直接取路由结果，不查 MongoDB

#### Scenario: 缓存未命中回源组装
- **WHEN** Redis plan_routing 未命中
- **THEN** 查 model_engine_plan.routes 展开为各 capability_id→route_id，再查各 model_engine_route.fields 展开为 field_code→model_version_id，再查各 model_engine_version 取 api_url/api_key/external_version/超时，组装路由结果结构回填 Redis（5min TTL）

#### Scenario: 回源时内联 out_field
- **WHEN** plan_routing 未命中回源组装
- **THEN** 收集该方案引用的全部 field_code 批量查 model_engine_field 取 out_field，内联进各 fields[] 元素，响应组装直接取 RoutingField.outField

### Requirement: 顺序两次 GET 查询
路由解析时 SHALL 顺序查询 mall_plan 与 plan_routing 两次 GET，不用 Redis Pipeline（plan_routing 的 key 依赖 plan_id，需先解析 mall_plan 才能拼 key，无法并行合并）。

#### Scenario: 顺序查询
- **WHEN** 路由解析需查 mall_plan 与 plan_routing
- **THEN** 先查 mall_plan 得 plan_id，再按 plan_id 拼 key 查 plan_routing，两次独立 GET

### Requirement: 按能力域过滤路由
每个识别接口对应一个能力域，路由解析结果 SHALL 按该能力域 capability_id 过滤出该能力域的路由模板与字段→版本映射。

#### Scenario: 票据识别只取票据能力域路由
- **WHEN** 调用 /api/v1/inference/receipt（capability_id=1）
- **THEN** 路由结果只含 capability_id=1 的路由模板与字段→版本映射，不含其他能力域

### Requirement: 版本停用后路由解析失败
版本停用后新请求路由解析时若该版本已被引用但状态非上线，SHALL 返回错误码。

#### Scenario: 路由引用停用版本
- **WHEN** 路由模板 fields 引用的 model_version_id 对应版本已停用(2)
- **THEN** 路由解析返回错误，提示版本不可用

