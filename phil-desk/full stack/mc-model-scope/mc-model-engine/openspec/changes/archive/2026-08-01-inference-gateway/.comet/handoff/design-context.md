# Comet Design Handoff

- Change: inference-gateway
- Phase: design
- Mode: compact
- Context hash: 0c670bb04a98a9b96fb8b1c44815d03a0be4592e86bd5c99f4f152cf8d68d1e6

Generated-by: comet-handoff.sh

OpenSpec remains the canonical capability spec. This handoff is a deterministic, source-traceable context pack, not an agent-authored summary.

## openspec/changes/inference-gateway/proposal.md

- Source: openspec/changes/inference-gateway/proposal.md
- Lines: 1-39
- SHA256: 255bddb11ac20fea2a6e5da796fa9bf363d2c46c1129cbedff024ca793e36e56

```md
## Why

识别模型能力引擎的核心价值是识别网关——宿主传图片+商场ID，引擎返回识别结果+路由信息。配置主数据域（config-master-data change）已提供字段/能力域/版本/路由模板/方案/订阅的主数据，本变更落地识别网关运行时链路：路由解析（商场→方案→路由模板→字段级模型版本）、Spring AI 多模态调用、按 out_field 响应解析、两层识别元数据落库。这是引擎"识别"能力的本体，后续 rate-limit-and-idempotent change 为其增加限流与幂等健壮性。

## What Changes

- 新增 2 个识别记录集合实体定义（model-engine-pojo）：`m_recognition_metadata`（主表，订单级，含能力域快照 capability_snapshots）、`m_recognition_metadata_field`（字段表，字段级版本落点）
- 新增 service 模块 6 个识别接口（model-engine-service-host）：POST `/api/v1/inference/receipt`、`/category`、`/check`、`/scanner`、`/similarity`、`/embedding`，每接口对应一个能力域
- 新增识别调度核心（model-engine-service-core/inference）：
  - `router/` 路由解析器：Redis 缓存 `model:mall_plan:{mall_id}` + `model:plan_routing:{plan_id}`（5min TTL），无订阅走默认方案兜底，MongoDB 回源；Redis Pipeline 合并 2 次 GET
  - `invoker/` 模型 HTTP 调用器：按 `model_engine_version` 运行时动态构造 Spring AI `OpenAiChatModel`（base-url/api-key/model/超时），同 model_version_id 字段合并为一次调用
  - `parser/` 响应解析器：按 `model_engine_field.out_field` 从 chat response content 提取字段值，null 不阻断其他字段
  - `metadata/` 元数据写入：主表 super.insert（含 capability_snapshots）+ 字段表 super.insertBatch
- 新增 InferenceRequest/InferenceResponse DTO（model-engine-service-contract）：请求含 mallId/imageByteData/imageUrl/compareImageByteData/compareImageUrl/orderNo，响应含 fields Map<out_field, {value, planVersion, routeVersion, modelVersion}>
- 新增路由解析结果缓存结构：`plan_routing` value 含 plan_id/plan_version/domains[]（capability_id/route_id/route_version/fields[]（field_code/model_version_id/model_version/api_url/api_key/connect_timeout/read_timeout））
- 新增输入校验：图片 ≤10MB、payload ≤20MB、mallId Long 正数、orderNo ≤64 字符，超限返回 400
- 新增 ModelFieldEnum 在路由解析与响应组装中的映射锚点作用（与 model_engine_field 表 code 对应）
- 引入 Spring AI 1.1（spring-ai-openai）依赖到 model-engine-service-core

## Capabilities

### New Capabilities
- `inference-routing`: 识别路由解析——商场→生效方案→路由模板→字段级模型版本映射，Redis 缓存 + MongoDB 回源 + 默认方案兜底 + Pipeline 优化
- `model-invocation`: 按 model_engine_version 运行时构造 Spring AI OpenAiChatModel 调用 OCR 模型，同版本字段合并调用，多模态图片消息
- `response-parsing`: 按 out_field 从 chat response content 提取字段值，null 字段不阻断，响应校验（HTTP 非 200/非 JSON）
- `recognition-metadata-persistence`: 两层识别元数据追加写入（主表含能力域快照 + 字段表 insertBatch），支持评估任务按 model_version_id 回溯
- `inference-api`: 6 个识别 HTTP 接口（receipt/category/check/scanner/similarity/embedding），输入校验与统一响应
- `inference-input-validation`: 识别请求输入校验（图片大小/payload/mallId/orderNo 格式）

### Modified Capabilities
<!-- 无现有 spec，全部为新增 -->

## Impact

- **代码**：model-engine-pojo（新增 2 识别记录实体）、model-engine-service-contract（InferenceRequest/Response）、model-engine-service-core（inference 包：router/invoker/parser/metadata + cache）、model-engine-service-host（6 个识别 Controller）
- **API**：新增 service 模块 6 个识别接口 `/api/v1/inference/*`
- **依赖**：model-engine-service-core 新增 `spring-ai-openai`（Spring AI 1.1）；复用 mc-mongodb-repository、model-engine-common
- **存储**：新增 2 个识别记录集合（m_recognition_metadata、m_recognition_metadata_field）；Redis 新增 mall_plan/plan_routing 缓存写入（config-master-data 已定义 key 失效）
- **前置依赖**：config-master-data change 的 7 个配置集合实体与 ModelFieldEnum

```

## openspec/changes/inference-gateway/design.md

- Source: openspec/changes/inference-gateway/design.md
- Lines: 1-74
- SHA256: c4f6371cb2eb7273edb84dedbcd80f66098987eda3f36d0c7fdf4f6686a7764b

```md
## Context

本变更是识别模型能力引擎的第二期，依赖 config-master-data change 已建好的 7 个配置集合实体与 ModelFieldEnum。项目骨架已有 service 模块（service-contract/core/host），service-core 依赖 mc-mongodb-repository、spring-boot-starter-web、spring-boot-starter-data-mongodb，但 **spring-ai-openai 尚未引入**，需在本变更新增。

识别链路见 README §3：输入校验→（幂等检查在 rate-limit change）→查 Redis mall_plan→查 Redis plan_routing→按能力域过滤路由→按 model_version_id 分组合并→（限流在 rate-limit change）→构造 OpenAiChatModel 调用→响应校验解析→两层元数据落库→返回。本变更实现除限流/幂等外的全部链路。

## Goals / Non-Goals

**Goals:**
- 2 个识别记录集合实体 + 6 个识别接口 + 路由解析 + Spring AI 调用 + 响应解析 + 两层元数据落库
- 引入 spring-ai-openai 1.1，按版本运行时动态构造 OpenAiChatModel
- Redis 路由缓存（mall_plan/plan_routing）写入与回源，Pipeline 合并查询
- 同版本字段合并调用优化
- 输入校验（图片/payload/mallId/orderNo）

**Non-Goals:**
- 配置主数据 CRUD（config-master-data change）
- 双层限流令牌桶、orderNo 幂等去重 SETNX、限流超时 429 → rate-limit-and-idempotent change
- HTTP 连接池（README §15.3 一期暂缓）
- 日志脱敏/内网安全边界（README §13 一期暂缓）
- 评估任务（task 模块）→ 后续 change
- 前端 → 本次后端范围不含

## Decisions

### 决策1：路由解析结果整体缓存（plan_routing 含全量版本 api 配置）
**选择**：plan_routing 缓存 value 含 plan_id/plan_version/domains[]，每个 domain 的 fields[] 内联 model_version_id/model_version/api_url/api_key/connect_timeout/read_timeout，即把版本 api 配置快照进缓存。
**理由**：识别热路径避免回源查 model_engine_version；5min TTL 平衡新鲜度与性能；config-master-data 的缓存失效保证变更后清缓存。
**备选**：只缓存路由结构、运行时再查版本 api——减少缓存体积但增加热路径 MongoDB 查询，与 README §18 路由结果结构设计相悖，放弃。

### 决策2：Spring AI OpenAiChatModel 运行时构造而非全局自动配置
**选择**：不从 spring.ai.openai.* 全局自动配置取单实例，按每个 model_engine_version 运行时 new OpenAiChatModel(openAiApi, OpenAiChatOptions.builder().model(externalVersion).build())。
**理由**：README §22.2 明确要求多版本动态调用不走全局自动配置；不同版本 base-url/api-key/model/超时各不同，单实例无法满足。
**备选**：全局单实例 + 参数覆盖——Spring AI 1.1 的 OpenAiChatOptions 可 per-request 覆盖 model，但 base-url/api-key 是 API 层属性无法 per-request 覆盖，放弃。

### 决策3：同版本字段合并按 model_version_id 分组
**选择**：路由解析后用 BaseEntityUtil.groupingBy(fields, f -> f.modelVersionId) 分组，同组字段 out_field 列表合并传调用器，一次响应按各 out_field 提取。
**理由**：README §15.1 核心优化，N 字段→N 版本（典型 4 字段→2 次调用）；用项目既有 BaseEntityUtil 而非 Collectors.groupingBy（quality-guidelines 禁用）。
**备选**：逐字段独立调用——调用次数翻倍，放弃。

### 决策4：响应解析按 out_field 从 content JSON 提取
**选择**：模型 chat response content 为 JSON，用 JsonUtil 解析后按各字段 out_field 取值，null 不阻断。
**理由**：README §3 步骤8 + §14.3 明确；out_field 是提取锚点（README §5）。
**备选**：用 JSON Path 动态提取——README §16 提及 "parser/（JSON Path 动态提取）"，但 out_field 即 JSON 顶层 key，直接 get 即可，无需 JSON Path 库的额外复杂度，除非模型响应嵌套层级不确定。若实测模型响应嵌套，再引入 JSON Path。

### 决策5：两层元数据用 super.insert + super.insertBatch
**选择**：主表 super.insert 1 条，字段表 super.insertBatch(Collection) N 条。
**理由**：README §15.2 明确；批量写入减少 MongoDB 网络往返；用 mc-mongodb-repository 基类方法（pitfalls 记录 insertBatch 处理 @AutoIncKey）。

### 决策6：6 个识别接口共用一个 InferenceService + capabilityId 参数
**选择**：6 个 Controller 方法都调用 InferenceService.infer(capabilityId, request)，按 capabilityId 区分能力域，不建 6 个 Service。
**理由**：识别流程统一（README §3 步骤一致），仅能力域不同；避免 6 份重复代码；符合 simplicity-first。
**备选**：6 个独立 Service——重复代码，放弃。

### 决策7：输入校验在 Controller 层前置 + Service 层业务校验
**选择**：图片/payload 大小在 Controller 入口校验（拦截器或方法首行），mallId/orderNo 用 @Validated JSR-303；业务校验（如 mallId 是否存在）在 Service。
**理由**：符合 error-handling.md 的 Request DTO JSR-303 + Controller @Validated 约定；大小校验需读取字节，放 Controller 入口最早拒绝。

## Risks / Trade-offs

- **[路由缓存与飞行中请求竞态]** → 版本停用清缓存后，飞行中请求用旧路由快照完成；README §14.4 明确允许最终一致性，不回滚。可接受。
- **[Spring AI 版本兼容]** → Spring AI 1.1 为快照版本（README 引 1.1-SNAPSHOT），API 可能变动；锁定具体 released 版本，实测 ChatClient/Media/OpenAiChatModel API。
- **[模型响应格式不确定]** → out_field 提取假设响应 content 为 JSON 且 out_field 为顶层 key；若模型返回自然语言或嵌套结构，需适配解析器。Open Question。
- **[图片 base64 解码内存]** → 10MB base64 解码为 bytes 占用内存，高并发下风险；一期暂缓连接池，接受单次解码开销。

## Open Questions

- 模型 chat response content 的确切 JSON 结构（out_field 是否为顶层 key、是否包裹在 data/choices 等结构内）需实测确认；若非顶层 key，response-parsing 的解析策略需调整。此问题不改变 spec 行为契约（仍按 out_field 提取），只影响解析实现细节，可在 build 阶段实测模型后确定。

## Migration Plan

- 全新项目，无数据迁移。
- 上线步骤：1) 引入 spring-ai-openai 依赖 2) 部署 service 服务 3) 通过 config-master-data API 初始化配置数据 4) 调用识别接口验证路由解析与模型调用。
- 回滚策略：识别接口为新增，回滚仅停服；配置数据保留。

```

## openspec/changes/inference-gateway/tasks.md

- Source: openspec/changes/inference-gateway/tasks.md
- Lines: 1-60
- SHA256: 5b586f51c46365dd63664d57c0e28c730ac6e6e857897979a4a8d9445c0c2a96

```md
## 1. 依赖引入

- [ ] 1.1 在 model-engine-service-core 的 pom.xml 新增 spring-ai-openai（Spring AI 1.1 released 版本）依赖
- [ ] 1.2 确认 Spring AI 1.1 的 ChatClient/OpenAiChatModel/Media API 可用，锁定版本号

## 2. 识别记录实体定义（model-engine-pojo）

- [ ] 2.1 新增 MRecognitionMetadata 实体（_id/order_no/mall_id/image_url/plan_id/plan_version/capability_snapshots(String JSON)/create_time/update_time）
- [ ] 2.2 新增 MRecognitionMetadataField 实体（_id/metadata_id/order_no/plan_id/route_id/model_version_id/field_code/value/create_time）
- [ ] 2.3 新增 CapabilitySnapshot 子文档类（capability_id/route_id/route_version），用于 capability_snapshots JSON 序列化

## 3. service-contract DTO 层

- [ ] 3.1 新增 InferenceRequest（mallId @NotNull、imageByteData、imageUrl、compareImageByteData、compareImageUrl、orderNo @NotBlank @Size(max=64)）
- [ ] 3.2 新增 InferenceResponse（fields: Map<String, FieldResult>），FieldResult 含 value/planVersion/routeVersion/modelVersion
- [ ] 3.3 新增错误码枚举值（MODEL_RESPONSE_ERROR、MODEL_RESPONSE_PARSE_ERROR、MODEL_VERSION_UNAVAILABLE 等）到 CodeEnum 或新增 ModelErrorCodeEnum

## 4. service-core 路由解析（inference/router + cache）

- [ ] 4.1 新增 RouteResolutionService：按 mall_id 解析生效方案（Redis mall_plan 缓存 + MongoDB subscription 回源 + 默认方案兜底，测试方案不兜底）
- [ ] 4.2 新增 PlanRoutingCacheService：按 plan_id 解析全量路由（Redis plan_routing 缓存 + MongoDB 回源组装 domains/fields/版本 api 配置，5min TTL 回填）
- [ ] 4.3 实现 Redis Pipeline 合并 mall_plan + plan_routing 查询（redisTemplate.executePipelined）
- [ ] 4.4 新增路由结果结构类 PlanRouting（plan_id/plan_version/domains[]）、RoutingDomain（capability_id/route_id/route_version/fields[]）、RoutingField（field_code/model_version_id/model_version/api_url/api_key/connect_timeout/read_timeout）
- [ ] 4.5 按能力域 capability_id 过滤路由结果，版本停用时返回 MODEL_VERSION_UNAVAILABLE 错误

## 5. service-core 模型调用（inference/invoker）

- [ ] 5.1 新增 ModelInvokerService：按 model_engine_version 运行时构造 OpenAiChatModel（base-url=api_url、api-key=api_key、model=external_version、超时 connect/read null 用默认 3000/10000）
- [ ] 5.2 实现同版本字段合并调用：BaseEntityUtil.groupingBy 按 model_version_id 分组，同组 out_field 列表合并，一次调用提取多字段
- [ ] 5.3 实现多模态图片消息构造：Media 承载 base64 image 或 image url，相似度识别双图并入同一条 User Message

## 6. service-core 响应解析（inference/parser）

- [ ] 6.1 新增 ResponseParserService：按 out_field 从 chat response content JSON 提取字段值，null 不阻断
- [ ] 6.2 实现响应校验：HTTP 非 200 返回 MODEL_RESPONSE_ERROR，非合法 JSON 返回 MODEL_RESPONSE_PARSE_ERROR
- [ ] 6.3 实测确认模型响应 JSON 结构，确定 out_field 提取路径（顶层 key 或嵌套）

## 7. service-core 元数据写入（inference/metadata）

- [ ] 7.1 新增 MRecognitionMetadataRepository（super.insert 主表）
- [ ] 7.2 新增 MRecognitionMetadataFieldRepository（super.insertBatch 字段表）
- [ ] 7.3 新增 MetadataPersistenceService：识别完成后写入主表（含 capability_snapshots）+ 字段表批量（携带 route_id/plan_id/metadata_id），核查字段存原始分数

## 8. service-core 识别调度（inference 主流程）

- [ ] 8.1 新增 InferenceService.infer(capabilityId, request) 主流程：输入校验→路由解析（按 capabilityId 过滤）→分组→调用→解析→落库→组装响应（预留限流/幂等接入点供 rate-limit change）
- [ ] 8.2 组装 InferenceResponse：fields 以 out_field 为 key，每字段含 value/planVersion/routeVersion/modelVersion

## 9. service-core 输入校验

- [ ] 9.1 新增 InferenceValidationService：图片大小 ≤10MB、payload ≤20MB、mallId Long 正数、orderNo ≤64，超限返回 400；不修改原图

## 10. service-host Controller 层

- [ ] 10.1 新增 InferenceController：6 个接口 POST /api/v1/inference/{receipt,category,check,scanner,similarity,embedding}，各传对应 capabilityId 调 InferenceService，@Validated

## 11. 编译验证

- [ ] 11.1 根目录 mvn -T 1C -DskipTests compile 全量编译通过（含 spring-ai 依赖解析）
- [ ] 11.2 触碰变更源文件后重编确认无 IDE 缓存假 SUCCESS

```

## openspec/changes/inference-gateway/specs/inference-api/spec.md

- Source: openspec/changes/inference-gateway/specs/inference-api/spec.md
- Lines: 1-41
- SHA256: df8749295b22735ec30631f0a6b12e6e0f0b60c3eae8144b1ebd66aafd8ed251

```md
## Purpose

提供 6 个识别 HTTP 接口，每接口对应一个能力域，宿主传图片+商场ID，引擎返回识别结果+路由信息，是识别网关对外的统一入口。

## ADDED Requirements

### Requirement: 6 个识别接口
系统 SHALL 提供 6 个识别接口，每接口对应一个预置能力域：POST `/api/v1/inference/receipt`（票据识别，字段 101-104/201-207）、`/category`（分类识别，301）、`/check`（核查识别，401-406）、`/scanner`（扫描仪识别，501）、`/similarity`（相似度识别，601）、`/embedding`（embedding 识别，701）。

#### Scenario: 票据识别接口
- **WHEN** POST /api/v1/inference/receipt，传入 mallId + 图片 + orderNo
- **THEN** 按能力域 code（receipt_recognition）查 model_engine_capability 取 capability_id，路由解析票据能力域，调用模型，返回 101-104/201-207 字段的识别结果+路由信息

#### Scenario: 核查识别接口
- **WHEN** POST /api/v1/inference/check
- **THEN** 按能力域 code（check_recognition）查 model_engine_capability 取 capability_id，返回 401-406 原始篡改分数

### Requirement: 统一请求响应结构
所有识别接口 SHALL 接受 InferenceRequest（mallId/imageByteData/imageUrl/compareImageByteData/compareImageUrl/orderNo），返回 InferenceResponse（fields: Map<out_field, {value, planVersion, routeVersion, modelVersion}>）。

#### Scenario: 请求结构
- **WHEN** 调用任一识别接口
- **THEN** 请求体含 mallId（Long）、imageByteData 或 imageUrl（二选一）、可选 compareImageByteData/compareImageUrl、orderNo

#### Scenario: 响应结构
- **WHEN** 识别成功
- **THEN** 响应 fields 以 out_field 为 key，每字段含 value/planVersion/routeVersion/modelVersion

### Requirement: 图片二选一
imageByteData 与 imageUrl SHALL 二选一传入，都不传返回 400。

#### Scenario: 主图二选一
- **WHEN** 请求同时缺 imageByteData 和 imageUrl
- **THEN** 返回 400 参数错误

### Requirement: 路由信息随响应返回
响应每个字段 SHALL 携带该字段的路由信息（planVersion/routeVersion/modelVersion），便于宿主感知路由落点。

#### Scenario: 字段级路由信息
- **WHEN** 响应含 shop 与 orderNbr 两个字段，分别走不同模型版本
- **THEN** fields.shop.modelVersion 与 fields.orderNbr.modelVersion 可不同，各自反映字段级路由落点

```

## openspec/changes/inference-gateway/specs/inference-input-validation/spec.md

- Source: openspec/changes/inference-gateway/specs/inference-input-validation/spec.md
- Lines: 1-48
- SHA256: aa373b5177bc6dfade88325ddae846627408e6aa3362c35ce2bf92ac1223ea1b

```md
## Purpose

提供识别请求的输入校验能力，对图片大小、payload 总大小、mallId、orderNo 格式做硬校验，超限直接拒绝返回 400，是识别网关的安全边界。

## ADDED Requirements

### Requirement: 图片大小硬限制
imageByteData/imageUrl 与 compareImageByteData/compareImageUrl 的大小 SHALL ≤ 10MB，超限返回 400。

#### Scenario: 主图超限
- **WHEN** imageByteData 解码后大小 > 10MB
- **THEN** 返回 400 {"code":400,"message":"图片大小超限，最大10MB"}

#### Scenario: 对比图超限
- **WHEN** compareImageByteData 大小 > 10MB
- **THEN** 返回 400

### Requirement: Payload 总大小限制
请求 payload 总大小（含 imageByteData + compareByteData）SHALL ≤ 20MB，超限返回 400。

#### Scenario: payload 超限
- **WHEN** 请求体总大小 > 20MB
- **THEN** 返回 400

### Requirement: mallId 格式校验
mallId SHALL 为 Long 正数，null 或非正数返回 400。

#### Scenario: mallId 为空
- **WHEN** 请求 mallId 为 null
- **THEN** 返回 400

#### Scenario: mallId 非正
- **WHEN** 请求 mallId ≤ 0
- **THEN** 返回 400

### Requirement: orderNo 格式校验
orderNo SHALL 为 String，长度 ≤ 64，超长返回 400。

#### Scenario: orderNo 超长
- **WHEN** orderNo 长度 > 64
- **THEN** 返回 400

### Requirement: 不修改原图
引擎 SHALL NOT 修改宿主传入的图片（不压缩/不缩放/不格式转换），超限直接拒绝。

#### Scenario: 超限不压缩
- **WHEN** 图片超 10MB
- **THEN** 直接返回 400，不尝试压缩后处理

```

## openspec/changes/inference-gateway/specs/inference-routing/spec.md

- Source: openspec/changes/inference-gateway/specs/inference-routing/spec.md
- Lines: 1-60
- SHA256: da847e0e6ac62019c655704d77ce980d67a917f7c7aa745f047965023763a404

```md
## Purpose

提供识别路由解析能力——商场→生效方案→路由模板→字段级模型版本映射的端到端解析，Redis 缓存加速 + MongoDB 回源 + 无订阅默认方案兜底，是识别网关调用模型前的路由决策核心。

## ADDED Requirements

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

```

## openspec/changes/inference-gateway/specs/model-invocation/spec.md

- Source: openspec/changes/inference-gateway/specs/model-invocation/spec.md
- Lines: 1-45
- SHA256: 5e5982f26004b2d925ba5463f2a10b9f68dc5cf1d9792de2dd3bcdf1ef82390c

```md
## Purpose

提供按 model_engine_version 运行时动态构造 Spring AI OpenAiChatModel 调用 OCR 模型的能力，支持同版本字段合并调用与多模态图片消息，是识别网关的模型调用核心。

## ADDED Requirements

### Requirement: 运行时动态构造 OpenAiChatModel
系统 SHALL 按 model_engine_version 运行时构造 Spring AI OpenAiChatModel，不从全局自动配置取单实例：base-url 取 api_url，api-key 取 api_key，model 取 external_version，超时取 connect_timeout（null 默认 3000）/read_timeout（null 默认 10000）。

#### Scenario: 动态构造模型客户端
- **WHEN** 路由解析得到某 model_version_id
- **THEN** 查 model_engine_version 取 api_url/api_key/external_version/connect_timeout/read_timeout，构造 OpenAiChatModel 实例（不依赖 spring.ai.openai.* 全局配置）

#### Scenario: 超时默认值
- **WHEN** 版本的 connect_timeout 或 read_timeout 为 null
- **THEN** 分别用默认 3000ms / 10000ms

### Requirement: 同版本字段合并调用
路由解析后 SHALL 按 model_version_id 分组字段，同一版本的字段合并为一次 HTTP 调用，各字段的 out_field 列表传给调用器，从一次响应中分别提取各字段值。

#### Scenario: 多字段同版本合并
- **WHEN** 路由解析得 4 字段，其中 101/102/104 同属 model_version_id=1001，103 属 1003
- **THEN** 只发 2 次 HTTP 调用：1001 一次（提取 shop/mall/payment 三个 out_field），1003 一次（提取 orderNbr）

### Requirement: 多模态图片消息
图片 SHALL 以 Spring AI 多模态用户消息传入（Media 承载 base64 image 或 image url），不入库不修改。

#### Scenario: base64 图片传入
- **WHEN** 请求含 imageByteData
- **THEN** 构造 Media 承载 base64 图片，并入 User Message 传给 chat model

#### Scenario: 图片 URL 传入
- **WHEN** 请求含 imageUrl（无 imageByteData）
- **THEN** 构造 Media 承载 image url，并入 User Message 传给 chat model

#### Scenario: 相似度识别双图
- **WHEN** 调用 /api/v1/inference/similarity 且含 compareImageByteData/compareImageUrl
- **THEN** 主图与对比图均以 Media 传入同一条 User Message

### Requirement: 模型调用方式为 OpenAI Chat
系统 SHALL 用 Spring AI 1.1 的 OpenAI Chat（ChatClient + OpenAiChatModel）对接模型，模型提供 OpenAI 兼容 chat completions 接口。

#### Scenario: ChatClient 调用
- **WHEN** 构造完成 OpenAiChatModel
- **THEN** 用 ChatClient.create(chatModel) 发起多模态 chat 调用，取 response content

```

## openspec/changes/inference-gateway/specs/recognition-metadata-persistence/spec.md

- Source: openspec/changes/inference-gateway/specs/recognition-metadata-persistence/spec.md
- Lines: 1-37
- SHA256: 5d77869414ec5d0e79ea3c533b8a3d509548ea8673f96b4b78e55986b2647ea9

```md
## Purpose

提供两层识别元数据追加写入能力——主表（订单级，含能力域快照）+ 字段表（字段级版本落点），支持评估任务按 model_version_id 回溯线上结果分组比对。

## ADDED Requirements

### Requirement: 主表追加写入
识别完成后 SHALL 向 m_recognition_metadata 追加写入 1 条主表记录（super.insert），含 order_no/mall_id/image_url/plan_id/plan_version/capability_snapshots（JSON 数组：[{capability_id, route_id, route_version}]）/create_time。

#### Scenario: 写入主表
- **WHEN** 识别完成
- **THEN** insert 1 条 m_recognition_metadata，capability_snapshots 记录本次涉及的所有能力域快照（capability_id/route_id/route_version）

### Requirement: 字段表批量写入
识别完成后 SHALL 向 m_recognition_metadata_field 批量写入 N 条字段记录（super.insertBatch），每条含 metadata_id/order_no（冗余）/plan_id/route_id/model_version_id/field_code/value/create_time。

#### Scenario: 批量写入字段表
- **WHEN** 识别完成，3 个字段（101→1001、103→1003、401→1005）
- **THEN** insertBatch 3 条 m_recognition_metadata_field，均关联主表 metadata_id，携带各自的 route_id/model_version_id/field_code/value

#### Scenario: 同路由不同版本字段
- **WHEN** 同一 route_id 下 101 走 1001、103 走 1003
- **THEN** 两条字段记录 route_id 相同，model_version_id 不同（字段级版本落点）

### Requirement: 追加写入语义
识别元数据为追加写入（订单可重复识别，每次追加新记录），不覆盖历史记录，便于评估任务回溯。

#### Scenario: 同订单多次识别追加
- **WHEN** 同一 orderNo 多次识别（如幂等未命中或重试）
- **THEN** 每次识别追加新主表+字段表记录，历史记录保留

### Requirement: 核查字段存原始分数
核查子字段（401-406、601）的 value SHALL 存模型返回的原始分数，不做 strict/loose 阈值判定。

#### Scenario: 核查字段落原始分
- **WHEN** 核查识别返回 tamperTp=0.12
- **THEN** 字段表 value="0.12"，不附加 threshold_strict/threshold_loose，不判定真伪

```

## openspec/changes/inference-gateway/specs/response-parsing/spec.md

- Source: openspec/changes/inference-gateway/specs/response-parsing/spec.md
- Lines: 1-42
- SHA256: 24b0331056a537a011f7c88046995779dfc0f3ce96a6c8751721530e4354e709

```md
## Purpose

提供按 out_field 从模型 chat response content 提取字段值的能力，含响应校验与 null 字段容错，是识别网关从模型响应到结构化结果的转换核心。

## ADDED Requirements

### Requirement: 按 out_field 提取字段值
系统 SHALL 按 model_engine_field.out_field 从 chat response content（JSON）提取各字段值，以 out_field 为 key 组织接口输出。model_engine_version 对接的模型接口为标准 OpenAI 兼容 chat completions，content 为标准 JSON，out_field 为 content JSON 的**顶层 key**，直接取值，不做嵌套路径提取。

#### Scenario: 提取文本字段
- **WHEN** 模型响应 content 含 {"shop":"泡泡玛特","orderNbr":"PM001"}
- **THEN** 按 out_field shop/orderNbr 提取值，组装为 fields.shop.value="泡泡玛特"、fields.orderNbr.value="PM001"

#### Scenario: 提取分数字段
- **WHEN** 模型响应含 {"tamperTp":0.12}
- **THEN** 按 out_field tamperTp 提取，fields.tamperTp.value=0.12（SCORE 类型存原始分数）

#### Scenario: 提取数组字段
- **WHEN** 模型响应含 {"embedding":[0.1,0.2,...]}
- **THEN** 按 out_field embedding 提取数组值

### Requirement: null 字段不阻断
某字段 out_field 提取为 null 时 SHALL 不阻断其他字段提取，该字段 value 置 null。

#### Scenario: 模型未返回某字段
- **WHEN** 模型响应未含某 out_field（如未返回 payment）
- **THEN** 该字段 value=null，其他字段（shop/orderNbr 等）正常返回

### Requirement: 模型响应校验
HTTP 调用返回后 SHALL 校验响应质量：HTTP 状态码非 200 返回 MODEL_RESPONSE_ERROR；响应体非合法 JSON 返回 MODEL_RESPONSE_PARSE_ERROR。

#### Scenario: HTTP 非 200
- **WHEN** 模型 HTTP 响应状态码非 200
- **THEN** 记为失败，返回错误码 MODEL_RESPONSE_ERROR

#### Scenario: 响应非 JSON
- **WHEN** 模型响应体非合法 JSON
- **THEN** 记为失败，返回错误码 MODEL_RESPONSE_PARSE_ERROR

#### Scenario: 响应 JSON 缺字段不阻断
- **WHEN** 响应 JSON 合法但缺某 out_field
- **THEN** 不判定整体失败，该字段 value=null，其他字段正常提取（见 null 字段不阻断）

```
