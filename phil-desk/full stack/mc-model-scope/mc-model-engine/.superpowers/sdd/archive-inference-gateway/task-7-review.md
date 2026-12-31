# Task 7 Review — Controller 层 + PermissionConstant

> Reviewer: inline (主会话内联审查，reviewer subagent 两次 API 422 失败后降级)
> Date: 2026-07-31
> Base commit: 2bdd8f5
> Files reviewed: PermissionConstant + 7 Controller（全量读取源码，diff 包因 git 在非仓库目录执行失败不可用，改用 Read + codegraph 交叉验证）

---

## 一、Spec 合规检查

### 1.1 PermissionConstant 12 个权限码常量（Step 1）

| 类别 | 常量 | 值 | 结论 |
|------|------|-----|------|
| 字段管理 | MODEL_FIELD_LIST / MODEL_FIELD_EDIT | ✅ | ✅ |
| 能力域管理 | MODEL_CAPABILITY_LIST / MODEL_CAPABILITY_EDIT | ✅ | ✅ |
| 版本管理 | MODEL_VERSION_LIST / MODEL_VERSION_EDIT | ✅ | ✅ |
| 路由模板管理 | MODEL_ROUTE_LIST / MODEL_ROUTE_EDIT | ✅ | ✅ |
| 方案管理 | MODEL_PLAN_LIST / MODEL_PLAN_EDIT | ✅ | ✅ |
| 订阅管理 | MODEL_SUBSCRIPTION_MANAGE | ✅ | ✅ |
| 元数据查询 | MODEL_METADATA_LIST | ✅ | ✅ |

12 个常量全部填充，值与常量名一致（brief 明确要求此写法）。**结论：✅ 合规**

### 1.2 7 个 Controller 路由 + 方法矩阵

| Controller | @RequestMapping | 方法 | @Tag | 结论 |
|-----------|-----------------|------|------|------|
| FieldController | api/v1/model/field | pageList + save | ✅ | ✅ |
| CapabilityController | api/v1/model/capability | pageList + save | ✅ | ✅ |
| VersionController | api/v1/model/version | pageList + save + online + disable + delete | ✅ | ✅ |
| RouteController | api/v1/model/route | pageList + save + online + disable | ✅ | ✅ |
| PlanController | api/v1/model/plan | pageList + save + online + disable + setDefault | ✅ | ✅ |
| SubscriptionController | api/v1/model/subscription | pageList + subscribe + unsubscribe | ✅ | ✅ |
| ChangeLogController | api/v1/model/change-log | pageList | ✅ | ✅ |

7 个路由路径全部唯一，方法集合与 brief Step 2-8 完全一致。**结论：✅ 合规**

### 1.3 disable → offline 映射（brief Step 4/5/6 关键约束）

| Controller | disable 方法体 | 结论 |
|-----------|---------------|------|
| VersionController:53 | `return versionService.offline(id);` | ✅ |
| RouteController:53 | `return routeService.offline(id);` | ✅ |
| PlanController:53 | `return planService.offline(id);` | ✅ |

3 个 disable 端点全部映射到 Service 的 offline 方法。**结论：✅ 合规**

### 1.4 @Validated 标注（brief 关键约束）

| 方法 | @Validated | 结论 |
|------|-----------|------|
| 5 个 save（Field/Capability/Version/Route/Plan） | ✅ 标注 | ✅ |
| subscribe（SubscriptionSaveRequest） | ✅ 标注 | ✅ |
| 7 个 pageList | 不加 | ✅ |
| online/disable/delete/setDefault/unsubscribe | 不加（@RequestParam Long） | ✅ |

save 类 Request 标注 @Validated，pageList 不加。**结论：✅ 合规**

### 1.5 Service 签名匹配（codegraph 交叉验证）

通过 codegraph_explore 确认 8 个 Service 的 public 方法签名：

| Controller 调用 | Service 方法存在 | 签名匹配 |
|----------------|-----------------|---------|
| fieldService.getPageList(FieldPageListRequest) | ✅ | ✅ |
| fieldService.save(FieldSaveRequest) | ✅ | ✅ |
| capabilityService.getPageList / save | ✅ | ✅ |
| versionService.getPageList / save / online(Long) / offline(Long) / delete(Long) | ✅ | ✅ |
| routeService.getPageList / save / online(Long) / offline(Long) | ✅ | ✅ |
| planService.getPageList / save / online(Long) / offline(Long) / setDefault(Long) | ✅ | ✅ |
| subscriptionService.getPageList / subscribe(SubscriptionSaveRequest) / unsubscribe(Long) | ✅ | ✅ |
| changeLogService.getPageList(ChangeLogPageListRequest) | ✅ (Task 4 已实现) | ✅ |

**结论：✅ 全部匹配**

### Spec 合规总结

**✅ 全部 spec 检查项通过**

---

## 二、代码质量检查

### 2.1 Critical（0 项）

无 Critical 问题。

### 2.2 Important（0 项）

无 Important 问题。

### 2.3 Minor（1 项）

**M-1: @RequestMapping 路径无前导斜杠**

- 文件：7 个 Controller 的 `@RequestMapping("api/v1/model/...")`
- 问题：路径字符串无前导 `/`（如 `"api/v1/model/field"` 而非 `"/api/v1/model/field"`）。RESTful 惯例通常加前导斜杠。
- 说明：brief Step 2 代码模板明确给出无前导斜杠写法，实现者照做，非实现者偏差。Spring 会自动处理无前导斜杠路径，功能不受影响。
- 建议：可选统一加前导斜杠，但属风格统一，不阻塞。
- 影响：无功能影响。

### 2.4 质量规约逐项确认

| 检查项 | 结论 | 说明 |
|--------|------|------|
| Controller 只调 Service，无业务逻辑 | ✅ | 所有方法体单行 `return xxxService.method(...)` |
| Controller 无 DB 操作 | ✅ | 零 mongoTemplate / Repository 直接调用 |
| import 正确 | ✅ | BizResult 统一来自 com.jd.mallcoo.rpc.rest.entity.BizResult；brief 模板多余的 BizResultUtil import 实现者正确移除 |
| 类名全局唯一 | ✅ | 7 个新 Controller 与 3 模块 TestController 无冲突（codegraph callers 确认） |
| 路由无重复 | ✅ | 7 个 @RequestMapping 路径全部不同 |
| @Autowired 字段注入 | ✅ | 7 个 Controller 全部使用 |
| @RestController + @Tag | ✅ | 全部标注，参照 TestController 模式 |
| @Validated 标注位置 | ✅ | save 类标注，pageList 不加 |
| POJO 布尔禁 is 前缀 | ✅ | 无布尔字段 |
| DTO/Request 禁用 @Field | ✅ | Controller 不涉及 @Field |

---

## 三、Cannot Verify 项

| # | 项 | 原因与处置 |
|---|----|----------|
| 1 | 编译验证 | diff 包失败无法交叉验证。但实现者报告两次 BUILD SUCCESS（65 源文件，3.983s + touch 2.987s），且源码全量读取 + Service 签名 codegraph 匹配 + import 正确，可信度高。Task 8 全量编译将最终确认。 |

---

## 四、总结

### Spec 合规：✅ PASS

PermissionConstant 12 权限码 + 7 Controller 路由/方法/disable→offline 映射/@Validated 标注全部符合 brief。

### 代码质量：Approved

- Critical: 0
- Important: 0
- Minor: 1（M-1 路径无前导斜杠，brief 明确如此，非实现者问题）
- Cannot verify: 1（编译，Task 8 全量编译确认）

Controller 层是薄层机械代码，实现质量高，Service-Controller 职责边界零违规，项目强制规约全部满足。审查通过，进入 Task 8 全量编译验证。
