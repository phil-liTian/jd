# 02 — 单版本全成功端到端 + 路由失败硬错误边界

**What to build:** 打通 fail-soft 地基的端到端垂直切片——在单版本、全部字段成功的场景下，识别主流程从调用到落库全程携带 `status=SUCCESS`，并明确路由解析失败作为"未进识别流程"的硬错误抛 `BizException`（不进 fail-soft）。

改造调用层（单版本场景）、解析层（逐字段赋 `SUCCESS`）、聚合逻辑（全成功→`SUCCESS`）、元数据落库（主表+字段表写 `status=1`）、`InferenceService` 编排。路由解析失败（方案缺失/能力域无路由/字段无版本映射/版本未上线）走 `BizException`（`MODEL_PLAN_ROUTING_EMPTY` 等），由 `GlobalExceptionHandler` 转 `BizResult.fail`——与 fail-soft（已进执行层、版本调用失败）语义边界明确（决策 #17）。

> 本切片不含幂等逻辑（05 承接）与多版本并发（03 承接），聚焦"单版本全成功 + 路由硬错误"最窄完整路径。

**Blocked by:** 01（契约与实体字段需先就位）

**Status:** ready-for-agent

- [ ] `ModelInvokerService` 单版本调用返回结构改造为可承载成败信号（为 03 并发预留，但本切片单版本即可）
- [ ] `ResponseParserService` 版本成功+out_field 存在 → 字段 `status=SUCCESS`；版本成功+out_field 缺失 → `SUCCESS`+value=null
- [ ] 整笔聚合：全字段 `status=SUCCESS` → `InferenceResponse.status=SUCCESS`
- [ ] `MetadataPersistenceService` 主表写 `status=1`、字段表写 `status=1`
- [ ] `InferenceService` 编排接入新调用/解析/聚合/落库
- [ ] 路由解析失败抛 `BizException`（方案/能力域/版本缺失场景），Controller 经 `GlobalExceptionHandler` 转 `BizResult.fail`
- [ ] 单版本全成功端到端 → `InferenceResponse.status=1`，字段全 `status=1`，元数据主表 `status=1`
- [ ] 路由缺失场景 → `BizResult.fail`（非 200 体内 fail，不进 fail-soft）
- [ ] `InferenceServiceTest`（新增最高编排缝）覆盖成功路径 + 路由硬错误边界
- [ ] 根目录 `mvn -T 1C -DskipTests compile` 通过
