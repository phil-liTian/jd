# 票据识别策略模式设计

## 概述

将三个票据能力域（票据分类 category_recognition、扫描仪 scanner_recognition、票据识别 receipt_recognition）从统一的 InferencesService 主流程中**以策略模式解耦**，使各能力域在模型调用（prompt 构造）和响应解析（递补/兜底）两个步骤有不同的行为，而其余步骤（校验、幂等、路由、状态聚合、元数据落库）保持通用。

## 背景

### 当前架构

`InferenceService.infer()` 是 12 步统一编排：

```
1. validationService.validate(request)
2. capabilityIdResolver.resolveId(code)         // 6 个常量
3. idempotentService.check(orderNo)
4. routeResolutionService.resolvePlanId(mallId)
5. planRoutingCacheService.resolvePlanRouting(planId)
6. planRoutingCacheService.filterByCapability(planRouting, capabilityId)
7. modelInvokerService.invoke(planRouting, capabilityId, request)
8. responseParserService.parse(versionResults, planRouting, capabilityId, request)
9. response.setStatus(aggregateStatus(fields))
10. metadataPersistenceService.save(...)
11. idempotentService.complete(orderNo, response)
12. return response
```

步骤 7（modelInvoke）和步骤 8（responseParse）目前对所有能力域**完全相同**：
- `buildUserMessage` 硬编码 prompt 文本 `"请识别以下字段，返回JSON：[out_fields...]"`
- `parse` 逐字段提取，无递补/兜底逻辑

### 三个票据能力域的差异

| 能力域 | code | prompt 差异化 | 递补/兜底 |
|--------|------|-------------|---------|
| 票据分类 | `category_recognition` | 分类专用 prompt | 模型漏返字段→兜底默认值 |
| 扫描仪 | `scanner_recognition` | 扫描仪专用 prompt | 模型漏返字段→兜底默认值 |
| 票据识别 | `receipt_recognition` | 票据识别专用 prompt | 模型漏返字段→兜底默认值 |

这些 prompt 具体内容先写死（用户选择 option 1），后续再根据实际 prompt 调整。

### 设计约束

- 三个能力域**无模型组合**：每个能力域单 model_version 内调用，不跨版本合并
- prompt **首期写死**（不在 DB 配置中维护）
- 递补逻辑放在 **ResponseParserService**（用户选择 option a）——降低编排复杂度
- 策略类名按 **capability code** 常量命名：`CategoryRecognitionStrategy`、`ScannerRecognitionStrategy`、`ReceiptRecognitionStrategy`
- 不新增能力域常量：复用 CapabilityIdResolver 6 个常量

## 架构设计

### 策略接口

```
InferenceStrategy（接口）
├── String capabilityCode()                      // 返回 CapabilityIdResolver 常量
├── String buildPrompt(List<RoutingField>)       // 构造该能力域的 prompt 文本
└── void applyFallback(Map<String, FieldResult>) // 递补：为 null 字段赋值默认值
```

`capabilityCode()` 返回 CapabilityIdResolver 常量，使 InferenceService 能按 code 选择策略，无需额外注册表。

### 三个实现

| 实现类 | capabilityCode() 返回值 | 职责 |
|--------|----------------------|------|
| `CategoryRecognitionStrategy` | `"category_recognition"` | 票据分类 prompt + 分类递补 |
| `ScannerRecognitionStrategy` | `"scanner_recognition"` | 扫描仪 prompt + 扫描仪递补 |
| `ReceiptRecognitionStrategy` | `"receipt_recognition"` | 票据识别 prompt + 票据识别递补 |

### 策略注入与选择

```java
// InferenceService 注入
@Autowired
private List<InferenceStrategy> strategies;

// 运行时按 capabilityCode 选择
private InferenceStrategy selectStrategy(String capabilityCode) {
    return strategies.stream()
        .filter(s -> s.capabilityCode().equals(capabilityCode))
        .findFirst()
        .orElseThrow(() -> new BizException(CodeEnum.MODEL_STRATEGY_NOT_FOUND));
}
```

Spring 自动收集所有 `InferenceStrategy` bean 到 List，按 capabilityCode 筛选。

## 数据流

### 步骤 7 改造：ModelInvokerService 注入策略

**改造点**：`buildUserMessage` 当前在 `invokeOne` 内部按版本分组硬编码 prompt（outFields 来自该组的 `groupFields`），需要改为由策略按 `groupFields` 构造。

**关键约束**：prompt 必须在 `invokeOne` 内部、按**每个版本分组**的 `groupFields` 构造——因为不同版本组负责的 out_field 不同，不能在 InferenceService 层构造一个统一 prompt 传给所有版本组。因此把 `InferenceStrategy` 作为参数传入 `invoke`/`invokeOne`，由 `invokeOne` 调 `strategy.buildPrompt(groupFields)`：

```java
// invoke 签名加 strategy 参数，透传给 invokeOne
public Map<Long, VersionInvokeResult> invoke(PlanRouting planRouting, Long capabilityId,
                                              InferenceRequest request, InferenceStrategy strategy) {
    // ... 分组、限流逻辑不变
    futures.add(AsyncUtil.supply(() -> invokeOne(version, groupFields, request, strategy), asyncExecutor));
    // ...
}

// invokeOne 调策略构造 prompt，再传给 buildUserMessage
VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                              InferenceRequest request, InferenceStrategy strategy) {
    try {
        OpenAiChatModel chatModel = buildChatModel(version);
        String promptText = strategy.buildPrompt(groupFields);
        UserMessage userMessage = buildUserMessage(request, promptText);
        ChatResponse response = chatModel.call(new Prompt(List.of(userMessage)));
        // ... 不变
    } catch (Exception e) { ... }
}
```

```java
// buildUserMessage 不再自己拼 outFields 文本，只负责媒体 + 传入 promptText
private UserMessage buildUserMessage(InferenceRequest request, String promptText) {
    List<Media> mediaList = new ArrayList<>();
    // ... 媒体列表构造不变（主图/对比图）
    return UserMessage.builder().text(promptText).media(mediaList).build();
}
```

> `buildUserMessage` 的 `groupFields` 参数移除——out_field 清单已由策略消化进 `promptText`，该方法只保留媒体装配职责。

**InferenceService 中调用**：

```java
// 步骤 7 改为
InferenceStrategy strategy = selectStrategy(capabilityCode);
Map<Long, VersionInvokeResult> invokeResults = modelInvokerService.invoke(
    planRouting, capabilityId, request, strategy);
```

### 步骤 8 改造：ResponseParserService 加递补

**在 `parse()` 方法末尾（步骤 3 逐字段赋值之后、return 之前）插入递补回调**：

```java
public InferenceResponse parse(Map<Long, VersionInvokeResult> versionResults, PlanRouting planRouting,
                               Long capabilityId, InferenceRequest request,
                               InferenceStrategy fallbackStrategy) {
    // ... 现有步骤 1-3 逐字段赋值不变

    // 4. 递补：策略为缺失字段提供默认值
    if (fallbackStrategy != null) {
        fallbackStrategy.applyFallback(result);
    }
    return response;
}
```

**递补时机**：在 `response.setFields(result)` 后、`return response` 前，此时所有字段已完成 status 赋值，策略只需检查 value==null 的字段并设默认值。

**InferenceService 中调用**：

```java
// 步骤 8 改为
InferenceResponse response = responseParserService.parse(
    invokeResults, planRouting, capabilityId, request, strategy);
```

### 完整改造后流程

```java
// InferenceService.infer() 改造后
public InferenceResponse infer(String capabilityCode, InferenceRequest request) {
    // 1-6. 校验、幂等、路由 不变
    validationService.validate(request);
    Long capabilityId = capabilityIdResolver.resolveId(capabilityCode);
    InferenceResponse cached = idempotentService.check(request.getOrderNo());
    if (cached != null) { return cached; }
    Long planId = routeResolutionService.resolvePlanId(request.getMallId());
    PlanRouting planRouting = planRoutingCacheService.resolvePlanRouting(planId);
    planRouting = planRoutingCacheService.filterByCapability(planRouting, capabilityId);

    // 7. 策略选择 + 模型调用（策略注入 invoke，prompt 在每个版本分组内构造）
    InferenceStrategy strategy = selectStrategy(capabilityCode);
    Map<Long, VersionInvokeResult> invokeResults = modelInvokerService.invoke(
        planRouting, capabilityId, request, strategy);

    // 8. 响应解析 + 递补（策略注入 fallback）
    InferenceResponse response = responseParserService.parse(
        invokeResults, planRouting, capabilityId, request, strategy);

    // 9-12. 聚合、落库、幂等回填、返回 不变
    response.setStatus(aggregateStatus(response.getFields()));
    metadataPersistenceService.save(planRouting, capabilityId, fields, request,
        response.getStatus(), representativeErrorCode(fields));
    idempotentService.complete(request.getOrderNo(), response);
    return response;
}

// 策略选择
private InferenceStrategy selectStrategy(String capabilityCode) {
    return strategies.stream()
        .filter(s -> s.capabilityCode().equals(capabilityCode))
        .findFirst()
        .orElseThrow(() -> new BizException(CodeEnum.MODEL_STRATEGY_NOT_FOUND));
}
```

## 接口定义

### InferenceStrategy

```java
package com.jd.mallcoo.service.service.inference.strategy;

public interface InferenceStrategy {

    /** 能力域 code（返回 CapabilityIdResolver 常量） */
    String capabilityCode();

    /**
     * 构造该能力域的 prompt 文本
     * @param groupFields 路由字段组（提供 out_field 清单）
     */
    String buildPrompt(List<RoutingField> groupFields);

    /**
     * 递补兜底：为缺失字段提供默认值（在逐字段 status 赋值后调用）
     * @param fields 当前字段结果（key=out_field），原地修改
     */
    void applyFallback(Map<String, FieldResult> fields);
}
```

### 三个策略实现的 prompt（写死）

**CategoryRecognitionStrategy**:
```
"请识别票据类型，返回JSON：[" + String.join(", ", outFields) + "]"
```

**ScannerRecognitionStrategy**:
```
"请识别扫描仪信息，返回JSON：[" + String.join(", ", outFields) + "]"
```

**ReceiptRecognitionStrategy**:
```
"请识别票据信息，返回JSON：[" + String.join(", ", outFields) + "]"
```

> prompt 文本后续可调整，首期写死即可。

### 递补规则（首期写死）

三个策略的 `applyFallback` 对各 `out_field` 提供默认值：字段 value 为 null 时设默认值。示例：

| out_field | 默认值 | 说明 |
|-----------|--------|------|
| `amount` | `"0"` | 金额缺失兜底为 0 |
| `category` | `"未知"` | 分类未知兜底 |
| `merchant_name` | `""` | 商户名缺失兜底空串 |

> 其他字段默认值后续根据实际需求调整。

## 影响范围

### 修改文件

| 文件 | 改动 | 原因 |
|------|------|------|
| `ModelInvokerService.java` | `invoke()` 和 `invokeOne()` 加 `InferenceStrategy` 参数；`invokeOne` 内调 `strategy.buildPrompt(groupFields)` 构造 prompt；`buildUserMessage` 改为接收 `promptText`（移除 `groupFields` 参数） | prompt 由策略按版本分组构造 |
| `ResponseParserService.java` | `parse()` 加 `InferenceStrategy` 参数，末尾调 `applyFallback` | 递补 |
| `InferenceService.java` | 注入 `List<InferenceStrategy>`；`infer()` 加策略选择 + 把 strategy 传入 invoke/parse | 编排集成 |

### 新增文件

| 文件 | 内容 |
|------|------|
| `InferenceStrategy.java` | 策略接口 |
| `CategoryRecognitionStrategy.java` | 票据分类策略 |
| `ScannerRecognitionStrategy.java` | 扫描仪策略 |
| `ReceiptRecognitionStrategy.java` | 票据识别策略 |

### 需补充

| 文件 | 内容 |
|------|------|
| `CodeEnum.java` | 补充 `MODEL_STRATEGY_NOT_FOUND` 错误码 |

## 实现决策

### 决策 #1：prompt 先写死，不配 DB

`InferenceStrategy.buildPrompt()` 内部直接返回字符串常量，不从 `RoutingField`/`ModelEngineVersion` 的 `system_prompt` 字段读取。后续如需配置化（如 DB 存 prompt 模板），将策略改为读取 `groupFields` 所属 version 的 prompt 字段即可，接口不变。

### 决策 #2：递补放在 ResponseParserService.parse() 末尾

`applyFallback` 在 `parse()` 内调用，而非在 `InferenceService.infer()` 中额外一步。理由：
- `parse()` 已持有字段结果 `Map<String, FieldResult>`，自然承接
- 避免编排层多一步 `strategy.applyFallback(response.getFields())`
- parse 内部流程完整：解析 JSON → 逐字段赋值 status → 递补兜底

### 决策 #3：策略按 capabilityCode 选择，不按 capabilityId

`capabilityCode()` 返回 CapabilityIdResolver 常量字符串，而非 capabilityId（Long）。理由：
- code 是 Controller 层常量，业务语义清晰
- id 需要先 resolve，策略选择早于 resolve 没问题——但 `capabilityCode` 是 Controller 传入的原始 code，不需要解析

### 决策 #4：策略注入使用 Spring List 自动收集

不建 `Map<String, InferenceStrategy>` 注册表。Spring 自动注入 `List<InferenceStrategy>`，运行时按 `capabilityCode()` 过滤。理由：
- 新增策略只需加 `@Service`，零注册
- 三个策略数量少，流式过滤无性能问题

### 决策 #5：传 `InferenceStrategy` 对象而非 prompt 字符串

`invoke`/`invokeOne` 加 `InferenceStrategy` 参数（不是 `String prompt`）。理由：
- prompt 必须在 `invokeOne` 内部按**每个版本分组的 `groupFields`** 构造——不同版本组负责不同 out_field，无法在 InferenceService 层构造一个统一 prompt
- 策略对象同时承载 prompt 构造和递补两个职责，传对象比分别传 prompt 字符串 + fallback 回调更内聚
- 后续如需更多策略能力（如响应后处理），接口扩展即可，无需改 invoke 签名

## 测试

### 测试缝

| 缝 | 类型 | 断言要点 |
|----|------|----------|
| `ModelInvokerServiceTest` | 现有·mock 外部模型 API | 改写：传入策略后 `invokeOne` 调用 `strategy.buildPrompt(groupFields)` 构造的 prompt 文本被正确塞入 UserMessage（mock 中捕获 text，断言包含正确的 out_field 清单） |
| `ResponseParserServiceTest` | 现有·内存 | 改写：验证递补回调 `applyFallback` 被调用时字段值被修改 |
| **`InferenceService.infer()`** | **新增·最高编排缝** | 策略选择正确（按 code 映射到对应策略）、strategy 正确传入 invoke/parse、递补在解析后执行 |

### 编译验证

根目录 `mvn -T 1C -DskipTests compile` 必须通过。

## Out of Scope

- **prompt 配置化**：本期写死，后续如需 DB 存储 prompt 模板再改
- **递补规则动态化**：本期写死在策略代码中，后续如需按字段配置化递补规则再改
- **其他 3 个能力域（check/similarity/embedding）**：本期不涉及
- **模型组合**：本期三个能力域均为单模型，无多版本组合场景