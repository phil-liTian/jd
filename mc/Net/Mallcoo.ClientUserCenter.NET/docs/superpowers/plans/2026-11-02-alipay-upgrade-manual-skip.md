# 支付宝升级失败明细人工跳过 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** 为当前第二版升级任务的失败明细提供逐条人工跳过，保存操作历史并可靠归集日志和统计。

**Architecture:** MP Business编排控制租约和校验，共享Store以同一Mongo事务完成父任务真实写入CAS、配置fence与明细/历史/回执CAS。现有Maintain在确认回执前幂等补写操作日志，失败/暂停任务保持状态。页面使用已有jQuery、Bootstrap和Razor。

**Tech Stack:** .NET 6、MongoDB Driver、jQuery 1.10.2、Bootstrap 3、xUnit、Node内置测试。

## Global Constraints

- 遵守已确认设计 `docs/superpowers/specs/2026-11-02-alipay-upgrade-manual-skip-design.md`。
- 仅当前模型2任务、配置30、状态20/21/22且非步骤5；仅已归集、无有效明细租约的失败记录。
- 原错误、远端尝试数、迁移/补偿/回滚证据保留；回执 `Fail=-1, Skipped=1`。
- 逐条操作，原因去空白后1至500字符，POST、防伪令牌、服务器操作者、已有工具授权。
- 不自动恢复21/22，不调用OP，不直接切换CardVersion，不提供撤销或回滚失败跳过。
- 所有.NET构建与测试由主代理依次运行；页面协作者只运行Node检查。

---

### Task 1: 明细处置与历史可靠保存（主代理）

**Files:**
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeManualOperation.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPay/AliPayCardUpgradeManualSkipRules.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPay/IAliPayCardUpgradeManualSkipStore.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPay/AliPayCardUpgradeStore.ManualSkip.cs`
- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.Business/AliPay/AliPayCardUpgradeManualSkipBusiness.cs`
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeDetail.cs`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.Business/AliPay/AliPayCardUpgradeDetailQuery.cs`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayCardUpgradeManualSkipStoreTests.cs`
- Test: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/AliPayCardUpgradeManualSkipBusinessTests.cs`

**Interfaces:**
- `AliPayCardUpgradeDetail.ManualOperations: List<AliPayCardUpgradeManualOperation>`；历史包含ID、LogID、ReceiptID、OperatorID、Operator、Time、Reason、BeforeState/Outcome、AfterState/Outcome、Error。
- `AliPayCardUpgradeManualSkipBusiness.SkipAsync(long taskId, long detailId, string reason, long operatorId, string operatorName): Task<string>`；null成功，文本为业务拒绝。
- `AliPayCardUpgradeManualSkipRules.CanControl(task, config): bool`；页面可复用。
- `AliPayCardUpgradeManualSkipRules.WasUpgradeFailed(detail): bool`；供回滚保留原失败语义。

- [x] 写失败测试：状态限制、历史BSON、CAS/回执、并发重推、重复请求、租约释放。
- [x] 运行Service/MP新增测试，记录功能缺失的RED，再实现上述接口。
- [x] 测试断言 `Fail=-1, Skipped=1, ProcessedCount=0, SuccessCount=0`，原LastError和RemoteAttemptCount未被更新，人工历史与PendingStatistics同一更新。
- [x] Store使用Primary和majority；控制租约内复核配置并更新fence；日志ID使用已有 `CreateIncIDAsync` 分配。

```csharp
var receipt = new AliPayCardUpgradeStatistics {
    ID = detail.ID + ":" + (detail.ReceiptSequence + 1),
    Sequence = detail.ReceiptSequence + 1, Fail = -1, Skipped = 1
};
```

### Task 2: 回执确认与回滚语义（主代理）

**Files:**
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPay/AliPayCardUpgradeStore.Maintenance.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/AliPayCardRollbackExecutor.cs`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayCardUpgradeManualSkipStoreTests.cs`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayCardRollbackExecutorTests.cs`

- [x] 写并验证日志失败/成功后确认中断的回执恢复测试；此组未单独留存RED证据。
- [x] 使用人工历史稳定LogID在已有升级日志集合中幂等写入；失败时保留统计回执。
- [x] 在 `AcknowledgeReceiptAsync` 的回执pull前执行人工日志投影，投影后再次核验父租约；旧回执已pull时不重复计数。
- [x] 回滚缺卡判定调用 `WasUpgradeFailed`，保留已人工跳过明细的原失败事实；迁移证据仍优先。

```csharp
Assert.True(owner.StatisticsPending);
Assert.Single(owner.PendingStatistics);
Assert.Single(owner.ManualOperations);
```

### Task 3: MP接口、按钮与历史展示（页面协作者）

**Files:**
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/DevConfigController.cs`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/FailedDetailListView.cshtml`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeDetail.cshtml`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/UpgradeDetailView.cshtml`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/devconfig/alipaycardupgrade.js`
- Test: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/alipaycardupgrade.test.cjs`
- Test: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/AliPayCardUpgradeManualSkipViewTests.cs`

**Interfaces:**
- POST `/DevConfig/SkipFailedDetail`，参数 `taskId, detailId, reason`，返回 `{success, err, msg}`。
- Controller调用Task 1的 `SkipAsync`，操作者来自 `Operator()`。
- `ViewBag.CanSkip` 由 `CanControl(task, config)`计算；详情历史使用Task 1字段。
- JS按钮使用 `data-skip-detail-id`，与已有查看明细事件选择器分开；长ID始终作为字符串。

- [x] 先增加Node失败测试：必填/长度、字符串ID、防伪令牌、防重复、失败重试与成功刷新。
- [x] 每行仅允许操作时显示“人工跳过”，Bootstrap弹窗展示身份与原错误，原因maxlength500。
- [x] 令牌由详情页 `@Html.AntiForgeryToken()`生成，接口加 `[ValidateAntiForgeryToken]`。
- [x] 成功刷新失败/已加载的全部明细及日志、概览，空末页回退；21/22提示手动恢复。
- [x] Razor新增测试验证状态和权限显示、历史转义，主代理统一运行.NET。

```js
assert.equal(request.data.detailId, '9007199254740993');
assert.equal(request.url, '/DevConfig/SkipFailedDetail');
assert.equal(request.type, 'POST');
```

### Task 4: 组合验证、文档与审查（主代理）

**Files:**
- Test: `source/tests/Mc.ClientUser.Integration.Tests/AliPay/AliPayUpgradeManualSkipFlowTests.cs`
- Modify: `AGENTS.md`、`.joycode/rules/data-access.md`、`.joycode/rules/mp-development.md`
- Modify: `docs/alipay/3.1/12-升级失败回滚设计与实现.md`、`source/tests/README.md`

- [x] 组合真实MP处置编排及回执确认 helper，数据库和日志边界使用替身；验证21/22保持、去重和日志恢复。
- [x] 补充回滚证据用例及日志中断恢复，检查失败为0但未归集时不允许完成。
- [x] 依次运行以下检查，预期所有用例通过、构建0错误。

```sh
node --test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/alipaycardupgrade.test.cjs
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --verbosity quiet -m:1
dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --filter 'FullyQualifiedName~AliPay|FullyQualifiedName~DevConfig' --verbosity quiet -m:1
dotnet test source/tests/Mc.ClientUser.Integration.Tests/Mc.ClientUser.Integration.Tests.csproj --no-restore --verbosity quiet -m:1
dotnet build source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Mc.ClientUser.MP.WebSite.csproj --no-restore --verbosity quiet -m:1
dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/Mc.ClientUser.TaskService.WebApi.csproj --no-restore --verbosity quiet -m:1
git diff --check
```

- [x] 同步规则及文档；独立代码审查，修复影响正确性的发现后完成。

当前进度：四项实现、规则文档及本地验证完成，本轮仅本地提交，未推送或部署。

验证记录（2026-11-02）：
- 初始历史字段Service RED 1失败、人工标签MP RED 1失败，分别见 `/tmp/alipay-manual-skip-red.log` 与 `/tmp/alipay-manual-skip-mp-red.log`；Node协作者记录RED→GREEN。其他新增用例为回归验证，不宣称各自具备独立RED证据。
- Service全量598通过，MP支付宝及研发配置459通过，Integration全量13通过，Node升级页54通过，共1124条、0失败。分别见 `/tmp/alipay-manual-skip-final-service.log`、`/tmp/alipay-manual-skip-final-mp.log`、`/tmp/alipay-manual-skip-integration.log`、`/tmp/alipay-manual-skip-final-node.log`。
- MP与TaskService.WebApi构建退出0、0错误，日志 `/tmp/alipay-manual-skip-final-mp-build.log`、`/tmp/alipay-manual-skip-final-task-build.log`；现有依赖和编译警告保留。
- Service.HostWeb补充构建退出0、0错误，日志 `/tmp/alipay-manual-skip-final-service-build.log`。最终`git diff --check`通过。
- 独立审查发现父租约检查与明细CAS分离的P1窗口；改为同一Mongo事务后复审通过。父真实写递增ManualOperationRevision，事务内三阶段任一CAS失配抛异常回滚，复用同一操作/日志/回执ID。
- 新增事务session替身验证三阶段共享session/选项、CAS拒绝不提交、已被接管的旧请求不写明细；跨层实际运行真实MP编排、Maintain及BSON更新/ACK helper，数据库/日志/OP为替身。
- 真实Mongo事务冲突、瞬态重试、提交结果未知、majority耐久性及真实浏览器未验证，上线前确认Mongo支持事务并完成环境并发联调；无非原子降级路径。
