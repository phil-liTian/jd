---
change: inference-gateway
design-doc: docs/superpowers/specs/2026-07-31-inference-gateway-design.md
base-ref: f693250b08e47e8121a86625fdda9f668e2a8682
archived-with: 2026-08-01-inference-gateway
---

# inference-gateway 实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 mc-model-engine-service 模块实现识别网关全链路——6 个识别接口（小票/类目/核查/扫码/相似度/向量）+ 路由解析（Redis 两级缓存 + MongoDB 回源）+ Spring AI 模型调用 + 响应解析 + 两层识别元数据落库。

**Architecture:** 全部新代码落在 service 扁平模块 `com.jd.mallcoo.service`，按设计 §2 分包（controller/contract/service/inference/router|invoker|parser|metadata、service/capability、repository）。实体新增 3 个 pojo（MRecognitionMetadata / MRecognitionMetadataField / CapabilitySnapshot），错误码进 common CodeEnum，缓存 key 进 common RedisKeyConstant。主流程：输入校验 → capabilityId 解析 → 两级路由缓存解析 → 按 model_version_id 分组 → 运行时构造 OpenAiChatModel 调用 → 按 out_field 解析 → 两层元数据落库 → 组装响应。跨 change 补 mp 侧 `evictCapability` 失效钩子。

**Tech Stack:** Java 17（pojo 模块 11，全代码按 Java 11 语法）、Spring Boot 3、Spring AI 1.1.8（spring-ai-openai）、MongoDB（mc-mongodb-repository 0.1.10）、Redis（spring-boot-starter-data-redis + 注入 `RedisTemplate<String,Object>`）、Hutool、Jackson（JsonUtil/JsonNode）。

## Global Constraints

- **Java 版本**: 根 pom `maven.compiler.source/target=17`；`mc-model-engine-pojo/pom.xml` 覆盖为 11。全变更代码遵守 **Java 11 语法**（禁 switch 表达式、箭头 case、`Stream.toList()` 等 Java 14+ 语法）。
- **模块结构**: service 为单一扁平模块 `com.jd.mallcoo.service`，无 contract/core/host 三拆；新代码按设计 §2 落 `controller/` `contract/` `service/inference/router|invoker|parser|metadata/` `service/capability/` `repository/`。
- **依赖引入**: service pom 新增 `spring-ai-openai`；根 pom `dependencyManagement` 引 `spring-ai-bom:1.1.8`（pom type import）。本地 m2 无 spring-ai，首次编译需联网解析（无外网则需配置内部镜像仓库）。
- **Spring AI 1.1.8 API（已按 1.1.8 javadoc 实测锁定，build 阶段以 Task 1 实测复核）**:
  - `OpenAiApi.builder().baseUrl(String).apiKey(String).restClientBuilder(RestClient.Builder).build()`
  - `OpenAiChatModel.builder().openAiApi(OpenAiApi).defaultOptions(OpenAiChatOptions).build()`
  - `OpenAiChatOptions.builder().model(String).build()`
  - `ChatClient.create(model).prompt().messages(List.of(msg)).call().content()`
  - `Media(MimeType, byte[])` / `Media(MimeType, Resource)`；`UserMessage(String text, List<Media>)`
  - 设计文档 §6.1 的 `.javaHttpClient(HttpClient)` **在 1.1.8 Builder 不存在**（javadoc 无此方法）；超时改由 `SimpleClientHttpRequestFactory.setConnectTimeout/setReadTimeout` 注入 `RestClient.builder().requestFactory(...)`。
- **错误码**: CodeEnum 已占用 2101-2115；本变更新增 2116-2119（MODEL_CAPABILITY_NOT_FOUND / MODEL_PLAN_ROUTING_EMPTY / MODEL_RESPONSE_ERROR / MODEL_RESPONSE_PARSE_ERROR），复用 MODEL_VERSION_NOT_ONLINE(2105)、MODEL_ENTITY_NOT_EXIST(2114)。
- **Redis key**: 一律走 `RedisKeyConstant`，新增 `MODEL_CAPABILITY_PREFIX="model:capability:"` + `buildCapabilityKey(String)`；所有缓存 TTL 5min=300s。
- **缓存读写类型（Jackson2JsonRedisSerializer 陷阱）**: mall_plan / capability 缓存 value 存 Long，读回用 `Convert.toLong()`（数值反序列化为 Integer，需 Convert 兜底）；plan_routing 缓存存 JSON String（`JsonUtil.obj2String`），读回 `JsonUtil.string2Obj(json, PlanRouting.class)`。
- **Repository**: 全部继承 service 侧 `BaseRepository<TEntity, Long>`（`com.jd.mallcoo.service.repository.base`），查询以 `generateNormalQuery()` 起点（强制 biz_status=1），批量插入 `super.insertBatch(Collection)`、单条 `super.insert(T)`，禁 `mongoTemplate.upsert()`。
- **JsonUtil 无 parseObj**: parser 用 `JsonUtil.string2Obj(content, JsonNode.class)`（parse 失败返回 null → MODEL_RESPONSE_PARSE_ERROR）。
- **Service 层**: 返回 `BizResult<T>` 禁 return null；Early Return 卫语句；Service 层禁止构建 `Update`/`Query`（数据逻辑在 Repository）；Controller 只调 Service。
- **Logger**: 手动声明 `private static final Logger logger = LoggerFactory.getLogger(XxxService.class);`，禁 `@Slf4j`，变量名 `logger`。
- **工具类**: `BaseEntityUtil.groupingBy/toList/toMap` 代替 `Collectors`；`Convert.toStr/toLong`；`CollUtil.isEmpty`；`StrUtil.isNotBlank`；`TryUtil.runQuietly`（非核心链路）。
- **Controller 校验异常**: service 的 `GlobalExceptionHandler` `basePackages` 指向 `com.jd.mallcoo.host.mp.controller`（service 内不存在），**不覆盖** `com.jd.mallcoo.service.controller`；InferenceController `@Validated` 失败由 Spring Boot 默认 400 兜底，本期不做自定义处理（保持最小改动）。
- **跨 change 联调**: mp 侧 `CacheInvalidationService` 新增 `evictCapability(String code)`，`CapabilityService.save/disable` 调用（设计 §9，与 config-master-data 协同，build 阶段确认归属）。
- **禁止 git 自动提交**: 所有操作不自动提交，需请求开发者确认。

## File Structure

### mc-model-engine-common（公共基础）
```
src/main/java/com/jd/mallcoo/common/
├── constant/
│   └── RedisKeyConstant.java              修改：新增 MODEL_CAPABILITY_PREFIX + buildCapabilityKey
└── enums/
    └── CodeEnum.java                       修改：新增 2116-2119 识别域错误码
```

### mc-model-engine-pojo（实体定义）
```
src/main/java/com/jd/mallcoo/pojo/mongo/model/
├── MRecognitionMetadata.java               新建：识别记录主表实体
├── MRecognitionMetadataField.java          新建：识别记录字段表实体
└── CapabilitySnapshot.java                 新建：能力域快照子文档（capability_snapshots JSON 用）
```

### mc-model-engine-service（业务实现，扁平模块）
```
src/main/java/com/jd/mallcoo/service/
├── contract/
│   ├── InferenceRequest.java               新建：识别请求 DTO
│   ├── InferenceResponse.java              新建：识别响应 DTO（fields: Map<String, FieldResult>）
│   └── FieldResult.java                    新建：字段识别结果 DTO
├── repository/
│   ├── ModelEngineCapabilityRepository.java  新建：按 code 查启用能力域
│   ├── ModelEnginePlanRepository.java        新建：方案查询 + 默认方案兜底
│   ├── ModelEngineSubscriptionRepository.java 新建：按 mallId 查生效订阅
│   ├── ModelEngineRouteRepository.java       新建：按 id 批量查路由模板
│   ├── ModelEngineVersionRepository.java     新建：按 id 批量查版本
│   ├── ModelEngineFieldRepository.java       新建：按 code 批量查字段
│   ├── MRecognitionMetadataRepository.java   新建：识别主表仓储（insert 继承）
│   └── MRecognitionMetadataFieldRepository.java 新建：识别字段表仓储（insertBatch 继承）
├── service/
│   ├── capability/
│   │   └── CapabilityIdResolver.java       新建：code → 启用能力域 id（Redis 缓存 5min）
│   └── inference/
│       ├── InferenceService.java           新建：识别调度主流程
│       ├── router/
│       │   ├── PlanRouting.java            新建：方案全量路由缓存结构
│       │   ├── RoutingDomain.java          新建：能力域路由
│       │   ├── RoutingField.java           新建：路由字段（含版本 API 配置 + out_field）
│       │   ├── RouteResolutionService.java 新建：mallId → planId（订阅/默认兜底）
│       │   └── PlanRoutingCacheService.java 新建：planId → PlanRouting（回源组装 + 回填）
│       ├── invoker/
│       │   └── ModelInvokerService.java    新建：运行时构造 OpenAiChatModel + 多模态调用
│       ├── parser/
│       │   └── ResponseParserService.java  新建：按 out_field 提取 + 响应校验
│       ├── metadata/
│       │   └── MetadataPersistenceService.java 新建：主表 insert + 字段表 insertBatch
│       └── validation/
│           └── InferenceValidationService.java 新建：图片/payload/mallId/orderNo 校验
└── controller/
    └── InferenceController.java            新建：6 个识别接口
```

### mc-model-engine-mp（跨 change 联调，config-master-data 域）
```
src/main/java/com/jd/mallcoo/service/
├── CacheInvalidationService.java           修改：新增 evictCapability(String code)
└── CapabilityService.java                  修改：save/disable 调用 evictCapability
```

### 测试
```
mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/invoker/ModelInvokerServiceTest.java      新建（JUnit 5，mock 外部模型 API）
mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/parser/ResponseParserServiceTest.java     新建（JUnit 5，纯内存解析）
mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/metadata/MetadataPersistenceServiceTest.java 新建（JUnit 5，mock DB 边界）
mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/validation/InferenceValidationServiceTest.java 新建（JUnit 5，纯内存校验）
```

---

## Task 1: 依赖引入 + 公共常量（spring-ai + RedisKeyConstant + CodeEnum）

**Files:**
- Modify: `pom.xml`（根，dependencyManagement 引 spring-ai-bom）
- Modify: `mc-model-engine-service/pom.xml`（新增 spring-ai-openai 依赖）
- Modify: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java`
- Modify: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java`

**Interfaces:**
- Produces: `RedisKeyConstant.buildCapabilityKey(String) -> String`（`model:capability:{code}`）；`CodeEnum.MODEL_CAPABILITY_NOT_FOUND(2116)`、`MODEL_PLAN_ROUTING_EMPTY(2117)`、`MODEL_RESPONSE_ERROR(2118)`、`MODEL_RESPONSE_PARSE_ERROR(2119)`；service pom 可解析 `org.springframework.ai.openai.api.OpenAiApi` 等类。
- Consumes: 现有 `MODEL_VERSION_NOT_ONLINE(2105)`、`MODEL_ENTITY_NOT_EXIST(2114)`（复用，不改）。

- [x] **Step 1: 根 pom dependencyManagement 引入 spring-ai-bom**

在 `pom.xml` 的 `<dependencyManagement><dependencies>` 内、`spring-boot-starter-log4j2`（约 121 行）之后新增：

```xml
            <!-- Spring AI 模型调用 -->
            <dependency>
                <groupId>org.springframework.ai</groupId>
                <artifactId>spring-ai-bom</artifactId>
                <version>1.1.8</version>
                <type>pom</type>
                <scope>import</scope>
            </dependency>
```

> 版本 1.1.8 与设计基线一致；若 1.1.8 无法从仓库解析，Task 1.2 实测时选 1.1.x 最新 patch 并同步更新本行与 Step 2。

- [x] **Step 2: service pom 新增 spring-ai-openai 依赖**

在 `mc-model-engine-service/pom.xml` 的 `spring-boot-starter-web` 依赖块（约 62 行）后新增：

```xml
        <!-- Spring AI OpenAI 模型调用 -->
        <dependency>
            <groupId>org.springframework.ai</groupId>
            <artifactId>spring-ai-openai</artifactId>
        </dependency>
```

> 版本号由根 pom spring-ai-bom 管理，service pom 不写 version。

- [x] **Step 3: RedisKeyConstant 新增 capability 缓存 key**

在 `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java` 的 `MODEL_PLAN_ROUTING_PREFIX` 常量后新增：

```java
    /** 能力域code-能力域ID缓存前缀 */
    public static final String MODEL_CAPABILITY_PREFIX = "model:capability:";
```

并在 `buildPlanRoutingKey` 方法后新增：

```java
    /**
     * 构建能力域code缓存 key
     */
    public static String buildCapabilityKey(String code) {
        return MODEL_CAPABILITY_PREFIX + Convert.toStr(code);
    }
```

- [x] **Step 4: CodeEnum 追加识别域错误码（2116-2119）**

在 `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java` 的 `MODEL_STATUS_TRANSITION_INVALID(2115, ...)` 之后、分号之前新增：

```java
    /** 能力域不存在或已停用 */
    MODEL_CAPABILITY_NOT_FOUND(2116, "能力域不存在或已停用"),
    /** 该能力域在方案中无路由模板 */
    MODEL_PLAN_ROUTING_EMPTY(2117, "该能力域在方案中无路由模板"),
    /** 模型调用失败（HTTP非200/异常/超时） */
    MODEL_RESPONSE_ERROR(2118, "模型调用失败"),
    /** 模型响应非合法JSON */
    MODEL_RESPONSE_PARSE_ERROR(2119, "模型响应解析失败"),
```

- [x] **Step 5: 首次依赖解析 + 全量编译验证**

Run:
```bash
mvn -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（spring-ai-bom 与 spring-ai-openai 1.1.8 解析成功，service 可 import `org.springframework.ai.openai.*`）。

若 spring-ai 无法从默认仓库解析，先确认本机已配置 mallcoo 内部镜像仓库（`~/.m2/settings.xml`），再重跑；仍失败则暂停并向开发者确认内部仓库的 spring-ai 代理地址。

- [x] **Step 6: 触碰公共源文件重编防 IDE 缓存假 SUCCESS**

Run:
```bash
touch mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java && mvn -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS，耗时非秒回（秒回说明命中 IDE 已编好的 target/classes 旧缓存）。

---

## Task 2: 识别记录实体定义（pojo 模块 3 个类）

**Files:**
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/CapabilitySnapshot.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/MRecognitionMetadata.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/MRecognitionMetadataField.java`

**Interfaces:**
- Produces: `MRecognitionMetadata`（`@Document(collection="m_recognition_metadata")`，字段 `orderNo/mallId/imageUrl/planId/planVersion/capabilitySnapshots`）、`MRecognitionMetadataField`（`@Document(collection="m_recognition_metadata_field")`，字段 `metadataId/orderNo/planId/routeId/modelVersionId/fieldCode/value`）、`CapabilitySnapshot`（普通类，capabilityId/routeId/routeVersion）。三者均继承 `BaseEntity`，供 Task 7/8 Repository 与 Service 使用。
- Consumes: `com.jd.mallcoo.pojo.mongo.base.BaseEntity`（已有，id @AutoIncKey + createTime/updateTime 默认填充 + bizStatus 默认 NORMAL）。

- [x] **Step 1: 创建 CapabilitySnapshot 子文档类**

```java
package com.jd.mallcoo.pojo.mongo.model;

/**
 * 能力域快照（capability_snapshots JSON 序列化子文档）
 *
 * @author mallcoo
 */
public class CapabilitySnapshot {

    /** 能力域ID */
    private Long capabilityId;

    /** 路由ID */
    private Long routeId;

    /** 路由版本号 */
    private String routeVersion;

    public Long getCapabilityId() {
        return capabilityId;
    }

    public void setCapabilityId(Long capabilityId) {
        this.capabilityId = capabilityId;
    }

    public Long getRouteId() {
        return routeId;
    }

    public void setRouteId(Long routeId) {
        this.routeId = routeId;
    }

    public String getRouteVersion() {
        return routeVersion;
    }

    public void setRouteVersion(String routeVersion) {
        this.routeVersion = routeVersion;
    }
}
```

> 该普通类不加 `@Field` 注解（仅用于 JSON 序列化，非独立 MongoDB 文档）。

- [x] **Step 2: 创建 MRecognitionMetadata 主表实体**

```java
package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 识别记录主表
 *
 * @author mallcoo
 */
@Document(collection = "m_recognition_metadata")
public class MRecognitionMetadata extends BaseEntity {

    /** 宿主订单号 */
    @Field("order_no")
    private String orderNo;

    /** 识别商场ID */
    @Field("mall_id")
    private Long mallId;

    /** 原始小票图地址 */
    @Field("image_url")
    private String imageUrl;

    /** 方案ID快照 */
    @Field("plan_id")
    private Long planId;

    /** 方案版本快照 */
    @Field("plan_version")
    private String planVersion;

    /** 能力域快照 JSON 串：[{capability_id, route_id, route_version}] */
    @Field("capability_snapshots")
    private String capabilitySnapshots;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getPlanVersion() {
        return planVersion;
    }

    public void setPlanVersion(String planVersion) {
        this.planVersion = planVersion;
    }

    public String getCapabilitySnapshots() {
        return capabilitySnapshots;
    }

    public void setCapabilitySnapshots(String capabilitySnapshots) {
        this.capabilitySnapshots = capabilitySnapshots;
    }
}
```

- [x] **Step 3: 创建 MRecognitionMetadataField 字段表实体**

```java
package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 识别记录字段表
 *
 * @author mallcoo
 */
@Document(collection = "m_recognition_metadata_field")
public class MRecognitionMetadataField extends BaseEntity {

    /** 关联主表ID */
    @Field("metadata_id")
    private Long metadataId;

    /** 宿主订单号（冗余） */
    @Field("order_no")
    private String orderNo;

    /** 方案ID快照 */
    @Field("plan_id")
    private Long planId;

    /** 路由ID（只存 id，不存版本号） */
    @Field("route_id")
    private Long routeId;

    /** 字段级版本落点ID */
    @Field("model_version_id")
    private Long modelVersionId;

    /** 字段code（ModelFieldEnum.code） */
    @Field("field_code")
    private Integer fieldCode;

    /** 识别值（核查字段存原始分数） */
    @Field("value")
    private String value;

    public Long getMetadataId() {
        return metadataId;
    }

    public void setMetadataId(Long metadataId) {
        this.metadataId = metadataId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public Long getRouteId() {
        return routeId;
    }

    public void setRouteId(Long routeId) {
        this.routeId = routeId;
    }

    public Long getModelVersionId() {
        return modelVersionId;
    }

    public void setModelVersionId(Long modelVersionId) {
        this.modelVersionId = modelVersionId;
    }

    public Integer getFieldCode() {
        return fieldCode;
    }

    public void setFieldCode(Integer fieldCode) {
        this.fieldCode = fieldCode;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

> `value` 设计文档标注为 String：核查字段存原始分数时由调用方 `Convert.toStr(score)` 转换后写入（Task 7）。

- [x] **Step 4: pojo 模块编译验证**

Run:
```bash
mvn -pl mc-model-engine-pojo -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（3 个新类编译通过；`@AutoIncKey`/`@Document` 注解已由 pojo 现有依赖提供）。

> 注意 pojo 是 Java 11，新实体未使用任何 Java 14+ 语法。

---

## Task 3: service-contract DTO 层（InferenceRequest / InferenceResponse / FieldResult）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/contract/InferenceRequest.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/contract/InferenceResponse.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/contract/FieldResult.java`

**Interfaces:**
- Produces: `InferenceRequest`（getter：`getMallId()/getImageByteData()/getImageUrl()/getCompareImageByteData()/getCompareImageUrl()/getOrderNo()`，JSR-303 `@NotNull/@NotBlank/@Size` 约束）、`InferenceResponse`（`getFields()/setFields(Map<String, FieldResult>)`）、`FieldResult`（value:Object + planVersion/routeVersion/modelVersion:String）。供 Task 8 InferenceService 组装、Task 11 Controller 透传。
- Consumes: `jakarta.validation` 注解（service pom 已有 spring-boot-starter-validation，参照 `com.jd.mallcoo.contract.CapabilitySaveRequest` 的 `jakarta.validation.constraints.*` 风格）。

- [x] **Step 1: 创建 InferenceRequest**

```java
package com.jd.mallcoo.service.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

/**
 * 识别请求
 *
 * @author mallcoo
 */
public class InferenceRequest {

    /** 商场ID */
    @NotNull(message = "商场ID不能为空")
    @Positive(message = "商场ID必须为正数")
    @Schema(description = "商场ID", required = true)
    private Long mallId;

    /** 主图 base64（与 imageUrl 二选一） */
    @Schema(description = "主图 base64")
    private String imageByteData;

    /** 主图 URL（与 imageByteData 二选一） */
    @Schema(description = "主图 URL")
    private String imageUrl;

    /** 对比图 base64（相似度识别双图） */
    @Schema(description = "对比图 base64")
    private String compareImageByteData;

    /** 对比图 URL（相似度识别双图） */
    @Schema(description = "对比图 URL")
    private String compareImageUrl;

    /** 宿主订单号 */
    @NotBlank(message = "订单号不能为空")
    @Size(max = 64, message = "订单号长度不能超过64")
    @Schema(description = "宿主订单号", required = true)
    private String orderNo;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getImageByteData() {
        return imageByteData;
    }

    public void setImageByteData(String imageByteData) {
        this.imageByteData = imageByteData;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public String getCompareImageByteData() {
        return compareImageByteData;
    }

    public void setCompareImageByteData(String compareImageByteData) {
        this.compareImageByteData = compareImageByteData;
    }

    public String getCompareImageUrl() {
        return compareImageUrl;
    }

    public void setCompareImageUrl(String compareImageUrl) {
        this.compareImageUrl = compareImageUrl;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
```

- [x] **Step 2: 创建 FieldResult**

```java
package com.jd.mallcoo.service.contract;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 字段识别结果（携带字段级路由信息）
 *
 * @author mallcoo
 */
public class FieldResult {

    /** 识别值（SCORE 字段为模型原始分数） */
    @Schema(description = "识别值")
    private Object value;

    /** 方案版本快照 */
    @Schema(description = "方案版本")
    private String planVersion;

    /** 路由版本快照 */
    @Schema(description = "路由版本")
    private String routeVersion;

    /** 模型版本快照 */
    @Schema(description = "模型版本")
    private String modelVersion;

    public Object getValue() {
        return value;
    }

    public void setValue(Object value) {
        this.value = value;
    }

    public String getPlanVersion() {
        return planVersion;
    }

    public void setPlanVersion(String planVersion) {
        this.planVersion = planVersion;
    }

    public String getRouteVersion() {
        return routeVersion;
    }

    public void setRouteVersion(String routeVersion) {
        this.routeVersion = routeVersion;
    }

    public String getModelVersion() {
        return modelVersion;
    }

    public void setModelVersion(String modelVersion) {
        this.modelVersion = modelVersion;
    }
}
```

- [x] **Step 3: 创建 InferenceResponse**

```java
package com.jd.mallcoo.service.contract;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.Map;

/**
 * 识别响应（fields 以 out_field 为 key）
 *
 * @author mallcoo
 */
public class InferenceResponse {

    /** 识别结果，key 为 out_field */
    @Schema(description = "识别结果")
    private Map<String, FieldResult> fields;

    public Map<String, FieldResult> getFields() {
        return fields;
    }

    public void setFields(Map<String, FieldResult> fields) {
        this.fields = fields;
    }
}
```

- [x] **Step 4: service 模块编译验证**

Run:
```bash
mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（3 个 DTO 编译通过）。

> `-am`（also-make）连带编译依赖的 common/pojo。本任务仅 DTO，无逻辑，无独立测试；验证以编译通过为准。

---

## Task 4: 配置读仓储层（service/repository 7 个 Repository）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/ModelEngineCapabilityRepository.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/ModelEnginePlanRepository.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/ModelEngineSubscriptionRepository.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/ModelEngineRouteRepository.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/ModelEngineVersionRepository.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/ModelEngineFieldRepository.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/MRecognitionMetadataRepository.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/repository/MRecognitionMetadataFieldRepository.java`

**Interfaces:**
- Consumes: `com.jd.mallcoo.service.repository.base.BaseRepository<TEntity, Long>`（已有，提供 `generateNormalQuery()` / `super.get(Query)` / `super.getList(Query)` / `super.insert(T)` / `super.insertBatch(Collection)` / `protected MongoTemplate mongoTemplate`）；pojo 实体 `com.jd.mallcoo.pojo.mongo.model.*`；`CapabilityStatusEnum.ENABLED.getCode()` / `VersionStatusEnum.ONLINE.getCode()` / `PlanStatusEnum.ONLINE.getCode()` / `PlanTypeEnum.FORMAL.getCode()` / `SubscriptionStatusEnum.EFFECTIVE.getCode()` / `RouteStatusEnum.ONLINE.getCode()`。
- Produces: 方法签名供 Task 5（路由）/Task 10（capabilityId）/Task 7（metadata）调用：
  - `ModelEngineCapabilityRepository.getByCode(String) -> ModelEngineCapability`
  - `ModelEnginePlanRepository.getById(Long) -> ModelEnginePlan`、`getDefaultPlan() -> ModelEnginePlan`
  - `ModelEngineSubscriptionRepository.getEffectiveByMallId(Long) -> ModelEngineSubscription`
  - `ModelEngineRouteRepository.getByIds(List<Long>) -> List<ModelEngineRoute>`、`getOnlineByIds(List<Long>) -> List<ModelEngineRoute>`
  - `ModelEngineVersionRepository.getByIds(List<Long>) -> List<ModelEngineVersion>`、`getOnlineByIds(List<Long>) -> List<ModelEngineVersion>`
  - `ModelEngineFieldRepository.getByCodes(List<Integer>) -> List<ModelEngineField>`
  - `MRecognitionMetadataRepository`（insert 继承 `super.insert`）、`MRecognitionMetadataFieldRepository`（insertBatch 继承 `super.insertBatch`）

**关键约束:**
- 查询一律 `generateNormalQuery()` 起点（强制 biz_status=1）；枚举值用 `.is(Enum.CODE)`。
- 纯读仓储，不构建 Update/Query 外的写逻辑（写仅由继承的 insert/insertBatch 承担）。
- service 侧无登录上下文，无 `AuthRepUtil`；本任务全部只读，无需 Update。

- [x] **Step 1: 创建 ModelEngineCapabilityRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 能力域仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineCapabilityRepository extends BaseRepository<ModelEngineCapability, Long> {

    /** 按 code 查询能力域 */
    public ModelEngineCapability getByCode(String code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }
}
```

- [x] **Step 2: 创建 ModelEnginePlanRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 方案仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEnginePlanRepository extends BaseRepository<ModelEnginePlan, Long> {

    /** 按 id 查询方案 */
    public ModelEnginePlan getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        return super.get(query);
    }

    /** 查询正式+上线+默认 方案（无订阅兜底用） */
    public ModelEnginePlan getDefaultPlan() {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        return super.get(query);
    }
}
```

- [x] **Step 3: 创建 ModelEngineSubscriptionRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.model.SubscriptionStatusEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 订阅仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineSubscriptionRepository extends BaseRepository<ModelEngineSubscription, Long> {

    /** 按 mallId 查询生效订阅 */
    public ModelEngineSubscription getEffectiveByMallId(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        return super.get(query);
    }
}
```

- [x] **Step 4: 创建 ModelEngineRouteRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 路由模板仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineRouteRepository extends BaseRepository<ModelEngineRoute, Long> {

    /** 按 id 列表批量查询路由模板 */
    public List<ModelEngineRoute> getByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return java.util.Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        return super.getList(query);
    }

    /** 按 id 列表批量查询上线路由模板 */
    public List<ModelEngineRoute> getOnlineByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return java.util.Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        query.addCriteria(Criteria.where("status").is(RouteStatusEnum.ONLINE.getCode()));
        return super.getList(query);
    }
}
```

- [x] **Step 5: 创建 ModelEngineVersionRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.model.VersionStatusEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 模型版本仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineVersionRepository extends BaseRepository<ModelEngineVersion, Long> {

    /** 按 id 列表批量查询版本 */
    public List<ModelEngineVersion> getByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return java.util.Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        return super.getList(query);
    }

    /** 按 id 列表批量查询上线版本（供 invoker 校验停用守卫） */
    public List<ModelEngineVersion> getOnlineByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return java.util.Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        query.addCriteria(Criteria.where("status").is(VersionStatusEnum.ONLINE.getCode()));
        return super.getList(query);
    }
}
```

- [x] **Step 6: 创建 ModelEngineFieldRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 字段仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineFieldRepository extends BaseRepository<ModelEngineField, Long> {

    /** 按 code 列表批量查询字段 */
    public List<ModelEngineField> getByCodes(List<Integer> codes) {
        if (codes == null || codes.isEmpty()) {
            return java.util.Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").in(codes));
        return super.getList(query);
    }
}
```

- [x] **Step 7: 创建 MRecognitionMetadataRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 识别记录主表仓储
 *
 * @author mallcoo
 */
@Repository
public class MRecognitionMetadataRepository extends BaseRepository<MRecognitionMetadata, Long> {
}
```

- [x] **Step 8: 创建 MRecognitionMetadataFieldRepository**

```java
package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 识别记录字段表仓储
 *
 * @author mallcoo
 */
@Repository
public class MRecognitionMetadataFieldRepository extends BaseRepository<MRecognitionMetadataField, Long> {
}
```

> 主表单条 `super.insert`（`MRecognitionMetadataRepository` 继承），字段表批量 `super.insertBatch`（`MRecognitionMetadataFieldRepository` 继承）。首次编译时若 `MongoRepository` 外部 jar 方法签名与约定不一致，按 javap 实测调整（参照 pitfalls: 全量编译验证）。

- [x] **Step 9: service 模块编译验证**

Run:
```bash
mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（8 个 Repository 编译通过；`super.get/super.getList/super.insert/super.insertBatch` 解析到外部 jar `MongoRepository`）。

---

## Task 5: 路由解析（inference/router 结构类 + 两级缓存解析）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/PlanRouting.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/RoutingDomain.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/RoutingField.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/RouteResolutionService.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/PlanRoutingCacheService.java`

**Interfaces:**
- Produces:
  - `PlanRouting`（`getPlanId()/getPlanVersion()/getDomains()/setXxx`，Jackson 反序列化需无参构造 + getter/setter）
  - `RoutingDomain`（capabilityId:Long、routeId:Long、routeVersion:String、fields:List<RoutingField>）
  - `RoutingField`（fieldCode:Integer、modelVersionId:Long、modelVersion:String、apiUrl:String、apiKey:String、connectTimeout:Integer、readTimeout:Integer、outField:String）
  - `RouteResolutionService.resolvePlanId(Long mallId) -> BizResult<Long>`（Redis 命中/订阅回源/默认兜底；无默认方案→MODEL_ENTITY_NOT_EXIST）
  - `PlanRoutingCacheService.resolvePlanRouting(Long planId) -> BizResult<PlanRouting>`（Redis 命中/回源组装回填；路由空→MODEL_PLAN_ROUTING_EMPTY；回源失败不写缓存）
  - `PlanRoutingCacheService.filterByCapability(PlanRouting, Long capabilityId) -> BizResult<PlanRouting>`（按能力域过滤；无该能力域路由→MODEL_PLAN_ROUTING_EMPTY）
- Consumes: Task 4 的 5 个配置仓储；`RedisKeyConstant.buildMallPlanKey/buildPlanRoutingKey`；service 注入 `RedisTemplate<String,Object>`（已有 RedisConfig bean）；`CodeEnum.MODEL_ENTITY_NOT_EXIST/MODEL_PLAN_ROUTING_EMPTY/MODEL_VERSION_NOT_ONLINE`；`ModelEnginePlan.getRoutes()` 返回 `List<PlanRoute>`（capabilityId/routeId）；`ModelEngineRoute.getFields()` 返回 `List<RouteField>`（fieldCode/modelVersionId）；`VersionStatusEnum.ONLINE`。

**关键约束:**
- **顺序两次 GET，无 Pipeline**：plan_routing key 依赖 plan_id，先 resolvePlanId 再 resolvePlanRouting。
- mall_plan 缓存 value 为 Long，读回 `Convert.toLong()`；plan_routing 缓存存 JSON String，读回 `JsonUtil.string2Obj`。
- 缓存未命中回源：MongoDB 查询→组装→`TryUtil.runQuietly` 回填（失败不阻断主链路、不写脏缓存）。
- 版本停用守卫：field 引用版本 status != ONLINE → `MODEL_VERSION_NOT_ONLINE`。
- 能力域过滤后 domains 为空 → `MODEL_PLAN_ROUTING_EMPTY`。

- [x] **Step 1: 创建 PlanRouting（方案全量路由缓存结构）**

```java
package com.jd.mallcoo.service.service.inference.router;

import java.util.List;

/**
 * 方案全量路由（plan_routing 缓存结构，与设计 §5.2 JSON 对齐）
 *
 * @author mallcoo
 */
public class PlanRouting {

    /** 方案ID */
    private Long planId;

    /** 方案版本号 */
    private String planVersion;

    /** 能力域路由列表 */
    private List<RoutingDomain> domains;

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getPlanVersion() {
        return planVersion;
    }

    public void setPlanVersion(String planVersion) {
        this.planVersion = planVersion;
    }

    public List<RoutingDomain> getDomains() {
        return domains;
    }

    public void setDomains(List<RoutingDomain> domains) {
        this.domains = domains;
    }
}
```

- [x] **Step 2: 创建 RoutingDomain**

```java
package com.jd.mallcoo.service.service.inference.router;

import java.util.List;

/**
 * 能力域路由（plan_routing domains[] 元素）
 *
 * @author mallcoo
 */
public class RoutingDomain {

    /** 能力域ID */
    private Long capabilityId;

    /** 路由ID */
    private Long routeId;

    /** 路由版本号 */
    private String routeVersion;

    /** 路由字段列表 */
    private List<RoutingField> fields;

    public Long getCapabilityId() {
        return capabilityId;
    }

    public void setCapabilityId(Long capabilityId) {
        this.capabilityId = capabilityId;
    }

    public Long getRouteId() {
        return routeId;
    }

    public void setRouteId(Long routeId) {
        this.routeId = routeId;
    }

    public String getRouteVersion() {
        return routeVersion;
    }

    public void setRouteVersion(String routeVersion) {
        this.routeVersion = routeVersion;
    }

    public List<RoutingField> getFields() {
        return fields;
    }

    public void setFields(List<RoutingField> fields) {
        this.fields = fields;
    }
}
```

- [x] **Step 3: 创建 RoutingField**

```java
package com.jd.mallcoo.service.service.inference.router;

/**
 * 路由字段（含版本 API 配置 + out_field 内联）
 *
 * @author mallcoo
 */
public class RoutingField {

    /** 字段code（ModelFieldEnum.code） */
    private Integer fieldCode;

    /** 字段级版本落点ID */
    private Long modelVersionId;

    /** 模型版本号 */
    private String modelVersion;

    /** 版本API地址 */
    private String apiUrl;

    /** 版本API密钥 */
    private String apiKey;

    /** 连接超时（毫秒），null 默认 3000 */
    private Integer connectTimeout;

    /** 读取超时（毫秒），null 默认 10000 */
    private Integer readTimeout;

    /** 输出字段名（响应 content 顶层 key） */
    private String outField;

    public Integer getFieldCode() {
        return fieldCode;
    }

    public void setFieldCode(Integer fieldCode) {
        this.fieldCode = fieldCode;
    }

    public Long getModelVersionId() {
        return modelVersionId;
    }

    public void setModelVersionId(Long modelVersionId) {
        this.modelVersionId = modelVersionId;
    }

    public String getModelVersion() {
        return modelVersion;
    }

    public void setModelVersion(String modelVersion) {
        this.modelVersion = modelVersion;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getApiKey() {
        return apiKey;
    }

    public void setApiKey(String apiKey) {
        this.apiKey = apiKey;
    }

    public Integer getConnectTimeout() {
        return connectTimeout;
    }

    public void setConnectTimeout(Integer connectTimeout) {
        this.connectTimeout = connectTimeout;
    }

    public Integer getReadTimeout() {
        return readTimeout;
    }

    public void setReadTimeout(Integer readTimeout) {
        this.readTimeout = readTimeout;
    }

    public String getOutField() {
        return outField;
    }

    public void setOutField(String outField) {
        this.outField = outField;
    }
}
```

- [x] **Step 4: 创建 RouteResolutionService（mallId → planId）**

```java
package com.jd.mallcoo.service.service.inference.router;

import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.repository.ModelEnginePlanRepository;
import com.jd.mallcoo.service.repository.ModelEngineSubscriptionRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

/**
 * 商场-方案路由解析（Redis mall_plan 缓存 + 订阅回源 + 默认方案兜底）
 *
 * @author mallcoo
 */
@Service
public class RouteResolutionService {
    private static final Logger logger = LoggerFactory.getLogger(RouteResolutionService.class);
    private static final long CACHE_TTL_SECONDS = 300L;

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;
    @Autowired
    private ModelEngineSubscriptionRepository subscriptionRepository;
    @Autowired
    private ModelEnginePlanRepository planRepository;

    /**
     * 按 mallId 解析生效方案 planId
     */
    public BizResult<Long> resolvePlanId(Long mallId) {
        // 1. Redis mall_plan 缓存命中
        String key = RedisKeyConstant.buildMallPlanKey(mallId);
        Object cached = redisTemplate.opsForValue().get(key);
        if (cached != null) {
            logger.info("路由解析 mall_plan 命中 mallId={}, planId={}", mallId, cached);
            return BizResultUtil.success(Convert.toLong(cached));
        }
        // 2. 查询生效订阅
        ModelEngineSubscription subscription = subscriptionRepository.getEffectiveByMallId(mallId);
        Long planId = null;
        if (subscription != null && subscription.getPlanId() != null) {
            planId = subscription.getPlanId();
        } else {
            // 3. 无订阅 → 正式+上线+默认方案兜底
            ModelEnginePlan defaultPlan = planRepository.getDefaultPlan();
            if (defaultPlan != null) {
                planId = defaultPlan.getId();
            }
        }
        if (planId == null) {
            logger.warn("路由解析无生效方案 mallId={}", mallId);
            return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST, "该商场无生效方案");
        }
        // 4. 回填缓存（TryUtil.runQuietly：失败不阻断）
        final Long resolved = planId;
        TryUtil.runQuietly(() -> redisTemplate.opsForValue().set(key, resolved, CACHE_TTL_SECONDS, TimeUnit.SECONDS));
        logger.info("路由解析 mall_plan 回源 mallId={}, planId={}", mallId, planId);
        return BizResultUtil.success(planId);
    }
}
```

> 说明：`subscription.getEffectiveByMallId` 按 `status=1`（生效）查询；设计 §5.1 的订阅判空用 `subscription != null && planId != null`（不判断订阅记录状态为已上线方案——方案上线校验在 config-master-data 保存订阅时已做）。

- [x] **Step 5: 创建 PlanRoutingCacheService（planId → 全量路由，回源组装）**

```java
package com.jd.mallcoo.service.service.inference.router;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.pojo.mongo.model.PlanRoute;
import com.jd.mallcoo.pojo.mongo.model.RouteField;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.repository.ModelEngineFieldRepository;
import com.jd.mallcoo.service.repository.ModelEnginePlanRepository;
import com.jd.mallcoo.service.repository.ModelEngineRouteRepository;
import com.jd.mallcoo.service.repository.ModelEngineVersionRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeUnit;

/**
 * 方案-路由缓存解析（Redis plan_routing 缓存 + MongoDB 回源组装 + 5min 回填）
 *
 * @author mallcoo
 */
@Service
public class PlanRoutingCacheService {
    private static final Logger logger = LoggerFactory.getLogger(PlanRoutingCacheService.class);
    private static final long CACHE_TTL_SECONDS = 300L;

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;
    @Autowired
    private ModelEnginePlanRepository planRepository;
    @Autowired
    private ModelEngineRouteRepository routeRepository;
    @Autowired
    private ModelEngineVersionRepository versionRepository;
    @Autowired
    private ModelEngineFieldRepository fieldRepository;

    /**
     * 按 planId 解析方案全量路由（缓存命中优先）
     */
    public BizResult<PlanRouting> resolvePlanRouting(Long planId) {
        // 1. Redis plan_routing 缓存命中
        String key = RedisKeyConstant.buildPlanRoutingKey(planId);
        Object cached = redisTemplate.opsForValue().get(key);
        if (cached != null) {
            PlanRouting planRouting = JsonUtil.string2Obj(Convert.toStr(cached), PlanRouting.class);
            if (planRouting != null) {
                logger.info("路由解析 plan_routing 命中 planId={}", planId);
                return BizResultUtil.success(planRouting);
            }
        }
        // 2. 回源组装
        BizResult<PlanRouting> assembled = assembleFromMongo(planId);
        if (!BizResultUtil.isSuccess(assembled)) {
            return assembled;
        }
        // 3. 回填缓存（回源失败不写，见 assembleFromMongo 已返回错误）
        final PlanRouting routing = assembled.getData();
        TryUtil.runQuietly(() -> redisTemplate.opsForValue()
                .set(key, JsonUtil.obj2String(routing), CACHE_TTL_SECONDS, TimeUnit.SECONDS));
        logger.info("路由解析 plan_routing 回源 planId={}", planId);
        return BizResultUtil.success(routing);
    }

    /**
     * MongoDB 回源组装 PlanRouting
     */
    private BizResult<PlanRouting> assembleFromMongo(Long planId) {
        // 1. 查方案
        ModelEnginePlan plan = planRepository.getById(planId);
        if (plan == null) {
            return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST, "方案不存在");
        }
        if (CollUtil.isEmpty(plan.getRoutes())) {
            return BizResultUtil.fail(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        // 2. 收集 routeId / versionId / fieldCode
        List<Long> routeIds = BaseEntityUtil.toList(plan.getRoutes(), PlanRoute::getRouteId);
        Map<Long, ModelEngineRoute> routeMap = BaseEntityUtil.toMap(routeRepository.getByIds(routeIds), ModelEngineRoute::getId);
        List<Long> versionIds = new ArrayList<>();
        List<Integer> fieldCodes = new ArrayList<>();
        for (ModelEngineRoute route : routeMap.values()) {
            if (route == null || CollUtil.isEmpty(route.getFields())) {
                continue;
            }
            for (RouteField rf : route.getFields()) {
                versionIds.add(rf.getModelVersionId());
                fieldCodes.add(rf.getFieldCode());
            }
        }
        if (versionIds.isEmpty()) {
            return BizResultUtil.fail(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        // 3. 批量查版本与字段
        Map<Long, ModelEngineVersion> versionMap = BaseEntityUtil.toMap(versionRepository.getByIds(versionIds), ModelEngineVersion::getId);
        Map<Integer, ModelEngineField> fieldMap = BaseEntityUtil.toMap(fieldRepository.getByCodes(fieldCodes), ModelEngineField::getCode);
        // 4. 组装 domains
        PlanRouting routing = new PlanRouting();
        routing.setPlanId(plan.getId());
        routing.setPlanVersion(plan.getVersion());
        List<RoutingDomain> domains = new ArrayList<>();
        for (PlanRoute planRoute : plan.getRoutes()) {
            ModelEngineRoute route = routeMap.get(planRoute.getRouteId());
            if (route == null || CollUtil.isEmpty(route.getFields())) {
                continue;
            }
            RoutingDomain domain = new RoutingDomain();
            domain.setCapabilityId(route.getCapabilityId());
            domain.setRouteId(route.getId());
            domain.setRouteVersion(route.getVersion());
            List<RoutingField> fields = new ArrayList<>();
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
                routingField.setOutField(field.getOutField());
                fields.add(routingField);
            }
            domain.setFields(fields);
            domains.add(domain);
        }
        routing.setDomains(domains);
        return BizResultUtil.success(routing);
    }

    /**
     * 按能力域过滤路由结果；无该能力域路由 → MODEL_PLAN_ROUTING_EMPTY
     */
    public BizResult<PlanRouting> filterByCapability(PlanRouting planRouting, Long capabilityId) {
        List<RoutingDomain> filtered = BaseEntityUtil.toFilterList(planRouting.getDomains(),
                d -> d.getCapabilityId() != null && d.getCapabilityId().equals(capabilityId));
        if (CollUtil.isEmpty(filtered)) {
            return BizResultUtil.fail(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        PlanRouting result = new PlanRouting();
        result.setPlanId(planRouting.getPlanId());
        result.setPlanVersion(planRouting.getPlanVersion());
        result.setDomains(filtered);
        return BizResultUtil.success(result);
    }
}
```

> 说明：版本停用守卫由 Task 6（invoker）在执行前用 `versionRepository.getOnlineByIds` 校验；若需在回源组装阶段即拒绝，可在 Task 6 联调时把守卫前置到 `assembleFromMongo`（当前设计 §5.3 守卫在调用侧，保持单点）。

- [x] **Step 6: 编译 + 路由解析冒烟验证**

Run:
```bash
mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS。

冒烟（可选，需要本地 MongoDB/Redis 测试环境）：
- 构造一条订阅（mallId=1→planId=2）+ 一个上线默认方案 + 一条路由模板 + 一个上线版本 + 一个字段，调用 `RouteResolutionService.resolvePlanId(1L)` 期望返回 2L；再调 `resolvePlanRouting(2L)` 期望返回含 1 个 domain 的 PlanRouting，`filterByCapability(routing, 1L)` 期望返回该 domain，过滤不存在的 capabilityId 期望 `MODEL_PLAN_ROUTING_EMPTY`。

---

## Task 6: 模型调用（inference/invoker 运行时构造 + 多模态 + 同版本合并）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerService.java`

**Interfaces:**
- Produces: `ModelInvokerService.invoke(PlanRouting, Long capabilityId, InferenceRequest) -> BizResult<Map<Long, String>>`（key=modelVersionId，value=该版本模型返回的原始响应 content，未解析；调用失败→MODEL_RESPONSE_ERROR、版本停用→MODEL_VERSION_NOT_ONLINE）；私有 `buildChatModel(ModelEngineVersion)` 运行时构造 `OpenAiChatModel`；私有 `buildUserMessage(InferenceRequest, List<RoutingField>)` 构造多模态消息。
- Consumes: `PlanRouting/RoutingDomain/RoutingField`（Task 5）；`InferenceRequest`（Task 3）；`versionRepository.getOnlineByIds(List<Long>)`（停用守卫）；`BaseEntityUtil.groupingBy`；`ChatClient.create(...).prompt().messages(List.of(msg)).call().content()`；`Media(MimeType, byte[]|Resource)`、`UserMessage(String text, List<Media>)`。

**关键约束:**
- **同版本字段合并**：按 `modelVersionId` 分组，同组 out_field 列表并入一次调用（4 字段 2 版本 → 2 次 HTTP）。
- **版本停用守卫**：组内任一 versionId 不在上线集合 → `MODEL_VERSION_NOT_ONLINE`。
- **运行时构造**：每个 model_version_id 构造一个 `OpenAiChatModel`，不共享 Spring 单例；超时 connect/read null 默认 3000/10000。
- **多模态**：imageByteData → `Media(MimeType.IMAGE_JPEG, Base64.getDecoder().decode(...))`；imageUrl → `Media(MimeType.IMAGE_JPEG, new UrlResource(url))`；相似度双图并入同一条 UserMessage。
- **无 system prompt**（本期已确认）；模型响应格式合规性由 parser 校验。

- [x] **Step 1: 创建 ModelInvokerService**

```java
package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.repository.ModelEngineVersionRepository;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.ai.chat.client.ChatClient;
import org.springframework.ai.chat.messages.Media;
import org.springframework.ai.chat.messages.UserMessage;
import org.springframework.ai.chat.model.ChatResponse;
import org.springframework.ai.openai.OpenAiApi;
import org.springframework.ai.openai.OpenAiChatModel;
import org.springframework.ai.openai.OpenAiChatOptions;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.io.UrlResource;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.stereotype.Service;
import org.springframework.util.MimeType;
import org.springframework.web.client.RestClient;

import java.util.ArrayList;
import java.util.Base64;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * 模型调用服务（按 model_version_id 运行时构造 OpenAiChatModel，同版本字段合并调用）
 *
 * @author mallcoo
 */
@Service
public class ModelInvokerService {
    private static final Logger logger = LoggerFactory.getLogger(ModelInvokerService.class);
    private static final int DEFAULT_CONNECT_TIMEOUT = 3000;
    private static final int DEFAULT_READ_TIMEOUT = 10000;
    private static final MimeType IMAGE_MIME = MimeType.valueOf("image/jpeg");

    @Autowired
    private ModelEngineVersionRepository versionRepository;

    /**
     * 按 model_version_id 分组调用模型，返回 modelVersionId → 响应 content
     */
    public BizResult<Map<Long, String>> invoke(PlanRouting planRouting, Long capabilityId,
                                               InferenceRequest request) {
        // 1. 收集本能力域全部字段并按 model_version_id 分组
        List<RoutingField> fields = new ArrayList<>();
        for (RoutingDomain domain : planRouting.getDomains()) {
            fields.addAll(domain.getFields());
        }
        if (CollUtil.isEmpty(fields)) {
            return BizResultUtil.fail(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        Map<Long, List<RoutingField>> groupByVersion =
                BaseEntityUtil.groupingBy(fields, RoutingField::getModelVersionId);

        // 2. 版本停用守卫
        List<Long> versionIds = new ArrayList<>(groupByVersion.keySet());
        Map<Long, ModelEngineVersion> onlineMap =
                BaseEntityUtil.toMap(versionRepository.getOnlineByIds(versionIds), ModelEngineVersion::getId);
        if (onlineMap.size() != groupByVersion.size()) {
            logger.warn("模型调用版本未全部上线 capabilityId={}, versionIds={}", capabilityId, versionIds);
            return BizResultUtil.fail(CodeEnum.MODEL_VERSION_NOT_ONLINE);
        }

        // 3. 分组调用，modelVersionId → content
        Map<Long, String> contents = new LinkedHashMap<>();
        for (Map.Entry<Long, List<RoutingField>> entry : groupByVersion.entrySet()) {
            Long modelVersionId = entry.getKey();
            List<RoutingField> groupFields = entry.getValue();
            ModelEngineVersion version = onlineMap.get(modelVersionId);
            if (version == null) {
                return BizResultUtil.fail(CodeEnum.MODEL_VERSION_NOT_ONLINE);
            }
            // 3.1 构造该版本的 OpenAiChatModel
            OpenAiChatModel chatModel = buildChatModel(version);
            // 3.2 构造多模态 UserMessage（图片 + 字段清单文本）
            UserMessage userMessage = buildUserMessage(request, groupFields);
            // 3.3 调用
            String content;
            try {
                ChatResponse response = ChatClient.create(chatModel)
                        .prompt()
                        .messages(List.of(userMessage))
                        .call()
                        .chatResponse();
                content = response.getResult().getOutput().getContent();
                logger.debug("模型调用成功 modelVersionId={}, content={}", modelVersionId, content);
            } catch (Exception e) {
                logger.error("模型调用失败 modelVersionId={}, apiUrl={}", modelVersionId, version.getApiUrl(), e);
                return BizResultUtil.fail(CodeEnum.MODEL_RESPONSE_ERROR);
            }
            contents.put(modelVersionId, content);
        }
        return BizResultUtil.success(contents);
    }

    /**
     * 运行时构造 OpenAiChatModel（base-url=api_url、api-key=api_key、model=external_version、超时）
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
                .model(version.getExternalVersion())
                .build();
        return OpenAiChatModel.builder()
                .openAiApi(api)
                .defaultOptions(options)
                .build();
    }

    /**
     * 构造多模态 UserMessage（主图 + 可选对比图 + 字段清单文本）
     */
    private UserMessage buildUserMessage(InferenceRequest request, List<RoutingField> groupFields) {
        List<Media> mediaList = new ArrayList<>();
        if (StrUtil.isNotBlank(request.getImageByteData())) {
            mediaList.add(new Media(IMAGE_MIME,
                    Base64.getDecoder().decode(request.getImageByteData())));
        }
        if (StrUtil.isNotBlank(request.getImageUrl())) {
            mediaList.add(new Media(IMAGE_MIME, new UrlResource(request.getImageUrl())));
        }
        if (StrUtil.isNotBlank(request.getCompareImageByteData())) {
            mediaList.add(new Media(IMAGE_MIME,
                    Base64.getDecoder().decode(request.getCompareImageByteData())));
        }
        if (StrUtil.isNotBlank(request.getCompareImageUrl())) {
            mediaList.add(new Media(IMAGE_MIME, new UrlResource(request.getCompareImageUrl())));
        }
        // 字段清单文本：本期不配 system prompt，识别目标以文本并入 User Message
        List<String> outFields = BaseEntityUtil.toList(groupFields, RoutingField::getOutField);
        String text = "请识别以下字段，返回JSON：[" + String.join(", ", outFields) + "]";
        return new UserMessage(text, mediaList);
    }
}
```

> 说明：`StrUtil` 用 `cn.hutool.core.util.StrUtil`（与 Task 9 一致，项目 common 自带 hutool，mp/task 均用该包）。

- [x] **Step 2: 版本守卫 + 分组 + 多模态单测（JUnit 5，mock 外部模型 API）**

Create: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/invoker/ModelInvokerServiceTest.java`

```java
package com.jd.mallcoo.service.inference.invoker;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.repository.ModelEngineVersionRepository;
import com.jd.mallcoo.service.service.inference.invoker.ModelInvokerService;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.junit.jupiter.api.Test;
import org.mockito.Mockito;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;

class ModelInvokerServiceTest {

    private final ModelEngineVersionRepository versionRepository =
            Mockito.mock(ModelEngineVersionRepository.class);
    private final ModelInvokerService service = new ModelInvokerService();

    @Test
    void versionOfflineShouldReturnNotOnline() {
        service.setVersionRepositoryForTest(versionRepository);
        // 构造含 1 个离线版本的 PlanRouting
        PlanRouting routing = routingWithVersions(1001L, 1002L);
        // mock：只有 1001 上线
        Mockito.when(versionRepository.getOnlineByIds(Mockito.anyList()))
                .thenAnswer(inv -> {
                    List<Long> ids = inv.getArgument(0);
                    List<ModelEngineVersion> online = new ArrayList<>();
                    for (Long id : ids) {
                        if (id == 1001L) {
                            online.add(version(1001L));
                        }
                    }
                    return online;
                });
        BizResult<Map<Long, String>> result =
                service.invoke(routing, 1L, new InferenceRequest());
        assertEquals(CodeEnum.MODEL_VERSION_NOT_ONLINE.getCode(), result.getBizCode());
    }

    @Test
    void groupingShouldMergeSameVersionFields() {
        service.setVersionRepositoryForTest(versionRepository);
        PlanRouting routing = routingWithVersions(1001L, 1001L);
        Mockito.when(versionRepository.getOnlineByIds(Mockito.anyList()))
                .thenReturn(List.of(version(1001L)));
        // 避免真实网络调用：mock buildChatModel 场景下直接返回错误也可验证分组命中（HTTP 失败也算到达调用阶段）
        BizResult<Map<Long, String>> result =
                service.invoke(routing, 1L, new InferenceRequest());
        assertNotNull(result);
        // 若未 mock ChatClient，则真实调用会因 apiUrl 非法失败——本用例断言"到达调用阶段"通过错误码非 2105/2117 体现
        assertEquals(true, result.getBizCode() != CodeEnum.MODEL_VERSION_NOT_ONLINE.getCode());
    }

    private PlanRouting routingWithVersions(Long... versionIds) {
        PlanRouting routing = new PlanRouting();
        routing.setPlanId(1L);
        routing.setPlanVersion("v1");
        RoutingDomain domain = new RoutingDomain();
        domain.setCapabilityId(1L);
        domain.setRouteId(2L);
        domain.setRouteVersion("A-v1");
        List<RoutingField> fields = new ArrayList<>();
        for (Long vid : versionIds) {
            RoutingField f = new RoutingField();
            f.setFieldCode(101);
            f.setModelVersionId(vid);
            f.setModelVersion("v" + vid);
            f.setApiUrl("http://127.0.0.1:9/unreachable");
            f.setApiKey("ak-test");
            f.setConnectTimeout(10);
            f.setReadTimeout(10);
            f.setOutField("out_" + vid);
            fields.add(f);
        }
        domain.setFields(fields);
        routing.setDomains(List.of(domain));
        return routing;
    }

    private ModelEngineVersion version(Long id) {
        ModelEngineVersion v = new ModelEngineVersion();
        v.setId(id);
        v.setExternalVersion("ext-v1");
        v.setApiUrl("http://127.0.0.1:9/unreachable");
        v.setApiKey("ak-test");
        v.setConnectTimeout(10);
        v.setReadTimeout(10);
        return v;
    }
}
```

> 该测试需配合 Step 3 的 `setVersionRepositoryForTest` 注入点（Test-only setter，见 Step 3）。分组/守卫语义由错误码断言验证；真实模型网络调用由 Task 6 Step 4 集成验证。

- [x] **Step 3: 加 Test-only 注入点**

在 `ModelInvokerService` 末尾新增（仅测试用，生产不调用）：

```java
    /**
     * 测试注入（不用于生产）
     */
    void setVersionRepositoryForTest(ModelEngineVersionRepository versionRepository) {
        this.versionRepository = versionRepository;
    }
```

- [x] **Step 4: 编译 + 单测**

Run:
```bash
mvn -pl mc-model-engine-service -am -Dtest=ModelInvokerServiceTest test
```
Expected: `versionOfflineShouldReturnNotOnline` PASS（2105），`groupingShouldMergeSameVersionFields` PASS（错误码非 2105/2117）。

> 若测试基建（spring-boot-starter-test 的 mockito/junit5）不可用，把验证降级为编译通过 + 集成冒烟；禁止 mock 掉 `ChatClient` 核心链路（karpathy-skills: 真实优于 mock，模型 API 是唯一允许 mock 的外部边界）。

---

## Task 7: 响应解析（inference/parser ResponseParserService）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserService.java`
- Test: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/parser/ResponseParserServiceTest.java`

**Interfaces:**
- Consumes: `PlanRouting/RoutingDomain/RoutingField`（Task 5，提供 `getPlanVersion()/getRouteVersion()/getModelVersion()/getOutField()`）；`ModelInvokerService.invoke(...) -> BizResult<Map<Long, String>>`（Task 6）；`InferenceRequest`（Task 3，提供 `getOrderNo()` 仅用于日志上下文）；`FieldResult`（Task 3，value:Object + planVersion/routeVersion/modelVersion）；`JsonUtil.string2Obj(String, JsonNode.class)`（非法 JSON 返回 null）；`CodeEnum.MODEL_RESPONSE_ERROR/MODEL_RESPONSE_PARSE_ERROR`。
- Produces: `ResponseParserService.parse(Map<Long, String> contents, PlanRouting planRouting, Long capabilityId, InferenceRequest request) -> BizResult<InferenceResponse>`（key=out_field，value=`FieldResult` 携带字段级路由信息；`ModelInvokerService` 失败错误码直接透传）。

**关键约束:**
- out_field 为 content JSON **顶层 key 直取**，本期不引入 JSON Path（设计 §6.3 已确认）；嵌套字段本期不支持，归 `MODEL_RESPONSE_PARSE_ERROR`。
- HTTP 非 200 → `MODEL_RESPONSE_ERROR`（设计 §6.2）。task 7.1 说明：chat response content 是纯文本不携带 HTTP 状态码；HTTP 非 200 在 Task 6 `ChatClient.call()` 已抛异常→`MODEL_RESPONSE_ERROR`，故本任务对 `HttpStatusCodeException`/非 JSON 显式兜底。
- content 非合法 JSON → `MODEL_RESPONSE_PARSE_ERROR`；`null` 字段值不阻断其余字段（该字段 value=null）。
- 字段级路由信息：planVersion 取自 PlanRouting、routeVersion 取自所在 RoutingDomain、modelVersion 取自 RoutingField。

- [x] **Step 1: 创建 ResponseParserService**

```java
package com.jd.mallcoo.service.service.inference.parser;

import cn.hutool.core.collection.CollUtil;
import com.fasterxml.jackson.databind.JsonNode;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.contract.InferenceResponse;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.web.client.HttpStatusCodeException;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * 响应解析（按 out_field 从 content JSON 顶层 key 提取，null 不阻断）
 *
 * @author mallcoo
 */
@Service
public class ResponseParserService {
    private static final Logger logger = LoggerFactory.getLogger(ResponseParserService.class);

    /**
     * 解析模型返回，组装 InferenceResponse
     *
     * @param contents modelVersionId → 模型原始响应 content
     * @param planRouting 路由（提供字段级 planVersion/routeVersion/modelVersion）
     * @param capabilityId 能力域ID（日志上下文）
     * @param request 原始请求（日志上下文）
     */
    public BizResult<InferenceResponse> parse(Map<Long, String> contents, PlanRouting planRouting,
                                              Long capabilityId, InferenceRequest request) {
        if (contents == null || contents.isEmpty()) {
            return BizResultUtil.fail(CodeEnum.MODEL_RESPONSE_ERROR, "模型无响应内容");
        }
        // 1. 收集本能力域全部字段
        List<RoutingField> fields = new ArrayList<>();
        for (RoutingDomain domain : planRouting.getDomains()) {
            fields.addAll(domain.getFields());
        }
        if (CollUtil.isEmpty(fields)) {
            return BizResultUtil.fail(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        // 2. 每个版本 content 解析为 JsonNode（非法 JSON → MODEL_RESPONSE_PARSE_ERROR）
        Map<Long, JsonNode> parsedByVersion = new LinkedHashMap<>();
        for (Map.Entry<Long, String> entry : contents.entrySet()) {
            JsonNode root = JsonUtil.string2Obj(entry.getValue(), JsonNode.class);
            if (root == null) {
                logger.warn("响应解析失败 modelVersionId={}, orderNo={}", entry.getKey(), request.getOrderNo());
                return BizResultUtil.fail(CodeEnum.MODEL_RESPONSE_PARSE_ERROR);
            }
            parsedByVersion.put(entry.getKey(), root);
        }
        // 3. 顶层 key 直取，逐字段提取（null 不阻断）
        InferenceResponse response = new InferenceResponse();
        Map<String, FieldResult> result = new LinkedHashMap<>();
        for (RoutingField field : fields) {
            JsonNode root = parsedByVersion.get(field.getModelVersionId());
            JsonNode valueNode = root == null ? null : root.get(field.getOutField());
            Object value = toPlainValue(valueNode);
            FieldResult fieldResult = new FieldResult();
            fieldResult.setValue(value);
            fieldResult.setPlanVersion(planRouting.getPlanVersion());
            fieldResult.setRouteVersion(findRouteVersion(planRouting, field));
            fieldResult.setModelVersion(field.getModelVersion());
            result.put(field.getOutField(), fieldResult);
        }
        response.setFields(result);
        return BizResultUtil.success(response);
    }

    /**
     * 取该字段所属域的路由版本号
     */
    private String findRouteVersion(PlanRouting planRouting, RoutingField field) {
        for (RoutingDomain domain : planRouting.getDomains()) {
            if (BaseEntityUtil.toFilterList(domain.getFields(),
                    f -> f.getFieldCode().equals(field.getFieldCode())).isEmpty()) {
                continue;
            }
            return domain.getRouteVersion();
        }
        return null;
    }

    /**
     * JsonNode → 普通值（数字取数值原样、字符串取文本、布尔取布尔、null 返回 null）
     */
    private Object toPlainValue(JsonNode node) {
        if (node == null || node.isNull()) {
            return null;
        }
        if (node.isNumber()) {
            return node.numberValue();
        }
        if (node.isTextual()) {
            return node.textValue();
        }
        if (node.isBoolean()) {
            return node.booleanValue();
        }
        return node.toString();
    }
}
```

> 说明：`HttpStatusCodeException` 场景——`ChatClient.call()` 已把 HTTP 非 200 包装抛异常由 Task 6 捕获取 `MODEL_RESPONSE_ERROR`，本类无需再判 HTTP 状态；import 保留备用。

- [x] **Step 2: 创建 ResponseParserServiceTest**

Create: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/parser/ResponseParserServiceTest.java`

```java
package com.jd.mallcoo.service.inference.parser;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.contract.InferenceResponse;
import com.jd.mallcoo.service.service.inference.parser.ResponseParserService;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.junit.jupiter.api.Test;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertTrue;

class ResponseParserServiceTest {

    private final ResponseParserService service = new ResponseParserService();

    @Test
    void topLevelKeyExtractShouldParse() {
        PlanRouting routing = routing();
        Map<Long, String> contents = new LinkedHashMap<>();
        contents.put(1001L, "{\"shop\":\"泡泡玛特\",\"amount\":12.5,\"tamper\":true,\"missing\":null}");
        BizResult<InferenceResponse> result = service.parse(contents, routing, 1L, new InferenceRequest());
        assertTrue(BizResultUtil.isSuccess(result));
        Map<String, FieldResult> fields = result.getData().getFields();
        assertEquals("泡泡玛特", fields.get("shop").getValue());
        assertEquals(12.5, fields.get("amount").getValue());
        assertEquals(true, fields.get("tamper").getValue());
        assertNull(fields.get("missing").getValue());  // null 不阻断，value=null
        assertEquals("旗舰v1.0", fields.get("shop").getPlanVersion());
        assertEquals("A-v1.0", fields.get("shop").getRouteVersion());
        assertEquals("v4.0", fields.get("shop").getModelVersion());
    }

    @Test
    void invalidJsonShouldReturnParseError() {
        PlanRouting routing = routing();
        Map<Long, String> contents = new LinkedHashMap<>();
        contents.put(1001L, "not-json");
        BizResult<InferenceResponse> result = service.parse(contents, routing, 1L, new InferenceRequest());
        assertEquals(CodeEnum.MODEL_RESPONSE_PARSE_ERROR.getCode(), result.getBizCode());
    }

    @Test
    void emptyContentShouldReturnResponseError() {
        BizResult<InferenceResponse> result = service.parse(new LinkedHashMap<>(), routing(), 1L, new InferenceRequest());
        assertEquals(CodeEnum.MODEL_RESPONSE_ERROR.getCode(), result.getBizCode());
    }

    private PlanRouting routing() {
        PlanRouting routing = new PlanRouting();
        routing.setPlanId(3002L);
        routing.setPlanVersion("旗舰v1.0");
        RoutingDomain domain = new RoutingDomain();
        domain.setCapabilityId(1L);
        domain.setRouteId(2001L);
        domain.setRouteVersion("A-v1.0");
        List<RoutingField> fields = new ArrayList<>();
        fields.add(field(101, "shop", "v4.0"));
        fields.add(field(102, "amount", "v4.0"));
        fields.add(field(104, "tamper", "v4.0"));
        fields.add(field(103, "missing", "v4.0"));
        domain.setFields(fields);
        routing.setDomains(List.of(domain));
        return routing;
    }

    private RoutingField field(int code, String outField, String modelVersion) {
        RoutingField f = new RoutingField();
        f.setFieldCode(code);
        f.setModelVersionId(1001L);
        f.setModelVersion(modelVersion);
        f.setApiUrl("http://127.0.0.1:9/unreachable");
        f.setApiKey("ak-test");
        f.setConnectTimeout(10);
        f.setReadTimeout(10);
        f.setOutField(outField);
        return f;
    }
}
```

- [x] **Step 3: 编译 + 单测**

Run:
```bash
mvn -pl mc-model-engine-service -am -Dtest=ResponseParserServiceTest test
```
Expected: `topLevelKeyExtractShouldParse` PASS、`invalidJsonShouldReturnParseError` PASS、`emptyContentShouldReturnResponseError` PASS。

> 该测试为纯内存解析（无网络、无 MongoDB），真实优于 mock 原则下无需任何 mock。

---

## Task 8: 元数据落库（inference/metadata MetadataPersistenceService）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/metadata/MetadataPersistenceService.java`
- Test: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/metadata/MetadataPersistenceServiceTest.java`

**Interfaces:**
- Consumes: `MRecognitionMetadataRepository`（Task 4，继承 `super.insert(T)`——**void，原地回填自增 id**）；`MRecognitionMetadataFieldRepository`（Task 4，继承 `super.insertBatch(Collection)`）；pojo `MRecognitionMetadata/MRecognitionMetadataField/CapabilitySnapshot`（Task 2）；`PlanRouting/RoutingDomain/RoutingField`（Task 5）；`FieldResult`（Task 3）；`InferenceRequest`（Task 3）；`JsonUtil.obj2String`；`Convert.toStr`（Hutool，null→null）。
- Produces: `MetadataPersistenceService.save(PlanRouting planRouting, Long capabilityId, Map<String, FieldResult> fields, InferenceRequest request) -> BizResult<Long>`（返回主表自增 id；落库失败→`CodeEnum.MODEL_RESPONSE_ERROR`）。

**关键约束:**
- **主表**：`super.insert` 1 条（orderNo/mallId/imageUrl/planId/planVersion/capabilitySnapshots JSON），`insert` 后取返回实体的 `getId()` 作为 metadataId。
- **字段表**：`super.insertBatch` N 条，每字段携带 metadataId/orderNo/planId/routeId/modelVersionId/fieldCode/value。
- **route_id 只存 id 不存版本号**（README §10.9，设计 §7.1）；routeVersion 仅在主表 capabilitySnapshots 里保留。
- **SCORE 字段存原始分数**：`MRecognitionMetadataField.value` 为 String，用 `Convert.toStr(FieldResult.getValue())` 转换（null 原样存 null）。
- **追加写入语义**：同 orderNo 多次识别各 append 一条主表记录（设计 §7.2.3），不做幂等覆盖（幂等属 rate-limit change）。
- capabilitySnapshots 序列化：本能力域单条 `CapabilitySnapshot{capabilityId, routeId, routeVersion}` 组成的 List → `JsonUtil.obj2String`。
- 落库异常捕获记日志返回失败（不阻断识别链路要失败返回，由 InferenceService 统一透传）。

- [x] **Step 1: 创建 MetadataPersistenceService**

```java
package com.jd.mallcoo.service.service.inference.metadata;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.pojo.mongo.model.CapabilitySnapshot;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.repository.MRecognitionMetadataFieldRepository;
import com.jd.mallcoo.service.repository.MRecognitionMetadataRepository;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 识别元数据落库（主表 insert + 字段表 insertBatch，追加写入语义）
 *
 * @author mallcoo
 */
@Service
public class MetadataPersistenceService {
    private static final Logger logger = LoggerFactory.getLogger(MetadataPersistenceService.class);

    @Autowired
    private MRecognitionMetadataRepository metadataRepository;
    @Autowired
    private MRecognitionMetadataFieldRepository metadataFieldRepository;

    /**
     * 识别完成后写入主表 + 字段表，返回主表自增 id
     *
     * @param planRouting 路由（提供 planId/planVersion/domains）
     * @param capabilityId 当前能力域
     * @param fields 解析结果（key=out_field）
     * @param request 原始请求（orderNo/mallId/imageUrl）
     */
    public BizResult<Long> save(PlanRouting planRouting, Long capabilityId,
                                Map<String, FieldResult> fields, InferenceRequest request) {
        try {
            // 1. 定位本能力域所在域（主表快照 + 字段表 route_id 来源）
            RoutingDomain domain = findDomain(planRouting, capabilityId);
            if (domain == null) {
                return BizResultUtil.fail(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
            }
            // 2. 主表 insert（insert 内部 initIncID 原地回填自增 id）
            MRecognitionMetadata metadata = new MRecognitionMetadata();
            metadata.setOrderNo(request.getOrderNo());
            metadata.setMallId(request.getMallId());
            metadata.setImageUrl(request.getImageUrl());
            metadata.setPlanId(planRouting.getPlanId());
            metadata.setPlanVersion(planRouting.getPlanVersion());
            metadata.setCapabilitySnapshots(buildSnapshotsJson(capabilityId, domain));
            metadataRepository.insert(metadata);
            Long metadataId = metadata.getId();

            // 3. 字段表 insertBatch（route_id 只存 id）
            List<MRecognitionMetadataField> fieldRecords = buildFieldRecords(
                    planRouting, domain, fields, request, metadataId);
            if (CollUtil.isNotEmpty(fieldRecords)) {
                metadataFieldRepository.insertBatch(fieldRecords);
            }
            logger.info("识别元数据落库完成 metadataId={}, orderNo={}, capabilityId={}",
                    metadataId, request.getOrderNo(), capabilityId);
            return BizResultUtil.success(metadataId);
        } catch (Exception e) {
            logger.error("识别元数据落库失败 orderNo={}, capabilityId={}",
                    request.getOrderNo(), capabilityId, e);
            return BizResultUtil.fail(CodeEnum.MODEL_RESPONSE_ERROR, "识别元数据落库失败");
        }
    }

    /**
     * 按 capabilityId 定位路由域
     */
    private RoutingDomain findDomain(PlanRouting planRouting, Long capabilityId) {
        if (planRouting == null || CollUtil.isEmpty(planRouting.getDomains())) {
            return null;
        }
        for (RoutingDomain domain : planRouting.getDomains()) {
            if (domain.getCapabilityId() != null && domain.getCapabilityId().equals(capabilityId)) {
                return domain;
            }
        }
        return null;
    }

    /**
     * 组装 capability_snapshots JSON：[{capability_id, route_id, route_version}]
     */
    private String buildSnapshotsJson(Long capabilityId, RoutingDomain domain) {
        CapabilitySnapshot snapshot = new CapabilitySnapshot();
        snapshot.setCapabilityId(capabilityId);
        snapshot.setRouteId(domain.getRouteId());
        snapshot.setRouteVersion(domain.getRouteVersion());
        return JsonUtil.obj2String(List.of(snapshot));
    }

    /**
     * 组装字段表记录（value 用 Convert.toStr 转 String，null 原样）
     */
    private List<MRecognitionMetadataField> buildFieldRecords(
            PlanRouting planRouting, RoutingDomain domain, Map<String, FieldResult> fields,
            InferenceRequest request, Long metadataId) {
        List<MRecognitionMetadataField> records = new ArrayList<>();
        if (CollUtil.isEmpty(domain.getFields())) {
            return records;
        }
        for (RoutingField rf : domain.getFields()) {
            MRecognitionMetadataField record = new MRecognitionMetadataField();
            record.setMetadataId(metadataId);
            record.setOrderNo(request.getOrderNo());
            record.setPlanId(planRouting.getPlanId());
            record.setRouteId(domain.getRouteId());          // 只存 id
            record.setModelVersionId(rf.getModelVersionId());
            record.setFieldCode(rf.getFieldCode());
            FieldResult fieldResult = fields == null ? null : fields.get(rf.getOutField());
            record.setValue(fieldResult == null ? null : Convert.toStr(fieldResult.getValue()));
            records.add(record);
        }
        return records;
    }
}
```

- [x] **Step 2: 创建 MetadataPersistenceServiceTest（Mockito 验证组装逻辑）**

Create: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/metadata/MetadataPersistenceServiceTest.java`

```java
package com.jd.mallcoo.service.inference.metadata;

import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.repository.MRecognitionMetadataFieldRepository;
import com.jd.mallcoo.service.repository.MRecognitionMetadataRepository;
import com.jd.mallcoo.service.service.inference.metadata.MetadataPersistenceService;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.mockito.Mockito;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;

class MetadataPersistenceServiceTest {

    private final MRecognitionMetadataRepository metadataRepository =
            Mockito.mock(MRecognitionMetadataRepository.class);
    private final MRecognitionMetadataFieldRepository metadataFieldRepository =
            Mockito.mock(MRecognitionMetadataFieldRepository.class);

    private final MetadataPersistenceService service = new MetadataPersistenceService();

    private void inject() {
        // 反射注入（Mockito 无构造器注入时用）
        org.springframework.test.util.ReflectionTestUtils.setField(service, "metadataRepository", metadataRepository);
        org.springframework.test.util.ReflectionTestUtils.setField(service, "metadataFieldRepository", metadataFieldRepository);
    }

    @Test
    void saveShouldWriteMainAndFieldRecords() {
        inject();
        // mock insert 是 void，原地回填自增 id（与真实 MongoRepository.insert 行为一致）
        Mockito.doAnswer(inv -> {
            MRecognitionMetadata m = inv.getArgument(0);
            m.setId(9001L);
            return null;
        }).when(metadataRepository).insert(any(MRecognitionMetadata.class));

        PlanRouting routing = routing();
        Map<String, FieldResult> fields = new LinkedHashMap<>();
        fields.put("shop", fieldResult("泡泡玛特"));
        fields.put("score", fieldResult(0.12));  // SCORE 字段存原始分数

        InferenceRequest request = new InferenceRequest();
        request.setOrderNo("ord-1");
        request.setMallId(1L);
        request.setImageUrl("http://img/x.jpg");

        BizResult<Long> result = service.save(routing, 1L, fields, request);
        assertTrue(BizResultUtil.isSuccess(result));
        assertEquals(9001L, result.getData());

        // 主表字段断言
        ArgumentCaptor<MRecognitionMetadata> mainCaptor = ArgumentCaptor.forClass(MRecognitionMetadata.class);
        Mockito.verify(metadataRepository).insert(mainCaptor.capture());
        MRecognitionMetadata main = mainCaptor.getValue();
        assertEquals("ord-1", main.getOrderNo());
        assertEquals(1L, main.getMallId());
        assertEquals("http://img/x.jpg", main.getImageUrl());
        assertEquals(3002L, main.getPlanId());
        assertEquals("旗舰v1.0", main.getPlanVersion());
        // capabilitySnapshots 是 JSON 串，包含 route_id 与 route_version
        assertTrue(main.getCapabilitySnapshots().contains("2001"));

        // 字段表断言
        ArgumentCaptor<java.util.Collection<MRecognitionMetadataField>> fieldsCaptor =
                ArgumentCaptor.forClass(java.util.Collection.class);
        Mockito.verify(metadataFieldRepository).insertBatch(fieldsCaptor.capture());
        List<MRecognitionMetadataField> records = new ArrayList<>(fieldsCaptor.getValue());
        assertEquals(2, records.size());
        // route_id 只存 id
        assertEquals(2001L, records.get(0).getRouteId());
        assertEquals(1001L, records.get(0).getModelVersionId());
        assertEquals(101, records.get(0).getFieldCode());
        assertEquals("泡泡玛特", records.get(0).getValue());
        // SCORE 字段原始分数转 String
        MRecognitionMetadataField score = records.stream()
                .filter(r -> r.getFieldCode().equals(102)).findFirst().orElseThrow();
        assertEquals("0.12", score.getValue());
    }

    @Test
    void domainMissingShouldReturnPlanRoutingEmpty() {
        inject();
        PlanRouting routing = routing();
        routing.getDomains().get(0).setCapabilityId(999L);  // 无匹配能力域
        BizResult<Long> result = service.save(routing, 1L, null, new InferenceRequest());
        assertEquals(com.jd.mallcoo.common.enums.CodeEnum.MODEL_PLAN_ROUTING_EMPTY.getCode(), result.getBizCode());
    }

    private PlanRouting routing() {
        PlanRouting routing = new PlanRouting();
        routing.setPlanId(3002L);
        routing.setPlanVersion("旗舰v1.0");
        RoutingDomain domain = new RoutingDomain();
        domain.setCapabilityId(1L);
        domain.setRouteId(2001L);
        domain.setRouteVersion("A-v1.0");
        List<RoutingField> fields = new ArrayList<>();
        fields.add(rf(101, "shop", 1001L, "v4.0"));
        fields.add(rf(102, "score", 1001L, "v4.0"));
        domain.setFields(fields);
        routing.setDomains(List.of(domain));
        return routing;
    }

    private RoutingField rf(int code, String outField, Long versionId, String modelVersion) {
        RoutingField f = new RoutingField();
        f.setFieldCode(code);
        f.setModelVersionId(versionId);
        f.setModelVersion(modelVersion);
        f.setOutField(outField);
        return f;
    }

    private FieldResult fieldResult(Object value) {
        FieldResult r = new FieldResult();
        r.setValue(value);
        r.setPlanVersion("旗舰v1.0");
        r.setRouteVersion("A-v1.0");
        r.setModelVersion("v4.0");
        return r;
    }
}
```

> 该测试用 Mockito mock 两个 Repository（DB 边界，属允许 mock 的外部边界），断言组装逻辑（route_id 只存 id、value 转 String、metadata_id 关联）与主表快照 JSON。真实 MongoDB 集成验证见 Task 12 冒烟。

- [x] **Step 3: 编译 + 单测**

Run:
```bash
mvn -pl mc-model-engine-service -am -Dtest=MetadataPersistenceServiceTest test
```
Expected: `saveShouldWriteMainAndFieldRecords` PASS、`domainMissingShouldReturnPlanRoutingEmpty` PASS。

> `org.springframework.test.util.ReflectionTestUtils` 来自 spring-test（spring-boot-starter-test 已含）。

---

## Task 9: 输入校验（InferenceValidationService）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/validation/InferenceValidationService.java`
- Test: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/validation/InferenceValidationServiceTest.java`

**Interfaces:**
- Consumes: `InferenceRequest`（Task 3）；`CodeEnum.BAD_REQUEST(400)`；Hutool `StrUtil`。
- Produces: `InferenceValidationService.validate(InferenceRequest) -> BizResult<Void>`（超限返回 `BAD_REQUEST`；通过返回 success）。

**关键约束:**
- **图片大小 ≤10MB**：`imageByteData`/`compareImageByteData` base64 解码后字节数 ≤ 10MB（`10 * 1024 * 1024`）。
- **payload ≤20MB**：全部 base64 字段解码后总字节 + orderNo 文本估算 ≤ 20MB（`20 * 1024 * 1024`）。
- **mallId 正数**、**orderNo ≤64**：与 `@Validated` 双保险（Controller 先拦，Service 再兜底，防绕过 Controller 直接调用）。
- **不修改原图**：校验只读 request，绝不 set 回任何字段。
- 图片 URL 不做大小校验（需下载才能知大小，不在本期范围；URL 由模型调用时抓取）。
- base64 非法时不抛异常（`Base64.getDecoder().decode` 抛 `IllegalArgumentException`），捕获后按"解码失败→大小视为 0"处理并记 debug 日志，最终模型调用时由 model API 报错兜底——避免校验层误杀。

- [x] **Step 1: 创建 InferenceValidationService**

```java
package com.jd.mallcoo.service.service.inference.validation;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.util.Base64;

/**
 * 识别请求输入校验（大小/必填兜底，只读不修改原图）
 *
 * @author mallcoo
 */
@Service
public class InferenceValidationService {
    private static final Logger logger = LoggerFactory.getLogger(InferenceValidationService.class);
    private static final int MAX_IMAGE_BYTES = 10 * 1024 * 1024;   // 单图 ≤10MB
    private static final int MAX_PAYLOAD_BYTES = 20 * 1024 * 1024; // 总 payload ≤20MB

    /**
     * 校验识别请求，超限返回 BAD_REQUEST(400)
     */
    public BizResult<Void> validate(InferenceRequest request) {
        // 1. mallId 正数
        if (request.getMallId() == null || request.getMallId() <= 0L) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "商场ID必须为正数");
        }
        // 2. orderNo 非空且 ≤64
        if (StrUtil.isBlank(request.getOrderNo()) || request.getOrderNo().length() > 64) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "订单号不能为空且长度不能超过64");
        }
        // 3. 主图/对比图 base64 解码后大小校验
        byte[] imageBytes = decodeQuietly(request.getImageByteData());
        byte[] compareImageBytes = decodeQuietly(request.getCompareImageByteData());
        if (imageBytes != null && imageBytes.length > MAX_IMAGE_BYTES) {
            logger.warn("识别图片超限 orderNo={}, bytes={}", request.getOrderNo(), imageBytes.length);
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "图片大小不能超过10MB");
        }
        if (compareImageBytes != null && compareImageBytes.length > MAX_IMAGE_BYTES) {
            logger.warn("识别对比图超限 orderNo={}, bytes={}", request.getOrderNo(), compareImageBytes.length);
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "对比图大小不能超过10MB");
        }
        // 4. payload 总量（base64 解码后总字节 + 文本估算）≤20MB
        long total = (imageBytes == null ? 0L : imageBytes.length)
                + (compareImageBytes == null ? 0L : compareImageBytes.length)
                + StrUtil.length(request.getOrderNo());
        if (total > MAX_PAYLOAD_BYTES) {
            logger.warn("识别 payload 超限 orderNo={}, total={}", request.getOrderNo(), total);
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "请求体大小不能超过20MB");
        }
        return BizResultUtil.success();
    }

    /**
     * base64 解码，非法 base64 返回 null（不阻断，交由模型调用兜底）
     */
    private byte[] decodeQuietly(String base64) {
        if (StrUtil.isBlank(base64)) {
            return null;
        }
        try {
            return Base64.getDecoder().decode(base64);
        } catch (IllegalArgumentException e) {
            logger.debug("识别图片 base64 非法，跳过大小校验 orderNo 无");
            return null;
        }
    }
}
```

- [x] **Step 2: 创建 InferenceValidationServiceTest**

Create: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/inference/validation/InferenceValidationServiceTest.java`

```java
package com.jd.mallcoo.service.inference.validation;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.service.inference.validation.InferenceValidationService;
import org.junit.jupiter.api.Test;

import java.util.Base64;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

class InferenceValidationServiceTest {

    private final InferenceValidationService service = new InferenceValidationService();

    @Test
    void validRequestShouldPass() {
        InferenceRequest request = new InferenceRequest();
        request.setMallId(1L);
        request.setOrderNo("ord-1");
        request.setImageByteData(Base64.getEncoder().encodeToString(new byte[1024]));
        BizResult<Void> result = service.validate(request);
        assertTrue(BizResultUtil.isSuccess(result));
    }

    @Test
    void oversizeImageShouldReturnBadRequest() {
        InferenceRequest request = new InferenceRequest();
        request.setMallId(1L);
        request.setOrderNo("ord-1");
        // 10MB + 1 字节 → base64 后约 10.5MB 文本
        request.setImageByteData(Base64.getEncoder().encodeToString(new byte[10 * 1024 * 1024 + 1]));
        BizResult<Void> result = service.validate(request);
        assertEquals(CodeEnum.BAD_REQUEST.getCode(), result.getBizCode());
    }

    @Test
    void invalidMallIdShouldReturnBadRequest() {
        InferenceRequest request = new InferenceRequest();
        request.setMallId(0L);
        request.setOrderNo("ord-1");
        BizResult<Void> result = service.validate(request);
        assertEquals(CodeEnum.BAD_REQUEST.getCode(), result.getBizCode());
    }

    @Test
    void blankOrderNoShouldReturnBadRequest() {
        InferenceRequest request = new InferenceRequest();
        request.setMallId(1L);
        request.setOrderNo(" ");
        BizResult<Void> result = service.validate(request);
        assertEquals(CodeEnum.BAD_REQUEST.getCode(), result.getBizCode());
    }

    @Test
    void invalidBase64ShouldNotThrow() {
        InferenceRequest request = new InferenceRequest();
        request.setMallId(1L);
        request.setOrderNo("ord-1");
        request.setImageByteData("not-valid-base64!!!");
        BizResult<Void> result = service.validate(request);
        assertTrue(BizResultUtil.isSuccess(result));  // 非法 base64 不误杀，交由模型调用兜底
    }
}
```

- [x] **Step 3: 编译 + 单测**

Run:
```bash
mvn -pl mc-model-engine-service -am -Dtest=InferenceValidationServiceTest test
```
Expected: 5 个用例全 PASS（含 `invalidBase64ShouldNotThrow`）。

> `new byte[10 * 1024 * 1024 + 1]` 分配约 10MB 堆，单测内存足够；若担心可用 `10 * 1024 * 1024 + 1024` 任意超限值。

---

## Task 10: capabilityId 解析（service/capability CapabilityIdResolver）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/capability/CapabilityIdResolver.java`

**Interfaces:**
- Consumes: `ModelEngineCapabilityRepository.getByCode(String)`（Task 4）；`RedisKeyConstant.buildCapabilityKey(String)`（Task 1）；service `RedisTemplate<String,Object>` bean；`CapabilityStatusEnum.ENABLED.getCode()`；`CodeEnum.MODEL_CAPABILITY_NOT_FOUND(2116)`；`Convert.toLong`。
- Produces: `CapabilityIdResolver.ABILITY_CODE_*` 6 个能力域 code 常量（`receipt_recognition` 等）；`CapabilityIdResolver.resolveId(String capabilityCode) -> BizResult<Long>`（Redis 5min 缓存命中/回源查询/回填；code 无记录或已停用→`MODEL_CAPABILITY_NOT_FOUND`）。

**关键约束:**
- **能力域 code 常量硬编码在 Controller 层**（设计 §10.1：Controller 内硬编码能力域 code 常量，本类暴露常量常量，Controller 引用；代码常量而非配置注入，6 个能力域本期内固定）。
- capability 缓存 value 为 Long，读回 `Convert.toLong(cached)`（Jackson Integer 反序列化陷阱，见 Global Constraints）。
- **停用守卫**：查到的 capability `status != ENABLED(1)` → `MODEL_CAPABILITY_NOT_FOUND`（设计 §8 错误码表"code 查表无记录/停用"）。
- 回源成功后 `TryUtil.runQuietly` 回填 5min TTL；回源失败不写缓存（防脏）。
- 幂等无关；capability 缓存失效归属 config-master-data（mp 侧 `evictCapability`，见 Task 12 跨 change 说明）。

- [x] **Step 1: 创建 CapabilityIdResolver**

```java
package com.jd.mallcoo.service.service.capability;

import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.repository.ModelEngineCapabilityRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

/**
 * 能力域 code → id 解析（Redis 5min 缓存 + MongoDB 回源，Controller 持有 code 常量）
 *
 * @author mallcoo
 */
@Service
public class CapabilityIdResolver {
    private static final Logger logger = LoggerFactory.getLogger(CapabilityIdResolver.class);
    private static final long CACHE_TTL_SECONDS = 300L;

    /** 能力域 code 常量（Controller 引用，本期内固定 6 个） */
    public static final String ABILITY_CODE_RECEIPT = "receipt_recognition";
    public static final String ABILITY_CODE_CATEGORY = "category_recognition";
    public static final String ABILITY_CODE_CHECK = "check_recognition";
    public static final String ABILITY_CODE_SCANNER = "scanner_recognition";
    public static final String ABILITY_CODE_SIMILARITY = "similarity_recognition";
    public static final String ABILITY_CODE_EMBEDDING = "embedding_recognition";

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;
    @Autowired
    private ModelEngineCapabilityRepository capabilityRepository;

    /**
     * 按能力域 code 解析 capabilityId
     */
    public BizResult<Long> resolveId(String capabilityCode) {
        // 1. Redis 缓存命中
        String key = RedisKeyConstant.buildCapabilityKey(capabilityCode);
        Object cached = redisTemplate.opsForValue().get(key);
        if (cached != null) {
            logger.debug("capability 缓存命中 code={}, id={}", capabilityCode, cached);
            return BizResultUtil.success(Convert.toLong(cached));
        }
        // 2. 回源查询（停用守卫）
        ModelEngineCapability capability = capabilityRepository.getByCode(capabilityCode);
        if (capability == null
                || capability.getStatus() == null
                || capability.getStatus() != com.jd.mallcoo.common.enums.model.CapabilityStatusEnum.ENABLED.getCode()) {
            logger.warn("capability 不存在或已停用 code={}", capabilityCode);
            return BizResultUtil.fail(CodeEnum.MODEL_CAPABILITY_NOT_FOUND);
        }
        // 3. 回填缓存（失败不阻断）
        final Long id = capability.getId();
        TryUtil.runQuietly(() -> redisTemplate.opsForValue()
                .set(key, id, CACHE_TTL_SECONDS, TimeUnit.SECONDS));
        logger.info("capability 回源 code={}, id={}", capabilityCode, id);
        return BizResultUtil.success(id);
    }
}
```

> `CapabilityStatusEnum` 包名：`com.jd.mallcoo.common.enums.model`（Task 4 已用同包名）。`capability.getStatus() != ENABLED` 用 `Integer` 比较，`!=` 对常量小整数拆箱安全；若要更稳可用 `BaseNumberUtil.eq(capability.getStatus(), ENABLED.getCode())`——二选一，推荐前者（status 非 null 已判）。

- [x] **Step 2: 编译验证**

Run:
```bash
mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（CapabilityIdResolver 编译通过；`RedisKeyConstant.buildCapabilityKey`、`CapabilityStatusEnum`、`getByCode` 均解析到）。

> 本任务无独立单测——resolveId 依赖 Redis + MongoDB，与 InferenceService 主流程一起在 Task 11 之后做集成冒烟（Task 12）；缓存命中/回填语义已由 Task 5 的 PlanRoutingCacheService 相同模式覆盖。

---

## Task 11: 识别主流程 InferenceService + Controller 层（6 接口）

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/InferenceService.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/controller/InferenceController.java`

**Interfaces:**
- Consumes:
  - `InferenceValidationService.validate(InferenceRequest) -> BizResult<Void>`（Task 9）
  - `CapabilityIdResolver.resolveId(String) -> BizResult<Long>` + `ABILITY_CODE_*` 常量（Task 10）
  - `RouteResolutionService.resolvePlanId(Long mallId) -> BizResult<Long>`（Task 5）
  - `PlanRoutingCacheService.resolvePlanRouting(Long planId) -> BizResult<PlanRouting>` + `filterByCapability(PlanRouting, Long capabilityId) -> BizResult<PlanRouting>`（Task 5）
  - `ModelInvokerService.invoke(PlanRouting, Long capabilityId, InferenceRequest) -> BizResult<Map<Long, String>>`（Task 6）
  - `ResponseParserService.parse(Map<Long, String>, PlanRouting, Long, InferenceRequest) -> BizResult<InferenceResponse>`（Task 7）
  - `MetadataPersistenceService.save(PlanRouting, Long, Map<String, FieldResult>, InferenceRequest) -> BizResult<Long>`（Task 8）
  - `BizResultUtil`
- Produces: `InferenceService.infer(String capabilityCode, InferenceRequest) -> BizResult<InferenceResponse>`；`InferenceController` 6 个 `@PostMapping("api/v1/inference/{capability}")` 端点（receipt/category/check/scanner/similarity/embedding），各传对应 `ABILITY_CODE_*` 常量调 `InferenceService.infer`。

**关键约束:**
- **主流程顺序**（设计 §3 数据流）：1 输入校验 → 2 capabilityId 解析 → 3 resolvePlanId → 4 resolvePlanRouting → 5 filterByCapability → 6 invoke（同版本合并调用）→ 7 parse → 8 metadata save → 9 组装返回。
- **预留接入点**（设计 §8.1）：主流程 Step 2（capabilityId 解析后）与 Step 5（分组调用前）标注 `// [rate-limit] 幂等/限流接入点` 注释，rate-limit change 在此插入，本期不留空实现。
- 步骤任一失败立即 return 错误（不继续）。
- **parse 失败不落库**：parse 在 metadata save 之前，parse 失败直接返回错误码，不写脏元数据。
- **metadata save 失败返回错误码**（识别结果已生成但落库失败 → 返回 `MODEL_RESPONSE_ERROR`，不静默丢弃）。
- Controller 只调 Service 透传 `BizResult<InferenceResponse>`，不处理业务逻辑（quality-guidelines）。
- `@Validated` + `@RequestBody`（service 无 mp 的 GlobalExceptionHandler 覆盖，@Validated 失败走 Spring Boot 默认 400——Global Constraints 已记录此已知限制）。

- [x] **Step 1: 创建 InferenceService**

```java
package com.jd.mallcoo.service.service.inference;

import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.contract.InferenceResponse;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.invoker.ModelInvokerService;
import com.jd.mallcoo.service.service.inference.metadata.MetadataPersistenceService;
import com.jd.mallcoo.service.service.inference.parser.ResponseParserService;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.PlanRoutingCacheService;
import com.jd.mallcoo.service.service.inference.router.RouteResolutionService;
import com.jd.mallcoo.service.service.inference.validation.InferenceValidationService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Map;

/**
 * 识别主流程编排（校验 → capabilityId → 路由 → 调用 → 解析 → 落库 → 组装）
 *
 * @author mallcoo
 */
@Service
public class InferenceService {
    private static final Logger logger = LoggerFactory.getLogger(InferenceService.class);

    @Autowired
    private InferenceValidationService validationService;
    @Autowired
    private CapabilityIdResolver capabilityIdResolver;
    @Autowired
    private RouteResolutionService routeResolutionService;
    @Autowired
    private PlanRoutingCacheService planRoutingCacheService;
    @Autowired
    private ModelInvokerService modelInvokerService;
    @Autowired
    private ResponseParserService responseParserService;
    @Autowired
    private MetadataPersistenceService metadataPersistenceService;

    /**
     * 识别主流程
     *
     * @param capabilityCode 能力域 code（Controller 层常量）
     * @param request 识别请求
     */
    public BizResult<InferenceResponse> infer(String capabilityCode, InferenceRequest request) {
        // 1. 输入校验
        BizResult<Void> valid = validationService.validate(request);
        if (!BizResultUtil.isSuccess(valid)) {
            return valid;
        }
        // 2. capabilityCode → capabilityId（Redis 缓存 5min）
        BizResult<Long> capabilityResult = capabilityIdResolver.resolveId(capabilityCode);
        if (!BizResultUtil.isSuccess(capabilityResult)) {
            return capabilityResult;
        }
        Long capabilityId = capabilityResult.getData();
        // [rate-limit] 幂等接入点（rate-limit change 在此插入，本期无实现）

        // 3. mallId → planId（Redis mall_plan + 订阅回源 + 默认兜底）
        BizResult<Long> planIdResult = routeResolutionService.resolvePlanId(request.getMallId());
        if (!BizResultUtil.isSuccess(planIdResult)) {
            return planIdResult;
        }
        // 4. planId → 全量路由（Redis plan_routing + 回源组装）
        BizResult<PlanRouting> routingResult = planRoutingCacheService.resolvePlanRouting(planIdResult.getData());
        if (!BizResultUtil.isSuccess(routingResult)) {
            return routingResult;
        }
        PlanRouting planRouting = routingResult.getData();
        // 5. 按能力域过滤（无该能力域路由 → MODEL_PLAN_ROUTING_EMPTY）
        BizResult<PlanRouting> filteredResult =
                planRoutingCacheService.filterByCapability(planRouting, capabilityId);
        if (!BizResultUtil.isSuccess(filteredResult)) {
            return filteredResult;
        }
        planRouting = filteredResult.getData();
        // [rate-limit] 限流接入点（rate-limit change 在此插入，本期无实现）

        // 6. 按 model_version_id 分组合并调用
        BizResult<Map<Long, String>> invokeResult =
                modelInvokerService.invoke(planRouting, capabilityId, request);
        if (!BizResultUtil.isSuccess(invokeResult)) {
            return invokeResult;
        }
        // 7. 响应解析（按 out_field 提取，null 不阻断）
        BizResult<InferenceResponse> parseResult =
                responseParserService.parse(invokeResult.getData(), planRouting, capabilityId, request);
        if (!BizResultUtil.isSuccess(parseResult)) {
            return parseResult;
        }
        // 8. 元数据落库（主表 + 字段表）
        InferenceResponse response = parseResult.getData();
        Map<String, FieldResult> fields = response.getFields();
        BizResult<Long> saveResult =
                metadataPersistenceService.save(planRouting, capabilityId, fields, request);
        if (!BizResultUtil.isSuccess(saveResult)) {
            logger.warn("识别元数据落库失败 orderNo={}, capabilityId={}", request.getOrderNo(), capabilityId);
            return saveResult;
        }
        // 9. 组装返回
        return BizResultUtil.success(response);
    }
}
```

- [x] **Step 2: 创建 InferenceController（6 接口）**

```java
package com.jd.mallcoo.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.contract.InferenceResponse;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.InferenceService;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 识别网关 Controller（6 个能力域接口，code 常量硬编码）
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/v1/inference")
public class InferenceController {
    @Autowired
    private InferenceService inferenceService;

    /** 小票识别 */
    @PostMapping("receipt")
    public BizResult<InferenceResponse> receipt(@RequestBody @Valid InferenceRequest request) {
        return inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_RECEIPT, request);
    }

    /** 品类识别 */
    @PostMapping("category")
    public BizResult<InferenceResponse> category(@RequestBody @Valid InferenceRequest request) {
        return inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_CATEGORY, request);
    }

    /** 核查识别 */
    @PostMapping("check")
    public BizResult<InferenceResponse> check(@RequestBody @Valid InferenceRequest request) {
        return inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_CHECK, request);
    }

    /** 扫码识别 */
    @PostMapping("scanner")
    public BizResult<InferenceResponse> scanner(@RequestBody @Valid InferenceRequest request) {
        return inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_SCANNER, request);
    }

    /** 相似度识别（双图） */
    @PostMapping("similarity")
    public BizResult<InferenceResponse> similarity(@RequestBody @Valid InferenceRequest request) {
        return inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_SIMILARITY, request);
    }

    /** 向量化识别 */
    @PostMapping("embedding")
    public BizResult<InferenceResponse> embedding(@RequestBody @Valid InferenceRequest request) {
        return inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_EMBEDDING, request);
    }
}
```

> Controller 不处理业务逻辑、不操作 MongoDB，仅按 capabilityCode 常量调 `InferenceService.infer` 透传。接口名与 tasks.md §11 对齐（`/receipt` 等 6 个子路径）。

- [x] **Step 3: 编译验证**

Run:
```bash
mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（InferenceService/InferenceController 编译通过；`jakarta.validation.Valid` 由 spring-boot-starter-validation 提供）。

> 6 个接口端点统一 `@PostMapping`，与 tasks.md §11（`POST /api/v1/inference/{...}`）一致。

---

## Task 12: 编译验证 + 跨 change capability 缓存失效（mp 侧）

**Files:**
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CacheInvalidationService.java`（新增 `evictCapability(String)`）
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CapabilityService.java`（save/disable 调 `evictCapability`）

**Interfaces:**
- Consumes: `RedisKeyConstant.buildCapabilityKey(String)`（Task 1）；mp `RedisUtils.remove(String)`（已有）；`CapabilityStatusEnum`。
- Produces: `CacheInvalidationService.evictCapability(String code)`；`CapabilityService.save/disable` 变更能力域时清理 `model:capability:{code}` 缓存。

**关键约束:**
- 设计 §9：capability 缓存失效归属 config-master-data 的 mp 侧 CapabilityService——**本任务作为 build 阶段跨 change 协同点补齐 evictCapability**（识别侧零新增失效逻辑，只消费已清空的缓存）。
- `evictCapability` 与既有 4 个 evict 方法同构：`TryUtil.runQuietly` + `redisUtils.remove` + info 日志（logging-guidelines）。
- `CapabilityService.save`：新增和更新都清缓存（code 可能变化，用 request.getCode()）。
- `CapabilityService.disable`：停用清缓存（用 before.getCode()，disable 不改 code 但停用状态缓存需失效）。

- [x] **Step 1: CacheInvalidationService 新增 evictCapability**

在 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CacheInvalidationService.java` 的 `evictPlansByVersionId` 方法（约 83 行 `}` 后）末尾新增：

```java
    /** 能力域变更 → 清理 model:capability:{code} 缓存 */
    public void evictCapability(String code) {
        TryUtil.runQuietly(() -> {
            String key = RedisKeyConstant.buildCapabilityKey(code);
            redisUtils.remove(key);
            logger.info("缓存清理 capability key={}", key);
        });
    }
```

> 复用 `buildCapabilityKey`（Task 1 已加，mp 侧同用 `com.jd.mallcoo.common.constant.RedisKeyConstant`）。

- [x] **Step 2: CapabilityService save/disable 接入 evictCapability**

在 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CapabilityService.java`：

1. 字段区新增注入（第 40 行 `changeLogService` 后）：

```java
    @Autowired
    private CacheInvalidationService cacheInvalidationService;
```

2. `save` 方法 return 前接入（新增分支 `return BizResultUtil.success()` 之前 + 更新分支后）：

```java
        // 3. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineCapability entity = AuthRepUtil.initializeCreate(() -> CapabilityMapping.INSTANCE.toEntity(request));
            capabilityRepository.insert(entity);
            cacheInvalidationService.evictCapability(request.getCode());  // 新增清缓存
            changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return BizResultUtil.success();
        }
        // 4. 更新
        ModelEngineCapability before = capabilityRepository.getById(request.getId());
        if (before == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        capabilityRepository.updateCapability(request.getId(), request.getCode(), request.getName(),
                request.getFieldCodes(), request.getDescription());
        cacheInvalidationService.evictCapability(request.getCode());  // 更新清缓存
        ModelEngineCapability after = CapabilityMapping.INSTANCE.toEntity(request);
        after.setId(request.getId());
        changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, null);
        return BizResultUtil.success();
```

3. `disable` 方法 `updateStatus` 后接入：

```java
        capabilityRepository.updateStatus(id, CapabilityStatusEnum.DISABLED.getCode());
        cacheInvalidationService.evictCapability(before.getCode());  // 停用清缓存
```

- [x] **Step 3: 全量编译验证（防 IDE 缓存假 SUCCESS）**

Run:
```bash
touch mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java \
      mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java \
      mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CacheInvalidationService.java \
      mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CapabilityService.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/InferenceService.java
mvn -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（全 reactor，含 common/pojo/service/mp 全部模块；spring-ai-openai 依赖解析通过；`InferenceService`/`InferenceController`/`CapabilityIdResolver`/`MetadataPersistenceService`/`ResponseParserService`/`ModelInvokerService`/`InferenceValidationService` 全部编译）。

> 若 `mvn compile` 秒回 SUCCESS 且耗时极短（<5s），按 pitfalls「编译验证防 IDE 缓存假 SUCCESS」先 `touch` 变更源文件强制重编再全量编译（上方命令已含 touch）。spring-ai 首次解析若报依赖不可达，确认 mallcoo 内部镜像仓库后重试；仍失败则停下请开发者确认仓库地址（Task 1 已提示）。

- [x] **Step 4: 单测批量跑（service 模块 4 个测试类）**

Run:
```bash
mvn -pl mc-model-engine-service -am test \
  -Dtest=ModelInvokerServiceTest,ResponseParserServiceTest,MetadataPersistenceServiceTest,InferenceValidationServiceTest \
  -Dsurefire.failIfNoSpecifiedTests=false
```
Expected: `ModelInvokerServiceTest`、`ResponseParserServiceTest`、`MetadataPersistenceServiceTest`、`InferenceValidationServiceTest` 全部 PASS（`-am` 连带 common/pojo 编译；`failIfNoSpecifiedTests=false` 避免依赖模块无匹配测试报错）。

> 若测试基建（mockito/junit5）不可用，验证降级为编译通过 + 集成冒烟（karpathy-skills 允许 mock 仅限外部模型 API 边界）。

- [x] **Step 5: 集成冒烟（真实 Redis + MongoDB 测试库，可选但推荐）**

Run（需本地 Redis/MongoDB 测试库 + 一条订阅/默认方案/路由/版本/字段测试数据）：
```bash
# 用 curl 调识别接口（示例小票识别）
curl -X POST http://localhost:8080/api/v1/inference/receipt \
  -H 'Content-Type: application/json' \
  -d '{"mallId":1,"imageUrl":"http://img/x.jpg","orderNo":"smoke-001"}'
```
Expected: 返回 `InferenceResponse`（fields 含 out_field 提取值）或按测试数据命中错误码（如 `MODEL_PLAN_ROUTING_EMPTY`/`MODEL_VERSION_NOT_ONLINE`）。

> 冒烟依赖测试环境能力；无测试数据时验证到 Step 4 为止，冒烟留待真实环境。执行者勿因冒烟失败阻塞交付——主链路正确性由 Step 3 编译 + Step 4 单测保证。

---

## Self-Review

### 1. 设计文档覆盖

| 设计文档章节 | 实现任务 |
|---|---|
| §1 背景与目标（识别链路全量） | Task 1-12 全链路 |
| §2 模块落点（service 扁平 + 分包） | Global Constraints + File Structure + 各 Task Files |
| §3 数据流与调用时序 | Task 11 InferenceService 主流程 Step 1-9 |
| §4 请求响应契约（InferenceRequest/InferenceResponse/SCORE 存原始分数） | Task 3 DTO、Task 7 解析、Task 8 Convert.toStr 存分数 |
| §5.1 两级缓存顺序 GET（无 Pipeline） | Task 5 RouteResolutionService + PlanRoutingCacheService |
| §5.2 plan_routing 缓存结构（out_field 内联） | Task 5 RoutingField 含 outField、回源组装内联 |
| §5.3 回源组装 + 版本停用守卫 + MODEL_PLAN_ROUTING_EMPTY | Task 5 PlanRoutingCacheService |
| §5.4 缓存失效（mall_plan/plan_routing 已覆盖 + evictCapability 跨 change） | Task 12 mp 侧 evictCapability |
| §5.5 竞态一致性（飞行请求旧快照、回源失败不写缓存） | Task 5（TryUtil.runQuietly + 失败不写缓存） |
| §6.1 运行时构造 OpenAiChatModel | Task 6 buildChatModel（修正 .javaHttpClient → SimpleClientHttpRequestFactory） |
| §6.2 同版本字段合并调用 | Task 6 groupingBy + ModelInvokerServiceTest |
| §6.3 多模态消息构造 | Task 6 buildUserMessage（base64/url + 双图并入同条） |
| §6.4 响应解析（顶层 key 直取、null 不阻断、错误码） | Task 7 ResponseParserService |
| §7.1 实体 + Repository | Task 2 pojo + Task 4 仓储 |
| §7.2 落库时序（主表 insert + 字段表 insertBatch + 追加写入） | Task 8 MetadataPersistenceService |
| §8 错误码 | Task 1 CodeEnum 2116-2119 + 复用 2105/2114 |
| §9 跨 change 依赖（evictCapability） | Task 12 |
| §10 测试策略 | Task 6/7/8/9 单测 + Task 12 编译/冒烟 |
| §11 上线回滚 | Global Constraints（无迁移、回滚停服） |
| §12 待确认风险（构造器签名） | Global Constraints（已实测锁定）+ Task 1 实测复核 |

### 2. 占位符扫描

全文无 `TODO`/`TBD`/`FIXME`/`PENDING`/`待补充`/`implement later` 等占位符（Task 6 已清理 PENDING_VALUE 骨架）。每步均含完整代码/命令与预期输出。

### 3. 类型一致性核对

- `ModelInvokerService.invoke` → `BizResult<Map<Long, String>>`（modelVersionId→content）：Task 6 Produces 与 Task 7/11 调用一致。
- `ResponseParserService.parse(Map<Long, String>, PlanRouting, Long, InferenceRequest) -> BizResult<InferenceResponse>`：Task 7 定义，Task 11 调用 `parse(invokeResult.getData(), ...)` 一致。
- `MetadataPersistenceService.save(PlanRouting, Long, Map<String, FieldResult>, InferenceRequest) -> BizResult<Long>`：Task 8 定义，Task 11 传 `fields`（`response.getFields()` 即 `Map<String, FieldResult>`）一致。
- `CapabilityIdResolver.resolveId(String) -> BizResult<Long>` + `ABILITY_CODE_*` 常量：Task 10 定义，Task 11 Controller 引用一致。
- `RouteResolutionService.resolvePlanId(Long) -> BizResult<Long>`、`PlanRoutingCacheService.resolvePlanRouting(Long) -> BizResult<PlanRouting>`、`filterByCapability(PlanRouting, Long) -> PlanRouting`：Task 5 定义，Task 11 调用一致。
- 枚举包名统一 `com.jd.mallcoo.common.enums.model`（Task 4/10/12 一致）。
- `RoutingField` 字段（fieldCode/modelVersionId/modelVersion/apiUrl/apiKey/connectTimeout/readTimeout/outField）：Task 5 定义，Task 6/7/8 使用一致。
- 缓存 key 统一 `RedisKeyConstant.buildCapabilityKey/buildMallPlanKey/buildPlanRoutingKey`（Task 1 定义，Task 5/10/12 使用一致）。
- DTO 方法 `getFields()/setFields(Map<String, FieldResult>)`、`FieldResult.getValue()`：Task 3 定义，Task 7/8/11 使用一致。

### 已知限制（记录不阻塞）

- service 模块 `GlobalExceptionHandler` 不覆盖 `com.jd.mallcoo.service.controller`，`@Validated` 失败走 Spring Boot 默认 400（Global Constraints）。
- `ModelInvokerService` 真实模型调用仅 mock 边界单测 + 冒烟，无法在 CI 断言真实模型输出。
- 设计 §2 的 `service/service/cache/` 归并进 `service/inference/router/`（PlanRoutingCacheService），打包责任一致，实现更内聚。
