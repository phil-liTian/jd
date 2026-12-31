# config-master-data 后端代码审查报告

## 审查范围
- **Base:** 2bdd8f5 (change 开始前)
- **Head:** 当前工作树
- **文件数:** 69 文件，4746 行新增
- **模块:** mc-model-engine-common / mc-model-engine-pojo / mc-model-engine-mp

---

## Strengths

1. **分层架构清晰**: Controller -> Service -> Repository -> POJO，职责边界严格分离，Controller 只透传 Service 结果，Service 不直接操作 DB。
2. **16 项强制规约全部通过自动化检查**:
   - Service 层零 Update/Query 泄漏
   - 所有 Repository 查询以 `generateNormalQuery()` 为起点
   - 枚举值全部 `.getCode()` 传递，无枚举对象传入 Criteria
   - 零 `upsert()`、`insertAll()`、`@Slf4j`、DTO `@Field`、POJO `is` 前缀、Long `.equals()` 问题
   - 手动 Logger 声明规范，`logger` 变量名正确
3. **状态机实现正确**:
   - Version/Route/Plan online 均允许 DRAFT/OFFLINE -> ONLINE
   - offline 仅 ONLINE -> OFFLINE
   - delete 禁 ONLINE（Version 已落实）
   - Route online 含每能力域唯一上线约束
   - Plan setDefault 禁 TEST 类型且要求 ONLINE 状态
4. **跨实体校验到位**:
   - Route.save: version 须 ONLINE + fieldCode 须属 capability 域
   - Plan.save: route 须存在 + 同 plan 内 capabilityId 唯一
   - Subscription.subscribe: plan 须 ONLINE
5. **变更日志完善**:
   - `ChangeLogService.record` 异步 (`AsyncUtil.run` + `TryUtil.runQuietly`)
   - operator 回退 "system" 已落实 (`Opt.ofNullable(...).map(...).orElse("system")`)
   - after 快照已修复 setId（Task 4 review 问题已确认修复）
6. **缓存清理规范**: `CacheInvalidationService` 4 个 evict 方法全部 `TryUtil.runQuietly` 包裹。
7. **Redis Key 命名合规**: 使用 `MODEL_KEY_PREFIX` 常量体系 + `Convert.toStr()` 构建动态 key。
8. **AuthRepUtil.buildUpdate()** 在所有 mp-core Repository 中正确使用，自动填充审计字段。
9. **MapStruct 用于全部 DTO 映射**，无手写 getter/setter 转换。
10. **CodeEnum 新增错误码**落在业务码段 [2101, 2115]，命名规范，无硬编码数字。

---

## Issues

### Critical (Must Fix)

#### 1. Plan.setDefault 并发竞态 — 可能产生多默认方案
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/PlanService.java:146-147`

```java
planRepository.clearOldDefault(id);   // updateOne: 清旧默认
planRepository.updateDefault(id, true); // updateOne: 设新默认
```

**问题**: 两个独立的 `updateOne` 调用非原子。并发场景下，两个线程同时调用 `setDefault(planA)` 和 `setDefault(planB)`，时序交错可能导致 planA 和 planB 同时为 `is_default=true`。

**为什么重要**: 默认方案要求全局唯一（FORMAL 类型下）。多默认会导致查询 `getDefaultPlan()` 只返回一条（`super.get` 取第一条），语义混乱且可能读取到非预期的默认方案。

**如何修**: 使用 MongoDB `findOneAndUpdate` 原子操作，或在 `clearOldDefault` + `updateDefault` 之间加分布式锁。最简单的方案：在 `PlanRepository` 中提供一个原子方法：
```java
public void setDefaultAtomically(Long id) {
    // 1. 原子清旧默认
    Query clearQuery = generateNormalQuery();
    clearQuery.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
    clearQuery.addCriteria(Criteria.where("is_default").is(true));
    clearQuery.addCriteria(Criteria.where("_id").ne(id));
    Update clearUpdate = AuthRepUtil.buildUpdate();
    clearUpdate.set("is_default", false);
    super.updateOne(clearQuery, clearUpdate);

    // 2. 设新默认
    Query setQuery = generateNormalQuery();
    setQuery.addCriteria(Criteria.where("_id").is(id));
    Update setUpdate = AuthRepUtil.buildUpdate();
    setUpdate.set("is_default", true);
    super.updateOne(setQuery, setUpdate);
}
```
实际上这两步仍非原子。推荐用 MongoDB 事务（`MongoTemplate` 的 `SessionCallback`）包裹，或接受业务层面通过乐观锁/唯一索引兜底。更务实的方案：在 `model_engine_plan` 集合对 `{type: 1, is_default: 1}` 建**部分唯一索引**（`is_default: true` 时唯一），让数据库拒绝并发写入多默认。

---

### Important (Should Fix)

#### 2. CapabilityService.save update 路径 after 快照未 setId
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CapabilityService.java:82`

```java
changeLogService.record(..., before, CapabilityMapping.INSTANCE.toEntity(request), null);
```

**问题**: 其他 Service（VersionService:74、PlanService:100、RouteService:102）在 update 路径中均对 after 实体显式 `setId(request.getId())`，但 CapabilityService 没有。`CapabilityMapping.INSTANCE.toEntity(request)` 的 after 快照中 `id` 为 0（BaseEntity 构造函数默认值），变更日志的 after 快照缺少正确 ID。

**如何修**: 与其他 Service 保持一致：
```java
ModelEngineCapability after = CapabilityMapping.INSTANCE.toEntity(request);
after.setId(request.getId());
changeLogService.record(..., before, after, null);
```

#### 3. deleteLogic 硬编码魔法数字 3
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/VersionRepository.java:110`、`FieldRepository.java:95`

```java
update.set("biz_status", 3);
```

**问题**: `3` 是魔法数字，应使用 `BizStatusEnum.DELETED.getCode()`（或项目中对应的删除状态枚举）。如果枚举值变更，此处会不一致。

**如何修**: 改为 `update.set("biz_status", BizStatusEnum.DELETED.getCode())`。

#### 4. SubscriptionService.subscribe 旧订阅变更日志 after 快照为 null
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/SubscriptionService.java:68-69`

```java
changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), oldSub.getId(),
        ChangeTypeEnum.UPDATE.getCode(), oldSub, null, List.of("status"));
```

**问题**: 旧订阅被 deactivate 后，changeLog 的 after 为 null。虽然变更字段列表包含 "status"，但 after 快照缺失使得审计不完整，无法从日志中看出旧订阅被改成了什么状态。

**如何修**: 构造 after 快照（或至少记录变更后的状态值）。例如：
```java
ModelEngineSubscription oldSubAfter = ... // clone oldSub 并 set status=INEFFECTIVE
changeLogService.record(..., oldSub, oldSubAfter, List.of("status"));
```

#### 5. PlanService.save update 路径 after 快照 defaultFlag 为 null
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/PlanService.java:99-100`

**问题**: `PlanMapping.INSTANCE.toEntity(request)` 映射出的 `after` 实体中 `defaultFlag` 为 null（PlanSaveRequest 不含此字段，setDefault 是独立接口）。变更日志的 after 快照缺少 `defaultFlag` 当前值，审计不完整。

**如何修**: 从 `before` 中复制 `defaultFlag` 到 `after`：
```java
ModelEnginePlan after = PlanMapping.INSTANCE.toEntity(request);
after.setId(request.getId());
after.setDefaultFlag(before.getDefaultFlag()); // 补全审计字段
```

---

### Minor (Nice to Have)

#### 6. PlanService.setDefault changedFields 命名不一致
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/PlanService.java:149`

```java
List.of("is_default")
```

**问题**: 使用 MongoDB 字段名 `is_default` 而非 Java 属性名 `defaultFlag`。changedFields 列表的命名风格与其他地方不一致（如 SubscriptionService 用 `"status"` 对应 POJO 的 `status`）。

**如何修**: 改为 `List.of("defaultFlag")` 以与 Java 属性名对齐。

#### 7. FieldService.getPageList 分页构建风格不一致
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/FieldService.java:46`

**问题**: 单独声明 `Pager<FieldVo> pager = new Pager<>(...)` 再 return，而其他 Service（CapabilityService、PlanService 等）直接 `return BizResultUtil.success(new Pager<>(...))`。风格不统一。

**如何修**: 与其他 Service 保持一致，去掉中间变量直接返回。

#### 8. RouteService.save 能力域不存在的错误码语义较泛
**File:** `mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/RouteService.java:77`

**问题**: capability 不存在返回 `MODEL_ENTITY_NOT_EXIST`（"配置实体不存在"），对调用方不够明确是能力域不存在还是路由模板不存在。

**如何修**: 建议新增 `MODEL_CAPABILITY_NOT_EXIST` 专用错误码，或在返回前包装更具体的错误消息。

---

## Recommendations

1. **数据库索引**: 建议为 `model_engine_plan` 的 `{type: 1, is_default: 1}` 创建部分唯一索引（`partialFilterExpression: {is_default: true}`），在数据库层兜住默认方案唯一约束，即使并发 setDefault 也不会出现多默认。
2. **变更日志完整性**: 建议建立变更日志快照的规范——所有 UPDATE 操作的 before/after 快照应包含完整实体状态（ID + 所有字段）。可考虑在 MapStruct Mapper 中增加 `clone` 方法或在 Service 层统一补全缺失字段。
3. **事务**: 涉及多文档修改的操作（如 subscribe 的 deactivate + insert、setDefault 的 clear + update）建议评估是否需要 MongoDB 事务保证一致性。
4. **测试覆盖**: 状态机流转、跨实体校验、并发 setDefault 等关键路径建议补充单元/集成测试。

---

## Assessment

**Ready to merge?** With fixes

**Reasoning**: 整体架构清晰、规约遵守到位、状态机和跨实体校验实现正确。但存在一个 Critical 并发问题（Plan.setDefault 非原子）和若干 Important 的审计完整性问题（CapabilityService after 快照缺 ID、deleteLogic 魔法数字、Subscription/Plan 变更日志 after 快照不完整）。修复上述问题后可安全合并。
