# Quality Guidelines

---

## 代码简洁性原则

- **无意义中间变量直接删**：`return BizResultUtil.success(orderRep.getList(query));` 不需要先赋变量
- **方法 ≤ 80 行，类 ≤ 500 行，嵌套 ≤ 3 层，参数 ≤ 5 个**
- **`var` 右侧类型明显时必用**：`var order = orderRep.getByOrderNo(no);`
- **字符串拼接用 `String.join`，禁 `StringBuilder.append`**（除循环大量拼接）

---

## Early Return（卫语句）

先判断异常路径立刻 return/throw，主逻辑零缩进：

```java
// ❌ 嵌套
if (plan != null) { if (plan.isSuccess()) { if (CollUtil.isNotEmpty(list)) { ... } } }

// ✅ 卫语句（Service 层抛异常）
if (plan == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
if (CollUtil.isEmpty(list)) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
return doProcess(plan);
```

---

## 复杂方法：步骤注释 + 私有方法拆分

超过 3 个步骤用 `// 1. 2. 3.` 标记，每步提取私有方法：

```java
// ✅ 正确
public ChainResult handle(InferenceContext context) {
    // 1. 校验请求
    if (!validate(context)) { return ChainResult.next(); }
    // 2. 解析能力域 ID
    Long capabilityId = resolveCapabilityId(context);
    // 3. 调用模型
    InferenceResponse resp = invokeModel(context, capabilityId);
    // 4. 解析响应
    return parseResponse(context, resp);
}
```

注释只写 WHY 或步骤边界，**不复述代码本身在做什么**。

---

## 工具类约定（禁止自己实现相同功能）

### BaseEntityUtil — List → Map/分组

| 方法 | 场景 |
|------|------|
| `toMap(list, keyFn)` | key 冲突保留后者 |
| `toMapFirst(list, keyFn)` | key 冲突保留第一条（已排序数据取最新） |
| `groupingBy(list, keyFn)` | `Map<K, List<V>>` 分组 |
| `toList(list, mapFn)` | 等价 `stream().map().collect` |
| `toFilterList(list, pred)` | 等价 `stream().filter(pred).collect(toList())`，替代手写 filter+collect |
| `toSet(list, keyFn)` | → Set |

❌ 禁用 `Collectors.toMap`（重复 key 抛异常）、`Collectors.groupingBy`、`stream().filter(...).collect(Collectors.toList())`（用 `toFilterList`）

### AsyncUtil — 异步执行

| 方法 | 场景 |
|------|------|
| `AsyncUtil.run(Runnable)` | 异步无返回值 |
| `AsyncUtil.supply(Supplier)` | 异步有返回值 |
| `AsyncUtil.allOfJoin(f1, f2...)` | 等待全部完成 |

❌ 禁用 `new Thread()`、`CompletableFuture.runAsync()`（使用默认 ForkJoinPool）

### TryUtil — 非核心链路异常处理

| 方法 | 场景 |
|------|------|
| `TryUtil.runQuietly(r)` | 异常静默忽略 |
| `TryUtil.supplyQuietly(s, default)` | 异常返回默认值 |
| `TryUtil.run(r)` | 异常记日志 |

❌ 禁止空 catch 块

### Opt — null 链式处理

| 方法 | 场景 |
|------|------|
| `Opt.ofNullable(val)` | 同 `Optional.ofNullable` |
| `Opt.ofBlankAble(str)` | 空白字符串视为 empty |
| `Opt.ofEmptyAble(col)` | 空集合视为 empty |
| `.orElseThrow(String)` | 为空抛 BizException |

❌ 禁止多层 `if (x != null && x.getY() != null)` 嵌套

### CollUtil / StrUtil / Convert

```java
CollUtil.isEmpty(list)           // 禁 list == null || list.isEmpty()
StrUtil.isNotBlank(str)          // 禁 str != null && !str.isEmpty()
Convert.toStr(obj)               // 构建 Redis key 时必用
Convert.toLong(obj)
```

### BranchUtil.whenTrue — 条件 setter

```java
// 连续默认值填充，代替多个 if 块
BranchUtil.whenTrue(route.getStatus() == null, () -> route.setStatus(RouteStatusEnum.DRAFT));
```

---

## 依赖注入

项目统一用 `@Autowired` / `@Resource` 字段注入，新代码保持一致（不改用构造器注入）：

```java
@Service
public class PlanService {
    private static final Logger logger = LoggerFactory.getLogger(PlanService.class);
    @Autowired private PlanRepository planRepository;
    @Autowired private ChangeLogService changeLogService;
}
```

---

## 必用模式

- **状态码用枚举**：`PlanStatusEnum.DRAFT.getCode()` 不写 `1`
- **DTO 映射用 MapStruct**：`PlanMapping.INSTANCE.toVo(plan)`
- **Controller 只调 Service**，不含业务逻辑，不直接操作 MongoDB
- **Repository 操作必须通过 Repository 类**，不在 Service 直接用 `mongoTemplate`

---

## 项目特有约定：写操作副作用

mp 模块所有写操作（新增/更新/上下线/删除）在 **DB 写入成功后**必须按序执行两个副流程，保持缓存一致并留存审计轨迹：

1. **清缓存**：调 `CacheInvalidationService.evictXxx(...)` 删除受影响的 Redis key（按变更维度选对应方法，见下表）。
2. **记变更日志**：调 `changeLogService.record(entityType, entityId, changeType, beforeObj, afterObj, changedFields)`（异步 `AsyncUtil.run` + `TryUtil.runQuietly` 兜底，失败不阻塞主流程）。

| 变更对象 | 清缓存方法 | entityType |
|---------|-----------|------------|
| 能力域 Capability | `evictCapability(code)` | `EntityTypeEnum.CAPABILITY` |
| 方案 Plan | `evictPlanRouting(planId)` | `EntityTypeEnum.PLAN` |
| 路由 Route | `evictPlansByRouteId(routeId)`（反查引用 plan） | `EntityTypeEnum.ROUTE` |
| 版本 Version | `evictPlansByVersionId(versionId)`（version→route→plan 全链路） | `EntityTypeEnum.VERSION` |
| 订阅 Subscription | `evictMallPlan(mallId)` | `EntityTypeEnum.SUBSCRIPTION` |

```java
// Service 写操作标准收尾：先清缓存、再记日志
capabilityRepository.insert(entity);
cacheInvalidationService.evictCapability(request.getCode());
changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), entity.getId(),
        ChangeTypeEnum.CREATE.getCode(), null, entity, null);
```

> 反查型清缓存（`evictPlansByRouteId` / `evictPlansByVersionId`）内部会查 DB 收集受影响 plan 再逐个删 key；新增此类方法时放在 `CacheInvalidationService` 集中维护，不要在业务 Service 里手写反查逻辑。

---

## pojo 字段必须有 Javadoc

```java
/** 能力域ID，0 表示全局（不限能力域） */
@Field("capability_id") private Long capabilityId;

/** 限流时间单位 1-秒 2-分 3-时 4-天 5-周 6-月 7-年 */
@Field("duration_unit") private Integer durationUnit;
```

Service/Repository public 方法有非显而易见行为时也需要 Javadoc。

---

## Code Review Checklist

- [ ] Controller 无业务逻辑，所有 DB 操作经 Repository
- [ ] 无魔法数字，用枚举/常量
- [ ] BizResult 正确处理，无 null return
- [ ] Update 操作有 update_time，查询有 biz_status 过滤
- [ ] 日志无敏感数据，request DTO 有 @Validated
- [ ] 方法 ≤ 80 行，类 ≤ 500 行
