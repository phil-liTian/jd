# 支付宝升级本地卡状态变化实施计划

> **For agentic workers:** 按已确认设计在当前会话逐项执行 TDD，并在最终回归时进行独立代码审查。

**Goal:** 状态变化造成的本地卡缺失按跳过成功结算，保存原因，并保证冻结或解绑恢复后的补偿。

**Architecture:** 在现有 AliPayCardUpdateCoordinator 内复查本地状态，返回具有显式 IsSkipped 属性的本地 ResponseModel 子类。冻结/解绑保留现有 SNS Pending 与目标；TSP 使用既有 Store 结算和维护收尾。

**Tech Stack:** .NET 6、MongoDB Repository、xUnit、现有 TSP/OP 客户端。

## Global Constraints

- 仅使用现有 MongoDB、RPC 与补偿周期，不新增数据库集合、站点或依赖。
- 复查限定商场及 UID，使用主库和有限读取；未知事实不得视为状态变化。
- SNS 补偿写入必须校验精确身份、当前租约、轮次和目标；跳过不得伪造实际模板。
- 测试放在 Mc.ClientUser.Service.Tests，不修改 MP 页面或外部接口。

## Task 1: 状态复查与补偿事实

**Files:**
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayCardUpdateCoordinator.cs`
- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayCardUpdateResult.cs`
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MallCardSNSRepo.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Business/AliPayCardMigrationBusiness.cs`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayCardMigrationTests.cs`
- Test substitute: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayCardRoutineUpdateTests.cs`

- [x] 增加正常卡查询为空后的冻结、删除、注销、解绑复查用例，断言 Code=1、原因保留和零 OP 调用；增加无记录/空卡号/未知状态与普通通知继续失败的边界用例。
- [x] 运行 Service.Tests 的 AliPayCardMigrationTests，确认状态变化用例因 Code=-1 失败。
- [x] 扩展 IAliPayCardUpdateOperations 的有限状态读取、原因读取和精确租约 Pending 写入；在 Coordinator 实现已确认分类。以 `new AliPayCardUpdateResult { IsSkipped = true, Message = reason }` 返回跳过。
- [x] 让 TSP 执行把 detail.TaskID 传入迁移业务；历史关联为 0 或同轮次才允许保存 Pending，其他轮次继续失败。
- [x] 运行状态用例和普通更新用例，验证冻结/解绑恢复后成功改卡且 Pending 清理。

## Task 2: 跳过原因与父任务收尾

**Files:**
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/AliPayCardUpgradeTspService.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/AliPayCardUpgradeOperations.cs`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayCardUpgradeTspServiceTests.cs`

- [x] 创建显式跳过并附原因的回调用例，检查 Outcome=Skipped、LastError、日志、零失败计数和 Maintain 后父任务完成；重复回调不重复统计。
- [x] 运行上述用例，确认旧实现把含原因结果计为 Success，测试失败。
- [x] 使用 `result is AliPayCardUpdateResult { IsSkipped: true } || result.Message == "Skipped"` 判断跳过，保留原因传入 Store 和日志。
- [x] 运行支付宝全量 Service.Tests 回归、相关站点构建和 git diff --check，完成独立代码审查。
- [x] 更新 `docs/alipay/3.1/06-3.1升级改动说明.md`，记录行为、发布范围、测试结果和真实环境验证边界。

验证入口：

```sh
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --verbosity quiet -m:1 --filter FullyQualifiedName~AliPay
```

预期状态用例先失败、修改后全部通过；构建退出码为 0，补丁格式检查无错误。

实际结果（2026-10-27）：状态RED为10失败/34通过，来源版本31恢复RED为1失败/2通过，含原因结算RED为1失败。最终支付宝回归351/351通过；四个执行站点Debug构建全部退出码0，补丁格式检查通过。独立只读审查未发现新增P1/P2，并核实仓储返回After快照。已补固定目标CAS和绑定本轮的来源31恢复，未部署；真实Mongo、TSP和OP环境验收仍需按改动说明进行。
