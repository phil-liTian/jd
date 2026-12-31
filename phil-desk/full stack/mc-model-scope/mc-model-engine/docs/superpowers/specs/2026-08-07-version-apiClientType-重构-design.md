# 模型调用与解析架构重构（按版本分发）

> 日期：2026-08-07
> 分支：feature_20260803_model_engine
> 范围：纯后端（mc-model-engine service / pojo / common）

## 1. 背景与动机

当前模型调用与解析以「能力域」为核心：`InferenceStrategy.protocolType()` 决定走 OpenAI 还是 OcrAgent 协议，`strategy.buildPrompt()` 硬编码 prompt，`strategy.invoke()` 覆写承载 OcrAgent 的三套调用逻辑。这导致：

- **调用协议与能力域强耦合**：同一能力域无法使用不同协议的版本，embedding 只能走 OceAgent，无法走 openai 标准 embedding 接口。
- **prompt 写死在策略类**：修改 prompt 需改代码重新部署，无法随版本配置。
- **字段提取逻辑单一**：parser 只能按 `outField` 从 JSON 顶层 key 提取，无法区分「模型返回字段名」与「输出字段名」，无法应对非 JSON 返回。
- **协议返回结构耦合解析层**：parser 需感知 mallcoo 的 `{"m":1,"d":{...}}` 包裹、openai 的 `data[0]` 数组结构，分支膨胀。

本次重构将调用分发主键从「能力域」转向「版本」，由 `version.apiClientType` 驱动调用器选择；prompt 与字段提取参数全部由 version 承载；strategy 退化为仅做递补兜底。

## 2. 设计目标

1. 调用分发按 `version.apiClientType` 选择调用器，同一能力域不同版本可用不同协议。
2. prompt 从 `version.userMessage / systemMessage` 取，不在代码中硬编码。
3. 字段提取由 `version.valueExtractType`（版本级）+ `FieldDTO.mappingField` 驱动。
4. 调用器屏蔽协议返回的包裹结构，parser 只做一层字段提取。
5. 策略层收敛为「递补兜底」单一职责。

## 3. 数据模型

### 3.1 枚举

| 枚举 | 位置 | 值 | 状态 |
|------|------|----|------|
| `ApiClientTypeEnum` | `common/enums/model/` | OPEN_AI_COMPLETIONS(1) / OPEN_AI_EMBEDDING(2) / MALLCOO_API(3) / PADDLE_OCR(4) | 调用分发主键 |
| `ValueExtractTypeEnum` | `common/enums/model/` | JSON(1) / STRING(2) | 版本级字段提取方式 |
| `ModelProtocolTypeEnum` | `common/enums/model/` | OPENAI(1) / OCR_AGENT(2) | **删除**（被 ApiClientTypeEnum 替代）|

### 3.2 实体

**`ModelEngineVersion`**（已有改动，本次基础上推进）
新增字段：
- `apiClientType`（Integer，`@Field("api_client_type")`，见 ApiClientTypeEnum）
- `valueExtractType`（Integer，`@Field("value_extract_type")`，见 ValueExtractTypeEnum）
- `userMessage`（String，`@Field("user_message")`）
- `systemMessage`（String，`@Field("system_message")`）

类型变更：
- `fieldCodes`：`List<Integer>` → `List<FieldDTO>`

**`FieldDTO`**（已有，`pojo/mongo/model/`）
```
code        Integer   字段code（唯一）
mappingField String   映射字段名（模型返回 JSON 中的 key）
outField     String   输出字段名（对外暴露的字段名）
```

**`ModelEngineField`**（已有改动）
新增 `mappingField`（`@Field("mapping_field")`）。仅作后台管理元数据，运行时不参与字段映射（运行时统一从 `version.fieldCodes` 取）。

**`RoutingField`**（需新增字段）
新增冗余字段：
- `mappingField`（String）—— 构造时从 `FieldDTO.mappingField` 填入
- `valueExtractType`（Integer）—— 构造时从 `version.valueExtractType` 填入

沿用现有 `RoutingField` 冗余 `apiUrl/apiKey/connectTimeout/readTimeout/rateLimit/outField/modelVersion` 的模式，使 parser 零 DB 访问。

### 3.3 字段语义约定

| 字段 | 含义 | 例 |
|------|------|----|
| `outField` | 最终写入 `InferenceResponse.fields` 的 key | `amount` |
| `mappingField` | 模型返回 JSON 里的 key | `paid` |
| `valueExtractType` | 从模型返回取值的方式（版本级） | JSON / STRING |

提取链路：
```
模型返回 content
  → 按 valueExtractType 处理
    JSON: root.get(mappingField)  （mappingField 为 null 时取整个 content，等价旧逻辑）
    STRING: content 整体作为值，忽略 mappingField
  → 写入 outField 作为 key
```

## 4. 调用层

### 4.1 ModelInvoker 接口

```java
public interface ModelInvoker {
    /** 该调用器处理的协议类型 */
    ApiClientTypeEnum apiClientType();

    /**
     * 调用模型，返回单版本结果（成功 content / 失败 errorCode）。
     * 调用与提取参数全部由 version 承载（apiClientType/valueExtractType/userMessage/systemMessage/fieldCodes）。
     *
     * @param version       模型版本（含调用与提取参数）
     * @param request       推理请求
     * @param capabilityCode 能力域 code（供 mallcoo 调用器区分 category/similarity 二次路由）
     */
    VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode);
}
```

设计要点：
- **去掉 groupFields 参数**：调用与提取参数全部由 version 定义，调用器不依赖路由字段组。
- **capabilityCode 参数**：多数调用器（openai 系）忽略此参数；`MallcooApiClientInvoker` 用它区分 category（单图）与 similarity（双图+角度）的请求构造。
- 调用器均为 Spring bean（`@Component`），便于注入 `OkHttpClient` 等依赖。

### 4.2 调用器实现

| 调用器 | apiClientType | 职责 |
|---|---|---|
| `OpenAiCompletionsInvoker` | OPEN_AI_COMPLETIONS | 迁移自 `OpenApiModelInvoker`；prompt 从 `version.userMessage/systemMessage` 取；硬编码 `topP(1.0)/temperature(0.0)/enable_thinking=false`；构造多模态 UserMessage（主图+可选对比图）；返回 chat 文本**不解包** |
| `OpenAiEmbeddingInvoker` | OPEN_AI_EMBEDDING | 用 `OpenAiEmbeddingModel`（spring-ai-openai，已有依赖）；**替换**现有 OceAgent embedding 路径；规整 `data[0].embedding` → `{"embedding":[...]}` 返回 |
| `MallcooApiClientInvoker` | MALLCOO_API | `OkHttpClient` 底层；单调用器 + capabilityCode 二次路由；category=单图 / similarity=双图+角度；校验 `m==1`（否则 fail），解包 `d` 内容返回干净业务 JSON |
| `PaddleOcrInvoker` | PADDLE_OCR | **不实现**，仅占枚举位；分发命中抛 `BizException` |

### 4.3 调用器规整规则

调用器屏蔽协议返回的包裹结构，parser 永远面对干净业务 JSON：

- `MallcooApiClientInvoker`：校验 `m==1`，把 `d` 内容序列化为 content 返回 → parser 拿到 `{"embedding":[...]}`
- `OpenAiEmbeddingInvoker`：把 `data[0].embedding` 规整为 `{"embedding":[...]}` 返回
- `OpenAiCompletionsInvoker`：返回模型生成的文本（本身就是干净业务 JSON，如 `{"shop":"星巴克","paid":100}`），**不解包**

### 4.4 ModelInvokerService 改造

- 注入 `List<ModelInvoker>`，去掉对 `InferenceStrategy` 的依赖。
- 签名变更：
  - 旧：`invoke(PlanRouting, Long capabilityId, InferenceRequest, InferenceStrategy strategy)`
  - 新：`invoke(PlanRouting, Long capabilityId, String capabilityCode, InferenceRequest request)`
- 内联分发逻辑：
  ```java
  ModelInvoker invoker = selectInvoker(version.getApiClientType());
  futures.add(AsyncUtil.supply(() -> invoker.invoke(version, request, capabilityCode), asyncExecutor));
  ```
- `selectInvoker`：从注入的 `List<ModelInvoker>` 按 `apiClientType()` 匹配，找不到抛 `BizException`。
- 保留现有 fail-soft（版本停用/限流超时仅标记该版本不中断其他版本）与按 modelVersionId 分组并发逻辑不变。

## 5. 解析层

### 5.1 ResponseParserService 改造

逐字段赋值时，按 `field.getValueExtractType()` 分支提取：

```java
// 版本成功 → 按 valueExtractType 提取
JsonNode root = parsedByVersion.get(field.getModelVersionId());
Object value = extractValue(root, field);
fieldResult.setValue(value);
fieldResult.setStatus(RecognitionStatusEnum.SUCCESS.getCode());
```

```java
/**
 * 按 valueExtractType 提取字段值。
 * JSON: 按 mappingField 取 key（mappingField 为 null 时取整个 content，等价旧逻辑）
 * STRING: content 整体作为值，忽略 mappingField
 */
private Object extractValue(JsonNode root, RoutingField field) {
    if (root == null || root.isNull()) {
        return null;
    }
    if (ValueExtractTypeEnum.JSON.getCode().equals(field.getValueExtractType())) {
        JsonNode target = StrUtil.isBlank(field.getMappingField())
                ? root : root.get(field.getMappingField());
        return toPlainValue(target);
    }
    // STRING: content 整体作为值
    return root.toString();
}
```

其余逻辑（版本级失败聚合、fail-soft、递补兜底 `strategy.applyFallback`）不变。

### 5.2 valueExtractType 的版本级约定

`valueExtractType` 为**版本级**字段，同一版本下所有字段使用同一种提取方式。因为一个版本调一次模型，返回格式是统一的（要么全 JSON 要么全 STRING），不可能同一次返回里一部分字段 JSON 一部分 STRING。

约定：
- embedding（openai / mallcoo）返回 `{"embedding":[...]}`，用 `JSON` 类型，`mappingField=embedding`。
- category 返回纯文本分类名，用 `STRING` 类型，`mappingField` 可为 null。
- completions（receipt/scanner/check）返回模型生成 JSON，用 `JSON` 类型，按各字段 `mappingField` 取。

## 6. 策略层

### 6.1 InferenceStrategy 接口精简

```java
public interface InferenceStrategy {
    /** 能力域 code */
    String capabilityCode();

    /** 递补兜底：为 value 为 null 的字段提供默认值（在逐字段 status 赋值后调用，原地修改） */
    default void applyFallback(Map<String, FieldResult> fields) {
    }
}
```

删除：`protocolType()` / `invoke()` / `buildPrompt()` 三个 default 方法。

### 6.2 6 个策略类改造

| 策略类 | 保留 | 删除 |
|--------|------|------|
| `ReceiptRecognitionStrategy` | capabilityCode + applyFallback | buildPrompt、SYSTEM_PROMPT_TEXT 常量保留作录入 DB 参考 |
| `CategoryRecognitionStrategy` | capabilityCode + applyFallback | invoke、protocolType |
| `ScannerRecognitionStrategy` | capabilityCode | buildPrompt、SYSTEM_PROMPT_TEXT 常量保留作录入 DB 参考 |
| `CheckRecognitionStrategy` | capabilityCode | —（原为空壳） |
| `SimilarityRecognitionStrategy` | capabilityCode | invoke、protocolType |
| `EmbeddingRecognitionStrategy` | capabilityCode | invoke、protocolType（调用逻辑迁移到 OpenAiEmbeddingInvoker） |

> `applyFallback` 中无字段需要递补的策略，该方法保留为接口 default 空实现即可，无需显式覆写。

### 6.3 InferenceService 改造

**`buildSingleVersionPlanRouting`（评估场景 sourceType=2）**：
- 去掉 `fieldRepository.getByCodes` 调用（`FieldDTO` 已自带 code/outField/mappingField）。
- 直接从 `version.getFieldCodes()`（`List<FieldDTO>`）构造 `RoutingField`，填入 `mappingField` 和 `valueExtractType`：

```java
List<RoutingField> routingFields = version.getFieldCodes().stream().map(dto -> {
    RoutingField field = new RoutingField();
    field.setFieldCode(dto.getCode());
    field.setMappingField(dto.getMappingField());
    field.setOutField(dto.getOutField());
    field.setValueExtractType(version.getValueExtractType());
    field.setModelVersionId(version.getId());
    field.setModelVersion(version.getVersion());
    field.setApiUrl(version.getApiUrl());
    field.setApiKey(version.getApiKey());
    field.setConnectTimeout(version.getConnectTimeout());
    field.setReadTimeout(version.getReadTimeout());
    field.setRateLimit(version.getRateLimit());
    return field;
}).collect(Collectors.toList());
```

**非评估场景（sourceType=1，路由解析链）**：
- `PlanRoutingCacheService` / `RouteResolutionService` 链路同步改为从 `version.fieldCodes`（List<FieldDTO>）构造 RoutingField。
- 统一两条链路都从 version 的 FieldDTO 构造，`ModelEngineField` 表不再参与运行时字段映射。

**调用编排**：
- `modelInvokerService.invoke` 去掉 strategy 参数，改传 capabilityCode。
- parser 阶段仍调 `strategy.applyFallback`。

## 7. 删除项清单

- `ModelProtocolTypeEnum`（common/enums/model/）—— 被 ApiClientTypeEnum 替代。
- `OpenApiModelInvoker`（service/inference/invoker/）—— 逻辑迁入 `OpenAiCompletionsInvoker`。
- `OceAgentApi`（service/client/）—— category/similarity 被 MallcooApiClientInvoker 替换，embedding 被 OpenAiEmbeddingInvoker 替换，整体废弃删除。
- 各策略类的 `invoke() / buildPrompt() / protocolType()` 覆写。

## 8. 配置

- service 模块 `config/` 下新建 `OkHttpConfig`，注册 `OkHttpClient` bean。
- `okhttp3` 由 `retrofit-spring-boot-starter` 传递引入（已验证，无需显式加依赖）。
- 连接/读超时：默认值配置，或运行时按 version 的 connectTimeout/readTimeout（与现有 OpenAiChatModel 构造一致）。

## 9. 范围边界

- **纯后端改动**，不涉及前端（`mc-model-web`）。
- **本次只改代码结构**，DB 数据迁移由后台操作人手动修改 version 配置（录入 apiClientType/valueExtractType/userMessage/systemMessage，fieldCodes 改为 FieldDTO 结构）。
- 现有改动（git status 中 7 个文件）作为本次重构基础，在此之上推进。
- `PADDLE_OCR` 协议本次不实现，仅占枚举位。
- 现有 6 个能力域 Controller 接口签名不变，对外行为兼容。

## 10. 影响面与验证

### 变更文件预估

| 模块 | 文件 | 改动 |
|------|------|------|
| common | `ModelProtocolTypeEnum.java` | 删除 |
| pojo | `RoutingField.java` | 新增 mappingField/valueExtractType 字段 |
| service | `ModelInvoker.java`（新增） | 接口定义 |
| service | `OpenAiCompletionsInvoker.java`（新增） | 迁移自 OpenApiModelInvoker |
| service | `OpenAiEmbeddingInvoker.java`（新增） | openai embedding 调用 |
| service | `MallcooApiClientInvoker.java`（新增） | mallcoo 协议调用 |
| service | `OpenApiModelInvoker.java` | 删除 |
| service | `OceAgentApi.java` | 删除 |
| service | `ModelInvokerService.java` | 分发逻辑改造 |
| service | `ResponseParserService.java` | valueExtractType 分支提取 |
| service | `InferenceStrategy.java` | 精简接口 |
| service | 6 个策略类 | 删除覆写 |
| service | `InferenceService.java` | buildSingleVersionPlanRouting + 编排改造 |
| service | `PlanRoutingCacheService` 等 | 路由链路同步 |
| service | `OkHttpConfig.java`（新增） | OkHttpClient bean |

### 验证方式
- 根目录 `mvn -T 1C -DskipTests compile` 必须通过。
- 编译验证防 IDE 缓存假 SUCCESS：改源码后先 `touch` 改动文件强制重编再全量编译。
- 6 个能力域调用链路人工验证（completions / embedding / category / similarity）。
