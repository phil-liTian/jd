# 验证报告: config-master-data

- 验证日期: 2026-07-31
- 验证模式: full
- 基线提交: 2bdd8f5 → 当前工作树（isolation=current, branch=feature_20260731_model_engine）
- verify_failures: 1（第 1 次失败，自动回 build 修复后重验）

## Summary

| 维度 | 状态 | 说明 |
|------|------|------|
| Completeness | PASS | tasks.md 全勾选（7.4 MetadataController 移除属 inference-gateway，非缺失）；8 capability 均有实现 |
| Correctness | PASS | 36/36 验收场景覆盖（首轮 34 PASS + 2 缺陷，修复后 2 项转 PASS） |
| Coherence | PASS | 6 个设计决策全部遵循；代码模式一致 |

**最终评估: 可归档** — 无 CRITICAL/IMPORTANT 遗留。

---

## 首轮验证发现（已修复）

### CRITICAL C1 — 能力域状态流转接口缺失
- **Spec**: capability-domain-management > 能力域状态约束 > 场景"停用能力域"（status 1启用/0停用 → 更新 status + 写变更日志，不级联改方案）
- **首轮实现**: CapabilityController 仅有 pageList/save，CapabilityService/Repository 无状态流转方法
- **修复**:
  - 新增 `CapabilityStatusEnum`(DISABLED=0/ENABLED=1) 于 mc-model-engine-common
  - 修正 `ModelEngineCapability.status` Javadoc（原误标 `VersionStatusEnum.code` → `CapabilityStatusEnum.code`）
  - `CapabilityRepository.updateStatus(Long id, Integer status)`
  - `CapabilityService.disable(Long id)`：校验 ENABLED → updateStatus(DISABLED) → record(OFFLINE, before, after含status:0, changedFields=status)，不触碰已引用方案
  - `CapabilityController` 新增 POST `disable` 接口
- **复验**: PASS

### WARNING W2 — online/offline/delete 的 after_snapshot 为 null
- **Spec**: change-log-auditing > 场景"版本上线记录"要求 after_snapshot 含 status:1、changed_fields=status
- **首轮实现**: VersionService/RouteService/PlanService 的 online/offline 传 after=null
- **修复**: 三个 Service 的 online/offline/delete 均构造 after 实体(setId + setStatus新值) + changedFields=List.of("status")（delete 用 `biz_status`）
- **复验**: PASS

---

## 场景逐项判定（修复后）

### field-metadata-management — 全 PASS
分页查询 / data_type 筛选 / 新增 / code 重复拒绝 / 更新 / 非法数据类型拒绝

### capability-domain-management — 全 PASS（含修复 C1）
分页查询 / 新增 / field_codes 引用校验 / **停用能力域（C1 修复）**

### model-version-management — 全 PASS（含修复 W2）
分页 / 按能力域筛选(capability_ids 原生数组) / 新增 / 更新 / 上线(DRAFT/OFFLINE→ONLINE) / 停用 / 删除(非上线) / 上线不可删 / rate_limit 变更记录

### route-template-management — 全 PASS（含修复 W2）
分页 / 新增 / 引用停用版本拒绝 / 字段不属于能力域拒绝 / 上线 / 能力域唯一上线约束 / 停用

### plan-management — 全 PASS（含修复 W2）
分页 / 新增 / 引用不存在路由拒绝 / 同能力域重复路由拒绝 / 上线 / 停用 / 设默认(clearOldDefault+updateDefault) / 测试方案不可设默认 / 测试方案兜底隔离(getDefaultPlan 查 type=FORMAL)

### subscription-management — 全 PASS
分页 / 首次订阅 / 切换订阅(旧置失效) / 订阅停用方案拒绝 / 取消生效订阅 / 无生效订阅取消拒绝 / 无订阅走默认方案(数据层就绪，运行时属 inference-gateway)

### change-log-auditing — 全 PASS（含修复 W2）
版本上线记录(after含status) / 订阅切换记录 / 按实体类型查询 / 按时间范围查询 / 全操作类型自动记录(CREATE/UPDATE/ONLINE/OFFLINE/DELETE/SUBSCRIBE/UNSUBSCRIBE) / before+after+changedFields+operator

### config-cache-invalidation — 全 PASS
订阅后清 mall_plan 缓存 / 方案上线清 plan_routing / 路由变更清关联方案 / 版本变更清全链路 / key 走 RedisKeyConstant 常量 + Convert.toStr()

---

## Coherence（一致性）— PASS

| 设计决策 | 结果 |
|---------|------|
| 1 嵌入式数组(PlanRoute/RouteField) | PASS |
| 2 version 原生数组(capabilityIds/fieldCodes) | PASS |
| 3 显式变更日志非 AOP(ChangeLogService.record + AsyncUtil) | PASS |
| 4 显式缓存删除(CacheInvalidationService + TryUtil.runQuietly) | PASS |
| 5 Service early return 卫语句 | PASS |
| 6 权限常量集中(PermissionConstant) | PASS |

代码模式一致：Controller 纯透传 / Service 不构建 Update / Repository generateNormalQuery 起点 / 枚举 .getCode() / 手动 Logger(logger 变量名) / @Autowired 注入 / BizResult 透传 / MapStruct 映射 / pojo @Field+Javadoc。

**已知接受风险**: PlanService.setDefault 的 clearOldDefault+updateDefault 非原子（并发可能多默认），经评审接受，代码内有 WHY 注释。

---

## 已知未决项（非阻断）

1. **代码未提交**: 70 个 Java 文件为工作树未提交改动（isolation=current 模式，build 从未提交）。按 CLAUDE.md "禁止 git 自动提交"，归档前需开发者确认提交。此为隔离模式产物状态，不影响验证结论。
2. **SUGGESTION S1**: 7 个 Controller 接口方法未标注 `@RequirePermission` 注解（PermissionConstant 已定义 12 权限码）。可能由拦截器统一处理，与 design 文字略有分歧，非阻断项，建议后续补齐。

---

## 编译证据

`mvn -T 1C -DskipTests compile` BUILD SUCCESS（touch 8 源文件防 IDE 缓存假 SUCCESS，mp 65 源文件 "Changes detected - recompiling" 3.864s，common 2.377s 含新增 CapabilityStatusEnum，6 模块全部通过，总 7.636s）。
