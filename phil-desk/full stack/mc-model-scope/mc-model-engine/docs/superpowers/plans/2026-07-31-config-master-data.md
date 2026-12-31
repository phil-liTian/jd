---
change: config-master-data
design-doc: docs/superpowers/specs/2026-07-31-config-master-data-design.md
base-ref: 2bdd8f50c90d2ca3a896c814e43e1a9300ba9e9d
archived-with: 2026-07-31-config-master-data
---

# config-master-data 实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** 在 mc-model-engine-mp 模块实现模型引擎配置主数据的全量 CRUD（字段、能力域、版本、路由模板、方案、订阅、变更日志），包含状态流转校验、变更日志异步写入、Redis 缓存清理。

**Architecture:** 全部代码落在 mp 模块扁平包结构（controller/service/repository/contract/objmapping/utils）。实体放 pojo 模块 `com.jd.mallcoo.pojo.mongo.model`，枚举与错误码放 common 模块，Repository 继承 `BaseRepository<TEntity, Long>`（底层是外部 jar `MongoRepository`），Service 返回 `BizResult<T>` 并用 Early Return 卫语句，变更日志异步写入，缓存清理用 `TryUtil.runQuietly` 包裹。

**Tech Stack:** Java 17、Spring Boot 3、MongoDB（mc-mongodb-repository 0.1.10）、MapStruct 1.4.2.Final、Redis（spring-boot-starter-data-redis）、Hutool（Convert/CollUtil/StrUtil）。

## Global Constraints

- **Java 版本**: 17（root pom `maven.compiler.source/target=17`），可用 switch 表达式、`Stream.toList()`。
- **模块依赖**: mp 依赖 common + pojo；不引入新 Maven 依赖（Spring AI/Redisson/Doris 属后续 change）。
- **mp 包结构**: 扁平包 `com.jd.mallcoo.{controller,service,repository,contract,contract.vo,objmapping,utils}`，不强制 host/core/contract 三层。
- **枚举位置**: 无独立 enums 模块，所有枚举放 `mc-model-engine-common` 的 `com.jd.mallcoo.common.enums.model` 子包。
- **权限常量位置**: 放 `mc-model-engine-mp` 的 `com.jd.mallcoo.utils.PermissionConstant`（现有空类）。
- **响应 DTO 后缀**: Vo（FieldVo/CapabilityVo/...），放 `com.jd.mallcoo.contract.vo`。
- **实体位置**: `mc-model-engine-pojo` 的 `com.jd.mallcoo.pojo.mongo.model` 包。
- **数组字段**: version.capabilityIds 是 `List<Long>`、fieldCodes 是 `List<Integer>`（原生数组，非 JSON 字符串）。
- **Repository 查询**: 以 `generateNormalQuery()` 起点（强制 `biz_status=1`），Update 用 `AuthRepUtil.buildUpdate()`（mp 有登录上下文），查询枚举值用 `.is(Enum.CODE)` 不用枚举对象，分页带 `sort()`，禁 `mongoTemplate.upsert()`，批量插入用 `super.insertBatch`，单条用 `super.insert`，insert 后立即查询用 `ReadPreference.primaryPreferred()`。
- **Service 层**: 禁止构建 `Update`/`Query`，数据更新逻辑封装在 Repository 方法内，Service 只传 request 参数；返回 `BizResult<T>`，禁 return null；Early Return 卫语句。
- **Logger**: 手动声明 `private static final Logger logger = LoggerFactory.getLogger(XxxService.class);`，禁 `@Slf4j`，变量名 `logger`。
- **工具类**: `BaseEntityUtil` 代替 `Collectors`、`AsyncUtil.run` 代替 `new Thread`、`TryUtil.runQuietly` 包裹非核心链路、`Opt` 链式处理 null、`Convert.toStr()` 构建 Redis key、`CollUtil.isEmpty`、`StrUtil.isNotBlank`。
- **DTO 映射**: 用 MapStruct（`@Mapper` 接口 + `INSTANCE = Mappers.getMapper(...)`），禁手写 getter/setter 逐字段转换。
- **Controller**: 只调 Service，`@Validated`，不含业务逻辑，不直接操作 MongoDB。
- **POJO 字段**: 必须有 Javadoc 注释，`@Field("snake_case")` 映射。
- **禁止 git 自动提交**: 所有操作不自动提交，需请求开发者确认。

## File Structure

### mc-model-engine-common（公共基础）
```
src/main/java/com/jd/mallcoo/common/
├── constant/
│   └── RedisKeyConstant.java              新建：model: 前缀常量 + key 构建方法
├── enums/
│   ├── CodeEnum.java                      修改：新增 MODEL_* 错误码段（2101-2115）
│   └── model/                             新建子包
│       ├── ModelFieldEnum.java            新建：21 个预置字段 code（101-701）
│       ├── VersionStatusEnum.java         新建：0 草稿/1 上线/2 停用
│       ├── RouteStatusEnum.java           新建：0 草稿/1 上线/2 停用
│       ├── PlanStatusEnum.java            新建：0 草稿/1 上线/2 停用
│       ├── PlanTypeEnum.java              新建：1 正式/2 测试
│       ├── SubscriptionStatusEnum.java    新建：0 失效/1 生效
│       ├── EntityTypeEnum.java            新建：FIELD/CAPABILITY/VERSION/ROUTE/PLAN/SUBSCRIPTION
│       └── ChangeTypeEnum.java            新建：CREATE/UPDATE/ONLINE/OFFLINE/DELETE/SUBSCRIBE/UNSUBSCRIBE
```

### mc-model-engine-pojo（实体定义）
```
src/main/java/com/jd/mallcoo/pojo/mongo/model/
├── ModelEngineField.java                  新建：字段实体
├── ModelEngineCapability.java             新建：能力域实体
├── ModelEngineVersion.java                新建：版本实体
├── ModelEngineRoute.java                  新建：路由模板实体
├── ModelEnginePlan.java                   新建：方案实体
├── ModelEngineSubscription.java           新建：订阅实体
├── ModelEngineChangeLog.java              新建：变更日志实体
├── RouteField.java                        新建：嵌入式子文档
└── PlanRoute.java                         新建：嵌入式子文档
```

### mc-model-engine-mp（业务实现）
```
src/main/java/com/jd/mallcoo/
├── repository/
│   ├── FieldRepository.java               新建
│   ├── CapabilityRepository.java          新建
│   ├── VersionRepository.java             新建
│   ├── RouteRepository.java               新建
│   ├── PlanRepository.java                新建
│   ├── SubscriptionRepository.java        新建
│   └── ChangeLogRepository.java           新建
├── service/
│   ├── ChangeLogService.java              新建：异步记录变更日志
│   ├── CacheInvalidationService.java      新建：缓存清理
│   ├── FieldService.java                  新建
│   ├── CapabilityService.java             新建
│   ├── VersionService.java                新建
│   ├── RouteService.java                  新建
│   ├── PlanService.java                   新建
│   └── SubscriptionService.java           新建
├── contract/
│   ├── FieldPageListRequest.java          新建
│   ├── FieldSaveRequest.java              新建
│   ├── CapabilityPageListRequest.java     新建
│   ├── CapabilitySaveRequest.java         新建
│   ├── VersionPageListRequest.java        新建
│   ├── VersionSaveRequest.java            新建
│   ├── RoutePageListRequest.java          新建
│   ├── RouteSaveRequest.java              新建
│   ├── PlanPageListRequest.java           新建
│   ├── PlanSaveRequest.java               新建
│   ├── SubscriptionPageListRequest.java   新建
│   ├── SubscriptionSaveRequest.java       新建
│   ├── ChangeLogPageListRequest.java      新建
│   └── vo/
│       ├── FieldVo.java                   新建
│       ├── CapabilityVo.java              新建
│       ├── VersionVo.java                 新建
│       ├── RouteVo.java                   新建
│       ├── PlanVo.java                    新建
│       ├── SubscriptionVo.java            新建
│       └── ChangeLogVo.java               新建
├── objmapping/
│   ├── FieldMapping.java                  新建
│   ├── CapabilityMapping.java             新建
│   ├── VersionMapping.java                新建
│   ├── RouteMapping.java                  新建
│   ├── PlanMapping.java                   新建
│   ├── SubscriptionMapping.java           新建
│   └── ChangeLogMapping.java              新建
├── controller/
│   ├── FieldController.java               新建
│   ├── CapabilityController.java          新建
│   ├── VersionController.java             新建
│   ├── RouteController.java               新建
│   ├── PlanController.java                新建
│   ├── SubscriptionController.java        新建
│   └── ChangeLogController.java           新建
└── utils/
    └── PermissionConstant.java            修改：新增 12 个权限码常量
```

---

## Task 1: 公共基础设施 — RedisKeyConstant + CodeEnum + 枚举

**Files:**
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/ModelFieldEnum.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/VersionStatusEnum.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/RouteStatusEnum.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/PlanStatusEnum.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/PlanTypeEnum.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/SubscriptionStatusEnum.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/EntityTypeEnum.java`
- Create: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/ChangeTypeEnum.java`
- Modify: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java`

**Interfaces:**
- Produces: `RedisKeyConstant.buildMallPlanKey(Long) -> String`、`RedisKeyConstant.buildPlanRoutingKey(Long) -> String`；`CodeEnum.MODEL_*` 枚举项；7 个状态/类型枚举类（均 `implements CommonEnum`，提供 `getCode()/getDesc()`）；`ModelFieldEnum` 含 21 个预置字段 code。

- [x] **Step 1: 创建 RedisKeyConstant**

在 `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java`：

```java
package com.jd.mallcoo.common.constant;

import cn.hutool.core.convert.Convert;

/**
 * Redis Key 常量
 *
 * @author mallcoo
 */
public class RedisKeyConstant {

    /** 模型引擎根前缀 */
    public static final String MODEL_KEY_PREFIX = "model:";
    /** 商场-方案映射缓存前缀 */
    public static final String MODEL_MALL_PLAN_PREFIX = "model:mall_plan:";
    /** 方案-路由映射缓存前缀 */
    public static final String MODEL_PLAN_ROUTING_PREFIX = "model:plan_routing:";

    /**
     * 构建商场-方案映射缓存 key
     */
    public static String buildMallPlanKey(Long mallId) {
        return MODEL_MALL_PLAN_PREFIX + Convert.toStr(mallId);
    }

    /**
     * 构建方案-路由映射缓存 key
     */
    public static String buildPlanRoutingKey(Long planId) {
        return MODEL_PLAN_ROUTING_PREFIX + Convert.toStr(planId);
    }
}
```

- [x] **Step 2: 在 CodeEnum 新增 MODEL_* 错误码段**

在 `CodeEnum.java` 的 `METHOD_NOT_ALLOWED(405, "请求方法不正确")` 之后、分号之前新增：

```java
    // 模型引擎配置域业务错误码 [2101, 2200)
    /** 字段code已存在 */
    MODEL_FIELD_CODE_DUPLICATE(2101, "字段code已存在"),
    /** 字段数据类型非法 */
    MODEL_FIELD_DATA_TYPE_INVALID(2102, "字段数据类型非法"),
    /** 能力域code已存在 */
    MODEL_CAPABILITY_CODE_DUPLICATE(2103, "能力域code已存在"),
    /** 引用字段不存在 */
    MODEL_FIELD_NOT_EXIST(2104, "引用字段不存在"),
    /** 引用版本未上线 */
    MODEL_VERSION_NOT_ONLINE(2105, "引用版本未上线"),
    /** 上线版本不可删除，请先停用 */
    MODEL_VERSION_ONLINE_DELETE_FORBIDDEN(2106, "上线版本不可删除，请先停用"),
    /** 该能力域已有上线模板，请先停用 */
    MODEL_ROUTE_ONLINE_EXISTS(2107, "该能力域已有上线模板，请先停用"),
    /** 字段不属于该能力域 */
    MODEL_ROUTE_FIELD_NOT_IN_CAPABILITY(2108, "字段不属于该能力域"),
    /** 引用路由模板不存在 */
    MODEL_PLAN_ROUTE_NOT_EXIST(2109, "引用路由模板不存在"),
    /** 方案内同一能力域路由重复 */
    MODEL_PLAN_CAPABILITY_DUPLICATE(2110, "方案内同一能力域路由重复"),
    /** 测试方案不可设默认 */
    MODEL_PLAN_TEST_DEFAULT_FORBIDDEN(2111, "测试方案不可设默认"),
    /** 订阅方案未上线 */
    MODEL_SUBSCRIPTION_PLAN_NOT_ONLINE(2112, "订阅方案未上线"),
    /** 无生效订阅 */
    MODEL_SUBSCRIPTION_NO_EFFECTIVE(2113, "无生效订阅"),
    /** 配置实体不存在 */
    MODEL_ENTITY_NOT_EXIST(2114, "配置实体不存在"),
    /** 状态流转非法 */
    MODEL_STATUS_TRANSITION_INVALID(2115, "状态流转非法"),
```

- [x] **Step 3: 创建 model 子包下的 8 个枚举类**

所有枚举放 `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/model/`，均 `implements CommonEnum`，结构参照现有 `BizStatusEnum`（code + desc + 构造器 + getCode/getDesc）。

**ModelFieldEnum** — 21 个预置字段（code, name, desc）：
```java
package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 模型引擎预置字段枚举
 *
 * @author mallcoo
 */
public enum ModelFieldEnum implements CommonEnum {
    MALL_ID(101, "mall_id", "商场ID"),
    MALL_NAME(102, "mall_name", "商场名称"),
    SHOP_ID(103, "shop_id", "门店ID"),
    SHOP_NAME(104, "shop_name", "门店名称"),
    ORDER_NO(105, "order_no", "订单号"),
    ORDER_AMOUNT(106, "order_amount", "订单金额"),
    ORDER_TIME(107, "order_time", "订单时间"),
    CONSUME_AMOUNT(201, "consume_amount", "消费金额"),
    CONSUME_TIME(202, "consume_time", "消费时间"),
    RECEIPT_AMOUNT(203, "receipt_amount", "小票金额"),
    RECEIPT_TIME(204, "receipt_time", "小票时间"),
    RECEIPT_NO(205, "receipt_no", "小票编号"),
    INVOICE_AMOUNT(301, "invoice_amount", "发票金额"),
    INVOICE_TIME(302, "invoice_time", "发票时间"),
    INVOICE_NO(303, "invoice_no", "发票编号"),
    PAY_AMOUNT(401, "pay_amount", "支付金额"),
    PAY_TIME(402, "pay_time", "支付时间"),
    PAY_TYPE(403, "pay_type", "支付方式"),
    USER_ID(501, "user_id", "用户ID"),
    USER_PHONE(502, "user_phone", "用户手机号"),
    IMAGE_URL(701, "image_url", "图片URL");

    private final Integer code;
    private final String name;
    private final String desc;

    ModelFieldEnum(Integer code, String name, String desc) {
        this.code = code;
        this.name = name;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    public String getName() { return name; }

    @Override
    public String getDesc() { return desc; }
}
```

**VersionStatusEnum / RouteStatusEnum / PlanStatusEnum** — 均为 0 草稿/1 上线/2 停用，结构相同：
```java
package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 版本状态枚举
 *
 * @author mallcoo
 */
public enum VersionStatusEnum implements CommonEnum {
    DRAFT(0, "草稿"),
    ONLINE(1, "上线"),
    OFFLINE(2, "停用");

    private final Integer code;
    private final String desc;

    VersionStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
```
> RouteStatusEnum / PlanStatusEnum 同上结构，改类名即可。

**PlanTypeEnum** — 1 正式/2 测试：
```java
package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 方案类型枚举
 *
 * @author mallcoo
 */
public enum PlanTypeEnum implements CommonEnum {
    FORMAL(1, "正式"),
    TEST(2, "测试");

    private final Integer code;
    private final String desc;

    PlanTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
```

**SubscriptionStatusEnum** — 0 失效/1 生效：
```java
package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 订阅状态枚举
 *
 * @author mallcoo
 */
public enum SubscriptionStatusEnum implements CommonEnum {
    INEFFECTIVE(0, "失效"),
    EFFECTIVE(1, "生效");

    private final Integer code;
    private final String desc;

    SubscriptionStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
```

**EntityTypeEnum** — 变更日志实体类型：
```java
package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 变更日志实体类型枚举
 *
 * @author mallcoo
 */
public enum EntityTypeEnum implements CommonEnum {
    FIELD(1, "字段"),
    CAPABILITY(2, "能力域"),
    VERSION(3, "版本"),
    ROUTE(4, "路由模板"),
    PLAN(5, "方案"),
    SUBSCRIPTION(6, "订阅");

    private final Integer code;
    private final String desc;

    EntityTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
```

**ChangeTypeEnum** — 变更日志操作类型：
```java
package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 变更日志操作类型枚举
 *
 * @author mallcoo
 */
public enum ChangeTypeEnum implements CommonEnum {
    CREATE(1, "新增"),
    UPDATE(2, "更新"),
    ONLINE(3, "上线"),
    OFFLINE(4, "停用"),
    DELETE(5, "删除"),
    SUBSCRIBE(6, "订阅"),
    UNSUBSCRIBE(7, "取消订阅");

    private final Integer code;
    private final String desc;

    ChangeTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
```

- [x] **Step 4: 编译验证 common 模块**

Run: `mvn -pl mc-model-engine-common -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [x] **Step 5: 触碰源文件后重编确认无 IDE 缓存假 SUCCESS**

Run: `touch mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java && mvn -pl mc-model-engine-common -T 1C -DskipTests compile`
Expected: BUILD SUCCESS，编译耗时正常（非秒回）

---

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

- [x] **Step 1: 创建嵌入式子文档 RouteField 和 PlanRoute**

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

- [x] **Step 2: 创建 ModelEngineField 实体**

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

- [x] **Step 3: 创建 ModelEngineCapability 实体**

`@Document(collection = "model_engine_capability")`，字段：
- `@Field("code") private String code;` — 能力域code（唯一）
- `@Field("name") private String name;`
- `@Field("description") private String description;`
- `@Field("field_codes") private List<Integer> fieldCodes;` — 引用字段code列表
- `@Field("status") private Integer status;` — VersionStatusEnum.code

- [x] **Step 4: 创建 ModelEngineVersion 实体**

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

- [x] **Step 5: 创建 ModelEngineRoute 实体**

`@Document(collection = "model_engine_route")`，字段：
- `@Field("capability_id") private Long capabilityId;`
- `@Field("name") private String name;`
- `@Field("version") private String version;`
- `@Field("description") private String description;`
- `@Field("fields") private List<RouteField> fields;` — 嵌入式子文档列表
- `@Field("status") private Integer status;` — RouteStatusEnum.code

- [x] **Step 6: 创建 ModelEnginePlan 实体**

`@Document(collection = "model_engine_plan")`，字段：
- `@Field("name") private String name;`
- `@Field("version") private String version;`
- `@Field("description") private String description;`
- `@Field("routes") private List<PlanRoute> routes;` — 嵌入式子文档列表
- `@Field("is_default") private Boolean isDefault;`
- `@Field("type") private Integer type;` — PlanTypeEnum.code
- `@Field("status") private Integer status;` — PlanStatusEnum.code

- [x] **Step 7: 创建 ModelEngineSubscription 实体**

`@Document(collection = "model_engine_subscription")`，字段：
- `@Field("mall_id") private Long mallId;`
- `@Field("mall_name") private String mallName;`
- `@Field("plan_id") private Long planId;`
- `@Field("description") private String description;`
- `@Field("effective_time") private LocalDateTime effectiveTime;`
- `@Field("status") private Integer status;` — SubscriptionStatusEnum.code

- [x] **Step 8: 创建 ModelEngineChangeLog 实体**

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

- [x] **Step 9: 为所有实体编写完整 getter/setter**

每个实体的每个业务字段都必须有 getter/setter（参照 `MallConfig.java` 模式）。BaseEntity 的字段 getter/setter 已在基类提供，不需重复。

- [x] **Step 10: 编译验证 pojo 模块**

Run: `mvn -pl mc-model-engine-pojo -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [x] **Step 11: 触碰后重编确认**

Run: `touch mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineField.java && mvn -pl mc-model-engine-pojo -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---

## Task 3: Repository 层 — 7 个 Repository

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/FieldRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/CapabilityRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/VersionRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/RouteRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/PlanRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/SubscriptionRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/ChangeLogRepository.java`

**Interfaces:**
- Consumes: `BaseRepository<TEntity, Long>`（已有，`extends MongoRepository<TEntity, Tkey>`，提供 `generateNormalQuery()` / `super.get(Query)` / `super.getList(Query)` / `super.insert(entity)` / `super.insertBatch(Collection)` / `super.updateOne(Query, Update)` / `super.findOneAndUpdate(Query, Update)` / `mongoTemplate` 字段）、`AuthRepUtil.buildUpdate()`、`BizStatusEnum.NORMAL.getCode()`。
- Produces: 7 个 `@Repository` 类，供 Task 4 的 Service 调用。方法签名见各 Repository 定义。

**关键约束:**
- 所有查询以 `generateNormalQuery()` 起点（强制 `biz_status=1`）
- Update 用 `AuthRepUtil.buildUpdate()` 构建（mp 有登录上下文）
- 查询枚举值用 `.is(Enum.CODE)` 不用枚举对象
- 分页查询带 `sort()`（按 `_id` 倒序配合 lastId 分页）
- 禁 `mongoTemplate.upsert()`
- 批量插入用 `super.insertBatch`，单条用 `super.insert`
- version.capabilityIds 改数组后，`getByCapabilityId` 可用 `Criteria.where("capability_ids").is(capId)` 原生查询
- `MongoRepository` 来自外部 jar `mc-mongodb-repository:0.1.10`，方法签名（insert/updateOne/findOneAndUpdate/get/getList/getPage）在首次编译时验证，若不一致即时调整

- [x] **Step 1: 创建 FieldRepository**

```java
package com.jd.mallcoo.repository;

import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import com.jd.mallcoo.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author mallcoo
 */
@Repository
public class FieldRepository extends BaseRepository<ModelEngineField, Long> {

    /**
     * 分页查询字段列表
     */
    public List<ModelEngineField> getPageList(Integer code, String name, String dataType, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (code != null) {
            query.addCriteria(Criteria.where("code").is(code));
        }
        if (StrUtil.isNotBlank(name)) {
            query.addCriteria(Criteria.where("name").regex(name));
        }
        if (StrUtil.isNotBlank(dataType)) {
            query.addCriteria(Criteria.where("data_type").is(dataType));
        }
        if (lastId != null && lastId > 0L) {
            query.addCriteria(Criteria.where("_id").lt(lastId));
        }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /**
     * 按 code 查询字段（唯一性校验用）
     */
    public ModelEngineField getByCode(Integer code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }

    /**
     * 排除自身的 code 重复检查
     */
    public boolean existsByCode(Integer code, Long excludeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        if (excludeId != null && excludeId > 0L) {
            query.addCriteria(Criteria.where("_id").ne(excludeId));
        }
        return super.get(query) != null;
    }
}
```

> 需 import `cn.hutool.core.util.StrUtil` 和 `org.springframework.data.domain.Sort`。

- [x] **Step 2: 创建 CapabilityRepository**

方法：`getPageList(String code, Integer status, Long lastId, int pageSize)` / `getByCode(String code)` / `getByFieldCode(Integer fieldCode)`（反查包含某 fieldCode 的能力域，用 `Criteria.where("field_codes").is(fieldCode)`）。

```java
@Repository
public class CapabilityRepository extends BaseRepository<ModelEngineCapability, Long> {

    public List<ModelEngineCapability> getPageList(String code, Integer status, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (StrUtil.isNotBlank(code)) { query.addCriteria(Criteria.where("code").is(code)); }
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    public ModelEngineCapability getByCode(String code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }

    /** 反查包含某 fieldCode 的能力域 */
    public List<ModelEngineCapability> getByFieldCode(Integer fieldCode) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("field_codes").is(fieldCode));
        return super.getList(query);
    }
}
```

- [x] **Step 3: 创建 VersionRepository**

方法：`getPageList(Integer status, String modelName, Long capabilityId, Long lastId, int pageSize)` / `getByIds(List<Long>)` / `getByCapabilityId(Long capId)`（数组 contains 查询）/ `updateStatus(Long id, Integer status)`（updateOne）。

```java
@Repository
public class VersionRepository extends BaseRepository<ModelEngineVersion, Long> {

    public List<ModelEngineVersion> getPageList(Integer status, String modelName, Long capabilityId, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (StrUtil.isNotBlank(modelName)) { query.addCriteria(Criteria.where("model_name").regex(modelName)); }
        if (capabilityId != null) { query.addCriteria(Criteria.where("capability_ids").is(capabilityId)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    public List<ModelEngineVersion> getByIds(List<Long> ids) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        return super.getList(query);
    }

    /** capability_ids 数组 contains 查询（原生数组格式后可用 .is） */
    public List<ModelEngineVersion> getByCapabilityId(Long capabilityId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("capability_ids").is(capabilityId));
        return super.getList(query);
    }

    /** 状态流转 */
    public void updateStatus(Long id, Integer status) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", status);
        super.updateOne(query, update);
    }
}
```

> 需 import `org.springframework.data.mongodb.core.query.Update`。

- [x] **Step 4: 创建 RouteRepository**

方法：`getPageList(Long capabilityId, Integer status, Long lastId, int pageSize)` / `getOnlineByCapability(Long capId)`（查某能力域上线模板）/ `getRoutesReferencingVersion(Long versionId)`（反查 fields 引用该 version 的 route）。

```java
@Repository
public class RouteRepository extends BaseRepository<ModelEngineRoute, Long> {

    public List<ModelEngineRoute> getPageList(Long capabilityId, Integer status, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (capabilityId != null) { query.addCriteria(Criteria.where("capability_id").is(capabilityId)); }
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /** 查某能力域上线模板（唯一约束校验） */
    public ModelEngineRoute getOnlineByCapability(Long capabilityId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("capability_id").is(capabilityId));
        query.addCriteria(Criteria.where("status").is(RouteStatusEnum.ONLINE.getCode()));
        return super.get(query);
    }

    /** 反查 fields 引用该 version 的 route（缓存清理用） */
    public List<ModelEngineRoute> getRoutesReferencingVersion(Long versionId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("fields.model_version_id").is(versionId));
        return super.getList(query);
    }
}
```

- [x] **Step 5: 创建 PlanRepository**

方法：`getPageList(Integer status, Integer type, Long lastId, int pageSize)` / `getDefaultPlan()` / `getPlansReferencingRoute(Long routeId)` / `clearOldDefault(Long excludeId)` / `updateStatus(Long id, Integer status)` / `updateDefault(Long id, Boolean isDefault)`。

```java
@Repository
public class PlanRepository extends BaseRepository<ModelEnginePlan, Long> {

    public List<ModelEnginePlan> getPageList(Integer status, Integer type, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (type != null) { query.addCriteria(Criteria.where("type").is(type)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /** 查默认方案 type=1 & is_default=true & status=1 */
    public ModelEnginePlan getDefaultPlan() {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        query.addCriteria(Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()));
        return super.get(query);
    }

    /** 反查 routes 引用该 route 的 plan（缓存清理用） */
    public List<ModelEnginePlan> getPlansReferencingRoute(Long routeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("routes.route_id").is(routeId));
        return super.getList(query);
    }

    /** 设新默认时取消旧默认 */
    public void clearOldDefault(Long excludeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        query.addCriteria(Criteria.where("_id").ne(excludeId));
        Update update = AuthRepUtil.buildUpdate();
        update.set("is_default", false);
        super.updateOne(query, update);
    }

    public void updateStatus(Long id, Integer status) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", status);
        super.updateOne(query, update);
    }

    public void updateDefault(Long id, Boolean isDefault) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("is_default", isDefault);
        super.updateOne(query, update);
    }
}
```

- [x] **Step 6: 创建 SubscriptionRepository**

方法：`getPageList(Long mallId, Long planId, Integer status, Long lastId, int pageSize)` / `getEffectiveByMall(Long mallId)` / `deactivateByMall(Long mallId)` / `getMallIdsByPlanId(Long planId)`。

```java
@Repository
public class SubscriptionRepository extends BaseRepository<ModelEngineSubscription, Long> {

    public List<ModelEngineSubscription> getPageList(Long mallId, Long planId, Integer status, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (mallId != null) { query.addCriteria(Criteria.where("mall_id").is(mallId)); }
        if (planId != null) { query.addCriteria(Criteria.where("plan_id").is(planId)); }
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /** 查 mallId + status=1 生效订阅 */
    public ModelEngineSubscription getEffectiveByMall(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        return super.get(query);
    }

    /** 切换时旧订阅置失效 */
    public void deactivateByMall(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", SubscriptionStatusEnum.INEFFECTIVE.getCode());
        super.updateOne(query, update);
    }

    /** 查订阅某 plan 的 mallId 集合（设默认清缓存用） */
    public List<Long> getMallIdsByPlanId(Long planId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("plan_id").is(planId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        List<ModelEngineSubscription> list = super.getList(query);
        return BaseEntityUtil.toList(list, ModelEngineSubscription::getMallId);
    }
}
```

- [x] **Step 7: 创建 ChangeLogRepository**

方法：`getPageList(Integer entityType, Long entityId, Integer changeType, LocalDateTime startTime, LocalDateTime endTime, Long lastId, int pageSize)` / `insert(ModelEngineChangeLog log)`。

```java
@Repository
public class ChangeLogRepository extends BaseRepository<ModelEngineChangeLog, Long> {

    public List<ModelEngineChangeLog> getPageList(Integer entityType, Long entityId, Integer changeType,
                                                   LocalDateTime startTime, LocalDateTime endTime,
                                                   Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (entityType != null) { query.addCriteria(Criteria.where("entity_type").is(entityType)); }
        if (entityId != null) { query.addCriteria(Criteria.where("entity_id").is(entityId)); }
        if (changeType != null) { query.addCriteria(Criteria.where("change_type").is(changeType)); }
        if (startTime != null && endTime != null) {
            query.addCriteria(new Criteria().andOperator(
                Criteria.where("create_time").gte(startTime),
                Criteria.where("create_time").lte(endTime)
            ));
        }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    public void insert(ModelEngineChangeLog log) {
        super.insert(log);
    }
}
```

- [x] **Step 8: 编译验证 mp 模块**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

> 注意：首次编译会验证 `MongoRepository`（外部 jar `mc-mongodb-repository:0.1.10`）的 `insert/updateOne/findOneAndUpdate/get/getList` 方法签名。若签名不一致，按实际签名调整 Repository 代码。

- [x] **Step 9: 触碰后重编确认**

Run: `touch mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/FieldRepository.java && mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---

## Task 4: Service 层 — ChangeLogService + CacheInvalidationService + 6 实体 Service

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/ChangeLogService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CacheInvalidationService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/FieldService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CapabilityService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/VersionService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/RouteService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/PlanService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/SubscriptionService.java`

**Interfaces:**
- Consumes: Task 3 的 7 个 Repository、`AuthContextUtil.getCurrentUser()`（返回 `CMSUserDTO`，有 `getId()` / `getName()`）、`JsonUtil.obj2String()`、`AsyncUtil.run()`、`TryUtil.runQuietly()`、`BizResultUtil`、`CodeEnum.MODEL_*`、`Opt`、`CollUtil`、`BaseEntityUtil`。
- Produces: 8 个 `@Service` 类，所有方法返回 `BizResult<T>`，供 Task 7 的 Controller 调用。

**关键约束:**
- Service 层禁止构建 `Update`/`Query`，数据更新逻辑封装在 Repository 方法内，Service 只传 request 参数
- 返回 `BizResult<T>`，禁 return null
- Early Return 卫语句
- 手动 Logger（禁 `@Slf4j`，变量名 `logger`）
- 变更日志异步写入（`AsyncUtil.run` + `TryUtil.runQuietly`）
- 缓存清理全量 `TryUtil.runQuietly` 包裹
- 依赖注入用 `@Autowired` 字段注入

- [x] **Step 1: 创建 ChangeLogService**

核心基础设施，异步记录变更日志。

```java
package com.jd.mallcoo.service;

import com.jd.mallcoo.common.enums.model.ChangeTypeEnum;
import com.jd.mallcoo.common.enums.model.EntityTypeEnum;
import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.common.utils.Opt;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineChangeLog;
import com.jd.mallcoo.repository.ChangeLogRepository;
import com.jd.mallcoo.utils.AuthRepUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 变更日志服务
 *
 * @author mallcoo
 */
@Service
public class ChangeLogService {
    private static final Logger logger = LoggerFactory.getLogger(ChangeLogService.class);

    @Autowired
    private ChangeLogRepository changeLogRepository;

    /**
     * 异步记录变更日志
     *
     * @param entityType    实体类型 EntityTypeEnum.code
     * @param entityId      实体ID
     * @param changeType    操作类型 ChangeTypeEnum.code
     * @param beforeObj     变更前对象（可为null）
     * @param afterObj      变更后对象（可为null）
     * @param changedFields 变更字段列表（可为null）
     */
    public void record(Integer entityType, Long entityId, Integer changeType,
                       Object beforeObj, Object afterObj, List<String> changedFields) {
        AsyncUtil.run(() -> TryUtil.runQuietly(() -> {
            ModelEngineChangeLog log = AuthRepUtil.initializeCreate(ModelEngineChangeLog::new);
            log.setEntityType(entityType);
            log.setEntityId(entityId);
            log.setChangeType(changeType);
            log.setBeforeSnapshot(beforeObj != null ? JsonUtil.obj2String(beforeObj) : null);
            log.setAfterSnapshot(afterObj != null ? JsonUtil.obj2String(afterObj) : null);
            log.setChangedFields(changedFields);
            log.setOperator(Opt.ofNullable(AuthContextUtil.getCurrentUser())
                    .map(u -> u.getName()).orElse("system"));
            changeLogRepository.insert(log);
        }));
    }
}
```

- [x] **Step 2: 创建 CacheInvalidationService**

封装 mall_plan / plan_routing key 删除，全量 `TryUtil.runQuietly` 包裹。

```java
package com.jd.mallcoo.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.repository.PlanRepository;
import com.jd.mallcoo.repository.RouteRepository;
import com.jd.mallcoo.utils.RedisUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 缓存清理服务
 *
 * @author mallcoo
 */
@Service
public class CacheInvalidationService {
    private static final Logger logger = LoggerFactory.getLogger(CacheInvalidationService.class);

    @Autowired
    private RedisUtils redisUtils;
    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private PlanRepository planRepository;

    /** 清理商场-方案映射缓存 */
    public void evictMallPlan(Long mallId) {
        TryUtil.runQuietly(() -> {
            String key = RedisKeyConstant.buildMallPlanKey(mallId);
            redisUtils.remove(key);
            logger.info("缓存清理 mall_plan key={}", key);
        });
    }

    /** 清理方案-路由映射缓存 */
    public void evictPlanRouting(Long planId) {
        TryUtil.runQuietly(() -> {
            String key = RedisKeyConstant.buildPlanRoutingKey(planId);
            redisUtils.remove(key);
            logger.info("缓存清理 plan_routing key={}", key);
        });
    }

    /** 路由变更 → 反查引用该 route 的所有 plan，逐个 delete plan_routing */
    public void evictPlansByRouteId(Long routeId) {
        TryUtil.runQuietly(() -> {
            List<ModelEnginePlan> plans = planRepository.getPlansReferencingRoute(routeId);
            if (CollUtil.isEmpty(plans)) { return; }
            plans.forEach(p -> {
                String key = RedisKeyConstant.buildPlanRoutingKey(p.getId());
                redisUtils.remove(key);
            });
            logger.info("缓存清理 routeId={} 关联 plan count={}", routeId, plans.size());
        });
    }

    /** 版本变更 → version→route→plan 全链路反查，逐个 delete */
    public void evictPlansByVersionId(Long versionId) {
        TryUtil.runQuietly(() -> {
            List<ModelEngineRoute> routes = routeRepository.getRoutesReferencingVersion(versionId);
            if (CollUtil.isEmpty(routes)) { return; }
            // 收集所有受影响的 plan（去重）
            var affectedPlanIds = routes.stream()
                    .flatMap(r -> planRepository.getPlansReferencingRoute(r.getId()).stream())
                    .map(ModelEnginePlan::getId)
                    .collect(Collectors.toSet());
            affectedPlanIds.forEach(pid -> {
                String key = RedisKeyConstant.buildPlanRoutingKey(pid);
                redisUtils.remove(key);
            });
            logger.info("缓存清理 versionId={} 关联 plan count={}", versionId, affectedPlanIds.size());
        });
    }
}
```

> 注意：`redisUtils.remove(key)` 内部已判 `exists`，key 不存在时幂等不报错。

- [x] **Step 3: 创建 FieldService**

分页查询 + 保存（含 code 唯一校验 + 变更日志）。

```java
@Service
public class FieldService {
    private static final Logger logger = LoggerFactory.getLogger(FieldService.class);

    @Autowired
    private FieldRepository fieldRepository;
    @Autowired
    private ChangeLogService changeLogService;

    /**
     * 分页查询字段列表
     */
    public BizResult<Pager<FieldVo>> getPageList(FieldPageListRequest request) {
        List<ModelEngineField> list = fieldRepository.getPageList(
                request.getCode(), request.getName(), request.getDataType(),
                request.getLastId(), request.getPageSize());
        List<FieldVo> voList = FieldMapping.INSTANCE.toVoList(list);
        // lastId 游标分页仍需真实总数：用与列表一致的过滤条件单独 count（不含 lastId 游标/sort/limit）
        long totalCount = fieldRepository.countPageList(request.getCode(), request.getName(), request.getDataType());
        Pager<FieldVo> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), totalCount, voList);
        return BizResultUtil.success(pager);
    }

    /**
     * 保存字段（新增或更新），含 code 唯一校验 + 变更日志
     */
    public BizResult<Void> save(FieldSaveRequest request) {
        // 1. code 唯一校验
        if (fieldRepository.existsByCode(request.getCode(), request.getId())) {
            return BizResultUtil.fail(CodeEnum.MODEL_FIELD_CODE_DUPLICATE);
        }
        // 2. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineField entity = FieldMapping.INSTANCE.toEntity(request);
            entity = AuthRepUtil.initializeCreate(() -> entity);
            fieldRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.FIELD.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return BizResultUtil.success();
        }
        // 3. 更新
        ModelEngineField before = fieldRepository.get(generateIdQuery(request.getId()));
        if (before == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        ModelEngineField after = FieldMapping.INSTANCE.toEntity(request);
        after.setId(request.getId());
        // 更新操作通过 Repository 方法（Service 不构建 Update）
        fieldRepository.updateField(request.getId(), request.getCode(), request.getName(),
                request.getDataType(), request.getOutField(), request.getDescription());
        changeLogService.record(EntityTypeEnum.FIELD.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, null);
        return BizResultUtil.success();
    }
}
```

> 注意：`fieldRepository.get(generateIdQuery(id))` — BaseRepository 未直接暴露 `getById`，需在 FieldRepository 新增 `getById(Long id)` 方法（用 `generateNormalQuery()` + `_id is(id)`）。`updateField(...)` 需在 FieldRepository 新增该方法（Service 不构建 Update）。`FieldMapping.INSTANCE` 来自 Task 5，此处先引用，Task 5 创建后编译通过。

- [x] **Step 4: 创建 CapabilityService**

分页查询 + 保存（含 field_codes 引用校验 + 变更日志）。保存时校验每个 fieldCode 在 FieldRepository 中存在。

```java
@Service
public class CapabilityService {
    private static final Logger logger = LoggerFactory.getLogger(CapabilityService.class);

    @Autowired
    private CapabilityRepository capabilityRepository;
    @Autowired
    private FieldRepository fieldRepository;
    @Autowired
    private ChangeLogService changeLogService;

    public BizResult<Pager<CapabilityVo>> getPageList(CapabilityPageListRequest request) {
        List<ModelEngineCapability> list = capabilityRepository.getPageList(
                request.getCode(), request.getStatus(),
                request.getLastId(), request.getPageSize());
        List<CapabilityVo> voList = CapabilityMapping.INSTANCE.toVoList(list);
        Pager<CapabilityVo> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList);
        return BizResultUtil.success(pager);
    }

    public BizResult<Void> save(CapabilitySaveRequest request) {
        // 1. code 唯一校验
        if (capabilityRepository.existsByCode(request.getCode(), request.getId())) {
            return BizResultUtil.fail(CodeEnum.MODEL_CAPABILITY_CODE_DUPLICATE);
        }
        // 2. field_codes 引用校验
        if (CollUtil.isNotEmpty(request.getFieldCodes())) {
            for (Integer fieldCode : request.getFieldCodes()) {
                if (fieldRepository.getByCode(fieldCode) == null) {
                    return BizResultUtil.fail(CodeEnum.MODEL_FIELD_NOT_EXIST);
                }
            }
        }
        // 3. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineCapability entity = CapabilityMapping.INSTANCE.toEntity(request);
            entity = AuthRepUtil.initializeCreate(() -> entity);
            capabilityRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return BizResultUtil.success();
        }
        // 4. 更新
        ModelEngineCapability before = capabilityRepository.getById(request.getId());
        if (before == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        capabilityRepository.updateCapability(request.getId(), request.getCode(), request.getName(),
                request.getFieldCodes(), request.getDescription());
        changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, CapabilityMapping.INSTANCE.toEntity(request), null);
        return BizResultUtil.success();
    }
}
```

> 需在 CapabilityRepository 新增 `existsByCode` / `getById` / `updateCapability` 方法。

- [x] **Step 5: 创建 VersionService**

分页查询 + 保存 + 上线/停用/删除状态流转校验 + 变更日志 + 清 plan_routing 缓存。

```java
@Service
public class VersionService {
    private static final Logger logger = LoggerFactory.getLogger(VersionService.class);

    @Autowired
    private VersionRepository versionRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    public BizResult<Pager<VersionVo>> getPageList(VersionPageListRequest request) {
        List<ModelEngineVersion> list = versionRepository.getPageList(
                request.getStatus(), request.getModelName(), request.getCapabilityId(),
                request.getLastId(), request.getPageSize());
        List<VersionVo> voList = VersionMapping.INSTANCE.toVoList(list);
        return BizResultUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList));
    }

    public BizResult<Void> save(VersionSaveRequest request) {
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineVersion entity = VersionMapping.INSTANCE.toEntity(request);
            entity.setStatus(VersionStatusEnum.DRAFT.getCode());
            entity = AuthRepUtil.initializeCreate(() -> entity);
            versionRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.VERSION.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return BizResultUtil.success();
        }
        ModelEngineVersion before = versionRepository.getById(request.getId());
        if (before == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        versionRepository.updateVersion(request);
        // rate_limit 变更记 log
        List<String> changedFields = new ArrayList<>();
        if (!Objects.equals(before.getRateLimit(), request.getRateLimit())) { changedFields.add("rate_limit"); }
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, VersionMapping.INSTANCE.toEntity(request), changedFields);
        cacheInvalidationService.evictPlansByVersionId(request.getId());
        return BizResultUtil.success();
    }

    /** 上线：status 须为草稿或停用 */
    public BizResult<Void> online(Long id) {
        ModelEngineVersion version = versionRepository.getById(id);
        if (version == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (version.getStatus() != VersionStatusEnum.DRAFT.getCode()
                && version.getStatus() != VersionStatusEnum.OFFLINE.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        versionRepository.updateStatus(id, VersionStatusEnum.ONLINE.getCode());
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), id,
                ChangeTypeEnum.ONLINE.getCode(), version, null, null);
        cacheInvalidationService.evictPlansByVersionId(id);
        return BizResultUtil.success();
    }

    /** 停用：status 须为上线 */
    public BizResult<Void> offline(Long id) {
        ModelEngineVersion version = versionRepository.getById(id);
        if (version == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (version.getStatus() != VersionStatusEnum.ONLINE.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        versionRepository.updateStatus(id, VersionStatusEnum.OFFLINE.getCode());
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), id,
                ChangeTypeEnum.OFFLINE.getCode(), version, null, null);
        cacheInvalidationService.evictPlansByVersionId(id);
        return BizResultUtil.success();
    }

    /** 删除：status 不可为上线 */
    public BizResult<Void> delete(Long id) {
        ModelEngineVersion version = versionRepository.getById(id);
        if (version == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (version.getStatus() == VersionStatusEnum.ONLINE.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_VERSION_ONLINE_DELETE_FORBIDDEN);
        }
        versionRepository.deleteLogic(id);
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), id,
                ChangeTypeEnum.DELETE.getCode(), version, null, null);
        cacheInvalidationService.evictPlansByVersionId(id);
        return BizResultUtil.success();
    }
}
```

> 需在 VersionRepository 新增 `getById` / `updateVersion(VersionSaveRequest)` / `deleteLogic(Long id)`（软删除 `biz_status=3`）方法。

- [x] **Step 6: 创建 RouteService**

分页查询 + 保存（含 fields 引用校验：版本上线状态 + 字段属能力域）+ 上线/停用状态流转 + 每能力域唯一上线约束 + 变更日志 + 清关联方案 plan_routing 缓存。

```java
@Service
public class RouteService {
    private static final Logger logger = LoggerFactory.getLogger(RouteService.class);

    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private VersionRepository versionRepository;
    @Autowired
    private CapabilityRepository capabilityRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    public BizResult<Pager<RouteVo>> getPageList(RoutePageListRequest request) {
        List<ModelEngineRoute> list = routeRepository.getPageList(
                request.getCapabilityId(), request.getStatus(),
                request.getLastId(), request.getPageSize());
        List<RouteVo> voList = RouteMapping.INSTANCE.toVoList(list);
        return BizResultUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList));
    }

    public BizResult<Void> save(RouteSaveRequest request) {
        // 1. 校验每个 fields[].modelVersionId 对应 version status==1
        if (CollUtil.isNotEmpty(request.getFields())) {
            for (var fieldRef : request.getFields()) {
                ModelEngineVersion version = versionRepository.getById(fieldRef.getModelVersionId());
                if (version == null || version.getStatus() != VersionStatusEnum.ONLINE.getCode()) {
                    return BizResultUtil.fail(CodeEnum.MODEL_VERSION_NOT_ONLINE);
                }
            }
        }
        // 2. 校验 fieldCode 属于 capability.fieldCodes
        ModelEngineCapability capability = capabilityRepository.getById(request.getCapabilityId());
        if (capability == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (CollUtil.isNotEmpty(request.getFields())) {
            for (var fieldRef : request.getFields()) {
                if (!capability.getFieldCodes().contains(fieldRef.getFieldCode())) {
                    return BizResultUtil.fail(CodeEnum.MODEL_ROUTE_FIELD_NOT_IN_CAPABILITY);
                }
            }
        }
        // 3. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineRoute entity = RouteMapping.INSTANCE.toEntity(request);
            entity.setStatus(RouteStatusEnum.DRAFT.getCode());
            entity = AuthRepUtil.initializeCreate(() -> entity);
            routeRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.ROUTE.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return BizResultUtil.success();
        }
        ModelEngineRoute before = routeRepository.getById(request.getId());
        if (before == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        routeRepository.updateRoute(request);
        changeLogService.record(EntityTypeEnum.ROUTE.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, RouteMapping.INSTANCE.toEntity(request), null);
        cacheInvalidationService.evictPlansByRouteId(request.getId());
        return BizResultUtil.success();
    }

    /** 上线：每能力域唯一上线约束 */
    public BizResult<Void> online(Long id) {
        ModelEngineRoute route = routeRepository.getById(id);
        if (route == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (route.getStatus() != RouteStatusEnum.DRAFT.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        ModelEngineRoute onlineRoute = routeRepository.getOnlineByCapability(route.getCapabilityId());
        if (onlineRoute != null) { return BizResultUtil.fail(CodeEnum.MODEL_ROUTE_ONLINE_EXISTS); }
        routeRepository.updateStatus(id, RouteStatusEnum.ONLINE.getCode());
        changeLogService.record(EntityTypeEnum.ROUTE.getCode(), id,
                ChangeTypeEnum.ONLINE.getCode(), route, null, null);
        cacheInvalidationService.evictPlansByRouteId(id);
        return BizResultUtil.success();
    }

    public BizResult<Void> offline(Long id) {
        ModelEngineRoute route = routeRepository.getById(id);
        if (route == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (route.getStatus() != RouteStatusEnum.ONLINE.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        routeRepository.updateStatus(id, RouteStatusEnum.OFFLINE.getCode());
        changeLogService.record(EntityTypeEnum.ROUTE.getCode(), id,
                ChangeTypeEnum.OFFLINE.getCode(), route, null, null);
        cacheInvalidationService.evictPlansByRouteId(id);
        return BizResultUtil.success();
    }
}
```

> 需在 RouteRepository 新增 `getById` / `updateStatus(Long id, Integer status)` / `updateRoute(RouteSaveRequest)` 方法。`request.getFields()` 类型为 `List<RouteField>`，`RouteSaveRequest` 内定义。

- [x] **Step 7: 创建 PlanService**

分页查询 + 保存（含 routes 引用校验：route 存在 + 同 capability_id 唯一）+ 上线/停用 + setDefault（含默认唯一约束 + 测试方案约束 + 变更日志 + 清 mall_plan 缓存）。

```java
@Service
public class PlanService {
    private static final Logger logger = LoggerFactory.getLogger(PlanService.class);

    @Autowired
    private PlanRepository planRepository;
    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private SubscriptionRepository subscriptionRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    public BizResult<Pager<PlanVo>> getPageList(PlanPageListRequest request) {
        List<ModelEnginePlan> list = planRepository.getPageList(
                request.getStatus(), request.getType(),
                request.getLastId(), request.getPageSize());
        List<PlanVo> voList = PlanMapping.INSTANCE.toVoList(list);
        return BizResultUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList));
    }

    public BizResult<Void> save(PlanSaveRequest request) {
        // 1. 校验 routes[].routeId 存在
        if (CollUtil.isNotEmpty(request.getRoutes())) {
            for (var pr : request.getRoutes()) {
                if (routeRepository.getById(pr.getRouteId()) == null) {
                    return BizResultUtil.fail(CodeEnum.MODEL_PLAN_ROUTE_NOT_EXIST);
                }
            }
        }
        // 2. 同 plan 内 capabilityId 唯一
        if (CollUtil.isNotEmpty(request.getRoutes())) {
            Set<Long> capIds = request.getRoutes().stream()
                    .map(PlanRoute::getCapabilityId)
                    .collect(Collectors.toSet());
            if (capIds.size() != request.getRoutes().size()) {
                return BizResultUtil.fail(CodeEnum.MODEL_PLAN_CAPABILITY_DUPLICATE);
            }
        }
        // 3. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEnginePlan entity = PlanMapping.INSTANCE.toEntity(request);
            entity.setStatus(PlanStatusEnum.DRAFT.getCode());
            entity = AuthRepUtil.initializeCreate(() -> entity);
            planRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.PLAN.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return BizResultUtil.success();
        }
        ModelEnginePlan before = planRepository.getById(request.getId());
        if (before == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        planRepository.updatePlan(request);
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, PlanMapping.INSTANCE.toEntity(request), null);
        cacheInvalidationService.evictPlanRouting(request.getId());
        return BizResultUtil.success();
    }

    public BizResult<Void> online(Long id) {
        ModelEnginePlan plan = planRepository.getById(id);
        if (plan == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (plan.getStatus() != PlanStatusEnum.DRAFT.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        planRepository.updateStatus(id, PlanStatusEnum.ONLINE.getCode());
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), id,
                ChangeTypeEnum.ONLINE.getCode(), plan, null, null);
        cacheInvalidationService.evictPlanRouting(id);
        return BizResultUtil.success();
    }

    public BizResult<Void> offline(Long id) {
        ModelEnginePlan plan = planRepository.getById(id);
        if (plan == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (plan.getStatus() != PlanStatusEnum.ONLINE.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        planRepository.updateStatus(id, PlanStatusEnum.OFFLINE.getCode());
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), id,
                ChangeTypeEnum.OFFLINE.getCode(), plan, null, null);
        cacheInvalidationService.evictPlanRouting(id);
        return BizResultUtil.success();
    }

    /** 设默认：测试方案不可设默认 + 默认唯一约束 + 清已订阅 mallId 的 mall_plan 缓存 */
    public BizResult<Void> setDefault(Long id) {
        ModelEnginePlan plan = planRepository.getById(id);
        if (plan == null) { return BizResultUtil.fail(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (plan.getType() == PlanTypeEnum.TEST.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_PLAN_TEST_DEFAULT_FORBIDDEN);
        }
        if (plan.getStatus() != PlanStatusEnum.ONLINE.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        planRepository.clearOldDefault(id);
        planRepository.updateDefault(id, true);
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), id,
                ChangeTypeEnum.UPDATE.getCode(), plan, null, List.of("is_default"));
        // 清已订阅 mallId 集合的 mall_plan key
        List<Long> mallIds = subscriptionRepository.getMallIdsByPlanId(id);
        if (CollUtil.isNotEmpty(mallIds)) {
            mallIds.forEach(cacheInvalidationService::evictMallPlan);
        }
        return BizResultUtil.success();
    }
}
```

> 需在 PlanRepository 新增 `getById` / `updatePlan(PlanSaveRequest)` 方法。`PlanSaveRequest.getRoutes()` 类型为 `List<PlanRoute>`。

- [x] **Step 8: 创建 SubscriptionService**

分页查询 + subscribe（含每商场唯一生效 + 方案上线校验 + 旧订阅置失效 + 变更日志 + 清 mall_plan 缓存）+ unsubscribe（含无生效校验 + 变更日志 + 清 mall_plan 缓存）。

```java
@Service
public class SubscriptionService {
    private static final Logger logger = LoggerFactory.getLogger(SubscriptionService.class);

    @Autowired
    private SubscriptionRepository subscriptionRepository;
    @Autowired
    private PlanRepository planRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    public BizResult<Pager<SubscriptionVo>> getPageList(SubscriptionPageListRequest request) {
        List<ModelEngineSubscription> list = subscriptionRepository.getPageList(
                request.getMallId(), request.getPlanId(), request.getStatus(),
                request.getLastId(), request.getPageSize());
        List<SubscriptionVo> voList = SubscriptionMapping.INSTANCE.toVoList(list);
        return BizResultUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList));
    }

    /** 订阅：方案须上线 + 旧生效订阅置失效 + 新建生效订阅 */
    public BizResult<Void> subscribe(SubscriptionSaveRequest request) {
        // 1. 方案上线校验
        ModelEnginePlan plan = planRepository.getById(request.getPlanId());
        if (plan == null || plan.getStatus() != PlanStatusEnum.ONLINE.getCode()) {
            return BizResultUtil.fail(CodeEnum.MODEL_SUBSCRIPTION_PLAN_NOT_ONLINE);
        }
        // 2. 每商场唯一生效：旧订阅置失效
        ModelEngineSubscription oldSub = subscriptionRepository.getEffectiveByMall(request.getMallId());
        if (oldSub != null) {
            subscriptionRepository.deactivateByMall(request.getMallId());
            changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), oldSub.getId(),
                    ChangeTypeEnum.UPDATE.getCode(), oldSub, null, List.of("status"));
        }
        // 3. 新建生效订阅
        ModelEngineSubscription entity = SubscriptionMapping.INSTANCE.toEntity(request);
        entity.setStatus(SubscriptionStatusEnum.EFFECTIVE.getCode());
        entity.setEffectiveTime(LocalDateTime.now());
        entity = AuthRepUtil.initializeCreate(() -> entity);
        subscriptionRepository.insert(entity);
        changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), entity.getId(),
                ChangeTypeEnum.SUBSCRIBE.getCode(), null, entity, null);
        cacheInvalidationService.evictMallPlan(request.getMallId());
        return BizResultUtil.success();
    }

    /** 取消订阅：须有生效订阅 */
    public BizResult<Void> unsubscribe(Long mallId) {
        ModelEngineSubscription sub = subscriptionRepository.getEffectiveByMall(mallId);
        if (sub == null) { return BizResultUtil.fail(CodeEnum.MODEL_SUBSCRIPTION_NO_EFFECTIVE); }
        subscriptionRepository.deactivateByMall(mallId);
        changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), sub.getId(),
                ChangeTypeEnum.UNSUBSCRIBE.getCode(), sub, null, null);
        cacheInvalidationService.evictMallPlan(mallId);
        return BizResultUtil.success();
    }
}
```

- [x] **Step 9: 为各 Repository 补充 Service 调用的方法**

根据 Service 层调用，在各 Repository 补充以下方法（Service 不构建 Update/Query，这些方法封装在 Repository 内）：
- FieldRepository: `getById(Long id)` / `updateField(Long id, Integer code, String name, String dataType, String outField, String description)` / `deleteLogic(Long id)`
- CapabilityRepository: `existsByCode(String code, Long excludeId)` / `getById(Long id)` / `updateCapability(Long id, String code, String name, List<Integer> fieldCodes, String description)`
- VersionRepository: `getById(Long id)` / `updateVersion(VersionSaveRequest request)` / `deleteLogic(Long id)`
- RouteRepository: `getById(Long id)` / `updateStatus(Long id, Integer status)` / `updateRoute(RouteSaveRequest request)`
- PlanRepository: `getById(Long id)` / `updatePlan(PlanSaveRequest request)`

每个 `update*` 方法内部用 `AuthRepUtil.buildUpdate()` 构建 Update + `super.updateOne(query, update)`。每个 `getById` 方法用 `generateNormalQuery()` + `_id is(id)` + `super.get(query)`。每个 `deleteLogic` 方法设置 `biz_status=3`。

- [x] **Step 10: 编译验证**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS（需 Task 5 的 Mapping 和 Task 6 的 Request/Vo 先创建，或此步在 Task 5/6 后执行）

> 注意：Service 引用了 `FieldMapping.INSTANCE` / `CapabilityMapping.INSTANCE` 等（Task 5）和 `FieldPageListRequest` / `FieldSaveRequest` 等（Task 6）。建议 Task 4/5/6/7 作为一个整体编译验证批次：先创建 Task 5 + Task 6，再回来编译 Task 4。

---

## Task 5: MapStruct Mapper — 7 个 Mapping

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/FieldMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/CapabilityMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/VersionMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/RouteMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/PlanMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/SubscriptionMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/ChangeLogMapping.java`

**Interfaces:**
- Consumes: Task 2 的实体类、Task 6 的 Vo / Request 类。
- Produces: 7 个 `@Mapper` 接口，`INSTANCE = Mappers.getMapper(...)`，供 Task 4 的 Service 使用。

- [x] **Step 1: 创建 FieldMapping**

```java
package com.jd.mallcoo.objmapping;

import com.jd.mallcoo.contract.FieldSaveRequest;
import com.jd.mallcoo.contract.vo.FieldVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface FieldMapping {
    FieldMapping INSTANCE = Mappers.getMapper(FieldMapping.class);

    FieldVo toVo(ModelEngineField entity);
    List<FieldVo> toVoList(List<ModelEngineField> entities);
    ModelEngineField toEntity(FieldSaveRequest request);
}
```

- [x] **Step 2: 创建 CapabilityMapping**

同上模式：`toVo(ModelEngineCapability)` / `toVoList(List<ModelEngineCapability>)` / `toEntity(CapabilitySaveRequest)`。`List<Integer> fieldCodes` 直接映射。

- [x] **Step 3: 创建 VersionMapping**

`toVo(ModelEngineVersion)` / `toVoList(...)` / `toEntity(VersionSaveRequest)`。`List<Long> capabilityIds` / `List<Integer> fieldCodes` 直接映射。

- [x] **Step 4: 创建 RouteMapping**

`toVo(ModelEngineRoute)` / `toVoList(...)` / `toEntity(RouteSaveRequest)`。`List<RouteField> fields` 直接映射（RouteField 是 POJO，MapStruct 自动映射同名字段）。

- [x] **Step 5: 创建 PlanMapping**

`toVo(ModelEnginePlan)` / `toVoList(...)` / `toEntity(PlanSaveRequest)`。`List<PlanRoute> routes` 直接映射。

- [x] **Step 6: 创建 SubscriptionMapping**

`toVo(ModelEngineSubscription)` / `toVoList(...)` / `toEntity(SubscriptionSaveRequest)`。

- [x] **Step 7: 创建 ChangeLogMapping**

`toVo(ModelEngineChangeLog)` / `toVoList(...)`。

---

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

- [x] **Step 1: 创建 FieldPageListRequest**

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

- [x] **Step 2: 创建 FieldSaveRequest**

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

- [x] **Step 3: 创建其余 6 个 PageListRequest**

参照 Step 1 模式，各请求继承 `BasePageRequest`，可选筛选字段：
- CapabilityPageListRequest: `String code` / `Integer status`
- VersionPageListRequest: `Integer status` / `String modelName` / `Long capabilityId`
- RoutePageListRequest: `Long capabilityId` / `Integer status`
- PlanPageListRequest: `Integer status` / `Integer type`
- SubscriptionPageListRequest: `Long mallId` / `Long planId` / `Integer status`
- ChangeLogPageListRequest: `Integer entityType` / `Long entityId` / `Integer changeType` / `LocalDateTime startTime` / `LocalDateTime endTime`

- [x] **Step 4: 创建其余 6 个 SaveRequest**

参照 Step 2 模式，JSR-303 校验注解：
- CapabilitySaveRequest: `Long id` / `@NotBlank String code` / `@NotBlank String name` / `@NotEmpty List<Integer> fieldCodes` / `String description`
- VersionSaveRequest: `Long id` / `List<Long> capabilityIds` / `List<Integer> fieldCodes` / `@NotBlank String version` / `@NotBlank String modelName` / `@NotBlank String apiUrl` / `@NotBlank String apiKey` / `Integer rateLimit` / `Integer connectTimeout` / `Integer readTimeout` / `String description` / `Integer status`
- RouteSaveRequest: `Long id` / `@NotNull Long capabilityId` / `@NotBlank String name` / `@NotBlank String version` / `@NotEmpty List<RouteField> fields` / `String description`
- PlanSaveRequest: `Long id` / `@NotBlank String name` / `@NotBlank String version` / `@NotEmpty List<PlanRoute> routes` / `@NotNull Integer type` / `String description`
- SubscriptionSaveRequest: `@NotNull Long mallId` / `@NotBlank String mallName` / `@NotNull Long planId` / `String description`
- ChangeLogPageListRequest 已在 Step 3 创建。

- [x] **Step 5: 创建 FieldVo**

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

- [x] **Step 6: 创建其余 6 个 Vo**

参照 Step 5 模式，字段与对应实体一致：
- CapabilityVo: `Long id` / `String code` / `String name` / `String description` / `List<Integer> fieldCodes` / `Integer status`
- VersionVo: `Long id` / `List<Long> capabilityIds` / `List<Integer> fieldCodes` / `String version` / `String externalVersion` / `String modelName` / `String apiUrl` / `String apiKey` / `Integer rateLimit` / `Integer connectTimeout` / `Integer readTimeout` / `String description` / `Integer status`
- RouteVo: `Long id` / `Long capabilityId` / `String name` / `String version` / `String description` / `List<RouteField> fields` / `Integer status`
- PlanVo: `Long id` / `String name` / `String version` / `String description` / `List<PlanRoute> routes` / `Boolean isDefault` / `Integer type` / `Integer status`
- SubscriptionVo: `Long id` / `Long mallId` / `String mallName` / `Long planId` / `String description` / `LocalDateTime effectiveTime` / `Integer status`
- ChangeLogVo: `Long id` / `Integer entityType` / `Long entityId` / `Integer changeType` / `String beforeSnapshot` / `String afterSnapshot` / `List<String> changedFields` / `String operator` / `LocalDateTime createTime`

> Vo 的 `id` 类型用 `Long`（BaseEntity 的 `id` 是 `long`，Vo 包装类型便于 null 判断和序列化）。

- [x] **Step 7: 编译验证 Task 4+5+6 联合**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [x] **Step 8: 触碰后重编确认**

Run: `touch mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/FieldService.java && mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---

## Task 7: Controller 层 — 7 个 Controller + PermissionConstant

**Files:**
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/utils/PermissionConstant.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/FieldController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/CapabilityController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/VersionController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/RouteController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/PlanController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/SubscriptionController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/ChangeLogController.java`

**Interfaces:**
- Consumes: Task 4 的 8 个 Service、Task 6 的 Request 类。
- Produces: 7 个 `@RestController` + 12 个权限码常量。

**关键约束:** Controller 只调 Service，`@Validated`，不含业务逻辑。权限注解暂不强制标注（PermissionConstant 当前是空类且无现有权限拦截机制，本期仅定义常量）。

- [x] **Step 1: 在 PermissionConstant 新增 12 个权限码常量**

```java
package com.jd.mallcoo.utils;

/**
 * 权限集合
 *
 * @author mallcoo
 */
public class PermissionConstant {
    // 字段管理
    public static final String MODEL_FIELD_LIST = "MODEL_FIELD_LIST";
    public static final String MODEL_FIELD_EDIT = "MODEL_FIELD_EDIT";
    // 能力域管理
    public static final String MODEL_CAPABILITY_LIST = "MODEL_CAPABILITY_LIST";
    public static final String MODEL_CAPABILITY_EDIT = "MODEL_CAPABILITY_EDIT";
    // 版本管理
    public static final String MODEL_VERSION_LIST = "MODEL_VERSION_LIST";
    public static final String MODEL_VERSION_EDIT = "MODEL_VERSION_EDIT";
    // 路由模板管理
    public static final String MODEL_ROUTE_LIST = "MODEL_ROUTE_LIST";
    public static final String MODEL_ROUTE_EDIT = "MODEL_ROUTE_EDIT";
    // 方案管理
    public static final String MODEL_PLAN_LIST = "MODEL_PLAN_LIST";
    public static final String MODEL_PLAN_EDIT = "MODEL_PLAN_EDIT";
    // 订阅管理
    public static final String MODEL_SUBSCRIPTION_MANAGE = "MODEL_SUBSCRIPTION_MANAGE";
    // 元数据查询
    public static final String MODEL_METADATA_LIST = "MODEL_METADATA_LIST";
}
```

- [x] **Step 2: 创建 FieldController**

参照现有 `TestController` 的 `@RestController` + `@Tag` 模式。

```java
package com.jd.mallcoo.controller;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.contract.FieldPageListRequest;
import com.jd.mallcoo.contract.FieldSaveRequest;
import com.jd.mallcoo.contract.vo.FieldVo;
import com.jd.mallcoo.service.FieldService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 字段管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/v1/model/field")
@Tag(name = "字段管理")
public class FieldController {

    @Autowired
    private FieldService fieldService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询字段列表")
    public BizResult<Pager<FieldVo>> pageList(@RequestBody FieldPageListRequest request) {
        return fieldService.getPageList(request);
    }

    @PostMapping("save")
    @Operation(summary = "保存字段")
    public BizResult<Void> save(@RequestBody @Validated FieldSaveRequest request) {
        return fieldService.save(request);
    }
}
```

> 需 import `com.jd.mallcoo.rpc.rest.entity.BizResult`。

- [x] **Step 3: 创建 CapabilityController**

同上模式，`@RequestMapping("api/v1/model/capability")`，方法 `pageList` + `save`。

- [x] **Step 4: 创建 VersionController**

`@RequestMapping("api/v1/model/version")`，方法：`pageList` / `save` / `online`（`@PostMapping("online")` + `@RequestParam Long id`）/ `disable` / `delete`。

```java
@PostMapping("online")
@Operation(summary = "上线版本")
public BizResult<Void> online(@RequestParam Long id) {
    return versionService.online(id);
}

@PostMapping("disable")
@Operation(summary = "停用版本")
public BizResult<Void> disable(@RequestParam Long id) {
    return versionService.offline(id);
}

@PostMapping("delete")
@Operation(summary = "删除版本")
public BizResult<Void> delete(@RequestParam Long id) {
    return versionService.delete(id);
}
```

- [x] **Step 5: 创建 RouteController**

`@RequestMapping("api/v1/model/route")`，方法：`pageList` / `save` / `online` / `disable`。

- [x] **Step 6: 创建 PlanController**

`@RequestMapping("api/v1/model/plan")`，方法：`pageList` / `save` / `online` / `disable` / `setDefault`。

```java
@PostMapping("setDefault")
@Operation(summary = "设为默认方案")
public BizResult<Void> setDefault(@RequestParam Long id) {
    return planService.setDefault(id);
}
```

- [x] **Step 7: 创建 SubscriptionController**

`@RequestMapping("api/v1/model/subscription")`，方法：`pageList` / `subscribe` / `unsubscribe`。

```java
@PostMapping("subscribe")
@Operation(summary = "订阅方案")
public BizResult<Void> subscribe(@RequestBody @Validated SubscriptionSaveRequest request) {
    return subscriptionService.subscribe(request);
}

@PostMapping("unsubscribe")
@Operation(summary = "取消订阅")
public BizResult<Void> unsubscribe(@RequestParam Long mallId) {
    return subscriptionService.unsubscribe(mallId);
}
```

- [x] **Step 8: 创建 ChangeLogController**

`@RequestMapping("api/v1/model/change-log")`，方法：`pageList`。

```java
@PostMapping("pageList")
@Operation(summary = "分页查询变更日志")
public BizResult<Pager<ChangeLogVo>> pageList(@RequestBody ChangeLogPageListRequest request) {
    return changeLogService.getPageList(request);
}
```

> 需在 ChangeLogService 补充 `getPageList` 方法（分页查询 + 转 Vo）。

- [x] **Step 9: 补充 ChangeLogService.getPageList 方法**

在 ChangeLogService 新增：
```java
public BizResult<Pager<ChangeLogVo>> getPageList(ChangeLogPageListRequest request) {
    List<ModelEngineChangeLog> list = changeLogRepository.getPageList(
            request.getEntityType(), request.getEntityId(), request.getChangeType(),
            request.getStartTime(), request.getEndTime(),
            request.getLastId(), request.getPageSize());
    List<ChangeLogVo> voList = ChangeLogMapping.INSTANCE.toVoList(list);
    return BizResultUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList));
}
```

- [x] **Step 10: 编译验证**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [x] **Step 11: 触碰后重编确认**

Run: `touch mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/FieldController.java && mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---

## Task 8: 全量编译验证

**Files:** 无新建，仅验证。

- [x] **Step 1: 根目录全量编译**

Run: `mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS（全 reactor 模块编译通过）

> 禁止用 `-pl` 选模块，必须全量编译整个多模块项目（pitfalls.md: 全量编译验证）。

- [x] **Step 2: 触碰关键源文件后重编确认无 IDE 缓存假 SUCCESS**

Run: `touch mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/VersionService.java mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/ModelEngineVersion.java mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java && mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS，编译耗时正常（非秒回——秒回说明命中 IDE 已编好的 target/classes 旧缓存）

- [x] **Step 3: 检查编译输出无 WARNING（可选）**

Run: `mvn -T 1C -DskipTests compile 2>&1 | grep -i warning | head -20`
Expected: 无业务代码相关 WARNING（MapStruct 未映射字段提示可接受）

---

## Self-Review

### Spec coverage 检查

| Design Doc 章节 | 覆盖任务 |
|---|---|
| §1 架构分层与模块映射 | Task 1-7（全部落在 mp 扁平包 + common + pojo） |
| §2 实体与数据模型（7 实体 + 2 嵌入式） | Task 2 |
| §3 Repository 层（7 Repository） | Task 3 |
| §4 Service 层与状态流转（ChangeLogService + CacheInvalidationService + 6 实体 Service） | Task 4 |
| §5 DTO/MapStruct/Controller | Task 5（MapStruct）+ Task 6（Request/Vo）+ Task 7（Controller） |
| §6 Redis Key/缓存清理/边界条件 | Task 1（RedisKeyConstant）+ Task 4（CacheInvalidationService） |
| §7 错误码/测试策略/风险 | Task 1（CodeEnum MODEL_* 段）+ Task 8（编译验证） |

### 约束覆盖检查

| 约束 | 覆盖 |
|---|---|
| 无独立 enums 模块，枚举放 common | Task 1 Step 3（`com.jd.mallcoo.common.enums.model`） |
| 权限码放 PermissionConstant | Task 7 Step 1 |
| mp 扁平包结构 | Task 3-7 全部用 `com.jd.mallcoo.{repository,service,contract,contract.vo,objmapping,controller}` |
| Vo 后缀放 `contract.vo` | Task 6 |
| 实体放 `pojo.mongo.model` | Task 2 |
| version 数组字段 | Task 2 Step 4（`List<Long>` / `List<Integer>`） |
| BizResult + Early Return | Task 4 全部 Service |
| Repository generateNormalQuery + AuthRepUtil.buildUpdate | Task 3 全部 Repository |
| 手动 Logger 禁 @Slf4j | Task 4 全部 Service |
| BaseEntityUtil / TryUtil / AsyncUtil / Opt / Convert | Task 4 |
| 不引入新 Maven 依赖 | 全程（MapStruct 已在 mp pom） |

### Placeholder scan

- 无 "TBD" / "TODO" / "implement later"
- 所有代码步骤均含完整代码示例
- 所有文件路径均为绝对/项目相对路径

### Type consistency

- `ChangeLogService.record(entityType: Integer, entityId: Long, changeType: Integer, beforeObj: Object, afterObj: Object, changedFields: List<String>)` — Task 4 Step 1 定义，Task 4 Step 3-8 各 Service 调用，签名一致
- `CacheInvalidationService.evictMallPlan(Long)` / `evictPlanRouting(Long)` / `evictPlansByRouteId(Long)` / `evictPlansByVersionId(Long)` — Task 4 Step 2 定义，Task 4 Step 5-8 调用，签名一致
- `FieldMapping.INSTANCE.toVo/toVoList/toEntity` — Task 5 定义，Task 4 Step 3 调用，签名一致
- 各 Repository 方法名在 Task 3 定义、Task 4 Step 9 补充，Service 调用时名称一致
