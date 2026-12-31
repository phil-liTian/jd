# plan-management Specification

## Purpose
提供识别方案（model_engine_plan）的配置化管理与状态流转，组合各能力域的路由模板（嵌入式 routes 数组），含默认方案唯一约束与测试方案(type=2)约束，是商场订阅的目标对象。
## Requirements
### Requirement: 方案分页查询
系统 SHALL 提供方案分页查询接口，支持按状态、类型筛选，返回含嵌入式 routes 数组。

#### Scenario: 分页查询方案
- **WHEN** 管理后台调用方案分页接口
- **THEN** 返回方案列表（_id/name/version/description/routes[]/is_default/type/status），routes 每元素含 capability_id 与 route_id，仅 biz_status=1

### Requirement: 方案保存
系统 SHALL 提供方案保存接口；routes 中的 route_id MUST 在 model_engine_route 中存在；同一方案 routes 内同一 capability_id MUST 唯一。

#### Scenario: 新增方案
- **WHEN** 传入不含 _id 的方案数据（name/version/routes/type）
- **THEN** 系统创建记录（status 默认 0 草稿），校验 routes 引用合法性后持久化

#### Scenario: 引用不存在的路由模板拒绝
- **WHEN** routes 中某 route_id 在 model_engine_route 中不存在
- **THEN** 系统返回业务失败

#### Scenario: 同能力域重复路由拒绝
- **WHEN** routes 内出现重复 capability_id
- **THEN** 系统返回业务失败

### Requirement: 方案状态流转
方案状态 SHALL 按草稿(0)→上线(1)→停用(2)流转。

#### Scenario: 方案上线
- **WHEN** 对草稿(0)方案调用上线
- **THEN** 状态变为上线(1)，写变更日志（change_type=ONLINE），清相关 plan_routing 缓存

#### Scenario: 方案停用
- **WHEN** 对上线(1)方案调用停用
- **THEN** 状态变为停用(2)，写变更日志（change_type=OFFLINE），清相关 plan_routing 缓存

### Requirement: 默认方案唯一约束
系统 MUST 保证至多一个 is_default=true 且 status=1(上线) 的正式方案；设新默认时自动取消旧默认。

#### Scenario: 设为默认方案
- **WHEN** 对上线正式方案调用 setDefault
- **THEN** 该方案 is_default=true，原默认方案 is_default 置 false，写变更日志，清 mall_plan 缓存

#### Scenario: 测试方案不可设默认
- **WHEN** 对 type=2(测试)方案调用 setDefault
- **THEN** 系统返回业务失败，测试方案不可设默认

### Requirement: 测试方案约束
type=2(测试)方案 MUST NOT 设 is_default=true，MUST NOT 被无订阅商场兜底命中（兜底只查 type=1 默认方案）。

#### Scenario: 测试方案兜底隔离
- **WHEN** 无订阅商场识别请求触发兜底
- **THEN** 兜底逻辑只从 type=1 且 is_default=true 的方案中选取，不命中测试方案

