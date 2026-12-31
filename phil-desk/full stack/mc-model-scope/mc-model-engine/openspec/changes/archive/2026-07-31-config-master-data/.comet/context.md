# Comet Design Handoff

- Change: config-master-data
- Phase: design
- Mode: compact
- Context hash: fc059143df97dc47837586838bc25cbebb9667b140c0c19f8c46115096c5ba1c

Generated-by: comet-handoff.sh

OpenSpec remains the canonical capability spec. This handoff is a deterministic, source-traceable context pack, not an agent-authored summary.

## openspec/changes/config-master-data/proposal.md

- Source: openspec/changes/config-master-data/proposal.md
- Lines: 1-40
- SHA256: 6c4491f96d03aeec73531f9cf5f2ea6685a5792faa5f7f2f7091b7789a8d5160

```md
## Why

识别模型能力引擎是从零搭建的独立微服务，其配置主数据域是识别网关路由解析的前提——没有字段元数据、能力域、模型版本、路由模板、识别方案和商场订阅的配置化管理，识别网关无法解析"商场→方案→路由模板→字段级模型版本"的链路。本次变更先落地配置主数据域全生命周期管理，为后续识别网关（inference-gateway）提供路由所需的主数据与缓存联动。

## What Changes

- 新增 7 个 MongoDB 集合实体定义（model-engine-pojo）：`model_engine_field`、`model_engine_capability`、`model_engine_version`、`model_engine_route`、`model_engine_plan`、`model_engine_subscription`、`model_engine_change_log`，含嵌入式数组字段（capability.field_codes、route.fields、plan.routes）与通用审计列
- 新增 ModelFieldEnum（model-engine-enums）：21 个预置字段 code 编译期常量（101-701），与 model_engine_field 表 code 一一对应
- 新增配置主数据 CRUD + 状态流转（model-engine-mp-core）：字段/能力域/版本/路由模板/方案/订阅的 Repository、Service、MapStruct Mapper
  - 版本状态流转：草稿(0)→上线(1)→停用(2)→删除(3)，上线↔停用可互切
  - 路由模板状态流转：草稿(0)→上线(1)→停用(2)，每能力域仅一个上线模板
  - 方案状态流转：草稿(0)→上线(1)→停用(2)，至多一个 is_default=true 且 status=1；测试方案(type=2)不可设默认、不可被兜底命中
  - 订阅状态流转：生效(1)⇄失效(0)，每商场仅 1 生效订阅，无订阅走默认方案兜底
- 新增配置管理接口（model-engine-mp-host）：字段/能力域/版本/路由模板/方案/订阅/变更日志/识别元数据的分页列表与操作接口
- 新增统一变更日志切面：所有配置实体变更（CREATE/UPDATE/ONLINE/OFFLINE/DELETE/SUBSCRIBE/UNSUBSCRIBE）写入 model_engine_change_log
- 新增 Redis 缓存清理联动：订阅变更清 `model:mall_plan:{mall_id}`，方案/路由模板/版本变更清 `model:plan_routing:{plan_id}`
- 新增权限常量：MODEL_FIELD_LIST/EDIT、MODEL_CAPABILITY_LIST/EDIT、MODEL_VERSION_LIST/EDIT、MODEL_ROUTE_LIST/EDIT、MODEL_PLAN_LIST/EDIT、MODEL_SUBSCRIPTION_MANAGE、MODEL_METADATA_LIST

## Capabilities

### New Capabilities
- `field-metadata-management`: 字段元数据（model_engine_field）的配置化管理，21 个预置字段的 CRUD 与分页查询
- `capability-domain-management`: 能力域（model_engine_capability）配置化管理，含嵌入式 field_codes 数组，6 个预置能力域
- `model-version-management`: 模型版本（model_engine_version）配置化管理与状态流转（草稿/上线/停用/删除），含 api_url/api_key/超时/限流配额
- `route-template-management`: 字段路由模板（model_engine_route）配置化管理与状态流转，含嵌入式 fields 路由明细数组，每能力域仅一上线模板
- `plan-management`: 识别方案（model_engine_plan）配置化管理与状态流转，含嵌入式 routes 数组、默认方案约束、测试方案(type=2)约束
- `subscription-management`: 商场订阅（model_engine_subscription）配置化管理，每商场仅 1 生效订阅，无订阅走默认方案兜底，订阅切换即灰度切流
- `change-log-auditing`: 统一变更日志（model_engine_change_log）全实体变更审计记录与查询
- `config-cache-invalidation`: 配置变更联动 Redis 缓存清理（mall_plan/plan_routing）

### Modified Capabilities
<!-- 无现有 spec，全部为新增 -->

## Impact

- **代码**：model-engine-pojo（新增 7 实体）、model-engine-enums（新增 ModelFieldEnum）、model-engine-mp-core（Repository/Service/objmapping）、model-engine-mp-host（Controller）、model-engine-common（RedisKeyConstant 新增 model: 前缀常量、权限常量）
- **API**：新增 mp 模块配置管理接口（/api/v1/model/field、/capability、/version、/route、/plan、/subscription、/change-log、/metadata）
- **依赖**：复用现有 mc-mongodb-repository、mc-mpuser-auth-filter、MapStruct；不引入新依赖（Spring AI / Redisson / Doris 属于后续 change）
- **存储**：9 个集合中的 7 个配置集合在本变更落地；识别记录集合（m_recognition_metadata*）不在本变更范围
- **缓存**：新增 Redis key 前缀 `model:mall_plan:` / `model:plan_routing:`（只做失效清理，缓存写入在识别网关 change）

```

## openspec/changes/config-master-data/design.md

- Source: openspec/changes/config-master-data/design.md
- Lines: 1-66
- SHA256: d9343007deca77a2f509ec54de05141ec1200383fb7c5b3d18da8ee016db8b7b

```md
## Context

识别模型能力引擎从零搭建，本变更为配置主数据域的第一期。项目已有 Maven 多模块骨架（common/pojo/enums/service/mp/task，Java 17 + Spring Boot 3.x），common 模块已有 BizResultUtil、Opt、AsyncUtil、BaseEntityUtil 等基础工具与 BizStatusEnum/CodeEnum 枚举。本变更在现有骨架上填充 mp 模块的配置管理能力。

数据模型见 README §10（9 集合中的 7 个配置集合），利用 MongoDB 嵌入式数组合并三对 1:N 关联表（capability.field_codes、route.fields、plan.routes）。通用审计列（create_time/update_time/creator_id/creator/updator_id/updator/biz_status）已在 mc-common-entity 与 mc-mongodb-repository 基础设施中约定。

## Goals / Non-Goals

**Goals:**
- 7 个配置集合实体 + Repository + Service + Controller + MapStruct 全链路落地
- 配置实体状态流转的约束校验（每能力域仅一上线模板、默认方案唯一、每商场仅 1 生效订阅、测试方案约束）
- 统一变更日志自动记录全实体变更
- 配置变更联动 Redis 缓存清理（mall_plan/plan_routing）
- 复用现有 mc-mongodb-repository（BaseRepository + generateNormalQuery + AuthRepUtil.buildUpdate）与项目规范

**Non-Goals:**
- 识别网关调用链路（路由解析运行时、Spring AI 调用、识别记录落库）→ inference-gateway change
- 双层限流令牌桶、幂等去重 SETNX、双层超时 → rate-limit-and-idempotent change
- 识别记录集合（m_recognition_metadata*）实体 → inference-gateway change
- Redis 缓存写入与读取（路由解析运行时缓存）→ inference-gateway change；本变更只做失效清理
- 评估任务（task 模块）→ 后续 change
- 前端（mc-model-web）→ 本次后端范围不含

## Decisions

### 决策1：实体嵌入数组而非关联表
**选择**：capability.field_codes、route.fields、plan.routes 用嵌入式数组，不建关联表。
**理由**：README §10 明确要求利用 MongoDB 嵌套文档合并三对 1:N 关联表，减少集合数与跨集合查询；路由解析时一次读取即可获得完整路由明细，无需 join。
**备选**：独立关联表（model_engine_capability_field 等）——查询更规范但增加 3 个集合与跨集合 join 成本，与 README 设计相悖，放弃。

### 决策2：version 的 capability_ids/field_codes 用原生数组存储
**选择**：capability_ids 字段类型为 `List<Long>`、field_codes 字段类型为 `List<Integer>`，存 MongoDB 原生数组而非 JSON 字符串。
**理由**：原生数组允许 MongoDB 用 `$in`/`.is()` 直接按 capability_id 筛选版本（路由解析与分页查询均需此能力），避免 JSON 字符串无法走原生查询、需 Java 层反序列化过滤的性能隐患；与 capability.field_codes（已为 `List<Integer>`）类型一致。
**备选**：String(JSON)——README §10.3 原标注类型，但无法原生查询且与 capability.field_codes 不一致，放弃。回写 README §10.3 同步修正。

### 决策3：变更日志通过 Service 层显式调用而非 AOP 切面
**选择**：在各配置 Service 的变更方法内显式调用 ChangeLogService.record(...)，不使用 AOP 自动切面。
**理由**：变更日志需精确捕获 before/after 快照与 changed_fields，AOP 切面难以可靠提取这些语义化字段（尤其 Update 操作的 diff）；显式调用可精确控制记录时机与内容，符合 quality-guidelines 的"不引入超出任务所需的抽象"。
**备选**：AOP 注解切面——更自动化但快照提取脆弱、调试困难，放弃。

### 决策4：缓存清理用 mp-core 现有 RedisTemplate 显式删除
**选择**：配置变更后直接 `redisTemplate.delete(key)` 删除缓存 key，不引入消息总线或事件发布。
**理由**：mp 模块已有 RedisTemplate（配置中心连接池已就绪，见 c5e35c7 提交）；缓存写入方在 service 模块（inference-gateway change），但 key 删除是幂等的——不存在也不报错；简单直接。
**备选**：Spring 事件 + 监听者——过度设计，单进程内直接调用即可，放弃。

### 决策5：状态流转校验在 Service 层 Early Return
**选择**：状态流转前置条件校验（如"能力域已有上线模板时拒绝上线"）用卫语句在 Service 方法开头判断，BizResult.fail 返回。
**理由**：符合 error-handling.md 的 Early Return 规范与 BizResult 透传约定；Controller 只调 Service 不含业务逻辑。
**备选**：状态机框架（如 Spring StateMachine）——配置域状态简单（2-4 态），引入框架属过度设计，放弃。

### 决策6：权限常量集中定义
**选择**：README §17 的 12 个权限码集中定义在 model-engine-mp-host 的权限常量类中，Controller 接口标注对应权限。
**理由**：与现有 mc-mpuser-auth-filter 集成方式一致；集中定义便于审计与前端对接。

## Risks / Trade-offs

- **[缓存清理与识别飞行中请求竞态]** → 配置变更清缓存后，飞行中识别请求可能用旧路由快照完成；README §14.4 已明确策略为"允许飞行中请求完成（最终一致性）"，本变更只负责清缓存，不回滚飞行请求。可接受。
- **[嵌入式数组体积膨胀]** → 若单能力域 field_codes 或单方案 routes 数量极大，文档体积增长；预置能力域最多 11 字段、6 能力域，规模可控。可接受。
- **[变更日志快照序列化一致性]** → before/after snapshot 用 JSON 字符串存储，实体字段变更时序列化格式需稳定；通过 JsonUtil 统一序列化规避。
- **[Redis 不可用时缓存清理失败]** → 删除 key 失败不应阻断配置变更主流程；用 TryUtil.runQuietly 包裹删除操作，记 WARN 日志，不抛异常。

## Migration Plan

- 全新项目，无数据迁移；部署即生效。
- 上线步骤：1) 部署 mp 服务 2) 通过配置管理 API 初始化预置字段/能力域/版本/路由/方案/订阅数据 3) 验证状态流转与缓存清理。
- 回滚策略：配置数据为追加式，回滚仅停服；无破坏性 schema 变更。

```

## openspec/changes/config-master-data/tasks.md

- Source: openspec/changes/config-master-data/tasks.md
- Lines: 1-59
- SHA256: 254d430ee54d8ddebae3004069d5355671ab5bfa9f119cc4579fbcf3173e8813

```md
## 1. 公共基础设施

- [ ] 1.1 在 model-engine-common 的 RedisKeyConstant 新增 model: 前缀常量（MODEL_MALL_PLAN_PREFIX、MODEL_PLAN_ROUTING_PREFIX）及 key 构建方法
- [ ] 1.2 在 model-engine-mp-host 新增权限常量类，定义 12 个权限码（MODEL_FIELD_LIST/EDIT、MODEL_CAPABILITY_LIST/EDIT、MODEL_VERSION_LIST/EDIT、MODEL_ROUTE_LIST/EDIT、MODEL_PLAN_LIST/EDIT、MODEL_SUBSCRIPTION_MANAGE、MODEL_METADATA_LIST）
- [ ] 1.3 在 model-engine-enums 新增 ModelFieldEnum（21 个预置字段 code，101-701）与实体状态枚举（VersionStatusEnum 0/1/2/3、RouteStatusEnum 0/1/2、PlanStatusEnum 0/1/2、PlanTypeEnum 1/2、SubscriptionStatusEnum 0/1、EntityTypeEnum、ChangeTypeEnum）

## 2. 实体定义（model-engine-pojo）

- [ ] 2.1 新增 ModelEngineField 实体（_id/code/name/data_type/out_field/description + 审计列），@Field 映射 snake_case
- [ ] 2.2 新增 ModelEngineCapability 实体（含嵌入式 field_codes: List<Integer> + status + 审计列）
- [ ] 2.3 新增 ModelEngineVersion 实体（capability_ids: List<Long>/field_codes: List<Integer> 原生数组、version/external_version/model_name/api_url/api_key/rate_limit/connect_timeout/read_timeout/status + 审计列）
- [ ] 2.4 新增 ModelEngineRoute 实体（capability_id/name/version/description + 嵌入式 fields: List<RouteField>（field_code/model_version_id）+ status + 审计列）
- [ ] 2.5 新增 ModelEnginePlan 实体（name/version/description + 嵌入式 routes: List<PlanRoute>（capability_id/route_id）+ is_default/type/status + 审计列）
- [ ] 2.6 新增 ModelEngineSubscription 实体（mall_id/mall_name/plan_id/description/effective_time/status + 审计列）
- [ ] 2.7 新增 ModelEngineChangeLog 实体（entity_type/entity_id/change_type/before_snapshot/after_snapshot/changed_fields/operator/create_time）
- [ ] 2.8 新增嵌入式子文档类 RouteField（field_code/model_version_id）与 PlanRoute（capability_id/route_id）

## 3. mp-core Repository 层

- [ ] 3.1 新增 ModelEngineFieldRepository（继承 BaseRepository，getByCode、分页查询）
- [ ] 3.2 新增 ModelEngineCapabilityRepository（分页查询、getByCode）
- [ ] 3.3 新增 ModelEngineVersionRepository（分页查询按 capability_ids 含某 ID 过滤、状态更新 updateOne）
- [ ] 3.4 新增 ModelEngineRouteRepository（按 capability_id+status 查上线模板、分页查询）
- [ ] 3.5 新增 ModelEnginePlanRepository（查默认方案 type=1&is_default=true&status=1、查引用某 route_id 的方案、设默认时取消旧默认 updateOne）
- [ ] 3.6 新增 ModelEngineSubscriptionRepository（按 mall_id+status=1 查生效订阅、切换时旧订阅置失效 updateOne）
- [ ] 3.7 新增 ModelEngineChangeLogRepository（分页查询按 entity_type/entity_id/change_type/时间范围，create_time 倒序，insert 单条）

## 4. mp-core Service 层（含状态流转与变更日志）

- [ ] 4.1 新增 ChangeLogService.record(entityType, entityId, changeType, before, after, changedFields) 通用记录方法
- [ ] 4.2 新增 FieldService（分页查询、保存含 code 唯一校验、变更日志）
- [ ] 4.3 新增 CapabilityService（分页查询、保存含 field_codes 引用校验、变更日志）
- [ ] 4.4 新增 VersionService（分页查询、保存、上线/停用/删除状态流转校验 + 变更日志 + 清 plan_routing 缓存；rate_limit 变更记录）
- [ ] 4.5 新增 RouteService（分页查询、保存含 fields 引用校验（版本上线状态+字段属能力域）、上线/停用状态流转 + 每能力域唯一上线约束 + 变更日志 + 清关联方案 plan_routing 缓存）
- [ ] 4.6 新增 PlanService（分页查询、保存含 routes 引用校验（route 存在+同 capability_id 唯一）、上线/停用 + 变更日志 + 清 plan_routing 缓存、setDefault 含默认唯一约束 + 测试方案约束 + 变更日志 + 清 mall_plan 缓存）
- [ ] 4.7 新增 SubscriptionService（分页查询、subscribe 含每商场唯一生效+方案上线校验+旧订阅置失效+变更日志+清 mall_plan 缓存、unsubscribe 含无生效校验+变更日志+清 mall_plan 缓存）
- [ ] 4.8 新增 CacheInvalidationService（封装 mall_plan/plan_routing key 删除，TryUtil.runQuietly 包裹，用 RedisKeyConstant 构建 key）

## 5. mp-core objmapping 层

- [ ] 5.1 新增 FieldMapping（ModelEngineField ↔ FieldDto/FieldPageListRequest）
- [ ] 5.2 新增 CapabilityMapping、VersionMapping、RouteMapping、PlanMapping、SubscriptionMapping、ChangeLogMapping（各 Entity ↔ DTO/Request）

## 6. mp-contract DTO 层

- [ ] 6.1 新增各实体分页 Request（继承 BasePageRequest）与 Response DTO：FieldDto/CapabilityDto/VersionDto/RouteDto/PlanDto/SubscriptionDto/ChangeLogDto
- [ ] 6.2 新增各实体 Save Request（含 @Validated 校验注解，如 mallId/planId @NotNull、名称 @NotBlank）

## 7. mp-host Controller 层

- [ ] 7.1 新增 FieldController（/api/v1/model/field/pageList、save，@Validated，权限注解）
- [ ] 7.2 新增 CapabilityController、VersionController（含 online/disable/delete）、RouteController（含 online/disable）
- [ ] 7.3 新增 PlanController（含 online/disable/setDefault）、SubscriptionController（含 subscribe/unsubscribe）、ChangeLogController（pageList）
- [ ] 7.4 预留 MetadataController 占位（/api/v1/model/metadata/*，识别元数据查询接口，识别记录集合在 inference-gateway change 后实现）

## 8. 编译验证

- [ ] 8.1 根目录 mvn -T 1C -DskipTests compile 全量编译通过
- [ ] 8.2 触碰变更的源文件后重编确认无 IDE 缓存假 SUCCESS

```

## openspec/changes/config-master-data/specs/capability-domain-management/spec.md

- Source: openspec/changes/config-master-data/specs/capability-domain-management/spec.md
- Lines: 1-30
- SHA256: 8f4c85e6cdcec76b835ae6d178898cfdfb6155b98001a7c16300a85bc6f52f14

```md
## Purpose

提供能力域（model_engine_capability）的配置化管理，将字段归类为业务能力域（如票据识别、核查识别），通过嵌入式 field_codes 数组表达字段归属，作为路由模板归属与方案组合的单元。

## ADDED Requirements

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
能力域 status 为 1 启用 / 0 停用；停用能力域不应阻断已上线路由模板，但不应被新方案引用。

#### Scenario: 停用能力域
- **WHEN** 将启用能力域状态改为停用
- **THEN** 系统更新 status 并写变更日志，不级联修改已引用该能力域的方案

```

## openspec/changes/config-master-data/specs/change-log-auditing/spec.md

- Source: openspec/changes/config-master-data/specs/change-log-auditing/spec.md
- Lines: 1-27
- SHA256: 0f84eb35b9e302da21c14e53f35772e3102d8a50f00485e0bb6664ab2c52beff

```md
## Purpose

提供统一变更日志（model_engine_change_log）的全实体变更审计记录与查询，覆盖字段/能力域/版本/路由模板/方案/订阅的全部状态变更，便于追溯与评估任务回溯。

## ADDED Requirements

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

```

## openspec/changes/config-master-data/specs/config-cache-invalidation/spec.md

- Source: openspec/changes/config-master-data/specs/config-cache-invalidation/spec.md
- Lines: 1-34
- SHA256: 9de8e4121a384dc9395a3f9747f4e4639a25a37befc39a89e75bfdb3043c6142

```md
## Purpose

提供配置变更联动 Redis 缓存清理能力，保证订阅变更后路由解析取到最新方案、方案/路由/版本变更后取到最新路由，避免脏缓存导致错误路由。

## ADDED Requirements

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

```

## openspec/changes/config-master-data/specs/field-metadata-management/spec.md

- Source: openspec/changes/config-master-data/specs/field-metadata-management/spec.md
- Lines: 1-38
- SHA256: 7f0a61bf887d2b20425bd487a879e5cad138aef167c38116e953e02f786a5ec9

```md
## Purpose

提供识别字段元数据（model_engine_field）的配置化管理，定义引擎可识别的字段 code、显示名、数据类型与输出字段名（out_field），作为能力域归属与模型响应提取的锚点。

## ADDED Requirements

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

```

## openspec/changes/config-master-data/specs/model-version-management/spec.md

- Source: openspec/changes/config-master-data/specs/model-version-management/spec.md
- Lines: 1-53
- SHA256: f7c22c6bcf895ec85a95d05b937a3ae36dbd8d0adbf952bf29b399b00a9a407b

```md
## Purpose

提供模型版本（model_engine_version）的配置化管理与状态流转，定义模型服务调用所需的 api_url/api_key/对外版本号/超时/限流配额，是字段级路由的调用落点。

## ADDED Requirements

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

```

## openspec/changes/config-master-data/specs/plan-management/spec.md

- Source: openspec/changes/config-master-data/specs/plan-management/spec.md
- Lines: 1-56
- SHA256: 4a7d36b273f0deabde078074899653335932af5151c045c5544df5c61dc3283e

```md
## Purpose

提供识别方案（model_engine_plan）的配置化管理与状态流转，组合各能力域的路由模板（嵌入式 routes 数组），含默认方案唯一约束与测试方案(type=2)约束，是商场订阅的目标对象。

## ADDED Requirements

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

```

## openspec/changes/config-master-data/specs/route-template-management/spec.md

- Source: openspec/changes/config-master-data/specs/route-template-management/spec.md
- Lines: 1-42
- SHA256: 98aca457e969d46c917a46d97af36dd23af9074b3adf991304ac83eb8f25a0cb

```md
## Purpose

提供字段路由模板（model_engine_route）的配置化管理与状态流转，按能力域切分，内嵌 fields 路由明细数组表达"字段 code → 模型版本"的字段级路由落点。

## ADDED Requirements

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

```

## openspec/changes/config-master-data/specs/subscription-management/spec.md

- Source: openspec/changes/config-master-data/specs/subscription-management/spec.md
- Lines: 1-45
- SHA256: 987a635261651e8d65501a022b12769a05f888f0222ddf6fb8189c5bd834c163

```md
## Purpose

提供商场订阅（model_engine_subscription）的配置化管理，每商场仅 1 生效订阅，无订阅走默认方案兜底；订阅切换即灰度切流/扩量/回滚，无需独立灰度表。

## ADDED Requirements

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

```
