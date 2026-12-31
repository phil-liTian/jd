## Task 6: Request / Vo — contract 层

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/FieldPageListRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/FieldSaveRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/CapabilityPageListRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/CapabilitySaveRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/VersionPageListRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/VersionSaveRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/RoutePageListRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/RouteSaveRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/PlanPageListRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/PlanSaveRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/SubscriptionPageListRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/SubscriptionSaveRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/ChangeLogPageListRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/vo/FieldVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/vo/CapabilityVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/vo/VersionVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/vo/RouteVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/vo/PlanVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/vo/SubscriptionVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/contract/vo/ChangeLogVo.java`

**Interfaces:**
- Consumes: `BasePageRequest`（已有，含 `lastId/prePageIndex/pageIndex/pageSize`）、`RouteField` / `PlanRoute`（Task 2，用于 Save Request 的嵌入式列表）。
- Produces: 13 个 Request 类 + 7 个 Vo 类，供 Task 4 Service 和 Task 5 Mapping 使用。

**关键约束:** Request 类禁用 `@Field`（非 MongoDB 实体），用 `@Schema` + JSR-303 校验注解。Vo 类继承 `BaseDTO`（含审计字段）或独立声明。

- [ ] **Step 1: 创建 FieldPageListRequest**

```java
package com.jd.mallcoo.contract;

import com.jd.mallcoo.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 字段分页查询请求
 *
 * @author mallcoo
 */
public class FieldPageListRequest extends BasePageRequest {
    @Schema(description = "字段code")
    private Integer code;

    @Schema(description = "字段名称（模糊）")
    private String name;

    @Schema(description = "数据类型")
    private String dataType;

    // getter/setter
}
```

- [ ] **Step 2: 创建 FieldSaveRequest**

```java
package com.jd.mallcoo.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;

/**
 * 字段保存请求
 *
 * @author mallcoo
 */
public class FieldSaveRequest {
    @Schema(description = "ID（更新时必传）")
    private Long id;

    @NotNull(message = "字段code不能为空")
    @Schema(description = "字段code", required = true)
    private Integer code;

    @NotBlank(message = "字段名称不能为空")
    @Schema(description = "字段名称", required = true)
    private String name;

    @NotBlank(message = "数据类型不能为空")
    @Schema(description = "数据类型", required = true)
    private String dataType;

    @NotBlank(message = "输出字段名不能为空")
    @Schema(description = "输出字段名", required = true)
    private String outField;

    @Schema(description = "描述")
    private String description;

    // getter/setter
}
```

- [ ] **Step 3: 创建其余 6 个 PageListRequest**

参照 Step 1 模式，各请求继承 `BasePageRequest`，可选筛选字段：
- CapabilityPageListRequest: `String code` / `Integer status`
- VersionPageListRequest: `Integer status` / `String modelName` / `Long capabilityId`
- RoutePageListRequest: `Long capabilityId` / `Integer status`
- PlanPageListRequest: `Integer status` / `Integer type`
- SubscriptionPageListRequest: `Long mallId` / `Long planId` / `Integer status`
- ChangeLogPageListRequest: `Integer entityType` / `Long entityId` / `Integer changeType` / `LocalDateTime startTime` / `LocalDateTime endTime`

- [ ] **Step 4: 创建其余 6 个 SaveRequest**

参照 Step 2 模式，JSR-303 校验注解：
- CapabilitySaveRequest: `Long id` / `@NotBlank String code` / `@NotBlank String name` / `@NotEmpty List<Integer> fieldCodes` / `String description`
- VersionSaveRequest: `Long id` / `List<Long> capabilityIds` / `List<Integer> fieldCodes` / `@NotBlank String version` / `@NotBlank String modelName` / `@NotBlank String apiUrl` / `@NotBlank String apiKey` / `Integer rateLimit` / `Integer connectTimeout` / `Integer readTimeout` / `String description` / `Integer status`
- RouteSaveRequest: `Long id` / `@NotNull Long capabilityId` / `@NotBlank String name` / `@NotBlank String version` / `@NotEmpty List<RouteField> fields` / `String description`
- PlanSaveRequest: `Long id` / `@NotBlank String name` / `@NotBlank String version` / `@NotEmpty List<PlanRoute> routes` / `@NotNull Integer type` / `String description`
- SubscriptionSaveRequest: `@NotNull Long mallId` / `@NotBlank String mallName` / `@NotNull Long planId` / `String description`
- ChangeLogPageListRequest 已在 Step 3 创建。

- [ ] **Step 5: 创建 FieldVo**

Vo 类继承 `BaseDTO`（含 creatorId/creator/createTime/updatorId/updator/updateTime），加 `@Schema` 注解。

```java
package com.jd.mallcoo.contract.vo;

import com.jd.mallcoo.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 字段Vo
 *
 * @author mallcoo
 */
public class FieldVo extends BaseDTO {
    @Schema(description = "ID")
    private Long id;

    @Schema(description = "字段code")
    private Integer code;

    @Schema(description = "字段名称")
    private String name;

    @Schema(description = "数据类型")
    private String dataType;

    @Schema(description = "输出字段名")
    private String outField;

    @Schema(description = "描述")
    private String description;

    // getter/setter
}
```

- [ ] **Step 6: 创建其余 6 个 Vo**

参照 Step 5 模式，字段与对应实体一致：
- CapabilityVo: `Long id` / `String code` / `String name` / `String description` / `List<Integer> fieldCodes` / `Integer status`
- VersionVo: `Long id` / `List<Long> capabilityIds` / `List<Integer> fieldCodes` / `String version` / `String externalVersion` / `String modelName` / `String apiUrl` / `String apiKey` / `Integer rateLimit` / `Integer connectTimeout` / `Integer readTimeout` / `String description` / `Integer status`
- RouteVo: `Long id` / `Long capabilityId` / `String name` / `String version` / `String description` / `List<RouteField> fields` / `Integer status`
- PlanVo: `Long id` / `String name` / `String version` / `String description` / `List<PlanRoute> routes` / `Boolean isDefault` / `Integer type` / `Integer status`
- SubscriptionVo: `Long id` / `Long mallId` / `String mallName` / `Long planId` / `String description` / `LocalDateTime effectiveTime` / `Integer status`
- ChangeLogVo: `Long id` / `Integer entityType` / `Long entityId` / `Integer changeType` / `String beforeSnapshot` / `String afterSnapshot` / `List<String> changedFields` / `String operator` / `LocalDateTime createTime`

> Vo 的 `id` 类型用 `Long`（BaseEntity 的 `id` 是 `long`，Vo 包装类型便于 null 判断和序列化）。

- [ ] **Step 7: 编译验证 Task 4+5+6 联合**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [ ] **Step 8: 触碰后重编确认**

Run: `touch mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/FieldService.java && mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---
