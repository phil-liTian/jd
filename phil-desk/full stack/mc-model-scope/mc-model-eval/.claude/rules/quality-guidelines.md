# Quality Guidelines

---

## 代码简洁性原则

- **无意义中间变量直接删**：`return BizResultUtil.success(orderRep.getList(query));` 不需要先赋变量
- **方法 ≤ 80 行，类 ≤ 500 行，嵌套 ≤ 3 层，参数 ≤ 5 个**
- **`var` 右侧类型明显时必用**：`var order = orderRep.getByOrderNo(no);`
- **字符串拼接用 `String.join`，禁 `StringBuilder.append`**（除循环大量拼接）

---

## Early Return（卫语句）

先判断异常路径立刻 return，主逻辑零缩进：

```java
// ❌ 嵌套
if (order != null) { if (order.isSuccess()) { if (CollUtil.isNotEmpty(list)) { ... } } }

// ✅ 卫语句
if (order == null) { return BizResultUtil.fail("订单不存在"); }
if (!order.isSuccess()) { return BizResultUtil.fail("状态异常"); }
if (CollUtil.isEmpty(list)) { return BizResultUtil.fail("明细为空"); }
return doProcess(order);
```

---

## 复杂方法：步骤注释 + 私有方法拆分

超过 3 个步骤用 `// 1. 2. 3.` 标记，每步提取私有方法：

```java
// ✅ 正确
public ChainResult handle(ReceiptCheckContext context) {
    // 1. 判断全局风控开关
    if (!isEnabled(context)) { return ChainResult.next(); }
    // 2. 获取风控配置
    RiskControlConfig config = getRiskConfig(context.getMallId());
    // 3. 调用风控服务
    RiskQueryResponse resp = queryRiskService(context, config);
    // 4. 执行处置策略
    return executeRiskStrategy(context, config, resp);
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
| `toSet(list, keyFn)` | → Set |

❌ 禁用 `Collectors.toMap`（重复 key 抛异常）、`Collectors.groupingBy`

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
BranchUtil.whenTrue(shop.getBillMode() == null, () -> shop.setBillMode(STRICT));
```

### ApolloConfigUtil — 动态配置

```java
// ✅ 统一通过静态方法读取
ApolloConfigUtil.getEnableSimilarityBill()
// ❌ 禁止直接注入 @ApolloConfig Config
```

---

## 依赖注入

项目统一用 `@Autowired` / `@Resource` 字段注入，新代码保持一致（不改用构造器注入）：

```java
@Service
public class OrderService {
    private static final Logger logger = LoggerFactory.getLogger(OrderService.class);
    @Autowired private OrderRepository orderRep;
    @Resource  private ConsumeBonusStrategyContext strategyContext;
}
```

---

## 必用模式

- **状态码用枚举**：`IdentifyStatusEnum.SUCCESS.getCode()` 不写 `1`
- **DTO 映射用 MapStruct**：`OrderMapping.INSTANCE.toDto(order)`
- **Controller 只调 Service**，不含业务逻辑，不直接操作 MongoDB
- **Repository 操作必须通过 Repository 类**，不在 Service 直接用 `mongoTemplate`

---

## pojo 字段必须有 Javadoc

```java
/** 门店ID，0 表示商场级别（不限门店） */
@Field("shop_id") private Long shopId;

/** 时间单位 1-秒 2-分 3-时 4-天 5-周 6-月 7-年 */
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

---

## 项目特有约定

**riskBehaviorVerifyResult 字段来源**：`RiskControlCheckRecord.behaviorVerifyResult`（Integer），不是 `remark`（String）。

**导出类风控字段**：`OrderExport*`/`AIIdentifyFormExport*` 需含 6 个风控字段（riskResponded/riskQueryId/riskLevel/riskDisposalType/riskStrategy/riskBehaviorVerifyResult），用 `@ExcelProperty` + `@ExcelEnumMapping`。
