# 支付宝升级名单数量与取消重加 Implementation Plan

> **For agentic workers:** 使用 `superpowers:executing-plans` 顺序执行；共享输出目录仅允许一个构建者。

**Goal:** 添加商场时保存有效支付宝卡预估数量，并安全支持取消商场重加。

**Architecture:** MP 添加前查询源数量，复用已有配置 CAS 及任务关联。取消后新增一轮任务，保留旧记录；周期初始化与回调接口保持原处理流程。

**Tech Stack:** .NET 6、MongoDB Repository、xUnit/Shouldly、Razor、jQuery。

## Global Constraints

- 只统计当前 MallID、AliPay、Normal，Primary，Count MaxTime 30 秒。
- 不在添加时设置 Initialized、SourceUpperID 或 SourceBoundaryCaptured。
- 不能覆盖仍活跃、跨商场或版本切换的任务；无有效租约的同商场模型 2 已取消任务可以重加。
- 不新增项目依赖、外部通信、框架；不修改现场数据，不提交或部署。

## Task 1：添加规则与预估统计

文件：`source/Mc.ClientUser.MP/Mc.ClientUser.MP.Business/AliPay/AliPayCardUpgradeAddMallRules.cs`、同目录 `AliPayCardUpgradeMpBusiness.cs`；`source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeTask.cs`；`source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPay/AliPayCardUpgradeSourceRepo.cs`；`source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/AliPayCardUpgradeAddMallRulesTests.cs`。

- [x] 先加入取消父任务及配置同步失败后的重加用例，运行确认现有逻辑失败；同时验证活跃租约、父任务身份、终态及模型保护。
- [x] 增加 `CreateTaskAsync(long mallId, long operatorId, string operatorName, Func<long, Task<long>> countSource)` 用例，确认调用数量查询并返回未初始化的新任务，包括 0 和统计异常。
- [x] 实现任务创建：`var count = await countSource(mallId);`，新任务写 `InitialTotalCount=count`、`InitialTotalCountCaptured=true`、`TaskModelVersion=2`、`IsActive=true`、`PendingCheck`、创建人和初始化步骤；其他扫描及统计字段沿用默认值。
- [x] 源仓储增加 `CountCurrentAsync(long mallId)`：`GetCollection(ReadPreference.Primary).CountDocumentsAsync(BaseFilter(mallId), new CountOptions { MaxTime = TimeSpan.FromSeconds(30) })`。
- [x] 添加编排在 ClaimFilter CAS 之前创建统计任务，异常捕获后记录商场失败并继续。删除原有重复任务初始化块，沿用插入、关联及审计。
- [x] `ValidateAsync` 查询非零关联任务：不存在沿用孤立恢复；同商场同 ID、模型 2、取消且不活跃、非 ApplyingVersion、无有效租约则放行；其余拒绝。

## Task 2：界面与验证

文件：`source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeListView.cshtml`、同目录 `AliPayCardUpgradeDetail.cshtml`；`source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/devconfig/alipaycardupgrade.js`；`docs/alipay/3.1/06-3.1升级改动说明.md`。

- [x] 列表和详情显示使用 `Initialized || InitialTotalCountCaptured`；扫描未完成时标记预估。
- [x] 取消记录为模型 2 且版本 30 时提供 `UpgradeList.readd(mallId)`，内部直接 `post("/DevConfig/AddMalls", { mallIds: mallId })`。
- [x] 回归源过滤条件、BSON 缺字段兼容及取消后配置 CAS 保护，检查 JS 语法。
- [x] 顺序编译依赖及测试，运行 `dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --no-build --filter 'FullyQualifiedName~AliPay|FullyQualifiedName~MemberCardConfigNotify' --verbosity quiet`，实际 108/108 通过。
- [x] 执行 `dotnet build source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Mc.ClientUser.MP.WebSite.csproj -c Release --no-restore --verbosity quiet -m:1 -p:UseSharedCompilation=false`，实际 0 错误；`git diff --check`通过。
- [x] 独立审查最终变更，未发现新增P1/P2；组合测试与真实Mongo证据缺口列入09说明，发布仅 `user.mp`。
