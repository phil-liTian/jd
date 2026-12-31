## Task 2: 实体定义 — pojo 模块 7 实体 + 2 嵌入式子文档

**Files:**
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/RouteField.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/PlanRoute.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineField.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineCapability.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineVersion.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineRoute.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEnginePlan.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineSubscription.java`
- Create: `mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineChangeLog.java`

**Interfaces:**
- Consumes: `com.jd.mallcoo.pojo.mongo.base.BaseEntity`（已有，含 `id/creatorId/creator/createTime/updatorId/updator/updateTime/bizStatus`，主键 `long id` + `@AutoIncKey`）。
- Produces: 7 个 `@Document` 实体类 + 2 个嵌入式 POJO，供 Task 3+ 的 Repository / Task 5 的 Vo 映射使用。

- [ ] **Step 1: 创建嵌入式子文档 RouteField 和 PlanRoute**

这两个类不继承 BaseEntity，是纯 POJO + `@Field` 映射。

`RouteField.java`：
```java
package com.jd.mallcoo.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 路由模板字段配置（嵌入式子文档）
 *
 * @author mallcoo
 */
public class RouteField {
    /** 字段code，引用 ModelEngineField.code */
    @Field("field_code")
    private Integer fieldCode;

    /** 模型版本ID，引用 ModelEngineVersion.id */
    @Field("model_version_id")
    private Long modelVersionId;

    public Integer getFieldCode() { return fieldCode; }
    public void setFieldCode(Integer fieldCode) { this.fieldCode = fieldCode; }
    public Long getModelVersionId() { return modelVersionId; }
    public void setModelVersionId(Long modelVersionId) { this.modelVersionId = modelVersionId; }
}
```

`PlanRoute.java`：
```java
package com.jd.mallcoo.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 方案路由配置（嵌入式子文档）
 *
 * @author mallcoo
 */
public class PlanRoute {
    /** 能力域ID */
    @Field("capability_id")
    private Long capabilityId;

    /** 路由模板ID */
    @Field("route_id")
    private Long routeId;

    public Long getCapabilityId() { return capabilityId; }
    public void setCapabilityId(Long capabilityId) { this.capabilityId = capabilityId; }
    public Long getRouteId() { return routeId; }
    public void setRouteId(Long routeId) { this.routeId = routeId; }
}
```

- [ ] **Step 2: 创建 ModelEngineField 实体**

参照现有 `MallConfig` 模式：`@Document(collection = "...")` + 继承 `BaseEntity` + `@Field("snake_case")`。

```java
package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 模型引擎字段实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_field")
public class ModelEngineField extends BaseEntity {
    /** 字段code（唯一） */
    @Field("code")
    private Integer code;

    /** 字段名称 */
    @Field("name")
    private String name;

    /** 数据类型 */
    @Field("data_type")
    private String dataType;

    /** 输出字段名 */
    @Field("out_field")
    private String outField;

    /** 描述 */
    @Field("description")
    private String description;

    // getter/setter 省略，需完整编写
}
```

> 其余 6 个实体同此模式。以下列出各实体特有字段（公共字段 id/creatorId/.../bizStatus 继承自 BaseEntity 不再声明）。

- [ ] **Step 3: 创建 ModelEngineCapability 实体**

`@Document(collection = "model_engine_capability")`，字段：
- `@Field("code") private String code;` — 能力域code（唯一）
- `@Field("name") private String name;`
- `@Field("description") private String description;`
- `@Field("field_codes") private List<Integer> fieldCodes;` — 引用字段code列表
- `@Field("status") private Integer status;` — VersionStatusEnum.code

- [ ] **Step 4: 创建 ModelEngineVersion 实体**

`@Document(collection = "model_engine_version")`，字段：
- `@Field("capability_ids") private List<Long> capabilityIds;` — 原生数组（Spec Patch）
- `@Field("field_codes") private List<Integer> fieldCodes;` — 原生数组（Spec Patch）
- `@Field("version") private String version;`
- `@Field("external_version") private String externalVersion;`
- `@Field("model_name") private String modelName;`
- `@Field("api_url") private String apiUrl;`
- `@Field("api_key") private String apiKey;`
- `@Field("rate_limit") private Integer rateLimit;`
- `@Field("connect_timeout") private Integer connectTimeout;`
- `@Field("read_timeout") private Integer readTimeout;`
- `@Field("description") private String description;`
- `@Field("status") private Integer status;` — VersionStatusEnum.code

- [ ] **Step 5: 创建 ModelEngineRoute 实体**

`@Document(collection = "model_engine_route")`，字段：
- `@Field("capability_id") private Long capabilityId;`
- `@Field("name") private String name;`
- `@Field("version") private String version;`
- `@Field("description") private String description;`
- `@Field("fields") private List<RouteField> fields;` — 嵌入式子文档列表
- `@Field("status") private Integer status;` — RouteStatusEnum.code

- [ ] **Step 6: 创建 ModelEnginePlan 实体**

`@Document(collection = "model_engine_plan")`，字段：
- `@Field("name") private String name;`
- `@Field("version") private String version;`
- `@Field("description") private String description;`
- `@Field("routes") private List<PlanRoute> routes;` — 嵌入式子文档列表
- `@Field("is_default") private Boolean isDefault;`
- `@Field("type") private Integer type;` — PlanTypeEnum.code
- `@Field("status") private Integer status;` — PlanStatusEnum.code

- [ ] **Step 7: 创建 ModelEngineSubscription 实体**

`@Document(collection = "model_engine_subscription")`，字段：
- `@Field("mall_id") private Long mallId;`
- `@Field("mall_name") private String mallName;`
- `@Field("plan_id") private Long planId;`
- `@Field("description") private String description;`
- `@Field("effective_time") private LocalDateTime effectiveTime;`
- `@Field("status") private Integer status;` — SubscriptionStatusEnum.code

- [ ] **Step 8: 创建 ModelEngineChangeLog 实体**

`@Document(collection = "model_engine_change_log")`，字段：
- `@Field("entity_type") private Integer entityType;` — EntityTypeEnum.code
- `@Field("entity_id") private Long entityId;`
- `@Field("change_type") private Integer changeType;` — ChangeTypeEnum.code
- `@Field("before_snapshot") private String beforeSnapshot;` — JSON 字符串
- `@Field("after_snapshot") private String afterSnapshot;` — JSON 字符串
- `@Field("changed_fields") private List<String> changedFields;`
- `@Field("operator") private String operator;` — 操作人名称
- `@Field("create_time") private LocalDateTime createTime;` — 复用 BaseEntity 的 createTime，但 changeLog 只增不改，这里显式声明便于日志查询

> 注意：ChangeLog 的 createTime 与 BaseEntity 重复，但 BaseEntity 构造器已初始化 createTime，ChangeLog 只需在 insert 时不覆盖即可。实际实现时 ChangeLog 可不显式声明 createTime，直接用 BaseEntity 的。如需独立字段名（如 `operate_time`），则显式声明。本计划采用 BaseEntity 的 createTime，不在 ChangeLog 重复声明。

- [ ] **Step 9: 为所有实体编写完整 getter/setter**

每个实体的每个业务字段都必须有 getter/setter（参照 `MallConfig.java` 模式）。BaseEntity 的字段 getter/setter 已在基类提供，不需重复。

- [ ] **Step 10: 编译验证 pojo 模块**

Run: `mvn -pl mc-model-engine-pojo -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [ ] **Step 11: 触碰后重编确认**

Run: `touch mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineField.java && mvn -pl mc-model-engine-pojo -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---
