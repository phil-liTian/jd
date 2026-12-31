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
