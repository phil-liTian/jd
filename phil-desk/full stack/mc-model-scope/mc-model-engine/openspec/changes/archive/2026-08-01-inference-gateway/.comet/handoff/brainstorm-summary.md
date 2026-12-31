# Brainstorm Summary

- Change: inference-gateway
- Date: 2026-07-31

## 确认的技术方案

（进行中，逐步累积）

### Prompt 来源（已确认）
识别调用模型时不引入 prompt 配置管理：`model_engine_version` 不加 prompt 字段，不传额外 system prompt。调用时只传图片 + 字段清单，模型响应格式靠模型自身能力；若响应不合规（非 JSON / 缺 out_field）归入 `MODEL_RESPONSE_PARSE_ERROR`。

### Redis 缓存查询方式（已确认）
修正 spec：删除「Redis Pipeline 合并 mall_plan + plan_routing 两次 GET」的验收场景。plan_routing 的 key 依赖 plan_id（先解析 mall_plan 才能拼 key），两次 GET 无法并行。改为顺序两次 GET：先 mall_plan（命中/回源）得 plan_id，再 plan_routing。

### Spring AI 运行时构造与超时（已确认）
按 model_engine_version 运行时构造 `OpenAiApi`（base-url=api_url、api-key=api_key，connect/read 超时在自定义 RestClient/RestClient.Builder 上设置，null 默认 3000/10000），再 `new OpenAiChatModel(openAiApi, OpenAiChatOptions.builder().model(externalVersion).build())`。多模态用 `Media` 承载 base64 图片或图片 URL，双图并入同一条 UserMessage。Spring AI 1.1 released 版本与构造器签名细节在 build 阶段实测锁定（tasks 1.2）。

### out_field 来源（已确认）
RoutingField 缓存结构补充 out_field 字段：路由组装时按 field_code 批量查 model_engine_field 表取 out_field（支持自定义字段），缓存进 plan_routing。响应组装直接取 RoutingField.outField。

### capabilityId 绑定（已确认）
6 个识别接口在 Controller 内硬编码能力域 code 字符串常量（receipt_recognition / category_recognition / check_recognition / scanner_recognition / similarity_recognition / embedding_recognition），按 code 查 model_engine_capability 表取 id（可缓存），传给 InferenceService.infer(capabilityId, request)。不依赖能力域 ID 恰好为 1-6；配置数据录入顺序变化时无需改常量。

### 响应解析策略（已确认）
out_field 是引擎 6 个识别接口对外返回的参数 key（fields 的 key），也是从模型响应提取的锚点。model_engine_version 对接的模型接口为标准 OpenAI API（openai 兼容 chat completions），响应 content 为标准 JSON。解析按 out_field 从 content JSON 顶层 key 直接取值（JsonUtil.get(out_field)），null 不阻断其他字段；HTTP 非 200 归 MODEL_RESPONSE_ERROR，响应非合法 JSON 归 MODEL_RESPONSE_PARSE_ERROR。不引入 JSON Path，build 阶段实测模型响应若嵌套再评估。

### 识别代码组织（已确认）
service 为单一扁平模块（无 contract/core/host 三拆，与 README §16 设计愿景不同，以实际为准），新代码落在 `com.jd.mallcoo.service` 下：
- `service/controller/`：InferenceController（6 识别接口）
- `service/contract/`：InferenceRequest / InferenceResponse 等 DTO
- `service/service/`：InferenceService（调度编排）
- `service/service/inference/router/`：路由解析（Redis 缓存 + MongoDB 回源）
- `service/service/inference/invoker/`：运行时构造 OpenAiChatModel + 多模态调用 + 同版本字段合并
- `service/service/inference/parser/`：按 out_field 提取
- `service/service/inference/metadata/`：两层识别元数据写入
- `service/service/cache/`：plan_routing 缓存写回
各子模块单类、单一职责、可独立单测。

## 关键取舍与风险

- [已确认] Redis Pipeline 合并存在依赖矛盾，修正 spec 去除，改顺序查询。
- [已确认] 模型响应格式不确定 → 本期不配置 prompt，响应不合规归 MODEL_RESPONSE_PARSE_ERROR。

## 测试策略

| 模块 | 方式 |
|------|------|
| 路由解析 | 真实 MongoDB 测试库回源组装 + Redis 缓存命中/回填断言；无订阅默认方案兜底；版本停用守卫 |
| 模型调用 | mock 外部模型 API（第三方边界），断言 OpenAiChatModel 构造参数（api_url/api_key/model/超时）与同版本合并调用次数（4 字段→2 次） |
| 响应解析 | 构造标准 JSON 响应，断言 out_field 顶层 key 提取、null 不阻断、错误码 |
| 元数据落库 | 真实测试库断言 insert/insertBatch 后主表+字段表记录字段值与关联；同 orderNo 两次识别追加不覆盖 |

编译验证：根目录 `mvn -T 1C -DskipTests compile`。

## Spec Patch

1. **inference-routing**：删除「Requirement: Redis Pipeline 合并查询」+ 验收场景，改顺序两次 GET（已确认）。
2. **inference-api**：验收场景「票据识别接口 capability_id=1」改为「按 capability code 查 model_engine_capability 取 id」（已确认）。
3. **response-parsing**：明确「模型对接标准 OpenAI 接口，content 为标准 JSON，out_field 为顶层 key」消歧（已确认）。
4. **inference-routing**：回源组装时批量查 model_engine_field 内联 out_field 进 plan_routing（已确认）。

均为补充/修正验收场景与歧义描述，不重写 delta spec 结构。
