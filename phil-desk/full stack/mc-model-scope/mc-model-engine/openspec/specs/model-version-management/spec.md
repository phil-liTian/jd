# model-version-management Specification

## Purpose
提供模型版本（model_engine_version）的配置化管理与状态流转，定义模型服务调用所需的 api_url/api_key/对外版本号/超时/限流配额，是字段级路由的调用落点。
## Requirements
### Requirement: 模型版本分页查询
系统 SHALL 提供模型版本分页查询接口，支持按状态、模型名称、能力域筛选。

#### Scenario: 分页查询版本
- **WHEN** 管理后台调用版本分页接口
- **THEN** 返回版本列表（_id/version/external_version/model_name/api_url/rate_limit/connect_timeout/read_timeout/status），仅 biz_status=1

#### Scenario: 按能力域筛选
- **WHEN** 查询传入 capability_id
- **THEN** 返回 capability_ids（List<Long> 原生数组）包含该 ID 的版本

### Requirement: 模型版本保存
系统 SHALL 提供版本保存接口；capability_ids 为 `List<Long>`、field_codes 为 `List<Integer>`（MongoDB 原生数组）；rate_limit 为 null 表示不限流；connect_timeout/read_timeout 为 null 时分别用默认 3000/10000。

#### Scenario: 新增版本
- **WHEN** 传入不含 _id 的版本数据
- **THEN** 系统创建记录（status 默认 0 草稿），持久化后写变更日志

#### Scenario: 更新版本
- **WHEN** 传入含 _id 的版本数据
- **THEN** 系统更新记录；若 rate_limit 变更，触发限流配额变更联动

### Requirement: 版本状态流转
版本状态 SHALL 按草稿(0)→上线(1)→停用(2)→删除(3)流转；上线(1)与停用(2)可互切；删除(3)为终态（软删除置 biz_status=0）。

#### Scenario: 版本上线
- **WHEN** 对草稿(0)或停用(2)版本调用上线
- **THEN** 状态变为上线(1)，写变更日志（change_type=ONLINE），清相关 plan_routing 缓存

#### Scenario: 版本停用
- **WHEN** 对上线(1)版本调用停用
- **THEN** 状态变为停用(2)，写变更日志（change_type=OFFLINE），清相关 plan_routing 缓存

#### Scenario: 版本删除
- **WHEN** 对非上线(1)版本调用删除
- **THEN** 置 biz_status=0 软删除，写变更日志（change_type=DELETE）

#### Scenario: 上线版本不可直接删除
- **WHEN** 对上线(1)版本调用删除
- **THEN** 系统返回业务失败，提示须先停用

### Requirement: 限流配额变更联动
版本 rate_limit 变更（含上线/停用/保存触发）SHALL 写变更日志，并在后续识别网关 change 中实现 Redis 限流 key 重建与本地桶重建。

#### Scenario: rate_limit 变更记录
- **WHEN** 版本的 rate_limit 字段被更新
- **THEN** 写变更日志（change_type=UPDATE，changed_fields 含 rate_limit）

