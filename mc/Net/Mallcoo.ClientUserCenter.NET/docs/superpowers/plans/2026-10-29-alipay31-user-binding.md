# 支付宝 3.1 开卡绑定修复计划

**目标：** 首次开卡、已有会员及有效幂等重试均通过公共绑定维护当前支付宝 UID 的正常用户关联。

**方案：** 保持 SPI 契约及开卡幂等键，增加内部操作委托以隔离数据库和外部调用。3.1 直接调用既有 `UserBusniess.BindUserAndUserSNSInfo`；公共方法及其关联、事件、Token 和卡任务规则均保持原样。

**约束：** 不修改登出流程；不部署、不修改测试数据库。旧模板合法重试继续返回原记录，身份不匹配、用户缺失或删除、冻结记录拒绝恢复绑定。

1. 在 `Mc.ClientUser.Service.Tests/AliPay/AliPayOpenCardBindingTests.cs` 复现删除绑定后的重试，并覆盖已有会员、重复请求、旧模板、冻结及绑定失败。
2. 在 `AliPayOpenCardService.cs` 首次请求和幂等响应中调用公共绑定并从 Primary 回读本次 UID 的正常关联。重试验证原记录 UID、项目和当前手机号；保留原卡号和首次新会员结论。
3. `UserBunisess.cs` 不作修改。SPI 调用原公共方法，并以本次 UID 传入既有 `notDelOpenID` 参数保护当前卡，不提供 3.0 开卡 AuthToken。UID 冲突时公共方法仍可能创建第三方任务；`MemberOpenManage.ThirdPartMemberBindBusiness` 先执行删卡，再校验开卡 AuthToken，本次保持原样。新会员必填校验在绑定之前；已有会员和有效重试不重新要求开卡字段。后续开卡失败不回滚已完成的绑定。
4. 更新开卡需求、OP 说明及项目绑定规范，执行以下命令并检查输出：

```sh
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --filter FullyQualifiedName~AliPayOpenCardBindingTests --verbosity quiet -m:1
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --no-build --verbosity quiet
dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Mc.ClientUser.Service.HostWeb.csproj --no-restore --verbosity quiet -m:1
git diff --check
```
