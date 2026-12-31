# field-metadata-management Specification

## Purpose
提供识别字段元数据（model_engine_field）的配置化管理，定义引擎可识别的字段 code、显示名、数据类型与输出字段名（out_field），作为能力域归属与模型响应提取的锚点。
## Requirements
### Requirement: 字段元数据分页查询
系统 SHALL 提供字段元数据的分页查询接口，支持按 code、名称、数据类型筛选，返回字段列表与分页信息。

#### Scenario: 分页查询字段列表
- **WHEN** 管理后台调用字段分页接口，传入分页参数与可选筛选条件
- **THEN** 系统返回符合筛选条件的字段列表（含 _id/code/name/data_type/out_field/description），仅返回 biz_status=1 的记录，按分页参数返回

#### Scenario: 按 data_type 筛选
- **WHEN** 查询传入 data_type=SCORE
- **THEN** 返回所有数据类型为 SCORE 的字段（如 401-406、601）

### Requirement: 字段元数据保存
系统 SHALL 提供字段元数据保存接口，支持新增与更新；code 字段 MUST 全局唯一。

#### Scenario: 新增字段
- **WHEN** 传入不含 _id 的字段数据（code/name/data_type/out_field）
- **THEN** 系统创建新记录，自动填充审计字段（create_time/update_time/creator），code 唯一性校验通过后持久化

#### Scenario: code 重复拒绝
- **WHEN** 传入已存在的 code
- **THEN** 系统返回业务失败，不创建重复记录

#### Scenario: 更新已有字段
- **WHEN** 传入含 _id 的字段数据
- **THEN** 系统更新对应记录，自动填充 update_time/updator

### Requirement: 字段数据类型约束
字段 data_type MUST 为 TEXT（文本）、SCORE（分数）或 ARRAY（数组）三者之一。

#### Scenario: 非法数据类型拒绝
- **WHEN** 传入 data_type 不在 TEXT/SCORE/ARRAY 范围内
- **THEN** 系统返回参数校验失败

