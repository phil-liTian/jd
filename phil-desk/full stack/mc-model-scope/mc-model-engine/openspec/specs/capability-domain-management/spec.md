# capability-domain-management Specification

## Purpose
提供能力域（model_engine_capability）的配置化管理，将字段归类为业务能力域（如票据识别、核查识别），通过嵌入式 field_codes 数组表达字段归属，作为路由模板归属与方案组合的单元。
## Requirements
### Requirement: 能力域分页查询
系统 SHALL 提供能力域分页查询接口，返回能力域列表（含嵌入式 field_codes 数组）。

#### Scenario: 分页查询能力域
- **WHEN** 管理后台调用能力域分页接口
- **THEN** 返回能力域列表（_id/code/name/description/field_codes/status），仅 biz_status=1

### Requirement: 能力域保存
系统 SHALL 提供能力域保存接口；code MUST 全局唯一；field_codes 中的字段 code MUST 在 model_engine_field 中存在。

#### Scenario: 新增能力域
- **WHEN** 传入不含 _id 的能力域数据（code/name/field_codes）
- **THEN** 系统创建记录，field_codes 校验通过后持久化

#### Scenario: field_codes 引用不存在的字段拒绝
- **WHEN** field_codes 包含 model_engine_field 中不存在的 code
- **THEN** 系统返回业务失败，提示引用字段不存在

### Requirement: 能力域状态约束
能力域 status SHALL 为 1 启用 / 0 停用；停用能力域 SHALL 不阻断已上线路由模板，但 SHALL NOT 被新方案引用。

#### Scenario: 停用能力域
- **WHEN** 将启用能力域状态改为停用
- **THEN** 系统更新 status 并写变更日志，不级联修改已引用该能力域的方案

