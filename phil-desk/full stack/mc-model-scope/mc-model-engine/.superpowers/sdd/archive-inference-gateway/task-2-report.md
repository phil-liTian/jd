# Task 2 报告 — 识别记录实体定义（POJO）

## 概述

在 pojo 模块定义 3 个识别记录实体，供 Task 4 仓储层与 Task 7/8 服务层使用。

## 交付文件

| 文件 | 说明 |
|------|------|
| `mc-model-engine-pojo/.../mongo/model/CapabilitySnapshot.java` | 能力域快照子文档（普通类，JSON 序列化） |
| `mc-model-engine-pojo/.../mongo/model/MRecognitionMetadata.java` | 识别记录主表实体 |
| `mc-model-engine-pojo/.../mongo/model/MRecognitionMetadataField.java` | 识别记录字段表实体 |

## 实现要点

### CapabilitySnapshot（普通类，非 MongoDB 文档）
- 3 字段：`capabilityId`(Long) / `routeId`(Long) / `routeVersion`(String)
- 无 `@Field` 注解（仅用于 `capability_snapshots` JSON 序列化子文档）
- 不继承 BaseEntity（非独立文档）

### MRecognitionMetadata（主表，继承 BaseEntity）
- `@Document(collection = "m_recognition_metadata")`
- 6 字段 + `@Field` 映射：`order_no` / `mall_id` / `image_url` / `plan_id` / `plan_version` / `capability_snapshots`(JSON 串)
- 继承 BaseEntity（id @AutoIncKey + createTime/updateTime 默认填充 + bizStatus 默认 NORMAL）

### MRecognitionMetadataField（字段表，继承 BaseEntity）
- `@Document(collection = "m_recognition_metadata_field")`
- 7 字段 + `@Field` 映射：`metadata_id` / `order_no`(冗余) / `plan_id` / `route_id`(只存 id) / `model_version_id` / `field_code`(Integer) / `value`(String，核查字段存原始分数)
- 继承 BaseEntity

## 与计划代码的一致性

3 个文件与计划 Task 2 Step 1-3 代码**逐字一致**（已 Read 核对），无适配修正。

## 设计决策落地

- ✅ `route_id` 只存 id 不存版本号（routeVersion 进主表 capabilitySnapshots 快照 JSON）
- ✅ `value` 为 String，核查字段用 Convert.toStr 存原始分数（Task 8 落库）
- ✅ `capability_snapshots` 存 JSON 串（List<CapabilitySnapshot> 序列化）
- ✅ `order_no` 字段表冗余（便于按订单反查字段）

## 编译验证

```
mvn -pl mc-model-engine-pojo -am -T 1C -DskipTests compile
→ BUILD SUCCESS
```

pojo 模块 Java 11 语法（计划约束），3 个新文件均符合。

## 依赖验证

- `com.jd.mallcoo.pojo.mongo.base.BaseEntity` ✅（已有，id @AutoIncKey + 时间戳填充 + bizStatus）
- `@Document` / `@Field` 来自 spring-data-mongodb ✅（pojo 模块已有依赖）
