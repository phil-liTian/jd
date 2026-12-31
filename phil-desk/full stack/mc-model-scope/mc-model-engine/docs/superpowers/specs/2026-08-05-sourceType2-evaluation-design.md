# 支持 sourceType=2（评估场景）直接指定 modelVersionId 调用

## 背景

评估场景的数据库直接指定版本 ID 识别数据，无需走 `mallId → planId → PlanRouting` 的订阅/路由解析链路。`InferenceRequest` 已存在 `sourceType=2` 和 `modelVersionId` 字段，但 `infer` 方法未做兼容分流。

## 设计

### 核心思路

`InferenceService.infer` 中，根据 `sourceType` 分流路由解析阶段：

| sourceType | 路由解析 | 后续流程 |
|-----------|---------|---------|
| 1 (photobonus) | 现有链路：`resolvePlanId → resolvePlanRouting → filterByCapability` | 复用 |
| 2 (评估) | `versionRepository.getById(modelVersionId)` → `buildSingleVersionPlanRouting` | 复用 |

后续 7 个步骤（幂等前置检查、模型调用、响应解析、状态聚合、元数据落库、幂等完成、组装返回）完全复用，`ModelInvokerService` / `ResponseParserService` / `MetadataPersistenceService` 均无需改动。

### 评估场景 PlanRouting 构造

构造一个"一域一字段"的最小 `PlanRouting` 结构：

| 字段 | 值 | 说明 |
|------|-----|------|
| `planId` | `0L` | 无关联方案 |
| `planVersion` | `null` | 无方案版本 |
| `domain.capabilityId` | 从 `capabilityCode` 解析的 ID | 策略选择需要 |
| `domain.routeId` | `0L` | 无关联路由 |
| `domain.routeVersion` | `null` | 无路由版本 |
| `field.modelVersionId` | `request.modelVersionId` | 直接指定 |
| `field.outField` | `"result"` | 默认输出字段名 |
| `field.apiUrl`/`apiKey`/超时/限流 | 从 `ModelEngineVersion` 实体取值 | 复用 |

### 校验与限流

评估场景**需校验版本上线状态**，也**走限流队列**——这些由 `ModelInvokerService.invoke` 内的 `getOnlineByIds` + `modelVersionRateLimiter.acquire` 天然覆盖，无需额外逻辑。

### 元数据落库

`MetadataPersistenceService.save` 的 planId=0、routeId=0 可清晰区分两条接入路径，不产生歧义。

## 改动点

### `InferenceService.java`

- `infer` 方法内路由解析阶段按 `sourceType` 分支
- 新增 `buildSingleVersionPlanRouting(ModelEngineVersion, Long)` 私有方法

### 无需改动

- `InferenceRequest.java`（字段已存在）
- `ModelInvokerService.java`（PlanRouting 结构兼容）
- `ResponseParserService.java`（仅遍历 fields）
- `MetadataPersistenceService.java`（planId/routeId = 0 有语义）
- `idempotentService`（orderNo 不变）
- 策略/限流/幂等均复用