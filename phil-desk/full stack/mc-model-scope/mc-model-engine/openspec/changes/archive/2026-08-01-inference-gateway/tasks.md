## 1. 依赖引入

- [x] 1.1 在 mc-model-engine-service 的 pom.xml 新增 spring-ai-openai（Spring AI 1.1 released 版本）依赖
- [x] 1.2 确认 Spring AI 1.1 的 ChatClient/OpenAiChatModel/Media API 可用，锁定版本号

## 2. 识别记录实体定义（model-engine-pojo）

- [x] 2.1 新增 MRecognitionMetadata 实体（_id/order_no/mall_id/image_url/plan_id/plan_version/capability_snapshots(String JSON)/create_time/update_time）
- [x] 2.2 新增 MRecognitionMetadataField 实体（_id/metadata_id/order_no/plan_id/route_id/model_version_id/field_code/value/create_time）
- [x] 2.3 新增 CapabilitySnapshot 子文档类（capability_id/route_id/route_version），用于 capability_snapshots JSON 序列化

## 3. service-contract DTO 层

- [x] 3.1 新增 InferenceRequest（mallId @NotNull、imageByteData、imageUrl、compareImageByteData、compareImageUrl、orderNo @NotBlank @Size(max=64)）
- [x] 3.2 新增 InferenceResponse（fields: Map<String, FieldResult>），FieldResult 含 value/planVersion/routeVersion/modelVersion
- [x] 3.3 在 CodeEnum 追加识别域错误码（MODEL_CAPABILITY_NOT_FOUND、MODEL_PLAN_ROUTING_EMPTY、MODEL_RESPONSE_ERROR、MODEL_RESPONSE_PARSE_ERROR），复用 MODEL_VERSION_NOT_ONLINE(2105)

## 4. service-core 路由解析（inference/router + cache）

- [x] 4.1 新增 RouteResolutionService：按 mall_id 解析生效方案（Redis mall_plan 缓存 + MongoDB subscription 回源 + 默认方案兜底，测试方案不兜底）
- [x] 4.2 新增 PlanRoutingCacheService：按 plan_id 解析全量路由（Redis plan_routing 缓存 + MongoDB 回源组装 domains/fields/版本 api 配置，5min TTL 回填）
- [x] 4.3 路由解析用顺序两次 GET 查 mall_plan + plan_routing（plan_routing key 依赖 plan_id，无法 Pipeline）
- [x] 4.4 新增路由结果结构类 PlanRouting（plan_id/plan_version/domains[]）、RoutingDomain（capability_id/route_id/route_version/fields[]）、RoutingField（field_code/model_version_id/model_version/api_url/api_key/connect_timeout/read_timeout/out_field）
- [x] 4.5 按能力域 capability_id 过滤路由结果，版本停用时返回 MODEL_VERSION_NOT_ONLINE 错误，能力域无路由返回 MODEL_PLAN_ROUTING_EMPTY

## 5. service-core 模型调用（inference/invoker）

- [x] 5.1 新增 ModelInvokerService：按 model_engine_version 运行时构造 OpenAiChatModel（base-url=api_url、api-key=api_key、model=external_version、超时 connect/read null 用默认 3000/10000）
- [x] 5.2 实现同版本字段合并调用：BaseEntityUtil.groupingBy 按 model_version_id 分组，同组 out_field 列表合并，一次调用提取多字段
- [x] 5.3 实现多模态图片消息构造：Media 承载 base64 image 或 image url，相似度识别双图并入同一条 User Message

## 6. service-core 响应解析（inference/parser）

- [x] 6.1 新增 ResponseParserService：按 out_field 从 chat response content JSON 提取字段值，null 不阻断
- [x] 6.2 实现响应校验：HTTP 非 200 返回 MODEL_RESPONSE_ERROR，非合法 JSON 返回 MODEL_RESPONSE_PARSE_ERROR
- [x] 6.3 已确认模型对接标准 OpenAI 接口、content 为标准 JSON，out_field 为顶层 key 直取（本期不引入 JSON Path，实测若嵌套再评估）

## 7. service-core 元数据写入（inference/metadata）

- [x] 7.1 新增 MRecognitionMetadataRepository（super.insert 主表）
- [x] 7.2 新增 MRecognitionMetadataFieldRepository（super.insertBatch 字段表）
- [x] 7.3 新增 MetadataPersistenceService：识别完成后写入主表（含 capability_snapshots）+ 字段表批量（携带 route_id/plan_id/metadata_id），核查字段存原始分数

## 8. service-core 识别调度（inference 主流程）

- [x] 8.1 新增 InferenceService.infer(capabilityId, request) 主流程：输入校验→路由解析（按 capabilityId 过滤）→分组→调用→解析→落库→组装响应（预留限流/幂等接入点供 rate-limit change）
- [x] 8.2 组装 InferenceResponse：fields 以 out_field 为 key，每字段含 value/planVersion/routeVersion/modelVersion

## 9. service-core 输入校验

- [x] 9.1 新增 InferenceValidationService：图片大小 ≤10MB、payload ≤20MB、mallId Long 正数、orderNo ≤64，超限返回 400；不修改原图

## 10. service 模块 capabilityId 解析

- [x] 10.1 新增 CapabilityIdResolver：Controller 内硬编码能力域 code 常量（receipt_recognition 等 6 个），按 code 查 model_engine_capability 取 id（Redis 缓存 5min）

## 11. service Controller 层

- [x] 11.1 新增 InferenceController：6 个接口 POST /api/v1/inference/{receipt,category,check,scanner,similarity,embedding}，各传对应 capabilityCode 调 InferenceService，@Validated

## 12. 编译验证

- [x] 12.1 根目录 mvn -T 1C -DskipTests compile 全量编译通过（含 spring-ai 依赖解析）
- [x] 12.2 触碰变更源文件后重编确认无 IDE 缓存假 SUCCESS

## 13. verify 修复

- [x] 13.1 CodeEnum 新增 MODEL_METADATA_PERSIST_ERROR(2120) 独立错误码
- [x] 13.2 MetadataPersistenceService 落库失败改用 MODEL_METADATA_PERSIST_ERROR
