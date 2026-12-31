---
comet_change: inference-gateway
role: technical-design
canonical_spec: openspec
archived-with: 2026-08-01-inference-gateway
status: final
---

# 识别网关（inference-gateway）技术设计

- 变更：inference-gateway
- 日期：2026-07-31
- 范围：识别链路（除限流/幂等外全量）——6 个识别接口 + 路由解析 + Spring AI 模型调用 + 响应解析 + 两层元数据落库
- 前置：依赖 config-master-data change 已建好的 7 个配置集合实体与 ModelFieldEnum；识别元数据实体（m_recognition_metadata / m_recognition_metadata_field）本变更新建

## 1. 背景与目标

引擎提供识别 API，宿主传图片 + 商场 ID，引擎返回识别结果 + 路由信息。识别链路见 README §3：输入校验 →（幂等在 rate-limit change）→ 查 Redis mall_plan → 查 Redis plan_routing → 按能力域过滤路由 → 按 model_version_id 分组合并 →（限流在 rate-limit change）→ 构造 OpenAiChatModel 调用 → 响应校验解析 → 两层元数据落库 → 返回。

本变更实现除限流/幂等外的全部链路，含引入 spring-ai-openai 1.1 依赖。

## 2. 模块落点

service 为**单一扁平模块**（无 contract/core/host 三拆，与 README §16 设计愿景不同，以实际目录为准），新代码落 `com.jd.mallcoo.service` 下：

| 层 | 归属包 | 内容 |
|----|--------|------|
| Controller | `service/controller/` | InferenceController（6 识别接口） |
| DTO | `service/contract/` | InferenceRequest / InferenceResponse / 字段值 DTO |
| 调度 | `service/service/` | InferenceService（编排） |
| 路由 | `service/service/inference/router/` | 路由解析（Redis 缓存 + MongoDB 回源） |
| 调用 | `service/service/inference/invoker/` | 运行时构造 OpenAiChatModel + 多模态调用 + 同版本合并 |
| 解析 | `service/service/inference/parser/` | 按 out_field 提取 |
| 元数据 | `service/service/inference/metadata/` | 两层识别元数据写入 |
| 缓存 | `service/service/cache/` | plan_routing 缓存写回 |
| 实体 | `pojo/.../mongo/model/` | 新增 RecognitionMetadata / RecognitionMetadataField |
| 错误码 | `common/.../common/enums/CodeEnum.java` | 追加识别域错误码 |

> 识别代码按 README §16 的 inference 子模块概念分包（router/invoker/parser/metadata），各子模块单类、单一职责、可独立单测。

## 3. 数据流与调用时序

```
InferenceController.infer(capabilityCode, request)
  → 1. 输入校验（图片大小≤10MB / payload≤20MB / mallId>0 / orderNo≤64）
  → 2. capabilityCode → 查 capability 表取 id（Redis 缓存 5min）
  → 3. mallId → Redis mall_plan 命中/回源订阅/默认方案兜底 → plan_id
  → 4. plan_id → Redis plan_routing 命中/回源组装 → 全量路由
  → 5. 按 capabilityId 过滤该能力域路由（domains[]）
  → 6. 按 model_version_id 分组（同版本字段合并为 1 次调用）
  → 7. 运行时构造 OpenAiChatModel 多模态调用（api_url/api_key/external_version/超时）
  → 8. 按 out_field 从 content 顶层 key 提取（null 不阻断），HTTP 非200→MODEL_RESPONSE_ERROR
  → 9. 主表 super.insert + 字段表 super.insertBatch，返回 InferenceResponse
```

## 4. 请求响应契约

### 4.1 InferenceRequest

| 字段 | 类型 | 约束 |
|------|------|------|
| mallId | Long | 必填，正数 |
| imageByteData | String | 与 imageUrl 二选一 |
| imageUrl | String | 与 imageByteData 二选一 |
| compareImageByteData | String | 可选（相似度识别双图） |
| compareImageUrl | String | 可选（相似度识别双图） |
| orderNo | String | 长度 ≤ 64 |

### 4.2 InferenceResponse

```json
{
  "fields": {
    "shop":  {"value": "泡泡玛特", "planVersion": "旗舰v1.0", "routeVersion": "A-v1.0", "modelVersion": "v4.0"},
    "tamperTp": {"value": 0.12, "planVersion": "旗舰v1.0", "routeVersion": "C-v1.0", "modelVersion": "v1.0"}
  }
}
```

- `fields` 以 out_field 为 key
- 每字段携带字段级路由信息（planVersion/routeVersion/modelVersion），各字段可不同
- SCORE 字段（核查 401-406、601）value 存模型返回原始分数，不做阈值判定

## 5. 路由解析与缓存

### 5.1 两级缓存模型（顺序两次 GET，无 Pipeline）

plan_routing 的 key 依赖 plan_id（先解析 mall_plan 才能拼 key），两次 GET 无法并行，改顺序查询（已确认修正 spec 去除 Pipeline 场景）。

```
capabilityCode → Redis model:capability:{code}（5min）→ capability_id
mallId         → Redis model:mall_plan:{mall_id}（5min）
                 未命中 → 查 model_engine_subscription(status=1) 生效订阅
                 无订阅 → 兜底 type=1 + is_default=true + status=1 默认方案 → plan_id
plan_id        → Redis model:plan_routing:{plan_id}（5min）
                 未命中 → MongoDB 回源组装 → 回填缓存
```

### 5.2 plan_routing 缓存结构（含 out_field 内联）

```json
{
  "plan_id": 3002, "plan_version": "旗舰v1.0",
  "domains": [
    {
      "capability_id": 1, "route_id": 2001, "route_version": "A-v1.0",
      "fields": [
        {"field_code": 101, "model_version_id": 1001, "model_version": "v4.0",
         "api_url": ".../api/receipt", "api_key": "ak-xxx",
         "connect_timeout": 3000, "read_timeout": 10000,
         "out_field": "shop"}
      ]
    }
  ]
}
```

> out_field 在回源组装时按 field_code 批量查 model_engine_field 表内联进 fields[]，热路径响应组装直接取，零 MongoDB。

### 5.3 回源组装（plan_routing 未命中）

1. 查 model_engine_plan（by plan_id）取 routes[]（capability_id → route_id）
2. 查各 model_engine_route（by route_id）取 fields[]（field_code → model_version_id）
3. 收集 model_version_id 批量查 model_engine_version 取 api 配置
4. 收集 field_code 批量查 model_engine_field 取 out_field
5. 组装为 5.2 结构，回填 Redis（5min TTL）

**版本停用守卫**：某 field 引用版本 status ≠ ONLINE → `MODEL_VERSION_NOT_ONLINE`（复用 2105）；该能力域在方案中无路由模板 → `MODEL_PLAN_ROUTING_EMPTY`。

### 5.4 缓存失效

- mall_plan / plan_routing 失效：config-master-data 的 CacheInvalidationService 已覆盖（evictMallPlan / evictPlanRouting / evictPlansByRouteId / evictPlansByVersionId），订阅/路由/版本变更自动清缓存，识别侧零新增
- **capability 缓存失效**：新增 `evictCapability(code)`，mp 侧 CapabilityService 保存能力域时调用——跨 change 协同点，build 阶段与 config-master-data 联调确认（见 §9 依赖）

### 5.5 竞态与一致性

- 飞行中请求用旧路由快照完成（README §14.4 允许最终一致性，不回滚）
- 回源组装失败不写缓存（防脏数据）

## 6. 模型调用与响应解析

### 6.1 运行时构造 OpenAiChatModel（invoker）

按每个 model_version_id 运行时构造，不从 Spring 容器/全局自动配置取单实例（各版本 api_url/api_key/model/超时不同）：

```java
// 1. 构造 OpenAiApi：base-url=api_url、api-key=api_key，超时在自定义 RestClient/javaHttpClient 上
// connect_timeout null 默认 3000；read_timeout null 默认 10000
RestClient.Builder builder = RestClient.builder()
    .baseUrl(version.getApiUrl())
    .defaultHeaders(h -> h.setBearerAuth(version.getApiKey()));
HttpClient httpClient = HttpClient.newBuilder()
    .connectTimeout(Duration.ofMillis(connectTimeout))
    .build();
OpenAiApi api = OpenAiApi.builder()
    .restClientBuilder(builder)
    .javaHttpClient(httpClient)
    .build();

// 2. model 取 external_version
OpenAiChatModel chatModel = new OpenAiChatModel(api,
    OpenAiChatOptions.builder().model(version.getExternalVersion()).build());
```

> Spring AI 1.1 具体构造器签名（OpenAiApi.builder() vs 构造器、readTimeout 设置方式）在 build 阶段 tasks 1.2 实测锁定。

### 6.2 同版本字段合并调用

路由解析后按 model_version_id 分组（BaseEntityUtil.groupingBy）：

```
4 字段：101→1001, 102→1001, 104→1001, 103→1003
  → 分组：{1001: [shop, mall, payment], 1003: [orderNbr]}
  → 2 次 HTTP 调用，每次带该组 out_field 清单
```

每次调用：构造 UserMessage（图片 + 字段清单文本）→ ChatClient.create(chatModel).prompt().messages(msg).call().content()。

### 6.3 多模态消息构造

- imageByteData → Media(MimeType.IMAGE_*, base64 bytes)
- imageUrl → Media(MimeType.IMAGE_*, url)
- 相似度双图 → 主图 + compareImage 并入同一条 UserMessage
- 字段清单以文本并入 User Message；本期不配 system prompt（已确认，模型响应格式靠模型自身，不合规归 MODEL_RESPONSE_PARSE_ERROR）

### 6.4 响应解析（parser）

```java
// 1. HTTP 状态码非 200 → MODEL_RESPONSE_ERROR
// 2. content 非合法 JSON → MODEL_RESPONSE_PARSE_ERROR
JsonObject root = JsonUtil.parseObj(content);   // 标准 JSON（已确认）
for (RoutingField field : groupFields) {
    Object val = root.get(field.getOutField());  // 顶层 key 直取
    result.put(field.getOutField(), new FieldValue(val, planVersion, routeVersion, modelVersion));
}
```

- out_field 为顶层 key 直取；null 不阻断其他字段，该字段 value=null
- 每字段附带 planVersion/routeVersion/modelVersion（字段级路由信息）
- 模型接口为标准 OpenAI 兼容 chat completions（已确认）

## 7. 识别元数据落库

### 7.1 实体（新增 2 个 pojo + Repository）

**RecognitionMetadata（m_recognition_metadata，主表，super.insert 1 条）**

| 字段 | 类型 | 说明 |
|------|------|------|
| id | Long | 主键 |
| orderNo | String | 宿主订单号 |
| mallId | Long | 识别商场 |
| imageUrl | String | 原始小票图地址 |
| planId | Long | 方案 ID 快照 |
| planVersion | String | 方案版本快照 |
| capabilitySnapshots | String(JSON) | `[{capability_id, route_id, route_version}]` |
| createTime | LocalDateTime | |

**RecognitionMetadataField（m_recognition_metadata_field，字段表，super.insertBatch N 条）**

| 字段 | 类型 | 说明 |
|------|------|------|
| id | Long | 主键 |
| metadataId | Long | 关联主表 |
| orderNo | String | 冗余 |
| planId | Long | 快照 |
| routeId | Long | 只存 id，不存版本号（README §10.9 明确） |
| modelVersionId | Long | 字段级版本落点 |
| fieldCode | Integer | 字段 code |
| value | String | 识别值（核查字段存原始分数） |
| createTime | LocalDateTime | |

继承 BaseRepository<TEntity, Long>（service 侧 photobonusMongoTemplate），追加写入、不做幂等覆盖。

### 7.2 落库时序

1. 主表 super.insert 1 条（orderNo/mallId/imageUrl/planId/planVersion/capabilitySnapshots）
2. 取 metadata.getId()，字段表 super.insertBatch N 条（每字段携带 route_id/model_version_id/field_code/value）
3. 同订单多次识别 → 每次 append 新记录（spec「追加写入语义」）

## 8. 错误码（统一进 CodeEnum）

| 错误码 | 场景 |
|--------|------|
| MODEL_CAPABILITY_NOT_FOUND | capability code 查表无记录/停用 |
| MODEL_PLAN_ROUTING_EMPTY | 该能力域在方案中无路由模板 |
| MODEL_VERSION_NOT_ONLINE（复用 2105） | 路由引用版本未上线 |
| MODEL_RESPONSE_ERROR | 模型 HTTP 调用失败（非200/异常/超时） |
| MODEL_RESPONSE_PARSE_ERROR | 响应非合法 JSON |

## 9. 跨 change 依赖与联调点

- **capability 缓存失效**：新增 evictCapability(code)，需动 config-master-data 的 mp 侧 CapabilityService——build 阶段与 config-master-data change 联调确认归属；或本变更在 mp 补失效调用
- 其余配置侧缓存失效 config-master-data 已覆盖，识别侧零新增

## 10. 测试策略

| 模块 | 方式 |
|------|------|
| 路由解析 | 真实 MongoDB 测试库回源组装 + Redis 缓存命中/回填断言；无订阅默认方案兜底；版本停用守卫 |
| 模型调用 | mock 外部模型 API（第三方边界），断言 OpenAiChatModel 构造参数（api_url/api_key/model/超时）与同版本合并调用次数（4 字段→2 次） |
| 响应解析 | 构造标准 JSON 响应，断言 out_field 顶层 key 提取、null 不阻断、错误码 |
| 元数据落库 | 真实测试库断言 insert/insertBatch 后主表+字段表记录字段值与关联；同 orderNo 两次识别追加不覆盖 |

编译验证：根目录 `mvn -T 1C -DskipTests compile`。

## 11. 上线与回滚

- 全新项目，无数据迁移
- 上线：1) 引入 spring-ai-openai 依赖 2) 部署 service 服务 3) 初始化配置数据（config-master-data）4) 调用识别接口验证
- 回滚：识别接口为新增，回滚仅停服；配置数据保留

## 12. 待确认风险

- **Spring AI 1.1 构造器签名**：OpenAiApi.builder() / OpenAiChatModel 构造器 / readTimeout 设置，build 阶段实测锁定
- **capability 缓存失效跨 change 归属**：见 §9
