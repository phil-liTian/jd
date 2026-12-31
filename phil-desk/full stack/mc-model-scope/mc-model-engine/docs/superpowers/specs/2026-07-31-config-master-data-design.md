---
comet_change: config-master-data
role: technical-design
canonical_spec: openspec
archived-with: 2026-07-31-config-master-data
status: final
---

# config-master-data 深度技术设计

> 本文档是对 OpenSpec `openspec/changes/config-master-data/design.md` 高层方案框架的深度技术细化，不替代或重写 OpenSpec delta spec。OpenSpec 产物仍是 canonical spec。

## 1. 架构分层与模块映射

全部落在 mp 模块，沿用现有扁平包结构（不强行迁移到 host/core/contract 三层），同时回写修正 `directory-structure.md` 规范使其与实际一致：

```
mc-model-engine-mp/src/main/java/com/jd/mallcoo/
├── controller/          新增配置域 Controller（FieldController 等）
│   └── TestController.java（已有）
├── service/             新增 Service（含 ChangeLogService、CacheInvalidationService）
├── repository/          新增 7 个 Repository（继承 BaseRepository）
│   ├── base/BaseRepository.java（已有）
│   └── MallConfigRepository.java（已有）
├── contract/            新增 Request
│   ├── base/BasePageRequest.java（已有）
│   └── vo/              新增响应 Vo
├── objmapping/          新增 MapStruct Mapper
└── utils/               已有 AuthRepUtil、RedisUtils、PermissionConstant
```

新增的公共基础：
- `mc-model-engine-common`：新增 `RedisKeyConstant`（model: 前缀常量体系）、在 `CodeEnum` 新增 MODEL_* 错误码、新增 `com.jd.mallcoo.common.enums.model` 子包放 ModelFieldEnum + 状态枚举
- `mc-model-engine-pojo`：新增 7 个实体 + RouteField/PlanRoute 嵌入式子文档，放 `com.jd.mallcoo.pojo.mongo.model` 包

依赖关系：mp 依赖 common + pojo；common 已有 BizResultUtil/BaseEntityUtil/Opt/TryUtil/AsyncUtil；pojo 已有 BaseEntity。不引入新 Maven 依赖（Spring AI / Redisson / Doris 属后续 change）。

**关于 enums 模块**：根 pom modules 只列 common/mp/pojo/service/task，无独立 enums 模块。directory-structure.md 提到的 `mc-photobonus-enums` 是旧项目约定，本项目枚举直接放 common 模块的 `com.jd.mallcoo.common.enums.model` 子包。

## 2. 实体与数据模型

7 个实体均继承 `com.jd.mallcoo.pojo.mongo.base.BaseEntity`（自带 `id/creatorId/creator/createTime/updatorId/updator/updateTime/bizStatus`，主键 `long id` + `@AutoIncKey` 自动生成），放在 `com.jd.mallcoo.pojo.mongo.model` 包。`@Document` 指定集合名，业务字段用 `@Field("snake_case")` 映射。

```
ModelEngineField        → model_engine_field       code/name/dataType/outField/description
ModelEngineCapability   → model_engine_capability  code/name/description/fieldCodes(List<Integer>)/status
ModelEngineVersion      → model_engine_version     capabilityIds(List<Long>)/fieldCodes(List<Integer>)/
                                                   version/externalVersion/modelName/apiUrl/apiKey/
                                                   rateLimit/connectTimeout/readTimeout/description/status
ModelEngineRoute        → model_engine_route       capabilityId/name/version/description/
                                                   fields(List<RouteField>)/status
ModelEnginePlan         → model_engine_plan        name/version/description/routes(List<PlanRoute>)/
                                                   isDefault/type/status
ModelEngineSubscription → model_engine_subscription mallId/mallName/planId/description/effectiveTime/status
ModelEngineChangeLog    → model_engine_change_log  entityType/entityId/changeType/beforeSnapshot/
                                                   afterSnapshot/changedFields/operator/createTime
```

**Spec Patch**：README §10.3 与 version spec 原定义 version.capabilityIds / fieldCodes 为 `String(JSON)`，现改为数组格式（capabilityIds 为 `List<Long>`、fieldCodes 为 `List<Integer>`），与 capability.fieldCodes 一致，使 MongoDB 可用 `$in`/`.is()` 原生查询，消除 Java 层 JSON 反序列化过滤的性能隐患。回写 README §10.3、version spec、design.md 决策2。

嵌入式子文档（不继承 BaseEntity，纯 POJO + `@Field`）：
- `RouteField`：`fieldCode(Integer)` + `modelVersionId(Long)`
- `PlanRoute`：`capabilityId(Long)` + `routeId(Long)`

关键映射决策：
- capability.fieldCodes 用 `List<Integer>`（原生数组，匹配 README §10.2）
- version.capabilityIds / fieldCodes 用数组（Spec Patch，见上）
- changeLog.beforeSnapshot / afterSnapshot 用 `String`（JSON 字符串，JsonUtil 序列化）；changedFields 用 `List<String>`
- changeLog 复用 BaseEntity 的 createTime（只增不改记录）

## 3. Repository 层

7 个 Repository 均继承 `BaseRepository<TEntity, Long>`，放在 `com.jd.mallcoo.repository` 包。所有查询以 `generateNormalQuery()` 起点（强制 `biz_status=1`），Update 用 `AuthRepUtil.buildUpdate()`（mp-core 有登录上下文）。

```
FieldRepository
  - getPageList(query)              分页查询（按 code/name/dataType 过滤）
  - getByCode(Integer code)         code 唯一性校验用
  - existsByCode(code, excludeId)   排除自身的 code 重复检查

CapabilityRepository
  - getPageList(query)              分页查询
  - getByCode(String code)
  - getByFieldCode(Integer code)    反查包含某 fieldCode 的能力域（版本/路由校验用）

VersionRepository
  - getPageList(query)              分页查询
  - getByIds(List<Long>)            批量查（路由保存校验 version 上线状态用）
  - getByCapabilityId(Long capId)   capability_ids 数组 contains 查询（数组格式后可用 .is/.in）
  - updateStatus(id, status)        状态流转 updateOne

RouteRepository
  - getPageList(query)              分页查询（按 capabilityId/status）
  - getOnlineByCapability(capId)    查某能力域上线模板（唯一约束校验）
  - getRoutesReferencingVersion(versionId)  反查 fields 引用该 version 的 route（缓存清理用）

PlanRepository
  - getPageList(query)              分页查询
  - getDefaultPlan()                查 type=1 & is_default=true & status=1
  - getPlansReferencingRoute(routeId)  反查 routes 引用该 route 的 plan（缓存清理用）
  - clearOldDefault(excludeId)      设新默认时取消旧默认 updateOne
  - updateStatus(id, status)        状态流转

SubscriptionRepository
  - getPageList(query)              分页查询
  - getEffectiveByMall(mallId)      查 mallId + status=1 生效订阅
  - deactivateByMall(mallId)        切换时旧订阅置失效 updateOne
  - getMallIdsByPlanId(planId)      查订阅某 plan 的 mallId 集合（设默认清缓存用）

ChangeLogRepository
  - getPageList(query)              分页查询（按 entityType/entityId/changeType/时间范围，create_time 倒序）
  - insert(log)                     单条插入
```

关键实现约束（来自 pitfalls.md）：
- 查询枚举值用 `.is(Enum.CODE)` 不用枚举对象
- 分页查询带 `sort()`（按 `_id` 倒序配合 lastId 分页），禁裸 `limit()`
- 批量插入用 `super.insertBatch`，单条用 `super.insert`，状态更新用 `super.updateOne`
- 禁止 `mongoTemplate.upsert()`（主键 Long，upsert 生成 ObjectId）——用 get+insert/update
- insert 后立即查询用 `ReadPreference.primaryPreferred()`
- version.capabilityIds 改数组后，`getByCapabilityId` 可用 `Criteria.where("capability_ids").is(capId)` 原生查询

**MongoRepository 外部 jar 方法签名**：insert/updateOne/findOneAndUpdate/get/getList/getPage 等方法来自 `mc-mongodb-repository` 依赖的 `MongoRepository` 基类，build 阶段首次编译验证签名，若不一致即时调整。

## 4. Service 层与状态流转

Service 放在 `com.jd.mallcoo.service` 包，所有方法返回 `BizResult<T>`，Early Return 卫语句校验。

### ChangeLogService（核心基础设施）

```
record(entityType, entityId, changeType, beforeObj, afterObj, changedFields)
  1. 用 JsonUtil 序列化 before/after 为 snapshot JSON 字符串
  2. operator 取 AuthContextUtil.getCurrentUser().getName()
  3. 构造 ModelEngineChangeLog（@Field 映射），super.insert
  4. 整个方法被 AsyncUtil.run 异步执行（不阻塞主操作）
  5. 内部 TryUtil.runQuietly 包裹，失败记 WARN 不抛异常
```

被各实体 Service 在主操作成功后显式调用。Service 层禁止构建 Update/Query（来自 pitfalls.md：Service 只传 request 参数，数据更新逻辑封装在 Repository 方法内）。

### CacheInvalidationService

```
evictMallPlan(mallId)          → redisTemplate.delete(buildMallPlanKey(mallId))
evictPlanRouting(planId)       → redisTemplate.delete(buildPlanRoutingKey(planId))
evictPlansByRouteId(routeId)   → 反查引用该 route 的所有 plan，逐个 delete plan_routing
evictPlansByVersionId(versionId) → version→route→plan 全链路反查，逐个 delete
```

全部 `TryUtil.runQuietly` 包裹（Redis 不可用不阻断主流程），key 用 `RedisKeyConstant` + `Convert.toStr()` 构建。

### 6 个实体 Service 的状态流转校验（Early Return）

```
VersionService:
  online(id):  get(id)→null fail; status!=0&&!=2 fail(须草稿或停用); updateOne(status=1); 异步changeLog(ONLINE); evictPlansByVersionId
  offline(id): get→null fail; status!=1 fail; updateOne(status=2); log(OFFLINE); evict
  delete(id):  get→null fail; status==1 fail(须先停用); updateOne(biz_status=0); log(DELETE); evict
  save(req):   新增 status=0; 更新时若 rate_limit 变更记 log(UPDATE,rate_limit)

RouteService:
  online(id):  get→null fail; status!=0 fail; getOnlineByCapability(capId)!=null fail(每能力域唯一上线); updateOne(status=1); log(ONLINE); evictPlansByRouteId
  offline(id): get→null fail; status!=1 fail; updateOne(status=2); log(OFFLINE); evict
  save(req):   校验每个 fields[].modelVersionId 对应 version status==1; 校验 fieldCode 属于 capability.fieldCodes

PlanService:
  online(id):  status!=0 fail; updateOne(status=1); log; evictPlanRouting(id)
  offline(id): status!=1 fail; updateOne(status=2); log; evict
  setDefault(id): get→null fail; type==2 fail(测试方案不可设默认); status!=1 fail; clearOldDefault(id); updateOne(is_default=true); log; evictMallPlan(订阅该 plan 的 mallId 集合)
  save(req):   校验 routes[].routeId 存在; 同 plan 内 capabilityId 唯一

SubscriptionService:
  subscribe(mallId, planId): plan status!=1 fail; getEffectiveByMall(mallId) 存在则 deactivateByMall; 新建 status=1; log(SUBSCRIBE); evictMallPlan(mallId)
  unsubscribe(mallId): getEffectiveByMall→null fail(无生效订阅); updateOne(status=0); log(UNSUBSCRIBE); evictMallPlan
```

save 方法的变更日志：保存接口（新增/更新）在调用 Repository 的 insert/updateOne 成功后，异步 record(CREATE 或 UPDATE)。UPDATE 时需对比 before/after 算 changedFields。Service 自身不构建 Update/Query，只传 request 参数给 Repository 方法。

## 5. DTO、MapStruct、Controller

### Request（放 `com.jd.mallcoo.contract` 包，禁用 `@Field`）

各实体分页 Request 继承 BasePageRequest（已有 lastId/pageIndex/pageSize）：
```
FieldPageListRequest        + code/name/dataType 可选筛选
CapabilityPageListRequest   + code/status
VersionPageListRequest      + status/modelName/capabilityId
RoutePageListRequest        + capabilityId/status
PlanPageListRequest         + status/type
SubscriptionPageListRequest + mallId/planId/status
ChangeLogPageListRequest    + entityType/entityId/changeType/startTime/endTime
```

各实体 Save Request（含 @Validated）：
```
FieldSaveRequest           id(可选)/code @NotNull/name @NotBlank/dataType @NotBlank/outField @NotBlank/description
CapabilitySaveRequest      id/code @NotBlank/name @NotBlank/fieldCodes @NotEmpty/description
VersionSaveRequest         id/capabilityIds/fieldCodes/version @NotBlank/modelName @NotBlank/apiUrl @NotBlank/apiKey @NotBlank/rateLimit/connectTimeout/readTimeout/description/status
RouteSaveRequest           id/capabilityId @NotNull/name @NotBlank/version @NotBlank/fields @NotEmpty/description
PlanSaveRequest            id/name @NotBlank/version @NotBlank/routes @NotEmpty/type @NotNull/description
SubscriptionSaveRequest    mallId @NotNull/mallName @NotBlank/planId @NotNull/description
```

### 响应 Vo（放 `com.jd.mallcoo.contract.vo` 包）

```
FieldVo / CapabilityVo / VersionVo / RouteVo / PlanVo / SubscriptionVo / ChangeLogVo
```
字段与实体一致，RouteVo 含 fields[]，PlanVo 含 routes[]。

### MapStruct Mapper（放 `com.jd.mallcoo.objmapping` 包）

```
FieldMapping.INSTANCE.toVo(entity) / toEntity(req) / toVoList(list)
CapabilityMapping / VersionMapping / RouteMapping / PlanMapping / SubscriptionMapping / ChangeLogMapping
```
`@Mapper` 接口，`INSTANCE = Mappers.getMapper(...)`。List<Integer>/List<Long> 数组字段直接映射。

### Controller（放 `com.jd.mallcoo.controller` 包，只调 Service，`@Validated`）

```
FieldController       /api/v1/model/field          pageList | save
CapabilityController  /api/v1/model/capability     pageList | save
VersionController     /api/v1/model/version        pageList | save | online | disable | delete
RouteController       /api/v1/model/route          pageList | save | online | disable
PlanController        /api/v1/model/plan           pageList | save | online | disable | setDefault
SubscriptionController/api/v1/model/subscription   pageList | subscribe | unsubscribe
ChangeLogController   /api/v1/model/change-log     pageList
```

> 识别元数据查询接口（README §8 的 `/api/v1/model/metadata/*`）属于 inference-gateway 变更范围（读取 m_recognition_metadata 集合），不在 config-master-data 内，本变更不创建 MetadataController。

权限注解：`PermissionConstant` 当前是空类且未见现有权限拦截机制，本期仅在 PermissionConstant 中定义 12 个权限码常量，Controller 方法暂不强制标注权限拦截（待权限框架接入后再加）。

## 6. Redis Key、缓存清理与边界条件

### RedisKeyConstant（放 `mc-model-engine-common` 的 `com.jd.mallcoo.common.constant` 包）

```
public static final String MODEL_KEY_PREFIX = "model:";
public static final String MODEL_MALL_PLAN_PREFIX = "model:mall_plan:";
public static final String MODEL_PLAN_ROUTING_PREFIX = "model:plan_routing:";

public static String buildMallPlanKey(Long mallId) {
    return MODEL_MALL_PLAN_PREFIX + Convert.toStr(mallId);
}
public static String buildPlanRoutingKey(Long planId) {
    return MODEL_PLAN_ROUTING_PREFIX + Convert.toStr(planId);
}
```

### 缓存清理调用链（CacheInvalidationService 内部，全量 TryUtil.runQuietly 包裹）

```
版本变更 → evictPlansByVersionId(versionId):
    routes = RouteRepository.getRoutesReferencingVersion(versionId)
    routeIds = routes.map(id)
    plans = PlanRepository.getPlansReferencingRoute(any of routeIds)
    plans.forEach(p -> redisTemplate.delete(buildPlanRoutingKey(p.id)))

路由变更 → evictPlansByRouteId(routeId):
    plans = PlanRepository.getPlansReferencingRoute(routeId)
    plans.forEach(p -> redisTemplate.delete(buildPlanRoutingKey(p.id)))

方案变更 → evictPlanRouting(planId):
    redisTemplate.delete(buildPlanRoutingKey(planId))

订阅变更 / 设默认 → evictMallPlan(mallId):
    redisTemplate.delete(buildMallPlanKey(mallId))
```

### 边界条件处理

1. **空集合保护**：反查返回空 plan/route 列表时，不执行 delete（`CollUtil.isEmpty` 判断），无空指针。
2. **Redis 不可用**：`TryUtil.runQuietly` 吞异常，记 WARN 日志 `log.warn("缓存清理失败 key={}", key, e)`，不阻断配置变更主流程。key 不存在时 `delete` 本身幂等不报错。
3. **缓存与飞行中请求竞态**：配置变更清缓存后，识别网关飞行中请求可能用旧路由快照完成——符合 README §14.4 最终一致性策略，本变更只清缓存不回滚飞行请求。
4. **变更日志异步丢失**：服务重启时未写完的 change_log 会丢失。可接受（审计日志非强一致要求）；若关键操作需保证，可在 verify 阶段补对账。降级路径明确。
5. **PlanService.setDefault 影响兜底**：设默认会改变所有无订阅商场的兜底方案，需清已订阅 mallId 集合的 mall_plan key（无订阅商场的 mall_plan key 不会被写入，兜底逻辑在识别网关不缓存，下次请求回源兜底自然取新默认）。

## 7. 错误码、测试策略、风险

### 新增 CodeEnum 错误码（MODEL_* 段，放 common 的 CodeEnum）

```
MODEL_FIELD_CODE_DUPLICATE(2101, "字段code已存在")
MODEL_FIELD_DATA_TYPE_INVALID(2102, "字段数据类型非法")
MODEL_CAPABILITY_CODE_DUPLICATE(2103, "能力域code已存在")
MODEL_FIELD_NOT_EXIST(2104, "引用字段不存在")
MODEL_VERSION_NOT_ONLINE(2105, "引用版本未上线")
MODEL_VERSION_ONLINE_DELETE_FORBIDDEN(2106, "上线版本不可删除，请先停用")
MODEL_ROUTE_ONLINE_EXISTS(2107, "该能力域已有上线模板，请先停用")
MODEL_ROUTE_FIELD_NOT_IN_CAPABILITY(2108, "字段不属于该能力域")
MODEL_PLAN_ROUTE_NOT_EXIST(2109, "引用路由模板不存在")
MODEL_PLAN_CAPABILITY_DUPLICATE(2110, "方案内同一能力域路由重复")
MODEL_PLAN_TEST_DEFAULT_FORBIDDEN(2111, "测试方案不可设默认")
MODEL_SUBSCRIPTION_PLAN_NOT_ONLINE(2112, "订阅方案未上线")
MODEL_SUBSCRIPTION_NO_EFFECTIVE(2113, "无生效订阅")
MODEL_ENTITY_NOT_EXIST(2114, "配置实体不存在")
MODEL_STATUS_TRANSITION_INVALID(2115, "状态流转非法")
```

集中在一个码段，前端可按码区分错误类型。Service 内 `BizResultUtil.fail(CodeEnum.MODEL_*)`。

### 测试策略（集成测试连现有测试库实例）

- 在 `mc-model-engine-mp/src/test/java` 新建测试目录，配 `application-test.properties` 指向测试 MongoDB + Redis 实例
- 测试类用 `@SpringBootTest` + 自定义 profile，连真实测试库（非 mock）
- 覆盖核心约束：每能力域唯一上线模板、默认方案唯一+测试方案不可设默认、每商场唯一生效订阅+切换、版本状态流转、变更日志写入、缓存 key 清理
- 测试数据隔离：每个测试用例用唯一 mallId/code 前缀，测试后清理（`@AfterEach` 删测试数据）
- 非核心 CRUD 不逐一写集成测试，靠核心约束测试 + 全量编译 + 人工 curl 覆盖

### 风险与缓解

1. **集成测试库依赖外部环境** → application-test.properties 占位符注入，CI/本地需保证测试库可达；测试不可达时 build 阶段先 `mvn -DskipTests compile` 保证编译，集成测试在 verify 阶段单独跑
2. **变更日志异步丢失** → 主操作成功即返回，change_log 异步写；丢失风险可接受（审计非强一致）；verify 阶段可抽样对账
3. **capability_ids 改数组偏离 README** → 回写 README §10.3 + version spec + design.md 决策2（Spec Patch）
4. **mp 包结构偏离 directory-structure.md** → 回写修正 directory-structure.md 规范
5. **MongoRepository 外部 jar 方法签名未实测** → build 阶段首次编译验证 insert/updateOne/findOneAndUpdate/getPage 等方法签名，若不一致即时调整

## Spec Patch 清单

需回写 OpenSpec delta spec 与项目规范：

1. **version spec / design.md 决策2**：version.capabilityIds 改为 `List<Long>`、fieldCodes 改为 `List<Integer>`（原 String JSON）
2. **README §10.3**：version 表结构 capability_ids/field_codes 类型从 String(JSON) 改为数组
3. **directory-structure.md**：mp 模块包结构说明改为"沿用扁平包（controller/service/repository/contract/objmapping/utils），不强制 host/core/contract 三层"
