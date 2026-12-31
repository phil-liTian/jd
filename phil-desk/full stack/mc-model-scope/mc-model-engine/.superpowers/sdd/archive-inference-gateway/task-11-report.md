# Task 11 报告 — 识别主流程 InferenceService + Controller

## 概述

实现识别主流程编排 `InferenceService`（9 步管线）+ `InferenceController`（6 个能力域接口），串联 Task 5-10 全部组件。

## 交付文件

| 文件 | 说明 |
|------|------|
| `mc-model-engine-service/.../service/inference/InferenceService.java` | 主流程编排服务 |
| `mc-model-engine-service/.../controller/InferenceController.java` | 6 接口 Controller |

## 主流程（`infer(capabilityCode, request)`）

1. **输入校验** → `validationService.validate` 失败即返回 BAD_REQUEST
2. **capabilityId 解析** → `capabilityIdResolver.resolveId`（Redis 5min 缓存）
3. `[rate-limit] 幂等接入点`（注释占位，本期无实现）
4. **resolvePlanId** → `routeResolutionService.resolvePlanId(mallId)`
5. **resolvePlanRouting** → `planRoutingCacheService.resolvePlanRouting(planId)`
6. **filterByCapability** → 按能力域过滤路由
7. `[rate-limit] 限流接入点`（注释占位）
8. **invoke** → `modelInvokerService.invoke`（同版本字段合并调用）
9. **parse** → `responseParserService.parse`（按 out_field 提取）
10. **metadata save** → `metadataPersistenceService.save`（主表+字段表）
11. **组装返回** → `BizResultUtil.success(response)`

任一步骤失败立即 return 错误码（不继续）；parse 失败不落库；metadata save 失败返回错误码不静默丢弃。

## 与计划代码的关键修正

**泛型类型不匹配修正**（计划代码无法编译）：

计划代码 `return valid;`（`BizResult<Void>`）等语句无法作为 `BizResult<InferenceResponse>` 返回。Java 泛型不支持 `BizResult<Void>` → `BizResult<InferenceResponse>` 协变。新增私有辅助方法：

```java
private static BizResult<InferenceResponse> propagateFail(BizResult<?> fail) {
    return BizResultUtil.fail(fail.getBizCode(), fail.getMsg());
}
```

将所有跨类型失败返回（Void/Long/PlanRouting/Map）统一通过 `propagateFail` 转换，携带原 bizCode + msg。`parseResult` 本身为 `BizResult<InferenceResponse>` 直接返回。

## Controller（6 接口）

`@RestController @RequestMapping("api/v1/inference")`，6 个 `@PostMapping`：
- `/receipt` → ABILITY_CODE_RECEIPT
- `/category` → ABILITY_CODE_CATEGORY
- `/check` → ABILITY_CODE_CHECK
- `/scanner` → ABILITY_CODE_SCANNER
- `/similarity` → ABILITY_CODE_SIMILARITY
- `/embedding` → ABILITY_CODE_EMBEDDING

Controller 只透传 `inferenceService.infer`，不处理业务逻辑。`@Valid`（jakarta.validation）触发 Bean 校验。

## 依赖验证（实测）

- `RouteResolutionService.resolvePlanId(Long)→BizResult<Long>` ✅（Task 5）
- `PlanRoutingCacheService.resolvePlanRouting(Long)→BizResult<PlanRouting>` + `filterByCapability(PlanRouting,Long)→BizResult<PlanRouting>` ✅（Task 5）
- 其余 Task 6-10 服务签名全部匹配 ✅
- `spring-boot-starter-validation`（jakarta.validation.Valid）✅
- `spring-boot-starter-web`（@RestController/@PostMapping）✅
- `BizResult.getBizCode()`(int) / `getMsg()`(String) / `getData()`(T) ✅（javap 实测）

## 编译验证

```
mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile
→ BUILD SUCCESS（38 源文件，"Changes detected" 非缓存）
```

## 关键设计决策落地

- ✅ 主流程 9 步顺序（设计 §3 数据流）
- ✅ 预留 rate-limit 接入点（注释占位，不实现）
- ✅ parse 失败不落库（防脏元数据）
- ✅ metadata save 失败返回错误码（不静默丢弃）
- ✅ Controller 只透传、code 常量硬编码
