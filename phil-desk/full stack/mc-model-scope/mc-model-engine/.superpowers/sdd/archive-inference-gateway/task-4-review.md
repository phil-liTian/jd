# Task 4 Review — Service 层 + Repository 补充方法

> Reviewer: task-4-reviewer (Sonnet 4.6)
> Date: 2026-07-31
> Base commit: 2bdd8f5
> Files reviewed: 8 Service + 5 Repository (全量读取，diff 文件因 git 仓库外执行失败不可用)

---

## 一、Spec 合规检查

### 1.1 8 个 Service 全部创建

| Service | 文件 | 状态 |
|---------|------|------|
| ChangeLogService | service/ChangeLogService.java | ✅ |
| CacheInvalidationService | service/CacheInvalidationService.java | ✅ |
| FieldService | service/FieldService.java | ✅ |
| CapabilityService | service/CapabilityService.java | ✅ |
| VersionService | service/VersionService.java | ✅ |
| RouteService | service/RouteService.java | ✅ |
| PlanService | service/PlanService.java | ✅ |
| SubscriptionService | service/SubscriptionService.java | ✅ |

**结论：✅ 8 个全部创建**

### 1.2 ChangeLogService.record

- ✅ 方法签名 `(Integer entityType, Long entityId, Integer changeType, Object beforeObj, Object afterObj, List<String> changedFields)` 符合 brief
- ✅ 异步写入：`AsyncUtil.run(() -> TryUtil.runQuietly(() -> {...}))` 双层包裹
- ✅ operator 取 `AuthContextUtil.getCurrentUser().getName()`，无登录回退 `"system"`（`Opt.ofNullable(...).map(u -> u.getName()).orElse("system")`，line 58-59）
- ✅ `AuthRepUtil.initializeCreate(ModelEngineChangeLog::new)` 初始化审计字段
- ✅ `JsonUtil.obj2String` 序列化 before/after snapshot（line 55-56）

**结论：✅ 完全合规**

### 1.3 ChangeLogService.getPageList（额外方法，Step 9 要求）

- ✅ 调用 `changeLogRepository.getPageList(entityType, entityId, changeType, startTime, endTime, lastId, pageSize)`
- ✅ `ChangeLogMapping.INSTANCE.toVoList(list)` 转换
- ✅ `new Pager<>(pageIndex, pageSize, voList.size(), voList)` 构造分页
- ✅ 返回 `BizResult.success(pager)`

**结论：✅ 合规**

### 1.4 CacheInvalidationService 4 个 evict 方法

| 方法 | TryUtil.runQuietly | RedisKeyConstant | RedisUtils.remove | 结论 |
|------|--------------------|--------------------|--------------------|------|
| evictMallPlan | ✅ line 38 | buildMallPlanKey ✅ | ✅ | ✅ |
| evictPlanRouting | ✅ line 47 | buildPlanRoutingKey ✅ | ✅ | ✅ |
| evictPlansByRouteId | ✅ line 56 | buildPlanRoutingKey ✅ | ✅ | ✅ |
| evictPlansByVersionId | ✅ line 69 | buildPlanRoutingKey ✅ | ✅ | ✅ |

**结论：✅ 4 个方法全量 TryUtil.runQuietly 包裹，key 构建用 RedisKeyConstant 常量**

### 1.5 6 个实体 Service：分页查询 + save + 状态流转

| Service | getPageList | save | online | offline | delete | setDefault | subscribe/unsubscribe |
|---------|-------------|------|--------|---------|--------|------------|----------------------|
| FieldService | ✅ | ✅ | — | — | — | — | — |
| CapabilityService | ✅ | ✅ | — | — | — | — | — |
| VersionService | ✅ | ✅ | ✅ | ✅ | ✅ | — | — |
| RouteService | ✅ | ✅ | ✅ | ✅ | — | — | — |
| PlanService | ✅ | ✅ | ✅ | ✅ | — | ✅ | — |
| SubscriptionService | ✅ | — | — | — | — | — | ✅/✅ |

- ✅ 所有 getPageList 用 Pager 构造器，返回 `BizResult<Pager<XxxVo>>`
- ✅ save 方法含新增（`request.getId() == null || == 0L`）与更新分支
- ✅ 状态流转有前置校验（status 枚举比对用 `.getCode()`）

**结论：✅ 全部合规**

### 1.6 Step 9 Repository 补充方法

| Repository | 方法 | generateNormalQuery | _id is(id) | super.get/updateOne | 结论 |
|------------|------|---------------------|------------|----------------------|------|
| FieldRepository | getById | ✅ | ✅ | super.get ✅ | ✅ |
| FieldRepository | updateField | ✅ | ✅ | AuthRepUtil.buildUpdate + super.updateOne ✅ | ✅ |
| FieldRepository | deleteLogic | ✅ | ✅ | biz_status=3 ✅ | ✅ |
| CapabilityRepository | existsByCode(String) | ✅ | _id.ne(excludeId) ✅ | super.get ✅ | ✅ |
| CapabilityRepository | getById | ✅ | ✅ | super.get ✅ | ✅ |
| CapabilityRepository | updateCapability | ✅ | ✅ | AuthRepUtil.buildUpdate + super.updateOne ✅ | ✅ |
| VersionRepository | getById | ✅ | ✅ | super.get ✅ | ✅ |
| VersionRepository | updateVersion | ✅ | ✅ | AuthRepUtil.buildUpdate + super.updateOne ✅ | ✅ |
| VersionRepository | deleteLogic | ✅ | ✅ | biz_status=3 ✅ | ✅ |
| RouteRepository | getById | ✅ | ✅ | super.get ✅ | ✅ |
| RouteRepository | updateStatus | ✅ | ✅ | AuthRepUtil.buildUpdate + super.updateOne ✅ | ✅ |
| RouteRepository | updateRoute | ✅ | ✅ | AuthRepUtil.buildUpdate + super.updateOne ✅ | ✅ |
| PlanRepository | getById | ✅ | ✅ | super.get ✅ | ✅ |
| PlanRepository | updatePlan | ✅ | ✅ | AuthRepUtil.buildUpdate + super.updateOne ✅ | ✅ |

**结论：✅ 全部合规**

### 1.7 已知偏差确认

1. **lambda effectively-final 修复**：✅ 6 个实体 Service 的 save 新增分支均在 `AuthRepUtil.initializeCreate` 的 Supplier 内构造实体并设置 status。FieldService（line 60）和 CapabilityService（line 70）因无默认状态字段，直接在 supplier 内 `toEntity(request)`；VersionService（line 59-63）、RouteService（line 87-91）、PlanService（line 85-89）、SubscriptionService（line 72-77）在 supplier 内构造 + setStatus + setEffectiveTime。`AuthRepUtil.initializeCreate` 无登录时回退 system/-1L（AuthRepUtil.java line 59-69 确认）。✅ 正确。

2. **FieldService.save 用 getById 替换 generateIdQuery**：✅ line 67 `fieldRepository.getById(request.getId())`，已新增 `FieldRepository.getById`。正确。

3. **ChangeLogService.getPageList**：✅ 已实现，供 Task 7 调用。

### Spec 合规总结

**✅ 全部 spec 检查项通过**

---

## 二、代码质量检查

### 2.1 Critical（0 项）

**无 Critical 问题。**

特别确认：Service 层禁止构建 Update/Query 检查——遍历 8 个 Service 文件，**未发现** `new Update()`、`AuthRepUtil.buildUpdate()`、`generateNormalQuery()`、`new Query()`、`Criteria.where` 出现在任何 Service 文件中。所有 Update/Query 构建均位于 Repository 文件内。✅ 职责边界完全合规。

### 2.2 Important（2 项）

**I-1: RouteService.online 上线校验缺少 OFFLINE 状态允许**

- 文件：`mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/RouteService.java:111`
- 问题：`online` 方法仅允许 `DRAFT → ONLINE`（`if (route.getStatus() != RouteStatusEnum.DRAFT.getCode())`），而 VersionService.online 允许 `DRAFT 或 OFFLINE → ONLINE`（line 86-88）。Brief Step 6 原文为"上线：每能力域唯一上线约束"，未明确是否允许 OFFLINE 重新上线。从业务对称性看，Route 有 offline 方法（ONLINE→OFFLINE），被停用的路由应能重新上线。
- 建议：确认 Route 的上线状态机是否应允许 `OFFLINE → ONLINE`。若允许，改为 `if (route.getStatus() != RouteStatusEnum.DRAFT.getCode() && route.getStatus() != RouteStatusEnum.OFFLINE.getCode())`。
- 备注：这是 brief 本身未明确的状态机定义问题，非实现者错误。降级为 Important 需产品确认。

**I-2: PlanService.online 上线校验缺少 OFFLINE 状态允许**

- 文件：`mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/PlanService.java:109`
- 问题：同 I-1，`online` 仅允许 `DRAFT → ONLINE`，不允许 `OFFLINE → ONLINE`。VersionService 允许两者。
- 建议：同 I-1，确认 Plan 状态机一致性。
- 备注：同上，brief 未明确。

### 2.3 Minor（4 项）

**M-1: VersionService.save 更新分支 changedFields 未传给 ChangeLog 的 after 对象不一致**

- 文件：`mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/VersionService.java:77`
- 问题：`VersionMapping.INSTANCE.toEntity(request)` 作为 after 对象传入 changeLog，但该 after 对象未设置 `id`（与 FieldService line 69-70 `after.setId(request.getId())` 不一致）。变更日志的 after_snapshot 可能缺少 id 字段。
- 建议：`var after = VersionMapping.INSTANCE.toEntity(request); after.setId(request.getId());` 然后传入 changeLog，与 FieldService 保持一致。
- 影响：低，仅影响变更日志快照完整性。

**M-2: PlanService.save 更新分支 after 对象未设置 id**

- 文件：`mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/PlanService.java:100`
- 问题：同 M-1，`PlanMapping.INSTANCE.toEntity(request)` 作为 after 对象未 setId。
- 建议：同 M-1。
- 影响：低。

**M-3: RouteService.save 更新分支 after 对象未设置 id**

- 文件：`mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/RouteService.java:102`
- 问题：同 M-1。
- 建议：同 M-1。
- 影响：低。

**M-4: CacheInvalidationService evictPlansByRouteId/evictPlansByVersionId 内部 forEach 未逐条记日志**

- 文件：`mc-model-engine-mp/src/main/java/com/jd/mallcoo/service/CacheInvalidationService.java:59-62, 77-80`
- 问题：批量删除 plan_routing key 时只在循环外打一条汇总日志（line 63/81），未逐条记录删除的 key。排查缓存问题时可能不够细。
- 建议：可选在 forEach 内加 `logger.debug("缓存清理 plan_routing key={}", key)`。
- 影响：低，仅日志粒度。

### 2.4 质量规约逐项确认

| 检查项 | 结论 | 说明 |
|--------|------|------|
| Service 禁止构建 Update/Query | ✅ | 8 个 Service 零违规 |
| 返回 BizResult<T>，禁 return null | ✅ | 所有 public 方法返回 BizResult，ChangeLogService.record/CacheInvalidation 4 方法为 void（基础设施类，brief 设计如此） |
| 手动 Logger，变量名 logger，禁 @Slf4j | ✅ | 8 个 Service 全部 `private static final Logger logger = LoggerFactory.getLogger(...)` |
| @Autowired 字段注入 | ✅ | 全部使用 |
| Early Return 卫语句，嵌套 ≤ 3 层 | ✅ | 所有方法使用卫语句，最大嵌套 2 层 |
| 方法 ≤ 80 行 | ✅ | 最大方法 PlanService.save 约 40 行 |
| 查询枚举值用 .getCode() | ✅ | VersionStatusEnum/RouteStatusEnum/PlanStatusEnum/PlanTypeEnum/SubscriptionStatusEnum 全部 .getCode() |
| 变更日志异步 | ✅ | AsyncUtil.run + TryUtil.runQuietly |
| 缓存清理 TryUtil.runQuietly | ✅ | 4 方法全包裹 |
| @Service 注解 | ✅ | 8 个全部标注 |
| 字符串拼接用 String.join | ✅ | 无循环大量 append 场景 |
| 无魔法数字 | ✅ | 状态值全部用枚举 .getCode()，deleteLogic 的 biz_status=3 在 Repository 内（brief 明确要求 biz_status=3） |
| 日志用 {} 占位符 | ✅ | 全部使用 {} |

---

## 三、Cannot Verify 项

| # | 项 | 原因 |
|---|----|------|
| 1 | 编译验证 | implementer report 声称 BUILD SUCCESS，但 diff 文件生成失败无法交叉验证。需在 Task 5/6（Mapping + Request/Vo）就绪后整体编译确认。implementer 已 touch + 重编防缓存假成功，可信度较高。 |
| 2 | RedisKeyConstant.buildMallPlanKey / buildPlanRoutingKey 是否存在 | 未读取 RedisKeyConstant 源码确认方法签名。brief 声称存在，implementer 直接调用。需 Task 3 确认。 |
| 3 | PlanRepository.getPlansReferencingRoute / RouteRepository.getRoutesReferencingVersion 是否由 Task 3 创建 | CacheInvalidationService 依赖这两个方法。未读取确认，属 Task 3 范围。 |
| 4 | SubscriptionRepository.getEffectiveByMall / deactivateByMall / getMallIdsByPlanId 是否由 Task 3 创建 | SubscriptionService 依赖。同上。 |
| 5 | FieldMapping/CapabilityMapping/VersionMapping/RouteMapping/PlanMapping/SubscriptionMapping INSTANCE.toEntity/toVoList 签名 | 由 Task 5 创建，未读取确认。 |
| 6 | Route/Plan online 是否应允许 OFFLINE→ONLINE（I-1/I-2） | 需产品/brief 作者确认状态机定义。 |

---

## 四、总结

### Spec 合规：✅ PASS

所有 8 个 Service + 5 个 Repository 补充方法完全符合 brief 要求。3 个已知偏差均已正确处理。

### 代码质量：Approved（有 Minor 改进建议）

- Critical: 0
- Important: 2（I-1/I-2 状态机一致性，需产品确认，非实现者错误）
- Minor: 4（M-1~M-3 after 对象未 setId 影响 changelog 快照；M-4 日志粒度）
- Cannot verify: 6 项（编译 + 跨 Task 依赖未交叉验证）

实现质量高，Service-Repository 职责边界零违规，项目强制规约全部满足。建议处理 M-1~M-3（after 对象 setId）以提升变更日志快照完整性，I-1/I-2 需产品确认 Route/Plan 的上线状态机。
