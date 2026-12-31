# 模型调用协议扩展（OcrAgentApi）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 `ModelEngineVersion` 上加 `protocolType` 字段区分调用协议，新增 `OcrAgentInvoker` 支持自定义 JSON 接口（相似度双图 / embedding 单图），补齐 `SimilarityStrategy` / `EmbeddingStrategy`，Controller 补充图片下载转 base64。

**架构:** 运行时按 `InferenceStrategy.protocolType()` 分流：`OPENAI` → 现有 `OpenAiChatModel` 调用，`OCR_AGENT` → `OcrAgentInvoker.invoke`。`ResponseParserService` 复用，零改动。mp 端版本 DTO + Repository 透传 `protocolType`。

**Tech Stack:** Java Spring Boot, Retrofit (`OceAgentApi`), MapStruct (`VersionMapping`), MongDB (`VersionRepository`)

## 全局约束

- `protocolType` null 按 `OPENAI` 处理（向后兼容）
- `InferenceStrategy.protocolType()` 默认返回 `OPENAI`
- `ResponseParserService` / 落库 / 限流链路不得改动
- Controller 图片处理加 `// todo: 临时处理` 注释（对齐 receipt 模式）

---

### Task 1: 枚举 + 实体字段

**Files:**
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/ModelProtocolTypeEnum.java`
- Modify: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineVersion.java`（加 `protocolType` 字段）

**Interfaces:**
- Produces: `ModelProtocolTypeEnum`（`OPENAI(1)` / `OCR_AGENT(2)`，含 `isOcrAgent(Integer code)` 静态方法）
- Produces: `ModelEngineVersion.protocolType` getter/setter

- [ ] **Step 1: 创建 `ModelProtocolTypeEnum`**

```java
package com.jd.mallcoo.common.enums.model;

/**
 * 模型调用协议类型
 *
 * @author mallcoo
 */
public enum ModelProtocolTypeEnum {

    /** openai 标准格式 */
    OPENAI(1, "openai标准"),
    /** ocrAgent 自定义 JSON 格式 */
    OCR_AGENT(2, "ocrAgent自定义JSON");

    private final Integer code;
    private final String desc;

    ModelProtocolTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public Integer getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    /**
     * 是否为 OcrAgent 协议（null 或非 2 视为 false，向后兼容）
     */
    public static boolean isOcrAgent(Integer code) {
        return code != null && code == 2;
    }
}
```

- [ ] **Step 2: `ModelEngineVersion` 加 `protocolType` 字段**

在 `modelKey` 字段后添加：

```java
    /** 调用协议 1-openai标准(默认) 2-ocrAgent自定义JSON */
    @Field("protocol_type")
    private Integer protocolType;
```

在 `modelKey` 的 getter/setter 后添加 getter/setter：

```java
    public Integer getProtocolType() {
        return protocolType;
    }

    public void setProtocolType(Integer protocolType) {
        this.protocolType = protocolType;
    }
```

- [ ] **Step 3: 编译验证**

```bash
mvn -T 1C -DskipTests compile
```

预期：BUILD SUCCESS

- [ ] **Step 4: 提交**

```bash
git add mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/ModelProtocolTypeEnum.java \
        mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineVersion.java
git commit -m "feat: 新增 ModelProtocolTypeEnum 枚举和 ModelEngineVersion.protocolType 字段"
```

---

### Task 2: InferenceStrategy 加 protocolType() 默认方法 + mp 侧 DTO/Repository/Controller 透传

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategy.java`
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/VersionSaveRequest.java`
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/VersionVo.java`
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/VersionRepository.java`

**Interfaces:**
- Consumes: `ModelProtocolTypeEnum`（Task 1）
- Produces: `InferenceStrategy.protocolType()` 默认方法（返回 `OPENAI`）
- Produces: `VersionSaveRequest.protocolType` / `VersionVo.protocolType` getter/setter
- Produces: `VersionRepository.updateVersion` 更新 `protocol_type`

- [ ] **Step 1: `InferenceStrategy` 加默认方法**

```java
    /**
     * 调用协议类型（默认 OPENAI = openai 标准）
     */
    default ModelProtocolTypeEnum protocolType() {
        return ModelProtocolTypeEnum.OPENAI;
    }
```

在 `capabilityCode()` 方法声明后插入。

- [ ] **Step 2: `VersionSaveRequest` 加 `protocolType`**

在 `status` 字段后添加：

```java
    /** 调用协议 1-openai标准 2-ocrAgent自定义JSON */
    @Schema(description = "调用协议 1-openai标准 2-ocrAgent自定义JSON")
    private Integer protocolType;
```

在 `status` getter/setter 后添加 getter/setter。

- [ ] **Step 3: `VersionVo` 加 `protocolType`**

在 `status` 字段后添加：

```java
    /** 调用协议 1-openai标准 2-ocrAgent自定义JSON */
    @Schema(description = "调用协议 1-openai标准 2-ocrAgent自定义JSON")
    private Integer protocolType;
```

在 `status` getter/setter 后添加 getter/setter。

- [ ] **Step 4: `VersionRepository.updateVersion` 加 protocol_type**

在 `update.set("description", request.getDescription())` 后添加：

```java
            update.set("protocol_type", request.getProtocolType());
```

- [ ] **Step 5: 编译验证**

```bash
mvn -T 1C -DskipTests compile
```

预期：BUILD SUCCESS

- [ ] **Step 6: 提交**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategy.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/VersionSaveRequest.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/VersionVo.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/VersionRepository.java
git commit -m "feat: InferenceStrategy 加 protocolType 默认方法，mp 端 DTO/Repository 透传"
```

---

### Task 3: 新增 SimilarityStrategy / EmbeddingStrategy

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/SimilarityRecognitionStrategy.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/EmbeddingRecognitionStrategy.java`

**Interfaces:**
- Consumes: `InferenceStrategy.protocolType()`（Task 2）
- Produces: `SimilarityRecognitionStrategy`（`capabilityCode()` → `ABILITY_CODE_SIMILARITY`）
- Produces: `EmbeddingRecognitionStrategy`（`capabilityCode()` → `ABILITY_CODE_EMBEDDING`）

两个 Strategy `protocolType()` 覆盖返回 `OCR_AGENT`，`buildPrompt`/`applyFallback` 首期写死空动作（与现有策略一致，具体 prompt 语义后续补充）。

- [ ] **Step 1: 创建 `SimilarityRecognitionStrategy`**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.common.enums.model.ModelProtocolTypeEnum;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.apache.commons.lang3.tuple.Pair;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Map;

/**
 * 相似度识别策略
 *
 * @author mallcoo
 */
@Service
public class SimilarityRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_SIMILARITY;
    }

    @Override
    public ModelProtocolTypeEnum protocolType() {
        return ModelProtocolTypeEnum.OCR_AGENT;
    }

    @Override
    public Pair<String, String> buildPrompt(List<RoutingField> groupFields) {
        // 首期写死空 prompt（具体语义后续补充）
        return Pair.of("", "");
    }

    @Override
    public void applyFallback(Map<String, FieldResult> fields) {
        // 首期无递补兜底
    }
}
```

- [ ] **Step 2: 创建 `EmbeddingRecognitionStrategy`**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.common.enums.model.ModelProtocolTypeEnum;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.apache.commons.lang3.tuple.Pair;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Map;

/**
 * embedding识别策略
 *
 * @author mallcoo
 */
@Service
public class EmbeddingRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_EMBEDDING;
    }

    @Override
    public ModelProtocolTypeEnum protocolType() {
        return ModelProtocolTypeEnum.OCR_AGENT;
    }

    @Override
    public Pair<String, String> buildPrompt(List<RoutingField> groupFields) {
        // 首期写死空 prompt（具体语义后续补充）
        return Pair.of("", "");
    }

    @Override
    public void applyFallback(Map<String, FieldResult> fields) {
        // 首期无递补兜底
    }
}
```

- [ ] **Step 3: 编译验证**

```bash
mvn -T 1C -DskipTests compile
```

预期：BUILD SUCCESS

- [ ] **Step 4: 提交**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/SimilarityRecognitionStrategy.java \
        mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/EmbeddingRecognitionStrategy.java
git commit -m "feat: 新增 SimilarityRecognitionStrategy / EmbeddingRecognitionStrategy"
```

---

### Task 4: 新增 OcrAgentInvoker + ModelInvokerService 协议分支

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OcrAgentInvoker.java`
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OpenApiModelInvokerService.java`

**Interfaces:**
- Consumes: `OceAgentApi`（已有），`ModelProtocolTypeEnum`（Task 1），`InferenceStrategy.protocolType()`（Task 2），`VersionInvokeResult`
- Produces: `OcrAgentInvoker.invoke(version, request, capabilityCode)` → `VersionInvokeResult`
- Produces: `OpenApiModelInvokerService.invokeOne` 加 `if (OCR_AGENT == strategy.protocolType())` 分支

- [ ] **Step 1: 创建 `OcrAgentInvoker`**

需要确认文件当前已有 `OpenApiModelInvokerService.java`（原 `ModelInvokerService.java`）。新建 `OcrAgentInvoker.java`：

```java
package com.jd.mallcoo.service.service.inference.invoker;

import com.alibaba.fastjson2.JSON;
import com.alibaba.fastjson2.JSONObject;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.service.client.OcrAgentApi;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * OcrAgentApi 协议调用器：构造自定义 JSON 请求体、调用 Retrofit 客户端、序列化 data 为 content。
 *
 * @author mallcoo
 */
@Component
public class OcrAgentInvoker {
    private static final Logger logger = LoggerFactory.getLogger(OcrAgentInvoker.class);

    @Autowired
    private OcrAgentApi ocrAgentApi;

    /**
     * 调用 OcrAgentApi 自定义 JSON 接口。
     *
     * @param version        模型版本（取 api_url 为完整地址）
     * @param request        识别请求（含图片 base64）
     * @param capabilityCode 能力域 code（区分相似度双图 / embedding 单图）
     * @return 成功→content=data 序列化；失败→fail with errorCode
     */
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        // 1. 按能力域构造请求体
        JSONObject body = new JSONObject();
        if (CapabilityIdResolver.ABILITY_CODE_SIMILARITY.equals(capabilityCode)) {
            body.put("image", request.getImageByteData());
            body.put("compare_image", request.getCompareImageByteData());
        } else {
            body.put("image", request.getImageByteData());
        }
        // 2. 调用 OcrAgentApi（api_url 存完整地址）
        ResultVO<JSON> res = ocrAgentApi.get(version.getApiUrl(), body);
        // 3. code==1 成功 → data 序列化为 content；失败 → fail
        if (res == null || res.code != 1) {
            logger.error("OcrAgentApi 调用失败 modelVersionId={}, apiUrl={}, code={}",
                    version.getId(), version.getApiUrl(), res != null ? res.code : null);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
        String content = JSON.toJSONString(res.data);
        logger.debug("OcrAgentApi 调用成功 modelVersionId={}, content={}", version.getId(), content);
        return VersionInvokeResult.success(content);
    }
}
```

- [ ] **Step 2: `OpenApiModelInvokerService.invokeOne` 加协议分支**

读取现有 `OpenApiModelInvokerService.java`（原 `ModelInvokerService.java`），注入 `OcrAgentInvoker`，修改 `invokeOne`：

```java
    @Autowired
    private OcrAgentInvoker ocrAgentInvoker;

    /**
     * 单版本调用（fail-soft 最小单元）：按协议类型分流。
     * OCR_AGENT→OcrAgentInvoker；OPENAI→现有 OpenAiChatModel 调用。
     * 可见性为包级以支持测试覆写模拟成败。
     */
    VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                                  InferenceRequest request, InferenceStrategy strategy) {
        try {
            if (ModelProtocolTypeEnum.OCR_AGENT == strategy.protocolType()) {
                return ocrAgentInvoker.invoke(version, request, strategy.capabilityCode());
            }
            OpenAiChatModel chatModel = buildChatModel(version);
            Pair<String, String> promptTextpair = strategy.buildPrompt(groupFields);
            UserMessage userMessage = buildUserMessage(request, promptTextpair.getLeft());
            SystemMessage systemMessage = SystemMessage.builder().text(promptTextpair.getRight()).build();
            ChatResponse response = chatModel.call(new Prompt(List.of(userMessage, systemMessage)));
            String content = response.getResult().getOutput().getText();
            logger.debug("模型调用成功 modelVersionId={}, content={}", version.getId(), content);
            return VersionInvokeResult.success(content);
        } catch (Exception e) {
            logger.error("模型调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }
```

需要补充 `ModelProtocolTypeEnum` 的 import：

```java
import com.jd.mallcoo.common.enums.model.ModelProtocolTypeEnum;
```

- [ ] **Step 3: 编译验证**

```bash
mvn -T 1C -DskipTests compile
```

预期：BUILD SUCCESS

- [ ] **Step 4: 提交**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OcrAgentInvoker.java \
        mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OpenApiModelInvokerService.java
git commit -m "feat: 新增 OcrAgentInvoker，OpenApiModelInvokerService 按 protocolType 分流"
```

---

### Task 5: Controller similarity/embedding 补图片下载转 base64

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/controller/InferenceController.java`

**Interfaces:**
- Consumes: `InferenceService.infer(capabilityCode, request)`（已有）
- Consumes: `ImageUtil.ConvertToByteByUrl`（已有）
- Output: `POST /inference/similarity` 和 `POST /inference/embedding` 补图片 base64

- [ ] **Step 1: 修改 `similarly` / `embedding` Controller 方法**

```java
    /**
     * 相似度识别（双图）
     */
    @PostMapping("similarity")
    public BizResult<InferenceResponse> similarity(@RequestBody @Valid InferenceRequest request) {
        // todo: 临时处理
        request.setImageByteData(Base64.getEncoder().encodeToString(ConvertToByteByUrl(request.getImageUrl())));
        request.setCompareImageByteData(Base64.getEncoder().encodeToString(ConvertToByteByUrl(request.getCompareImageUrl())));
        return BizResultUtil.success(inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_SIMILARITY, request));
    }

    /**
     * embedding识别
     */
    @PostMapping("embedding")
    public BizResult<InferenceResponse> embedding(@RequestBody @Valid InferenceRequest request) {
        // todo: 临时处理
        request.setImageByteData(Base64.getEncoder().encodeToString(ConvertToByteByUrl(request.getImageUrl())));
        return BizResultUtil.success(inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_EMBEDDING, request));
    }
```

- [ ] **Step 2: 编译验证**

```bash
mvn -T 1C -DskipTests compile
```

预期：BUILD SUCCESS

- [ ] **Step 3: 提交**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/controller/InferenceController.java
git commit -m "feat: Controller 补 similarity/embedding 图片下载转 base64"
```

---

### Task 6: 编译全量验证

**Files:** 无代码改动

- [ ] **Step 1: touch 源文件 + 全量编译**

```bash
find . -name "*.java" -newer mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/ModelProtocolTypeEnum.java -exec touch {} + 2>/dev/null; mvn -T 1C -DskipTests compile
```

预期：BUILD SUCCESS（若非，逐一排查编译错误）

- [ ] **Step 2: 检查 git 状态**

```bash
git status --short
```

确认无预期外的改动文件。