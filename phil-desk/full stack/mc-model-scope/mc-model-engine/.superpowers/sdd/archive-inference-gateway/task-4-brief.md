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

- [ ] **Step 1: 创建 ChangeLogService**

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

- [ ] **Step 2: 创建 CacheInvalidationService**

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

- [ ] **Step 3: 创建 FieldService**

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
        // 简单分页：不查总数（lastId 分页模式），totalCount 设为 voList.size()
        Pager<FieldVo> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList);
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

- [ ] **Step 4: 创建 CapabilityService**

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

- [ ] **Step 5: 创建 VersionService**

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

- [ ] **Step 6: 创建 RouteService**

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

- [ ] **Step 7: 创建 PlanService**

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

- [ ] **Step 8: 创建 SubscriptionService**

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

- [ ] **Step 9: 为各 Repository 补充 Service 调用的方法**

根据 Service 层调用，在各 Repository 补充以下方法（Service 不构建 Update/Query，这些方法封装在 Repository 内）：
- FieldRepository: `getById(Long id)` / `updateField(Long id, Integer code, String name, String dataType, String outField, String description)` / `deleteLogic(Long id)`
- CapabilityRepository: `existsByCode(String code, Long excludeId)` / `getById(Long id)` / `updateCapability(Long id, String code, String name, List<Integer> fieldCodes, String description)`
- VersionRepository: `getById(Long id)` / `updateVersion(VersionSaveRequest request)` / `deleteLogic(Long id)`
- RouteRepository: `getById(Long id)` / `updateStatus(Long id, Integer status)` / `updateRoute(RouteSaveRequest request)`
- PlanRepository: `getById(Long id)` / `updatePlan(PlanSaveRequest request)`

每个 `update*` 方法内部用 `AuthRepUtil.buildUpdate()` 构建 Update + `super.updateOne(query, update)`。每个 `getById` 方法用 `generateNormalQuery()` + `_id is(id)` + `super.get(query)`。每个 `deleteLogic` 方法设置 `biz_status=3`。

- [ ] **Step 10: 编译验证**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS（需 Task 5 的 Mapping 和 Task 6 的 Request/Vo 先创建，或此步在 Task 5/6 后执行）

> 注意：Service 引用了 `FieldMapping.INSTANCE` / `CapabilityMapping.INSTANCE` 等（Task 5）和 `FieldPageListRequest` / `FieldSaveRequest` 等（Task 6）。建议 Task 4/5/6/7 作为一个整体编译验证批次：先创建 Task 5 + Task 6，再回来编译 Task 4。

---
