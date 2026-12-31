# Task 5 Report — 路由解析（inference/router 结构类 + 两级缓存解析）

## 创建的文件清单

全部位于 `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/router/`：

| # | 文件 | 类型 | 职责 |
|---|------|------|------|
| 1 | `PlanRouting.java` | 结构类 | 方案全量路由缓存结构（planId/planVersion/domains） |
| 2 | `RoutingDomain.java` | 结构类 | 能力域路由（capabilityId/routeId/routeVersion/fields） |
| 3 | `RoutingField.java` | 结构类 | 路由字段（fieldCode + 版本 API 配置 + outField 内联） |
| 4 | `RouteResolutionService.java` | Service | mallId → planId 解析（Redis mall_plan 缓存 + 订阅回源 + 默认方案兜底） |
| 5 | `PlanRoutingCacheService.java` | Service | planId → 全量路由（Redis plan_routing 缓存 + MongoDB 回源组装 + 能力域过滤） |

共 5 个文件：3 个无参 POJO（Jackson 反序列化需无参构造 + getter/setter，均含默认无参构造），2 个 `@Service`。

## 接口契约

- `RouteResolutionService.resolvePlanId(Long mallId) -> BizResult<Long>`
  - Redis mall_plan 命中 → `Convert.toLong(cached)` 返回
  - 未命中 → 查生效订阅 `subscriptionRepository.getEffectiveByMallId`；无订阅 → 默认方案 `planRepository.getDefaultPlan` 兜底
  - 仍无 → `MODEL_ENTITY_NOT_EXIST("该商场无生效方案")`
  - 回填：`TryUtil.runQuietly` 写 300s TTL，失败不阻断
- `PlanRoutingCacheService.resolvePlanRouting(Long planId) -> BizResult<PlanRouting>`
  - Redis plan_routing 命中 → `JsonUtil.string2Obj(Convert.toStr(cached), PlanRouting.class)`
  - 未命中 → `assembleFromMongo` 回源组装：方案→路由→版本→字段批量查询组装
  - 回源失败（方案不存在/路由空）不写缓存，直接返回错误
  - 回填：`JsonUtil.obj2String(routing)` 写 300s TTL
- `PlanRoutingCacheService.filterByCapability(PlanRouting, Long capabilityId) -> BizResult<PlanRouting>`
  - `BaseEntityUtil.toFilterList` 按 capabilityId 过滤 domains
  - 过滤后空 → `MODEL_PLAN_ROUTING_EMPTY`

## 编译验证

### 第一次编译
```
JAVA_HOME=/opt/homebrew/opt/openjdk mvn -f .../mc-model-engine/pom.xml -pl mc-model-engine-service -am -T 1C -DskipTests compile
```
- 结果：**BUILD SUCCESS**
- 编译源文件数：31（Task 4 的 26 + Task 5 新增 5）
- "Changes detected - recompiling the module!" 确认真实编译

### 第二次编译（touch 重编确认，防缓存假 SUCCESS）
```
touch PlanRoutingCacheService.java && mvn ... compile
```
- 结果：**BUILD SUCCESS**
- "Changes detected - recompiling the module!" + "Compiling 31 source files" 确认非缓存

## 验证过的关键事实（依赖核对）

1. **POJO 实体 getter 全部对齐**：
   - `ModelEngineSubscription.getPlanId() -> Long` ✓
   - `ModelEnginePlan.getId()/getVersion()/getRoutes() -> List<PlanRoute>` ✓
   - `PlanRoute.getRouteId()/getCapabilityId() -> Long` ✓
   - `ModelEngineRoute.getId()/getCapabilityId()/getVersion()/getFields() -> List<RouteField>` ✓
   - `RouteField.getFieldCode() -> Integer / getModelVersionId() -> Long` ✓
   - `ModelEngineVersion.getVersion()/getApiUrl()/getApiKey()/getConnectTimeout()/getReadTimeout()` ✓
   - `ModelEngineField.getCode() -> Integer / getOutField() -> String` ✓
2. **`BaseEntity.getId()` 返回基本类型 `long`**：经自动装箱适配 `Function<T, Long>`，`BaseEntityUtil.toMap(..., ModelEngineRoute::getId)` 返回 `Map<Long, ...>`，与 `routeMap.get(planRoute.getRouteId())`（Long）兼容，编译通过。
3. **工具类方法签名**（`com.jd.mallcoo.common.utils`）：
   - `BaseEntityUtil.toList(Collection, Function)` / `toMap(Collection, Function) -> Map` / `toFilterList(Collection, Predicate) -> List` ✓
   - `BizResultUtil.success(T) / fail(CodeEnum) / fail(CodeEnum, String) / isSuccess(BizResult<?>)` ✓
   - `TryUtil.runQuietly(UncheckedRunnable)`，`UncheckedRunnable.run() throws Exception`，lambda `() -> redisTemplate.opsForValue().set(...)`（set 返回 void）兼容 ✓
   - `JsonUtil.obj2String(Object) -> String` / `string2Obj(String, Class<T>) -> T` ✓
4. **`CodeEnum` 枚举值**：`MODEL_ENTITY_NOT_EXIST(2114)`、`MODEL_PLAN_ROUTING_EMPTY(2117)`、`MODEL_VERSION_NOT_ONLINE(2105)` 均存在 ✓
5. **`RedisKeyConstant.buildMallPlanKey(Long)` / `buildPlanRoutingKey(Long)`** 已在 Task 1 确认 ✓
6. **`RedisTemplate<String, Object>` bean**：`service/config/RedisConfig.java` 提供，value 用 `Jackson2JsonRedisSerializer<Object>` —— 与全局约束一致（mall_plan 存 Long 读回 `Convert.toLong`；plan_routing 存 JSON String 读回 `JsonUtil.string2Obj`）✓
7. **Task 4 仓储方法**：`subscriptionRepository.getEffectiveByMallId`、`planRepository.getById/getDefaultPlan`、`routeRepository.getByIds`、`versionRepository.getByIds`、`fieldRepository.getByCodes` 均在 Task 4 创建并编译通过 ✓

## 关键约束落实

- **顺序两次 GET，无 Pipeline**：`resolvePlanId` 先解析 planId，`resolvePlanRouting` 再用 planId 查路由，两次独立 `redisTemplate.opsForValue().get`，未用 pipeline ✓
- **缓存读回类型守卫**：mall_plan 用 `Convert.toLong(cached)`（Jackson 可能反序列化为 Integer）；plan_routing 用 `Convert.toStr(cached)` + `JsonUtil.string2Obj` ✓
- **回源失败不写脏缓存**：`assembleFromMongo` 失败直接 return 错误 BizResult，`resolvePlanRouting` 仅在 `isSuccess` 后才回填 ✓
- **回填失败不阻断主链路**：`TryUtil.runQuietly` 包裹 set 操作 ✓
- **Logger 手写**：`private static final Logger logger = LoggerFactory.getLogger(...)`，未用 `@Slf4j` ✓

## 遇到的问题

无。5 个文件按计划代码一次性创建，全部依赖预先核对，编译一次通过。

## 下一步

Task 6（模型调用 Invoker，计划 L1495-1817）：基于 Task 5 的 `PlanRouting` + Spring AI `OpenAiChatModel` 执行推理调用，版本停用守卫（`versionRepository.getOnlineByIds`）+ 响应解析（out_field 顶层 key）。
