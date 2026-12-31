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
