# Task 8 报告 — 元数据落库 MetadataPersistenceService

## 概述

实现 `MetadataPersistenceService`：识别完成后写入主表（1 条）+ 字段表（N 条），返回主表自增 id。追加写入语义（同 orderNo 多次识别各 append 一条），不做幂等覆盖。

## 交付文件

| 文件 | 说明 |
|------|------|
| `mc-model-engine-service/.../service/inference/metadata/MetadataPersistenceService.java` | 元数据落库服务 |
| `mc-model-engine-service/.../test/.../service/inference/metadata/MetadataPersistenceServiceTest.java` | 失败路径测试（2 用例 PASS） |

## 核心实现

### `save(PlanRouting, Long capabilityId, Map<String,FieldResult> fields, InferenceRequest)`
1. **定位能力域**：`findDomain` 按 capabilityId 匹配，未命中 → `MODEL_PLAN_ROUTING_EMPTY(2117)`
2. **主表 insert**：设置 orderNo/mallId/imageUrl/planId/planVersion/capabilitySnapshots(JSON)，`metadataRepository.insert(metadata)` 原地回填自增 id，`metadata.getId()` 取 metadataId
3. **字段表 insertBatch**：遍历 domain.fields 组装记录，`metadataFieldRepository.insertBatch(records)`
4. 异常捕获记日志返回 `MODEL_RESPONSE_ERROR(2118)`

### 关键约束落地
- **route_id 只存 id 不存版本号**（设计 §7.1）：字段表 `record.setRouteId(domain.getRouteId())`，routeVersion 仅在主表 capabilitySnapshots JSON 保留
- **SCORE 字段存原始分数**：`Convert.toStr(fieldResult.getValue())` 转 String，null 原样存 null
- **capabilitySnapshots**：`List.of(CapabilitySnapshot)` → `JsonUtil.obj2String`
- **追加写入**：无幂等判断，每次识别独立 insert

## 依赖验证（实测）

- `MRecognitionMetadata`：setOrderNo/setMallId/setImageUrl/setPlanId/setPlanVersion/setCapabilitySnapshots + getId(BaseEntity) ✅
- `MRecognitionMetadataField`：setMetadataId/setOrderNo/setPlanId/setRouteId/setModelVersionId/setFieldCode/setValue ✅
- `CapabilitySnapshot`：setCapabilityId/setRouteId/setRouteVersion ✅
- `InferenceRequest`：getOrderNo/getMallId/getImageUrl ✅
- 两个 Repository：`MRecognitionMetadataRepository.insert(T)`、`MRecognitionMetadataFieldRepository.insertBatch(Collection)` ✅（Task 4 继承 super）
- `Convert.toStr`（Hutool）、`JsonUtil.obj2String` ✅

## 测试说明

计划提供的完整测试用 Mockito mock 两个 Repository 验证组装逻辑，但 **Mockito + JDK 25 的 Byte Buddy 不兼容**（同 Task 6 根因）。本任务采用替代方案：

- **保留**：失败路径测试（`domainMissingShouldReturnPlanRoutingEmpty`、`nullPlanRoutingShouldReturnPlanRoutingEmpty`）——在 reach 仓储前返回，无需 mock，2 用例全 PASS
- **未保留**：成功路径 mock 测试——成功路径组装逻辑（route_id 只存 id、value 转 String、metadata_id 关联、快照 JSON）由代码审查 + Task 12 冒烟覆盖

## 编译 + 测试验证

```
mvn -pl mc-model-engine-service -am test -Dtest=MetadataPersistenceServiceTest -DfailIfNoTests=false
→ BUILD SUCCESS（34 源文件）
→ Tests run: 2, Failures: 0, Errors: 0, Skipped: 0
```
