# 模型调用协议扩展设计（OcrAgentApi）

> 日期：2026-08-06
> 状态：已获用户批准
> 相关能力域：similarity（相似度，双图）、embedding（单图）

## 背景与目标

当前所有模型版本统一通过 Spring AI `OpenAiChatModel`（标准 openai 兼容格式）调用。业务需要接入第二类模型——相似度 / embedding 模型——它们走自定义 JSON 接口（`OceAgentApi`，Retrofit `@Url + @Body Object`，`ResultVO<JSON>` 返回）。

核心诉求：
1. 支持第二套调用协议（OcrAgentApi 自定义 JSON）。
2. 在 `ModelEngineVersion` 上加参数区分协议类型。
3. similarity / embedding 能力域整体走 OcrAgentApi 协议，但**同能力域下不同版本协议可能混用**（`protocolType` 必须参与真实运行时分支）。

## 现状梳理

- 主链路：`InferenceService.infer` → `selectStrategy(capabilityCode)` → `ModelInvokerService.invoke` → `invokeOne` 构造 `OpenAiChatModel` 调用 → `VersionInvokeResult(content | errorCode)`。
- `ResponseParserService.parse` 把成功版本的 `content`（String）解析为 JSON，按 `out_field` 顶层 key 提取字段值到 `InferenceResponse.fields`。
- `OceAgentApi`（`client/OcrAgentApi.java`）为泛化接口：`@POST ResultVO<JSON> get(@Url String url, @Body Object param)`，目前无调用方。
- **similarity / embedding 目前没有对应 `InferenceStrategy` 实现**，调用 `selectStrategy` 会抛 `MODEL_STRATEGY_NOT_FOUND`（现有链路必需，本次一并补齐）。
- service 侧 `InferenceRequest` 已含 `imageByteData` / `compareImageByteData`（base64）、`imageUrl` / `compareImageUrl`。

## 设计决策

| 决策点 | 选择 | 理由 |
|--------|------|------|
| 协议区分存储 | `ModelEngineVersion.protocolType` 版本级字段 | 需求明确；同能力域协议可能混用，必须版本级 |
| 协议区分运行时判断 | `InferenceStrategy.protocolType()` 默认方法（默认 `OPENAI`） | 一并补齐 Strategy 后，按能力域行为路由；版本字段承载配置存储 |
| OcrAgentApi URL | `api_url` 存完整地址 | 用户确认，OcrAgentApi `@Url` 直接使用 |
| 请求体结构 | 代码按能力域写死（不做模板占位符） | 双图/单图结构差异由能力域天然区分，模板化过度设计 |
| 请求体图片 | 传 base64（`imageByteData`/`compareImageByteData`） | 用户确认 |
| 响应结构 | ResultVO 风格，`code==1` 成功，`data` 业务结果 | 复用项目 ResultVO 约定 |
| 响应映射 | `data` 序列化为 content → 复用 `ResponseParserService` 从 data JSON 顶层 key 提取字段值 | 解析层零改动 |

## 架构设计

### 分层结构

```
InferenceController（similarity/embedding 补图片下载转 base64）
        │
        ▼
InferenceService.infer（选 Strategy）
        │
        ▼
ModelInvokerService.invoke → invokeOne
        │  strategy.protocolType() == OCR_AGENT ?
        ├── false ──► 现有 OpenAiChatModel 调用（不变）
        └── true  ──► OcrAgentInvoker.invoke
                          │
                          ▼
                     OcrAgentApi.get(apiUrl, body)
                          │  code==1 ?
                          ├── true  ──► VersionInvokeResult.success(JSON.toJSONString(data))
                          └── false ──► VersionInvokeResult.fail(MODEL_RESPONSE_ERROR)
        │
        ▼
ResponseParserService.parse（复用，从 content JSON 顶层 key 提取）
```

### 关键数据流

1. Controller 从 `imageUrl` / `compareImageUrl` 下载图片 → base64 填充 `imageByteData` / `compareImageByteData`。
2. `invokeOne` 按 `strategy.protocolType()` 分流到 `OcrAgentInvoker`。
3. `OcrAgentInvoker` 按能力域构造请求体 → `ocrAgentApi.get(apiUrl, body)`。
4. `code==1` → `JSON.toJSONString(res.data)` 作为 content；否则 fail。
5. `ResponseParserService.parse` 复用：从 content（即 data）JSON 顶层 key 提取 `out_field` 值 → `InferenceResponse.fields`。

## 详细设计

### 1. pojo 实体：`ModelEngineVersion` 加 `protocolType`

```java
/** 调用协议 1-openai标准(默认) 2-ocrAgent自定义JSON */
@Field("protocol_type")
private Integer protocolType;
```

null 按 `OPENAI` 处理（向后兼容存量版本）。

### 2. 枚举：`ModelProtocolTypeEnum`（`common/enums/model/`）

```java
public enum ModelProtocolTypeEnum {
    OPENAI(1, "openai标准"),
    OCR_AGENT(2, "ocrAgent自定义JSON");
}
```

含 `isOcrAgent(Integer code)` 静态判断（null 或非 2 视为 false）。

### 3. `InferenceStrategy` 加默认方法

```java
/** 调用协议类型（默认 OPENAI = openai 标准） */
default ModelProtocolTypeEnum protocolType() {
    return ModelProtocolTypeEnum.OPENAI;
}
```

### 4. 新增 `SimilarityStrategy` / `EmbeddingStrategy`

各实现 `capabilityCode()`（对应 `CapabilityIdResolver.ABILITY_CODE_SIMILARITY` / `ABILITY_CODE_EMBEDDING`）、`buildPrompt()`、`applyFallback()`，并覆盖 `protocolType()` 返回 `ModelProtocolTypeEnum.OCR_AGENT`。

### 5. 新增 `OcrAgentInvoker`（`service/inference/invoker/`）

```java
@Component
public class OcrAgentInvoker {
    @Autowired private OcrAgentApi ocrAgentApi;

    VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        // 1. 按能力域构造请求体（相似度双图 / embedding单图）
        JSON body = buildRequestBody(capabilityCode, request);
        // 2. 调用 OcrAgentApi（api_url 存完整地址）
        ResultVO<JSON> res = ocrAgentApi.get(version.getApiUrl(), body);
        // 3. code==1 成功 → data 序列化为 content；失败 → fail
        if (res == null || res.code != 1) {
            logger.error("OcrAgentApi 调用失败 modelVersionId={}, apiUrl={}, result={}", version.getId(), version.getApiUrl(), res);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
        return VersionInvokeResult.success(JSON.toJSONString(res.data));
    }

    private JSON buildRequestBody(String capabilityCode, InferenceRequest request) {
        JSON body = new JSON();
        if (CapabilityIdResolver.ABILITY_CODE_SIMILARITY.equals(capabilityCode)) {
            body.put("image", request.getImageByteData());
            body.put("compare_image", request.getCompareImageByteData());
        } else {
            body.put("image", request.getImageByteData());
        }
        return body;
    }
}
```

> 请求体字段名（`image` / `compare_image`）为能力域代码约定，需与相似度模型实际接口对齐；如实际字段名不同，仅需调整此处。
>
> `capabilityCode` 直接取 `strategy.capabilityCode()`（`invokeOne` 已有 strategy 引用），按 code 常量对照判断双图/单图，无需反查 capabilityId。

### 6. `ModelInvokerService.invokeOne` 加协议分支

```java
VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                              InferenceRequest request, InferenceStrategy strategy) {
    if (ModelProtocolTypeEnum.OCR_AGENT == strategy.protocolType()) {
        return ocrAgentInvoker.invoke(version, request, strategy.capabilityCode());
    }
    // ...现有 OpenAiChatModel 调用不变...
}
```

`ModelInvokerService` 注入 `OcrAgentInvoker`。`invokeOne` 已有 strategy 引用，无需新增 `capabilityId` 参数。

### 7. Controller：similarity / embedding 补图片下载转 base64

```java
@PostMapping("similarity")
public BizResult<InferenceResponse> similarity(@RequestBody @Valid InferenceRequest request) {
    // todo: 临时处理（对齐 receipt）
    request.setImageByteData(Base64.getEncoder().encodeToString(ConvertToByteByUrl(request.getImageUrl())));
    request.setCompareImageByteData(Base64.getEncoder().encodeToString(ConvertToByteByUrl(request.getCompareImageUrl())));
    return BizResultUtil.success(inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_SIMILARITY, request));
}

@PostMapping("embedding")
public BizResult<InferenceResponse> embedding(@RequestBody @Valid InferenceRequest request) {
    // todo: 临时处理（对齐 receipt）
    request.setImageByteData(Base64.getEncoder().encodeToString(ConvertToByteByUrl(request.getImageUrl())));
    return BizResultUtil.success(inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_EMBEDDING, request));
}
```

### 8. mp 侧配置透传

- `VersionSaveRequest` 加 `protocolType` 字段（含 `@Schema` 描述）。
- `VersionVo` 加 `protocolType` 字段。
- `VersionRepository.updateVersion` 加 `update.set("protocol_type", request.getProtocolType())`。
- `VersionMapping` MapStruct 自动映射同名新字段，无需改。

## 兼容性

- 存量版本 `protocolType == null` → 走 openai，行为不变。
- `strategy.protocolType()` 默认 `OPENAI`，现有能力域 Strategy 不受影响。
- `ResponseParserService` / 落库 / 限流链路零改动。

## 测试计划

- **单元**：`OcrAgentInvoker` 请求体构造（similarity 双图 / embedding 单图）；`invokeOne` 协议分流（`strategy.protocolType()` 为 OCR_AGENT / OPENAI）。
- **集成**：`OceAgentApi` 用真实（或测试库）服务验证 `code==1` / `code!=1` 两分支；`protocolType` 保存/读取链路。
- **端到端**：mp 配置一个 similarity 版本（`protocolType=2`），版本测试走通 OcrAgentApi 返回相似度分数。

## 范围外

- OcrAgentApi 请求体字段名的最终确认（需与相似度模型接口对齐，见 §5 注释）。
- similarity / embedding 能力的 prompt 语义细节（`buildPrompt` 首期写死，与现有策略一致）。
- openai 协议调用路径的改动。
