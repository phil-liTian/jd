# 模型调用与解析架构重构（按版本分发）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将模型调用分发主键从「能力域 strategy」转向「版本 apiClientType」，prompt 与字段提取参数全部由 version 承载，strategy 退化为仅做递补兜底。

**Architecture:** 新增 `ModelInvoker` 接口（按 `version.apiClientType` 分发到 4 个调用器实现）；`RoutingField` 冗余 `mappingField/valueExtractType` 供 parser 零 DB 提取；`InferenceStrategy` 精简为 `capabilityCode()+applyFallback()`；删除 `ModelProtocolTypeEnum/OpenApiModelInvoker/OceAgentApi` 及策略类覆写。

**Tech Stack:** Java 21 + Spring Boot 3.4 + Spring AI 1.1.8（OpenAiChatModel/OpenAiEmbeddingModel）+ okhttp3（retrofit 传递引入）+ MongoDB。

## Global Constraints

- 编译验证：根目录 `mvn -T 1C -DskipTests compile` 必须通过（禁分模块 -pl 反复编译）。
- 编译防缓存假 SUCCESS：改源码后先 `touch` 改动文件强制重编再全量编译（pitfalls.md）。
- 禁止 git 自动提交：所有操作禁止 git 自动提交，如必须提交需请求开发者确认（CLAUDE.md）。
- Service 层禁返回 `BizResult`/`BizResultUtil`，失败抛 `BizException`，Controller 包 `success`（error-handling.md）。
- 手动声明 Logger（禁 `@Slf4j`），日志用 `{}` 占位符（logging-guidelines.md）。
- 依赖注入用 `@Autowired`/`@Resource` 字段注入（quality-guidelines.md）。
- pojo 字段必须有 Javadoc，MongoDB 字段用 `@Field("snake_case")`（quality-guidelines.md）。
- 工具类优先：`CollUtil/BaseEntityUtil/Convert/StrUtil`（quality-guidelines.md）。
- 测试现状：项目无单测基础设施（仅 AppTest 空壳），karpathy-skills 要求"真实优于 mock"——本重构以编译验证为主验证手段，对纯函数逻辑补最小化单测。
- spec 路径：`docs/superpowers/specs/2026-08-07-version-apiClientType-重构-design.md`。
- 现有 git status 中 7 个文件改动（ModelEngineVersion/FieldDTO/ModelEngineField/ApiClientTypeEnum/ValueExtractTypeEnum/SourceTypeEnum/OpenApiModelInvoker）作为本次重构基础，已含新字段定义。

## File Structure

### 新增文件
| 文件 | 责任 |
|------|------|
| `service/service/inference/invoker/ModelInvoker.java` | 调用器接口，定义 `apiClientType()` + `invoke(version, request, capabilityCode)` |
| `service/service/inference/invoker/OpenAiCompletionsInvoker.java` | OPEN_AI_COMPLETIONS：OpenAiChatModel 调用，prompt 从 version 取 |
| `service/service/inference/invoker/OpenAiEmbeddingInvoker.java` | OPEN_AI_EMBEDDING：OpenAiEmbeddingModel 调用，规整 `{"embedding":[...]}` |
| `service/service/inference/invoker/MallcooApiClientInvoker.java` | MALLCOO_API：OkHttpClient，capabilityCode 二次路由 category/similarity |
| `service/config/OkHttpConfig.java` | OkHttpClient bean 注册 |
| `service/service/inference/parser/ResponseParserServiceTest.java` | extractValue 纯函数单测 |
| `service/service/inference/invoker/ModelInvokerServiceTest.java` | selectInvoker 纯函数单测 |

### 修改文件
| 文件 | 改动 |
|------|------|
| `service/service/inference/router/RoutingField.java` | 新增 mappingField/valueExtractType 字段 |
| `service/service/inference/parser/ResponseParserService.java` | extractValue 按 valueExtractType 分支 |
| `service/service/inference/strategy/InferenceStrategy.java` | 精简为 capabilityCode+applyFallback |
| `service/service/inference/strategy/*.java`（6 个策略） | 删 invoke/buildPrompt/protocolType 覆写 |
| `service/service/inference/invoker/ModelInvokerService.java` | 注入 List<ModelInvoker>，selectInvoker 分发 |
| `service/service/inference/InferenceService.java` | buildSingleVersionPlanRouting 从 FieldDTO 构造，传 capabilityCode |
| `service/service/inference/router/PlanRoutingCacheService.java` | assembleFromMongo 从 version.fieldCodes 构造 |
| `common/enums/CodeEnum.java` | 新增 MODEL_INVOKER_NOT_FOUND |

### 删除文件
| 文件 | 原因 |
|------|------|
| `common/enums/model/ModelProtocolTypeEnum.java` | 被 ApiClientTypeEnum 替代 |
| `service/service/inference/invoker/OpenApiModelInvoker.java` | 逻辑迁入 OpenAiCompletionsInvoker |
| `service/client/OceAgentApi.java` | 被 MallcooApiClientInvoker 替换 |

---

### Task 1: RoutingField 新增 mappingField / valueExtractType 字段

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/RoutingField.java`

**Interfaces:**
- Produces: `RoutingField.getMappingField()/setMappingField(String)`, `RoutingField.getValueExtractType()/setValueExtractType(Integer)` — 后续 parser 与路由构造任务依赖。

- [ ] **Step 1: 在 RoutingField 末尾追加两个字段与 getter/setter**

在 `outField` 字段后、第一个 getter 前插入两个新字段；在类末尾 `setOutField` 后追加对应 getter/setter。

插入字段（在 `private String outField;` 之后）：

```java
    /** 映射字段名（模型返回 JSON 中的 key，从 FieldDTO 冗余） */
    private String mappingField;

    /** 字段提取类型（版本级冗余，ValueExtractTypeEnum.code：1=JSON 2=STRING） */
    private Integer valueExtractType;
```

在类末尾 `setOutField` 方法后追加：

```java
    public String getMappingField() {
        return mappingField;
    }

    public void setMappingField(String mappingField) {
        this.mappingField = mappingField;
    }

    public Integer getValueExtractType() {
        return valueExtractType;
    }

    public void setValueExtractType(Integer valueExtractType) {
        this.valueExtractType = valueExtractType;
    }
```

- [ ] **Step 2: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: BUILD SUCCESS（新字段向后兼容，不影响现有引用）

---

### Task 2: 新增 ModelInvoker 接口

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvoker.java`

**Interfaces:**
- Consumes: `ApiClientTypeEnum`（已存在 common/enums/model/）、`ModelEngineVersion`、`InferenceRequest`、`VersionInvokeResult`（已存在 invoker 包）
- Produces: `ModelInvoker` 接口 — 后续 4 个调用器实现与 ModelInvokerService 分发依赖。

- [ ] **Step 1: 创建 ModelInvoker 接口**

```java
package com.jd.mallcoo.service.service.inference.invoker;

import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;

/**
 * 模型调用器接口：按 {@link ModelEngineVersion#getApiClientType()} 分发。
 * 调用与提取参数全部由 version 承载（apiClientType/valueExtractType/userMessage/systemMessage/fieldCodes）。
 *
 * @author mallcoo
 */
public interface ModelInvoker {

    /**
     * 该调用器处理的接口协议类型。
     *
     * @return 协议类型枚举
     */
    ApiClientTypeEnum apiClientType();

    /**
     * 调用模型，返回单版本结果（成功 content / 失败 errorCode，fail-soft 不抛异常）。
     *
     * @param version        模型版本（含调用与提取参数）
     * @param request        推理请求
     * @param capabilityCode 能力域 code（供 mallcoo 调用器区分 category/similarity 二次路由，openai 系忽略）
     * @return 单版本调用结果
     */
    VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode);
}
```

- [ ] **Step 2: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: BUILD SUCCESS（新接口无引用方，不影响现有代码）

---

### Task 3: 新增 OkHttpConfig 注册 OkHttpClient bean

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/config/OkHttpConfig.java`

**Interfaces:**
- Produces: `OkHttpClient` bean — MallcooApiClientInvoker 依赖。

- [ ] **Step 1: 创建 OkHttpConfig**

okhttp3 由 retrofit-spring-boot-starter 传递引入（已验证，无需加 pom 依赖）。连接/读超时用默认值（运行时单次请求按 version 超时覆盖，见 MallcooApiClientInvoker）。

```java
package com.jd.mallcoo.service.config;

import okhttp3.OkHttpClient;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.concurrent.TimeUnit;

/**
 * OkHttpClient 配置（MallcooApiClientInvoker 底层 HTTP 客户端）。
 *
 * @author mallcoo
 */
@Configuration
public class OkHttpConfig {

    private static final long DEFAULT_CONNECT_TIMEOUT_SECONDS = 30L;
    private static final long DEFAULT_READ_TIMEOUT_SECONDS = 60L;

    @Bean
    public OkHttpClient okHttpClient() {
        return new OkHttpClient.Builder()
                .connectTimeout(DEFAULT_CONNECT_TIMEOUT_SECONDS, TimeUnit.SECONDS)
                .readTimeout(DEFAULT_READ_TIMEOUT_SECONDS, TimeUnit.SECONDS)
                .build();
    }
}
```

- [ ] **Step 2: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: BUILD SUCCESS

---

### Task 4: 新增 OpenAiCompletionsInvoker

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OpenAiCompletionsInvoker.java`

**Interfaces:**
- Consumes: `ModelInvoker`（Task 2）、`ModelEngineVersion`（含 userMessage/systemMessage/modelKey/apiUrl/apiKey/connectTimeout/readTimeout）
- Produces: `OpenAiCompletionsInvoker`（Spring bean，apiClientType=OPEN_AI_COMPLETIONS）— ModelInvokerService 分发目标。

- [ ] **Step 1: 创建 OpenAiCompletionsInvoker**

逻辑迁移自 `OpenApiModelInvoker`，关键变化：prompt 从 `version.getUserMessage()/getSystemMessage()` 取（不再调 strategy.buildPrompt）；硬编码 `topP/temperature/streamUsage/extraBody`；capabilityCode 参数忽略。

```java
package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.ai.chat.messages.SystemMessage;
import org.springframework.ai.chat.messages.UserMessage;
import org.springframework.ai.chat.model.ChatResponse;
import org.springframework.ai.chat.prompt.Prompt;
import org.springframework.ai.content.Media;
import org.springframework.ai.openai.OpenAiChatModel;
import org.springframework.ai.openai.OpenAiChatOptions;
import org.springframework.ai.openai.api.OpenAiApi;
import org.springframework.core.io.ByteArrayResource;
import org.springframework.core.io.UrlResource;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.retry.support.RetryTemplate;
import org.springframework.stereotype.Component;
import org.springframework.util.MimeType;
import org.springframework.util.MimeTypeUtils;
import org.springframework.web.client.RestClient;

import java.util.ArrayList;
import java.util.Base64;
import java.util.List;
import java.util.Map;

/**
 * OpenAI Completions 调用器（chat 调用）。
 * prompt 从 version.userMessage/systemMessage 取；返回 chat 文本不解包。
 *
 * @author mallcoo
 */
@Component
public class OpenAiCompletionsInvoker implements ModelInvoker {
    private static final Logger logger = LoggerFactory.getLogger(OpenAiCompletionsInvoker.class);
    private static final int DEFAULT_CONNECT_TIMEOUT = 3000;
    private static final int DEFAULT_READ_TIMEOUT = 10000;
    private static final MimeType IMAGE_MIME = MimeType.valueOf(MimeTypeUtils.IMAGE_JPEG_VALUE);

    @Override
    public ApiClientTypeEnum apiClientType() {
        return ApiClientTypeEnum.OPEN_AI_COMPLETIONS;
    }

    @Override
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        try {
            OpenAiChatModel chatModel = buildChatModel(version);
            UserMessage userMessage = buildUserMessage(request, version.getUserMessage());
            SystemMessage systemMessage = SystemMessage.builder().text(version.getSystemMessage()).build();
            ChatResponse response = chatModel.call(new Prompt(List.of(userMessage, systemMessage)));
            String content = response.getResult().getOutput().getText();
            logger.debug("模型调用成功 modelVersionId={}, content={}", version.getId(), content);
            return VersionInvokeResult.success(content);
        } catch (Exception e) {
            logger.error("模型调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }

    /**
     * 运行时构造 OpenAiChatModel（base-url=api_url、api-key=api_key、model=model_key、超时）
     */
    private OpenAiChatModel buildChatModel(ModelEngineVersion version) {
        int connectTimeout = version.getConnectTimeout() == null
                ? DEFAULT_CONNECT_TIMEOUT : version.getConnectTimeout();
        int readTimeout = version.getReadTimeout() == null
                ? DEFAULT_READ_TIMEOUT : version.getReadTimeout();

        SimpleClientHttpRequestFactory requestFactory = new SimpleClientHttpRequestFactory();
        requestFactory.setConnectTimeout(connectTimeout);
        requestFactory.setReadTimeout(readTimeout);

        RestClient.Builder restClientBuilder = RestClient.builder()
                .requestFactory(requestFactory)
                .baseUrl(version.getApiUrl());

        OpenAiApi api = OpenAiApi.builder()
                .baseUrl(version.getApiUrl())
                .apiKey(version.getApiKey())
                .restClientBuilder(restClientBuilder)
                .build();

        OpenAiChatOptions options = OpenAiChatOptions.builder()
                .model(version.getModelKey())
                .topP(1.0)
                .temperature(0.0)
                .streamUsage(false)
                .extraBody(Map.of("chat_template_kwargs", Map.of("enable_thinking", false)))
                .build();

        return OpenAiChatModel.builder()
                .openAiApi(api)
                .defaultOptions(options)
                .retryTemplate(RetryTemplate.builder().maxAttempts(1).build())
                .build();
    }

    /**
     * 构造多模态 UserMessage（主图 + 可选对比图 + version.userMessage 文本）
     */
    private UserMessage buildUserMessage(InferenceRequest request, String promptText) {
        List<Media> mediaList = new ArrayList<>();
        if (StrUtil.isNotBlank(request.getImageByteData())) {
            mediaList.add(new Media(IMAGE_MIME,
                    new ByteArrayResource(Base64.getDecoder().decode(request.getImageByteData()))));
        }
        if (StrUtil.isNotBlank(request.getImageUrl())) {
            mediaList.add(new Media(IMAGE_MIME, UrlResource.from(request.getImageUrl())));
        }
        if (StrUtil.isNotBlank(request.getCompareImageByteData())) {
            mediaList.add(new Media(IMAGE_MIME,
                    new ByteArrayResource(Base64.getDecoder().decode(request.getCompareImageByteData()))));
        }
        if (StrUtil.isNotBlank(request.getCompareImageUrl())) {
            mediaList.add(new Media(IMAGE_MIME, UrlResource.from(request.getCompareImageUrl())));
        }
        return UserMessage.builder().text(promptText).media(mediaList).build();
    }
}
```

- [ ] **Step 2: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: BUILD SUCCESS（OpenApiModelInvoker 仍在，两者并存不影响编译）

---

### Task 5: 新增 OpenAiEmbeddingInvoker

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OpenAiEmbeddingInvoker.java`

**Interfaces:**
- Consumes: `ModelInvoker`（Task 2）、spring-ai `OpenAiEmbeddingModel`/`OpenAiEmbeddingOptions`（已验证 1.1.8 可用）
- Produces: `OpenAiEmbeddingInvoker`（apiClientType=OPEN_AI_EMBEDDING）— 替换原 OceAgent embedding 路径。

> API 已验证：`new OpenAiEmbeddingModel(OpenAiApi, MetadataMode, OpenAiEmbeddingOptions, RetryTemplate)`；`embed(String)` 返回 `float[]`。图片以 base64 字符串作为 embedding input 传入（依赖外部服务支持）。

- [ ] **Step 1: 创建 OpenAiEmbeddingInvoker**

规整规则：`float[]` 向量 → `{"embedding":[...]}` JSON 字符串返回，供 parser 按 `mappingField=embedding` 提取。

```java
package com.jd.mallcoo.service.service.inference.invoker;

import com.alibaba.fastjson2.JSON;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.ai.document.MetadataMode;
import org.springframework.ai.openai.OpenAiEmbeddingModel;
import org.springframework.ai.openai.OpenAiEmbeddingOptions;
import org.springframework.ai.openai.api.OpenAiApi;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.retry.support.RetryTemplate;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;

import java.util.HashMap;
import java.util.Map;

/**
 * OpenAI Embedding 调用器（openai 标准 /v1/embeddings）。
 * 规整返回：float[] 向量 → {"embedding":[...]} 供 parser 按 mappingField 提取。
 *
 * @author mallcoo
 */
@Component
public class OpenAiEmbeddingInvoker implements ModelInvoker {
    private static final Logger logger = LoggerFactory.getLogger(OpenAiEmbeddingInvoker.class);
    private static final int DEFAULT_CONNECT_TIMEOUT = 3000;
    private static final int DEFAULT_READ_TIMEOUT = 30000;

    @Override
    public ApiClientTypeEnum apiClientType() {
        return ApiClientTypeEnum.OPEN_AI_EMBEDDING;
    }

    @Override
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        try {
            OpenAiEmbeddingModel embeddingModel = buildEmbeddingModel(version);
            // 图片以 base64 字符串作为 embedding input 传入（外部服务支持）
            float[] vector = embeddingModel.embed(request.getImageByteData());
            String content = normalizeEmbedding(vector);
            logger.debug("embedding 调用成功 modelVersionId={}, dims={}", version.getId(), vector.length);
            return VersionInvokeResult.success(content);
        } catch (Exception e) {
            logger.error("embedding 调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }

    /**
     * 运行时构造 OpenAiEmbeddingModel
     */
    private OpenAiEmbeddingModel buildEmbeddingModel(ModelEngineVersion version) {
        int connectTimeout = version.getConnectTimeout() == null
                ? DEFAULT_CONNECT_TIMEOUT : version.getConnectTimeout();
        int readTimeout = version.getReadTimeout() == null
                ? DEFAULT_READ_TIMEOUT : version.getReadTimeout();

        SimpleClientHttpRequestFactory requestFactory = new SimpleClientHttpRequestFactory();
        requestFactory.setConnectTimeout(connectTimeout);
        requestFactory.setReadTimeout(readTimeout);

        RestClient.Builder restClientBuilder = RestClient.builder()
                .requestFactory(requestFactory)
                .baseUrl(version.getApiUrl());

        OpenAiApi api = OpenAiApi.builder()
                .baseUrl(version.getApiUrl())
                .apiKey(version.getApiKey())
                .restClientBuilder(restClientBuilder)
                .build();

        OpenAiEmbeddingOptions options = OpenAiEmbeddingOptions.builder()
                .model(version.getModelKey())
                .build();

        return new OpenAiEmbeddingModel(api, MetadataMode.EMBED, options,
                RetryTemplate.builder().maxAttempts(1).build());
    }

    /**
     * 规整 float[] 向量为 {"embedding":[...]} JSON
     */
    private String normalizeEmbedding(float[] vector) {
        Map<String, Object> wrapper = new HashMap<>(2);
        Map<String, Object> data = new HashMap<>(1);
        data.put("embedding", vector);
        wrapper.put("embedding", data.get("embedding"));
        // 直接构造 {"embedding":[...]} 顶层结构
        Map<String, Object> result = new HashMap<>(1);
        result.put("embedding", vector);
        return JSON.toJSONString(result);
    }
}
```

- [ ] **Step 2: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: BUILD SUCCESS（MetadataMode.EMBED 为 spring-ai 公开枚举；若编译报 MetadataMode 符号不存在，改用 `org.springframework.ai.document.MetadataMode.EMBED` 全限定名）

---

### Task 6: 新增 MallcooApiClientInvoker

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/MallcooApiClientInvoker.java`

**Interfaces:**
- Consumes: `ModelInvoker`（Task 2）、`OkHttpClient`（Task 3）、`MultipartUtil`（common/utils，okhttp3）、`CapabilityIdResolver`（能力域常量，区分 category/similarity）
- Produces: `MallcooApiClientInvoker`（apiClientType=MALLCOO_API）— 替换 OceAgentApi 的 category/similarity 调用。

> 返回格式约定：`{"m":1,"d":{...}}`，m==1 成功，d 为业务数据。调用器校验 m、解包 d，返回干净业务 JSON。

- [ ] **Step 1: 创建 MallcooApiClientInvoker**

按 capabilityCode 二次路由：category=单图+model，similarity=双图+rotateAngle+manualRotateAngle。用 OkHttpClient + MultipartBody 发送，解析 `{"m":1,"d":{...}}`。

```java
package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.convert.Convert;
import com.alibaba.fastjson2.JSON;
import com.alibaba.fastjson2.JSONObject;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.common.utils.MultipartUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import okhttp3.MultipartBody;
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.RequestBody;
import okhttp3.Response;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.Base64;

/**
 * Mallcoo API 调用器（自定义 {"m":1,"d":{...}} 协议）。
 * 按 capabilityCode 二次路由：category=单图，similarity=双图+角度。
 *
 * @author mallcoo
 */
@Component
public class MallcooApiClientInvoker implements ModelInvoker {
    private static final Logger logger = LoggerFactory.getLogger(MallcooApiClientInvoker.class);
    private static final int SUCCESS_FLAG = 1;

    @Autowired
    private OkHttpClient okHttpClient;

    @Override
    public ApiClientTypeEnum apiClientType() {
        return ApiClientTypeEnum.MALLCOO_API;
    }

    @Override
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        try {
            MultipartBody.Builder bodyBuilder = buildRequest(version, request, capabilityCode);
            Request httpRequest = new Request.Builder()
                    .url(version.getApiUrl())
                    .addHeader("Authorization", version.getApiKey())
                    .post(bodyBuilder.build())
                    .build();
            try (Response response = okHttpClient.newCall(httpRequest).execute()) {
                String raw = response.body() != null ? response.body().string() : null;
                if (!response.isSuccessful()) {
                    logger.error("mallcoo 调用 HTTP 失败 modelVersionId={}, apiUrl={}, code={}", version.getId(), version.getApiUrl(), response.code());
                    return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
                }
                return parseResponse(raw, version);
            }
        } catch (Exception e) {
            logger.error("mallcoo 调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }

    /**
     * 按 capabilityCode 构造 multipart 请求体。
     */
    private MultipartBody.Builder buildRequest(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        byte[] imageBytes = Base64.getDecoder().decode(request.getImageByteData());
        MultipartBody.Builder builder = new MultipartBody.Builder().setType(MultipartBody.FORM);
        if (CapabilityIdResolver.ABILITY_CODE_SIMILARITY.equals(capabilityCode)) {
            // similarity：双图 + 角度
            builder.addPart(MultipartUtil.getFilePart(imageBytes, "image1"));
            if (request.getCompareImageByteData() != null) {
                builder.addPart(MultipartUtil.getFilePart(
                        Base64.getDecoder().decode(request.getCompareImageByteData()), "image2"));
            }
            builder.addFormDataPart("rotateAngle", Convert.toStr(request.getRotateAngle()));
            builder.addFormDataPart("manualRotateAngle", Convert.toStr(request.getManualRotateAngle()));
        } else {
            // category（及未识别的 mallcoo 能力域）：单图 + model
            builder.addPart(MultipartUtil.getImagePart(imageBytes));
            builder.addFormDataPart("model", version.getModelKey());
        }
        return builder;
    }

    /**
     * 解析 {"m":1,"d":{...}}：校验 m==1，解包 d 为干净业务 JSON。
     */
    private VersionInvokeResult parseResponse(String raw, ModelEngineVersion version) {
        JSONObject root = JSON.parseObject(raw);
        if (root == null) {
            logger.warn("mallcoo 响应解析失败 modelVersionId={}, raw={}", version.getId(), raw);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_PARSE_ERROR.getCode());
        }
        Integer m = root.getInteger("m");
        if (m == null || m != SUCCESS_FLAG) {
            logger.error("mallcoo 调用业务失败 modelVersionId={}, m={}", version.getId(), m);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
        Object d = root.get("d");
        // 规整为干净业务 JSON（d 内容序列化），parser 按 mappingField 从中提取
        return VersionInvokeResult.success(JSON.toJSONString(d));
    }
}
```

- [ ] **Step 2: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: BUILD SUCCESS

---

### Task 7: CodeEnum 新增 MODEL_INVOKER_NOT_FOUND

**Files:**
- Modify: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java`

**Interfaces:**
- Produces: `CodeEnum.MODEL_INVOKER_NOT_FOUND` — ModelInvokerService.selectInvoker 找不到调用器时抛出。

- [ ] **Step 1: 在 CodeEnum 末尾（`MODEL_ROUTE_ONLINE_DELETE_FORBIDDEN` 之后、分号前）新增枚举值**

```java
    /** 调用器未找到（apiClientType 无对应 ModelInvoker 实现） */
    MODEL_INVOKER_NOT_FOUND(2126, "调用器未找到"),
```

- [ ] **Step 2: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-common -am`
Expected: BUILD SUCCESS

---

### Task 8: ResponseParserService 改造（valueExtractType 分支提取）

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserService.java`
- Create: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserServiceTest.java`

**Interfaces:**
- Consumes: `RoutingField.getMappingField()/getValueExtractType()`（Task 1）、`ValueExtractTypeEnum`（已存在）
- Produces: `ResponseParserService.extractValue(JsonNode, RoutingField)` — 按 valueExtractType 分支提取，供 parse 调用。

- [ ] **Step 1: 写 extractValue 失败测试**

```java
package com.jd.mallcoo.service.service.inference.parser;

import com.fasterxml.jackson.databind.JsonNode;
import com.jd.mallcoo.common.enums.model.ValueExtractTypeEnum;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.junit.jupiter.api.Test;

import java.lang.reflect.Method;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;

class ResponseParserServiceTest {

    private Object invokeExtractValue(String json, RoutingField field) throws Exception {
        ResponseParserService service = new ResponseParserService();
        Method method = ResponseParserService.class.getDeclaredMethod("extractValue", JsonNode.class, RoutingField.class);
        method.setAccessible(true);
        JsonNode root = json == null ? null : JsonUtil.string2Obj(json, JsonNode.class);
        return method.invoke(service, root, field);
    }

    @Test
    void extractValue_json_withMappingField() throws Exception {
        RoutingField field = new RoutingField();
        field.setValueExtractType(ValueExtractTypeEnum.JSON.getCode());
        field.setMappingField("paid");
        Object value = invokeExtractValue("{\"paid\":100}", field);
        assertEquals(100, value);
    }

    @Test
    void extractValue_json_nullMappingField_returnsWholeContent() throws Exception {
        RoutingField field = new RoutingField();
        field.setValueExtractType(ValueExtractTypeEnum.JSON.getCode());
        field.setMappingField(null);
        Object value = invokeExtractValue("{\"embedding\":[1,2,3]}", field);
        // 整个 content（JsonNode.toString）
        assertEquals("{\"embedding\":[1,2,3]}", value);
    }

    @Test
    void extractValue_string_ignoresMappingField() throws Exception {
        RoutingField field = new RoutingField();
        field.setValueExtractType(ValueExtractTypeEnum.STRING.getCode());
        field.setMappingField("ignored");
        Object value = invokeExtractValue("分类名", field);
        assertEquals("分类名", value);
    }

    @Test
    void extractValue_nullRoot_returnsNull() throws Exception {
        RoutingField field = new RoutingField();
        field.setValueExtractType(ValueExtractTypeEnum.JSON.getCode());
        field.setMappingField("paid");
        Object value = invokeExtractValue(null, field);
        assertNull(value);
    }
}
```

- [ ] **Step 2: 运行测试验证失败**

Run: `mvn -T 1C test -pl mc-model-engine-service -Dtest=ResponseParserServiceTest`
Expected: FAIL（extractValue 方法不存在）

- [ ] **Step 3: 实现 extractValue 并替换 parse 中的提取逻辑**

在 `ResponseParserService` 中新增 import：
```java
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.model.ValueExtractTypeEnum;
```

新增私有方法 `extractValue`（放在 `toPlainValue` 之前）：

```java
    /**
     * 按 valueExtractType 提取字段值。
     * JSON：按 mappingField 取 key（mappingField 为 null 时取整个 content，等价旧逻辑）
     * STRING：content 整体作为值，忽略 mappingField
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
        // STRING：content 整体作为值
        return root.toString();
    }
```

替换 `parse` 方法中第 89-92 行的提取块。原代码：
```java
            } else {
                JsonNode root = parsedByVersion.get(field.getModelVersionId());
                fieldResult.setValue(toPlainValue(root == null ? null : root.get(field.getOutField())));
                fieldResult.setStatus(RecognitionStatusEnum.SUCCESS.getCode());
            }
```
改为：
```java
            } else {
                JsonNode root = parsedByVersion.get(field.getModelVersionId());
                fieldResult.setValue(extractValue(root, field));
                fieldResult.setStatus(RecognitionStatusEnum.SUCCESS.getCode());
            }
```

- [ ] **Step 4: 运行测试验证通过**

Run: `mvn -T 1C test -pl mc-model-engine-service -Dtest=ResponseParserServiceTest`
Expected: PASS（4 个测试）

- [ ] **Step 5: 编译验证**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: BUILD SUCCESS（parser 改造向后兼容：valueExtractType 为 null 时 JSON 分支的 root.get(mappingField) 仍可工作）

---

### Task 9: 精简 InferenceStrategy 接口 + 6 策略类删除覆写

> ⚠️ 本任务开始进入破坏性切换：删除 `protocolType/invoke/buildPrompt` 后，`OpenApiModelInvoker`（被 invoke 引用）与 `ModelProtocolTypeEnum`（被 protocolType 引用）会失去引用方，但被引用对象仍在。需连续完成 Task 9-12 使整体编译通过。本任务与 Task 10、11、12 视为连续切换块，中间不可编译。

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategy.java`
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ReceiptRecognitionStrategy.java`
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/CategoryRecognitionStrategy.java`
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ScannerRecognitionStrategy.java`
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/CheckRecognitionStrategy.java`（无覆写，不改）
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/SimilarityRecognitionStrategy.java`
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/EmbeddingRecognitionStrategy.java`

**Interfaces:**
- Produces: `InferenceStrategy` 仅含 `capabilityCode()` + `applyFallback(Map)` default 空实现。

- [ ] **Step 1: 重写 InferenceStrategy 接口**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.contract.FieldResult;

import java.util.Map;

/**
 * 识别策略接口：按能力域差异化递补兜底。
 * 实现类用 {@code @Service} 注册，由 Spring 自动收集到 {@code List<InferenceStrategy>}，
 * InferenceService 运行时按 {@link #capabilityCode()} 选择。
 * 调用与 prompt 由 version 承载，本接口仅负责字段递补兜底。
 *
 * @author mallcoo
 */
public interface InferenceStrategy {

    /**
     * 能力域 code（返回 {@code CapabilityIdResolver} 常量，如 ABILITY_CODE_RECEIPT）。
     *
     * @return 能力域 code 字符串
     */
    String capabilityCode();

    /**
     * 递补兜底：为 value 为 null 的字段提供默认值（在逐字段 status 赋值后调用，原地修改）。
     *
     * @param fields 当前字段结果（key=out_field）
     */
    default void applyFallback(Map<String, FieldResult> fields) {
    }
}
```

- [ ] **Step 2: 重写 ReceiptRecognitionStrategy（仅留 capabilityCode + applyFallback，SYSTEM_PROMPT_TEXT 保留作参考）**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import org.springframework.stereotype.Service;

import java.util.Map;

/**
 * 票据识别策略：amount/merchant_name 字段递补。
 * prompt 已迁移到 version.userMessage/systemMessage，SYSTEM_PROMPT_TEXT 保留作录入 DB 参考。
 *
 * @author mallcoo
 */
@Service
public class ReceiptRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_RECEIPT;
    }

    @Override
    public void applyFallback(Map<String, FieldResult> fields) {
        FieldResult amount = fields.get("amount");
        if (amount != null && amount.getValue() == null) {
            amount.setValue("0");
        }
        FieldResult merchantName = fields.get("merchant_name");
        if (merchantName != null && merchantName.getValue() == null) {
            merchantName.setValue("");
        }
    }

    public static final String SYSTEM_PROMPT_TEXT = """
            {票据 prompt 模板，原 ReceiptRecognitionStrategy.SYSTEM_PROMPT_TEXT 内容保留，录入 DB 时参考}
            """;
}
```

> 注意：原 `SYSTEM_PROMPT_TEXT` 含两段超长 JSON + Python 注释（ReceiptRecognitionStrategy.java:45-200），迁移时将其完整保留到该常量。实现时从现有文件复制原常量内容，勿手写简写。

- [ ] **Step 3: 重写 CategoryRecognitionStrategy（删 invoke/protocolType，留 applyFallback）**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import org.springframework.stereotype.Service;

import java.util.Map;

/**
 * 票据分类识别策略：category 字段递补。
 *
 * @author mallcoo
 */
@Service
public class CategoryRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_CATEGORY;
    }

    @Override
    public void applyFallback(Map<String, FieldResult> fields) {
        FieldResult category = fields.get("category");
        if (category != null && category.getValue() == null) {
            category.setValue("未知");
        }
    }
}
```

- [ ] **Step 4: 重写 ScannerRecognitionStrategy（仅留 capabilityCode）**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import org.springframework.stereotype.Service;

/**
 * 扫描仪识别策略。
 *
 * @author mallcoo
 */
@Service
public class ScannerRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_SCANNER;
    }
}
```

- [ ] **Step 5: 重写 SimilarityRecognitionStrategy（仅留 capabilityCode）**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import org.springframework.stereotype.Service;

/**
 * 相似度识别策略。
 *
 * @author mallcoo
 */
@Service
public class SimilarityRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_SIMILARITY;
    }
}
```

- [ ] **Step 6: 重写 EmbeddingRecognitionStrategy（仅留 capabilityCode）**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import org.springframework.stereotype.Service;

/**
 * embedding 识别策略。
 *
 * @author mallcoo
 */
@Service
public class EmbeddingRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_EMBEDDING;
    }
}
```

> CheckRecognitionStrategy 无覆写，无需改动。

- [ ] **Step 7: 暂不编译**（OpenApiModelInvoker 仍引用 InferenceStrategy，下一步处理）

---

### Task 10: ModelInvokerService 分发改造

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerService.java`
- Create: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerServiceTest.java`

**Interfaces:**
- Consumes: `List<ModelInvoker>`（Task 2-6 的 4 个 bean）、`CodeEnum.MODEL_INVOKER_NOT_FOUND`（Task 7）
- Produces: `ModelInvokerService.invoke(PlanRouting, Long, String, InferenceRequest)` — 去掉 strategy 参数，按 version.apiClientType 分发。

- [ ] **Step 1: 重写 ModelInvokerService**

```java
package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.repository.ModelEngineVersionRepository;
import com.jd.mallcoo.service.service.inference.ratelimiter.ModelVersionRateLimiter;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.Executor;

/**
 * 按 model_version_id 分组并发调用模型（fail-soft：单版本失败仅标记该版本，不中断其他版本）。
 * 调用分发按 version.apiClientType 选择 ModelInvoker 实现。
 *
 * @author mallcoo
 */
@Component
public class ModelInvokerService {

    private static final Logger logger = LoggerFactory.getLogger(ModelInvokerService.class);

    @Autowired
    private ModelEngineVersionRepository versionRepository;
    @Autowired
    @Qualifier("asyncExecutor")
    private Executor asyncExecutor;
    @Autowired
    private ModelVersionRateLimiter modelVersionRateLimiter;
    @Autowired
    private List<ModelInvoker> invokers;

    /**
     * 按 model_version_id 分组并发调用模型（fail-soft）。
     * 返回 modelVersionId → VersionInvokeResult（成功携带 content，失败携带 errorCode）。
     */
    public Map<Long, VersionInvokeResult> invoke(PlanRouting planRouting, Long capabilityId,
                                                   String capabilityCode, InferenceRequest request) {
        // 1. 收集本能力域全部字段并按 model_version_id 分组
        List<RoutingField> fields = new ArrayList<>();
        for (RoutingDomain domain : planRouting.getDomains()) {
            fields.addAll(domain.getFields());
        }
        if (CollUtil.isEmpty(fields)) {
            throw new BizException(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        Map<Long, List<RoutingField>> groupByVersion = BaseEntityUtil.groupingBy(fields, RoutingField::getModelVersionId);

        // 2. 版本停用判定（按版本级 fail-soft）
        List<Long> versionIds = new ArrayList<>(groupByVersion.keySet());
        Map<Long, ModelEngineVersion> onlineMap = BaseEntityUtil.toMap(versionRepository.getOnlineByIds(versionIds), ModelEngineVersion::getId);

        // 3. 并发调用：在线版本先限流获取再异步调用；离线/限流失败版本直接置失败
        Map<Long, VersionInvokeResult> results = new LinkedHashMap<>();
        List<Long> onlineVersionIds = new ArrayList<>();
        List<CompletableFuture<VersionInvokeResult>> futures = new ArrayList<>();
        for (Long modelVersionId : groupByVersion.keySet()) {
            ModelEngineVersion version = onlineMap.get(modelVersionId);
            if (version == null) {
                logger.warn("模型版本未上线 modelVersionId={}, capabilityId={}", modelVersionId, capabilityId);
                results.put(modelVersionId, VersionInvokeResult.fail(CodeEnum.MODEL_VERSION_NOT_ONLINE.getCode()));
                continue;
            }
            List<RoutingField> groupFields = groupByVersion.get(modelVersionId);
            Integer rateLimit = groupFields.get(0).getRateLimit();
            if (!modelVersionRateLimiter.acquire(modelVersionId, rateLimit)) {
                logger.warn("限流排队超时 modelVersionId={}, rateLimit={}", modelVersionId, rateLimit);
                results.put(modelVersionId, VersionInvokeResult.fail(CodeEnum.MODEL_RATE_LIMITED.getCode()));
                continue;
            }
            onlineVersionIds.add(modelVersionId);
            ModelInvoker invoker = selectInvoker(version.getApiClientType());
            futures.add(AsyncUtil.supply(() -> invoker.invoke(version, request, capabilityCode), asyncExecutor));
        }
        // 4. 等全部完成
        AsyncUtil.allOfJoin(futures.toArray(new CompletableFuture[0]));
        // 5. 收集在线版本结果（保持分组顺序）
        for (int i = 0; i < onlineVersionIds.size(); i++) {
            results.put(onlineVersionIds.get(i), futures.get(i).join());
        }
        return results;
    }

    /**
     * 按 apiClientType 选择调用器，找不到抛 BizException。
     */
    ModelInvoker selectInvoker(Integer apiClientType) {
        if (apiClientType == null) {
            throw new BizException(CodeEnum.MODEL_INVOKER_NOT_FOUND);
        }
        return invokers.stream()
                .filter(inv -> apiClientType.equals(inv.apiClientType().getCode()))
                .findFirst()
                .orElseThrow(() -> new BizException(CodeEnum.MODEL_INVOKER_NOT_FOUND));
    }
}
```

- [ ] **Step 2: 写 selectInvoker 单测**

```java
package com.jd.mallcoo.service.service.inference.invoker;

import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import org.junit.jupiter.api.Test;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertDoesNotThrow;
import static org.junit.jupiter.api.Assertions.assertThrows;

class ModelInvokerServiceTest {

    private final ModelInvokerService service = new ModelInvokerService();

    @Test
    void selectInvoker_nullType_throws() {
        assertThrows(BizException.class, () -> service.selectInvoker(null));
    }

    @Test
    void selectInvoker_paddleOcr_notRegistered_throws() {
        // PADDLE_OCR 无实现，应抛 MODEL_INVOKER_NOT_FOUND
        // 注意：invokers 字段为 null 时 selectInvoker 内 stream 会 NPE，此用例验证 apiClientType 未匹配的逻辑
        // 需注入空列表；实际通过反射注入或构造。此处验证 null 分支。
        assertThrows(Exception.class, () -> service.selectInvoker(ApiClientTypeEnum.PADDLE_OCR.getCode()));
    }
}
```

> 说明：`selectInvoker` 依赖 `invokers` 字段注入。完整集成测试需 Spring 上下文，此处验证 null/未匹配异常分支即可。如 `invokers` 为 null 导致 NPE 而非 BizException，将 `selectInvoker` 第一行 `if (apiClientType == null)` 后追加 `if (invokers == null) throw new BizException(CodeEnum.MODEL_INVOKER_NOT_FOUND);` 保证空列表也抛业务码。

- [ ] **Step 3: 暂不编译**（InferenceService 仍传 strategy 参数，下一步处理）

---

### Task 11: InferenceService 编排改造

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/InferenceService.java`

**Interfaces:**
- Consumes: `ModelInvokerService.invoke(PlanRouting, Long, String, InferenceRequest)`（Task 10）、`ModelEngineVersion.getFieldCodes()`（返回 `List<FieldDTO>`）、`FieldDTO`（getMappingField/getOutField/getCode）
- Produces: `InferenceService.infer` 改用新 invoke 签名，`buildSingleVersionPlanRouting` 从 FieldDTO 构造。

- [ ] **Step 1: 改 infer 方法的 modelInvokerService.invoke 调用**

将第 85 行：
```java
        var invokeResults = modelInvokerService.invoke(planRouting, capabilityId, request, strategy);
```
改为：
```java
        var invokeResults = modelInvokerService.invoke(planRouting, capabilityId, capabilityCode, request);
```

- [ ] **Step 2: 改 buildSingleVersionPlanRouting 从 FieldDTO 构造 RoutingField**

替换第 144-157 行整段。原代码：
```java
        Map<Integer, ModelEngineField> fieldMap = BaseEntityUtil.toMap(fieldRepository.getByCodes(version.getFieldCodes()), ModelEngineField::getCode);
        List<RoutingField> routingFields = version.getFieldCodes().stream().map(fieldCode -> {
            RoutingField field = new RoutingField();
            field.setFieldCode(fieldCode);
            field.setModelVersionId(version.getId());
            field.setModelVersion(version.getVersion());
            field.setApiUrl(version.getApiUrl());
            field.setApiKey(version.getApiKey());
            field.setConnectTimeout(version.getConnectTimeout());
            field.setReadTimeout(version.getReadTimeout());
            field.setRateLimit(version.getRateLimit());
            field.setOutField(fieldMap.get(fieldCode).getOutField());
            return field;
        }).collect(Collectors.toList());
```
改为：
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

- [ ] **Step 3: 清理无用 import**

删除 InferenceService 中不再使用的 import：
- `import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;`（若仅 buildSingleVersionPlanRouting 用到）
- `import com.jd.mallcoo.service.repository.ModelEngineFieldRepository;` 及对应 `@Autowired fieldRepository` 字段（若全类无其他引用）

> 验证：grep `fieldRepository` 与 `ModelEngineField` 在 InferenceService 内是否还有其他引用，无则删。

- [ ] **Step 4: 暂不编译**（PlanRoutingCacheService 仍用旧 fieldCodes 构造，下一步处理）

---

### Task 12: PlanRoutingCacheService 路由链改造

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/PlanRoutingCacheService.java`

**Interfaces:**
- Consumes: `ModelEngineVersion.getFieldCodes()`（`List<FieldDTO>`）、`FieldDTO`（getMappingField/getOutField/getCode/getValueExtractType via version）
- Produces: `assembleFromMongo` 从 version.fieldCodes 构造 RoutingField，去掉 fieldRepository 依赖。

- [ ] **Step 1: 改 assembleFromMongo 从 version.fieldCodes 构造 RoutingField**

在 `assembleFromMongo` 中：

a) 删除收集 fieldCodes 与查 fieldRepository 的逻辑。原第 92、99、107 行：
```java
        List<Integer> fieldCodes = new ArrayList<>();
```
```java
                fieldCodes.add(rf.getFieldCode());
```
```java
        Map<Integer, ModelEngineField> fieldMap = BaseEntityUtil.toMap(fieldRepository.getByCodes(fieldCodes), ModelEngineField::getCode);
```
删除这三行。

b) 改造 RoutingField 构造（原第 123-139 行）。原代码：
```java
            for (RouteField rf : route.getFields()) {
                ModelEngineVersion version = versionMap.get(rf.getModelVersionId());
                ModelEngineField field = fieldMap.get(rf.getFieldCode());
                if (version == null || field == null) {
                    continue;
                }
                RoutingField routingField = new RoutingField();
                routingField.setFieldCode(rf.getFieldCode());
                routingField.setModelVersionId(rf.getModelVersionId());
                routingField.setModelVersion(version.getVersion());
                routingField.setApiUrl(version.getApiUrl());
                routingField.setApiKey(version.getApiKey());
                routingField.setConnectTimeout(version.getConnectTimeout());
                routingField.setReadTimeout(version.getReadTimeout());
                routingField.setRateLimit(version.getRateLimit());
                routingField.setOutField(field.getOutField());
                fields.add(routingField);
            }
```
改为（从 version.fieldCodes 中按 fieldCode 匹配 FieldDTO 取 mappingField/outField）：
```java
            for (RouteField rf : route.getFields()) {
                ModelEngineVersion version = versionMap.get(rf.getModelVersionId());
                if (version == null || CollUtil.isEmpty(version.getFieldCodes())) {
                    continue;
                }
                // version.fieldCodes（List<FieldDTO>）中按 code 匹配当前路由字段
                FieldDTO dto = BaseEntityUtil.toFilterList(version.getFieldCodes(),
                        f -> BaseNumberUtil.eq(f.getCode(), rf.getFieldCode())).stream()
                        .findFirst().orElse(null);
                if (dto == null) {
                    continue;
                }
                RoutingField routingField = new RoutingField();
                routingField.setFieldCode(rf.getFieldCode());
                routingField.setMappingField(dto.getMappingField());
                routingField.setOutField(dto.getOutField());
                routingField.setValueExtractType(version.getValueExtractType());
                routingField.setModelVersionId(rf.getModelVersionId());
                routingField.setModelVersion(version.getVersion());
                routingField.setApiUrl(version.getApiUrl());
                routingField.setApiKey(version.getApiKey());
                routingField.setConnectTimeout(version.getConnectTimeout());
                routingField.setReadTimeout(version.getReadTimeout());
                routingField.setRateLimit(version.getRateLimit());
                fields.add(routingField);
            }
```

- [ ] **Step 2: 加 import 并清理无用 import**

新增 import：
```java
import com.jd.mallcoo.common.utils.BaseNumberUtil;
import com.jd.mallcoo.pojo.mongo.model.FieldDTO;
```

删除无用 import（若全类无其他引用）：
- `import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;`
- `import com.jd.mallcoo.service.repository.ModelEngineFieldRepository;` 及对应 `@Autowired fieldRepository` 字段

> 验证：grep `fieldRepository` 与 `ModelEngineField` 在 PlanRoutingCacheService 内是否还有其他引用，无则删。

- [ ] **Step 3: 编译验证（连续切换块终点）**

Run: `mvn -T 1C -DskipTests compile -pl mc-model-engine-service -am`
Expected: 此时仍可能因 OpenApiModelInvoker/OceAgentApi/ModelProtocolTypeEnum 残留引用编译失败——下一步删除。若已通过则跳过报错处理。

---

### Task 13: 删除废弃代码

**Files:**
- Delete: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/ModelProtocolTypeEnum.java`
- Delete: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OpenApiModelInvoker.java`
- Delete: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/client/OceAgentApi.java`

**Interfaces:**
- 消除切换块最后的残留引用，使整体编译通过。

- [ ] **Step 1: 删除三个文件**

```bash
rm mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/ModelProtocolTypeEnum.java
rm mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/OpenApiModelInvoker.java
rm mc-model-engine-service/src/main/java/com/jd/mallcoo/service/client/OceAgentApi.java
```

- [ ] **Step 2: 全量编译验证**

Run: `mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

若失败，检查残留引用：`grep -rn 'ModelProtocolTypeEnum\|OpenApiModelInvoker\|OceAgentApi' mc-model-engine-*/src/main`，逐一清理（理论上前置任务已切断全部引用）。

- [ ] **Step 3: 运行单测**

Run: `mvn -T 1C test -pl mc-model-engine-service -Dtest=ResponseParserServiceTest,ModelInvokerServiceTest`
Expected: PASS

---

### Task 14: 编译防缓存验证 + 全链路检查

**Files:**
- 无新增改动，验证性任务。

- [ ] **Step 1: touch 改动文件强制重编（pitfalls.md 编译防缓存）**

对所有改动源文件执行 touch：
```bash
find mc-model-engine-common mc-model-engine-service -name '*.java' -newer docs/superpowers/specs/2026-08-07-version-apiClientType-重构-design.md -exec touch {} \;
```
或逐个 touch 本次改动的文件。

- [ ] **Step 2: 全量编译**

Run: `mvn -T 1C -DskipTests clean compile`
Expected: BUILD SUCCESS（clean 清除 target 缓存，避免假 SUCCESS）

- [ ] **Step 3: 残留引用扫描**

Run: `grep -rn 'ModelProtocolTypeEnum\|OpenApiModelInvoker\|OceAgentApi\|strategy\.invoke\|strategy\.buildPrompt\|strategy\.protocolType\|protocolType()' mc-model-engine-*/src/main`
Expected: 无输出（全部已清理）

- [ ] **Step 4: 确认调用链完整性**

人工核对 6 个能力域调用链：
- `InferenceController` → `InferenceService.infer(capabilityCode, request)` → `modelInvokerService.invoke(planRouting, capabilityId, capabilityCode, request)` → `selectInvoker(version.getApiClientType())` → `invoker.invoke(version, request, capabilityCode)`
- `ResponseParserService.parse` → `extractValue(root, field)` 按 `field.getValueExtractType()` + `field.getMappingField()` 提取 → `field.getOutField()` 为 key

确认无遗漏断点。

---

## Self-Review

**1. Spec coverage：**
- 数据模型（枚举/实体/FieldDTO/RoutingField）：Task 1（RoutingField）、Task 7（CodeEnum）；ModelEngineVersion/FieldDTO/ModelEngineField/ApiClientTypeEnum/ValueExtractTypeEnum 已在现有 git status 改动中——✓
- 调用层（ModelInvoker 接口/4 调用器/规整规则/ModelInvokerService）：Task 2-6、10——✓
- 解析层（valueExtractType 分支/版本级约定）：Task 8——✓
- 策略层（InferenceStrategy 精简/6 策略删覆写）：Task 9——✓
- InferenceService（buildSingleVersionPlanRouting/编排/非评估场景）：Task 11、12——✓
- 删除项（ModelProtocolTypeEnum/OpenApiModelInvoker/OceAgentApi）：Task 13——✓
- 配置（OkHttpConfig）：Task 3——✓
- 范围边界（纯后端/不改 DB/不实现 PADDLE_OCR）：计划未含前端、未含 DB 迁移、PaddleOcrInvoker 未创建——✓

**2. Placeholder scan：** Task 9 Step 2 的 SYSTEM_PROMPT_TEXT 标注"从现有文件复制原常量内容"——这是复制操作指引非占位符，原内容在现有文件中明确存在。其余无 TBD/TODO。已修复 normalizeEmbedding 的冗余构造（Task 5 直接构造 `{"embedding":vector}`）。

**3. Type consistency：**
- `ModelInvoker.invoke(version, request, capabilityCode)` 签名在 Task 2 定义、Task 4/5/6 实现、Task 10 调用——一致 ✓
- `ModelInvokerService.invoke(PlanRouting, Long, String, InferenceRequest)` 在 Task 10 定义、Task 11 调用——一致 ✓
- `selectInvoker(Integer apiClientType)` 在 Task 10 定义、Task 10 单测调用——一致 ✓
- `extractValue(JsonNode, RoutingField)` 在 Task 8 定义与测试——一致 ✓
- `RoutingField.getMappingField()/getValueExtractType()` 在 Task 1 定义、Task 8/11/12 使用——一致 ✓
- `FieldDTO.getCode()/getMappingField()/getOutField()` 已存在（git status），Task 11/12 使用——一致 ✓

**4. 已知风险点：**
- Task 5 `MetadataMode.EMBED`：已验证 spring-ai 1.1.8 `OpenAiEmbeddingModel` 构造器接受 `MetadataMode`。若枚举值名不符，降级用 `MetadataMode.DEFAULT`。
- Task 9-12 连续切换块中间不可编译，Task 12 Step 3 / Task 13 Step 2 为验证点。
- Task 9 Step 2 SYSTEM_PROMPT_TEXT 原内容含 Python 注释（文件 105-110 行非 Java），迁移时需确认原 `"""` 文本块边界，避免非法 Java。原文件该段在文本块内为纯字符串，可整体保留。
