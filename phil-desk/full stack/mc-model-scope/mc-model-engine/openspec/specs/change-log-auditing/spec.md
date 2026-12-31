# change-log-auditing Specification

## Purpose
提供统一变更日志（model_engine_change_log）的全实体变更审计记录与查询，覆盖字段/能力域/版本/路由模板/方案/订阅的全部状态变更，便于追溯与评估任务回溯。
## Requirements
### Requirement: 变更日志自动记录
所有配置实体的 CREATE/UPDATE/ONLINE/OFFLINE/DELETE/SUBSCRIBE/UNSUBSCRIBE/TEST 变更 SHALL 自动写入 model_engine_change_log，记录 entity_type、entity_id、change_type、before_snapshot、after_snapshot、changed_fields、operator、create_time。

#### Scenario: 版本上线记录
- **WHEN** 模型版本从草稿(0)上线为上线(1)
- **THEN** 写入一条 change_log，entity_type=VERSION，change_type=ONLINE，before_snapshot 含 status:0，after_snapshot 含 status:1，changed_fields=status

#### Scenario: 订阅切换记录
- **WHEN** 商场切换订阅方案
- **THEN** 写入一条 change_log，entity_type=SUBSCRIPTION，change_type=SUBSCRIBE，after_snapshot 含 mall_id 与 plan_id

### Requirement: 变更日志分页查询
系统 SHALL 提供变更日志分页查询接口，支持按 entity_type、entity_id、change_type、时间范围筛选，按 create_time 倒序。

#### Scenario: 按实体类型查询
- **WHEN** 查询传入 entity_type=VERSION
- **THEN** 返回所有版本相关的变更日志，按 create_time 倒序分页

#### Scenario: 按时间范围查询
- **WHEN** 查询传入起止时间
- **THEN** 返回该时间范围内的变更日志

