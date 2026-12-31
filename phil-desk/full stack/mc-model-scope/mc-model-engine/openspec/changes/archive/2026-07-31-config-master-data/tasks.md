## 1. 公共基础设施

- [x] 1.1 在 model-engine-common 的 RedisKeyConstant 新增 model: 前缀常量（MODEL_MALL_PLAN_PREFIX、MODEL_PLAN_ROUTING_PREFIX）及 key 构建方法
- [x] 1.2 在 model-engine-mp-host 新增权限常量类，定义 12 个权限码（MODEL_FIELD_LIST/EDIT、MODEL_CAPABILITY_LIST/EDIT、MODEL_VERSION_LIST/EDIT、MODEL_ROUTE_LIST/EDIT、MODEL_PLAN_LIST/EDIT、MODEL_SUBSCRIPTION_MANAGE、MODEL_METADATA_LIST）
- [x] 1.3 在 model-engine-enums 新增 ModelFieldEnum（21 个预置字段 code，101-701）与实体状态枚举（VersionStatusEnum 0/1/2/3、RouteStatusEnum 0/1/2、PlanStatusEnum 0/1/2、PlanTypeEnum 1/2、SubscriptionStatusEnum 0/1、EntityTypeEnum、ChangeTypeEnum）

## 2. 实体定义（model-engine-pojo）

- [x] 2.1 新增 ModelEngineField 实体（_id/code/name/data_type/out_field/description + 审计列），@Field 映射 snake_case
- [x] 2.2 新增 ModelEngineCapability 实体（含嵌入式 field_codes: List<Integer> + status + 审计列）
- [x] 2.3 新增 ModelEngineVersion 实体（capability_ids: List<Long>/field_codes: List<Integer> 原生数组、version/external_version/model_name/api_url/api_key/rate_limit/connect_timeout/read_timeout/status + 审计列）
- [x] 2.4 新增 ModelEngineRoute 实体（capability_id/name/version/description + 嵌入式 fields: List<RouteField>（field_code/model_version_id）+ status + 审计列）
- [x] 2.5 新增 ModelEnginePlan 实体（name/version/description + 嵌入式 routes: List<PlanRoute>（capability_id/route_id）+ is_default/type/status + 审计列）
- [x] 2.6 新增 ModelEngineSubscription 实体（mall_id/mall_name/plan_id/description/effective_time/status + 审计列）
- [x] 2.7 新增 ModelEngineChangeLog 实体（entity_type/entity_id/change_type/before_snapshot/after_snapshot/changed_fields/operator/create_time）
- [x] 2.8 新增嵌入式子文档类 RouteField（field_code/model_version_id）与 PlanRoute（capability_id/route_id）

## 3. mp-core Repository 层

- [x] 3.1 新增 ModelEngineFieldRepository（继承 BaseRepository，getByCode、分页查询）
- [x] 3.2 新增 ModelEngineCapabilityRepository（分页查询、getByCode）
- [x] 3.3 新增 ModelEngineVersionRepository（分页查询按 capability_ids 含某 ID 过滤、状态更新 updateOne）
- [x] 3.4 新增 ModelEngineRouteRepository（按 capability_id+status 查上线模板、分页查询）
- [x] 3.5 新增 ModelEnginePlanRepository（查默认方案 type=1&is_default=true&status=1、查引用某 route_id 的方案、设默认时取消旧默认 updateOne）
- [x] 3.6 新增 ModelEngineSubscriptionRepository（按 mall_id+status=1 查生效订阅、切换时旧订阅置失效 updateOne）
- [x] 3.7 新增 ModelEngineChangeLogRepository（分页查询按 entity_type/entity_id/change_type/时间范围，create_time 倒序，insert 单条）

## 4. mp-core Service 层（含状态流转与变更日志）

- [x] 4.1 新增 ChangeLogService.record(entityType, entityId, changeType, before, after, changedFields) 通用记录方法
- [x] 4.2 新增 FieldService（分页查询、保存含 code 唯一校验、变更日志）
- [x] 4.3 新增 CapabilityService（分页查询、保存含 field_codes 引用校验、变更日志）
- [x] 4.4 新增 VersionService（分页查询、保存、上线/停用/删除状态流转校验 + 变更日志 + 清 plan_routing 缓存；rate_limit 变更记录）
- [x] 4.5 新增 RouteService（分页查询、保存含 fields 引用校验（版本上线状态+字段属能力域）、上线/停用状态流转 + 每能力域唯一上线约束 + 变更日志 + 清关联方案 plan_routing 缓存）
- [x] 4.6 新增 PlanService（分页查询、保存含 routes 引用校验（route 存在+同 capability_id 唯一）、上线/停用 + 变更日志 + 清 plan_routing 缓存、setDefault 含默认唯一约束 + 测试方案约束 + 变更日志 + 清 mall_plan 缓存）
- [x] 4.7 新增 SubscriptionService（分页查询、subscribe 含每商场唯一生效+方案上线校验+旧订阅置失效+变更日志+清 mall_plan 缓存、unsubscribe 含无生效校验+变更日志+清 mall_plan 缓存）
- [x] 4.8 新增 CacheInvalidationService（封装 mall_plan/plan_routing key 删除，TryUtil.runQuietly 包裹，用 RedisKeyConstant 构建 key）

## 5. mp-core objmapping 层

- [x] 5.1 新增 FieldMapping（ModelEngineField ↔ FieldDto/FieldPageListRequest）
- [x] 5.2 新增 CapabilityMapping、VersionMapping、RouteMapping、PlanMapping、SubscriptionMapping、ChangeLogMapping（各 Entity ↔ DTO/Request）

## 6. mp-contract DTO 层

- [x] 6.1 新增各实体分页 Request（继承 BasePageRequest）与 Response DTO：FieldDto/CapabilityDto/VersionDto/RouteDto/PlanDto/SubscriptionDto/ChangeLogDto
- [x] 6.2 新增各实体 Save Request（含 @Validated 校验注解，如 mallId/planId @NotNull、名称 @NotBlank）

## 7. mp-host Controller 层

- [x] 7.1 新增 FieldController（/api/v1/model/field/pageList、save，@Validated，权限注解）
- [x] 7.2 新增 CapabilityController、VersionController（含 online/disable/delete）、RouteController（含 online/disable）
- [x] 7.3 新增 PlanController（含 online/disable/setDefault）、SubscriptionController（含 subscribe/unsubscribe）、ChangeLogController（pageList）

> 注：MetadataController 占位（/api/v1/model/metadata/*）属于元数据查询接口，将在 inference-gateway change 中实现，不在本 change 范围。

## 8. 编译验证

- [x] 8.1 根目录 mvn -T 1C -DskipTests compile 全量编译通过
- [x] 8.2 触碰变更的源文件后重编确认无 IDE 缓存假 SUCCESS

## 9. 最终代码审查结果（review_mode=standard）

审查基线：2bdd8f5 → 当前工作树（69 文件 / 4746 行）。审查报告见 `.superpowers/sdd/final-review.md`。

**已修复（Critical + Important）**：
- Critical #1 PlanService.setDefault 并发竞态 — 详见下方"接受风险"。
- Important #2 CapabilityService.update after 快照未 setId — 已补 `after.setId(request.getId())`。
- Important #3 VersionRepository/FieldRepository deleteLogic 魔数 3 — 已替换为 `BizStatusEnum.DELETED.getCode()` 并补 import。
- Important #4 SubscriptionService.subscribe 旧订阅 after 快照为 null — 已构造 after 实体（复制 id/业务字段 + status=INEFFECTIVE）。
- Important #5 PlanService.save update 路径 after 快照 defaultFlag 为 null — 已补 `after.setDefaultFlag(before.getDefaultFlag())`。
- Minor #6 PlanService.setDefault changedFields 命名不一致 — 已由 `"is_default"` 改为 `"defaultFlag"`。
- Minor #7 FieldService.getPageList 中间变量 — 已改为内联返回 Pager。

**接受风险（Critical #1）**：
PlanService.setDefault 的 `clearOldDefault + updateDefault` 两步非原子，并发 setDefault 理论上可能产生多个默认方案。经评审决定接受该并发风险，不做加锁或唯一索引兜底。理由：本接口为低频后台运营操作（非高并发 C 端路径），并发触发概率极低；且 `getDefaultPlan` 使用 `super.get` 只取首条，多默认时不影响调用方语义。已在 PlanService.setDefault 代码内添加 WHY 注释记录该已知限制。

**接受的 Minor（不修复，记录理由）**：
- Minor #8 RouteService.save 能力域不存在的错误码 `MODEL_ENTITY_NOT_EXIST` 语义较泛 — 接受现状，不新增 `MODEL_CAPABILITY_NOT_EXIST` 专用错误码。理由：该错误码在配置域上下文已足够区分，新增专用码属可选优化，不阻塞合并；如后续调用方反馈语义不清再补。

修复后全量编译 `mvn -T 1C -DskipTests compile` BUILD SUCCESS（touch 防缓存，mp 65 源文件真实重编译 4.200s，6 模块全部通过）。

**Verify 阶段回 build 修复（verify_failures=1）**：

完整验证发现 1 CRITICAL + 1 WARNING，执行 verify-fail 回 build 修复：
- CRITICAL C1 能力域状态流转接口缺失 — capability-spec 要求"停用能力域"场景，但 CapabilityController/Service/Repository 均无状态流转。已修复：新增 `CapabilityStatusEnum`(DISABLED=0/ENABLED=1)，修正 ModelEngineCapability.status Javadoc（原误标 VersionStatusEnum），新增 `CapabilityRepository.updateStatus`、`CapabilityService.disable`、`CapabilityController.disable` 接口，停用写变更日志(OFFLINE, before/after含status, changedFields=status)。spec 要求"不级联修改方案"，实现不触碰已引用方案。
- WARNING W2 online/offline/delete 的 after_snapshot 为 null — change-log spec 要求 after_snapshot 含新 status、changed_fields=status。已修复 VersionService/RouteService/PlanService 的 online/offline（delete 也补 after + changedFields=biz_status）：构造 after 实体(setId+setStatus) + changedFields=List.of("status")。

修复后全量编译 BUILD SUCCESS（touch 8 个源文件防缓存，mp 65 源文件 "Changes detected - recompiling" 3.864s，common 2.377s 含新增枚举，6 模块全部通过，总 7.636s）。
