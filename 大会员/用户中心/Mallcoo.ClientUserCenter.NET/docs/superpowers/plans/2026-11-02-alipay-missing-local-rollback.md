# 本地会员卡缺失时自动跳过回滚实施计划

**目标：** 将用户已确认的缺卡处理规则放入现有回滚周期，历史失败卡通过页面重试即可处理。

**范围：** 只修改回滚执行器及其 Service 测试和现有规则文档；复用原 OP、租约、查询与统计，不增加接口、数据库字段或脚本入口。

**判定：** 本地会员卡读取结果为 null；原升级 `ProcessState=Fail/Outcome=Failed`；目标匹配且非回滚专用明细；远端次数为空或零；来源为未知或3.0；实际模板为空或合法3.0模板；没有迁移轮次、目标需求、pending、补偿时间。允许已有本地回滚尝试。该业务跳过不证明历史从未发出改卡请求，不补写远端零次。

**执行：** 持卡租约下复核模板与迁移字段；调用父任务检查回调、续卡租约，再从 Primary 复查配置、卡快照及本地卡仍缺失。成功返回 `AliPayCardUpdateResult { IsSkipped = true }`，周期保存回滚状态3与明确原因，保留原升级失败、尝试和原始错误。异常继续原失败/延后流程，有迁移迹象不跳过。

实施顺序：

- [x] 在 `AliPayCardRollbackExecutorTests.cs` 复现历史缺远端字段、回滚失败三次、无迁移记录且无本地卡；覆盖远端/迁移证据、身份不匹配、配置和快照变化、父租约丢失、本地卡恢复。
- [x] 执行新增用例，确认历史卡当前返回失败而不是跳过。
- [x] 在 `AliPayCardRollbackExecutor.cs` 的本地卡读取后增加缺卡分支及复核；不以错误文字判定，不清理未知远端状态。
- [x] 用真实执行器串联既有周期替身，验证保存状态3、独立统计跳过、原升级失败保留、周期完成42。
- [x] 执行 Service 支付宝回归及 TaskService.WebApi 构建，更新 `AGENTS.md`、任务服务规则与回滚设计文档；独立复核代码。

验证入口：

```sh
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --verbosity quiet --filter FullyQualifiedName~AliPayCardRollbackExecutorTests -m:1
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --verbosity quiet --filter FullyQualifiedName~AliPay -m:1
dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/Mc.ClientUser.TaskService.WebApi.csproj --no-restore --verbosity quiet -m:1
```

部署后已有41失败任务仍使用页面“重试回滚”登记40；没有直接批量修改历史任务或自动重试所有失败卡。

实际验证：修复前Executor回归15失败、94通过；修复后Service支付宝562通过、0失败。TaskService.WebApi构建0错误、63个既有警告。独立源码审查未发现新增实质缺陷。尚未提交或部署，OP和Mongo仅使用替身验证。
