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
