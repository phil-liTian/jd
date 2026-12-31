# route-template-management Specification

## Purpose
提供字段路由模板（model_engine_route）的配置化管理与状态流转，按能力域切分，内嵌 fields 路由明细数组表达"字段 code → 模型版本"的字段级路由落点。
## Requirements
### Requirement: 路由模板分页查询
系统 SHALL 提供路由模板分页查询接口，支持按能力域、状态筛选，返回含嵌入式 fields 明细数组。

#### Scenario: 分页查询路由模板
- **WHEN** 管理后台调用路由模板分页接口
- **THEN** 返回模板列表（_id/capability_id/name/version/description/fields[]/status），fields 每元素含 field_code 与 model_version_id，仅 biz_status=1

### Requirement: 路由模板保存
系统 SHALL 提供路由模板保存接口；fields 中的 model_version_id MUST 在 model_engine_version 中存在且为上线状态；field_code MUST 属于该模板的 capability_id 对应能力域。

#### Scenario: 新增路由模板
- **WHEN** 传入不含 _id 的模板数据（capability_id/name/version/fields）
- **THEN** 系统创建记录（status 默认 0 草稿），校验 fields 引用合法性后持久化

#### Scenario: 引用停用版本拒绝
- **WHEN** fields 中某 model_version_id 对应版本非上线(1)状态
- **THEN** 系统返回业务失败，提示引用版本不可用

#### Scenario: 字段不属于该能力域拒绝
- **WHEN** fields 中某 field_code 不属于 capability_id 对应能力域的 field_codes
- **THEN** 系统返回业务失败

### Requirement: 路由模板状态流转与唯一上线约束
路由模板状态 SHALL 按草稿(0)→上线(1)→停用(2)流转；每个能力域同一时间 MUST 至多有一个上线(1)模板。

#### Scenario: 模板上线
- **WHEN** 对草稿(0)模板调用上线，且该能力域当前无上线模板
- **THEN** 状态变为上线(1)，写变更日志（change_type=ONLINE），清相关 plan_routing 缓存

#### Scenario: 能力域已有上线模板时拒绝上线
- **WHEN** 对草稿(0)模板调用上线，但该能力域已存在另一个上线(1)模板
- **THEN** 系统返回业务失败，提示须先停用现有上线模板

#### Scenario: 模板停用
- **WHEN** 对上线(1)模板调用停用
- **THEN** 状态变为停用(2)，写变更日志（change_type=OFFLINE），清相关 plan_routing 缓存

