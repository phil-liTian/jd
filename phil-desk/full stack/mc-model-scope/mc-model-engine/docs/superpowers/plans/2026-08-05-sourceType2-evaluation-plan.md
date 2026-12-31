# InferenceService 兼容 sourceType=2（评估场景）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task.

**Goal:** `InferenceService.infer` 方法支持 `sourceType=2`（评估场景），直接根据 `modelVersionId` 跳过路由解析链路，构造最小 PlanRouting 走完整流程。

**Architecture:** `infer` 方法内按 `sourceType` 分支，评估走 `buildSingleVersionPlanRouting` → 复用后续调用链。

**Tech Stack:** Java 21, Spring Boot, MongoDB, Redis, MapStruct

## 全局约束

- Service 层返回原始对象，失败抛 `BizException`
- Controller 层只 `BizResultUtil.success()` 包裹
- `biz_status` 过滤软删记录
- 项目各模块约定见 `directory-structure.md`

---

### Task 1: InferenceService 新增评估分支 + 构造方法

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/InferenceService.java`

**Interfaces:**
- Produces: `buildSingleVersionPlanRouting(ModelEngineVersion version, Long capabilityId)` — 返回 `PlanRouting` 对象

- [ ] **Step 1: infer 方法内按 sourceType 分支**

```diff
  public InferenceResponse infer(String capabilityCode, InferenceRequest request) {
      // ... 1-3 校验/幂等不变 ...
-     // 4. mallId → planId（Redis mall_plan + 订阅回源 + 默认兜底）
-     var planId = routeResolutionService.resolvePlanId(request.getMallId());
-     // 5. planId → 全量路由（Redis plan_routing + 回源组装）
-     var planRouting = planRoutingCacheService.resolvePlanRouting(planId);
-     // 6. 按能力域过滤
-     planRouting = planRoutingCacheService.filterByCapability(planRouting, capabilityId);
+     // --- 4-6. 根据 sourceType 分流路由解析 ---
+     PlanRouting planRouting;
+     if (BaseNumberUtil.eq(request.getSourceType(), 2)) {
+         // sourceType=2：评估场景直接按 version 构造路由
+         ModelEngineVersion version = versionRepository.getById(request.getModelVersionId());
+         if (version == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
+         planRouting = buildSingleVersionPlanRouting(version, capabilityId);
+     } else {
+         // sourceType=1：走现有路由解析链
+         var planId = routeResolutionService.resolvePlanId(request.getMallId());
+         planRouting = planRoutingCacheService.resolvePlanRouting(planId);
+         planRouting = planRoutingCacheService.filterByCapability(planRouting, capabilityId);
+     }
      // ... 7-12 后续流程不变 ...
  }
```

- [ ] **Step 2: 新增 buildSingleVersionPlanRouting 方法**

```java
/**
 * 构造单版本路由（评估场景用，跳过路由解析链）。
 * planId=0 / routeId=0 表示无关联方案/路由。
 */
private PlanRouting buildSingleVersionPlanRouting(ModelEngineVersion version, Long capabilityId) {
    PlanRouting routing = new PlanRouting();
    routing.setPlanId(0L);
    routing.setPlanVersion(null);

    RoutingDomain domain = new RoutingDomain();
    domain.setCapabilityId(capabilityId);
    domain.setRouteId(0L);
    domain.setRouteVersion(null);

    RoutingField field = new RoutingField();
    field.setFieldCode(0);
    field.setModelVersionId(version.getId());
    field.setModelVersion(version.getVersion());
    field.setApiUrl(version.getApiUrl());
    field.setApiKey(version.getApiKey());
    field.setConnectTimeout(version.getConnectTimeout());
    field.setReadTimeout(version.getReadTimeout());
    field.setRateLimit(version.getRateLimit());
    field.setOutField("result");
    domain.setFields(List.of(field));

    routing.setDomains(List.of(domain));
    return routing;
}
```

- [ ] **Step 3: 新增 import**

```diff
+ import com.jd.mallcoo.common.utils.BaseNumberUtil;
+ import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
+ import com.jd.mallcoo.service.repository.ModelEngineVersionRepository;
+ import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
+ import com.jd.mallcoo.service.service.inference.router.RoutingField;
```

- [ ] **Step 4: 新增 ModelEngineVersionRepository 注入**

```diff
  @Autowired
  private PlanRoutingCacheService planRoutingCacheService;
+ @Autowired
+ private ModelEngineVersionRepository versionRepository;
```

- [ ] **Step 5: 编译验证**

```bash
mvn -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS