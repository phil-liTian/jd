# 新商场支付宝会员卡配置保存 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox syntax for tracking.

**Goal:** 新商场按任意顺序保存 Tab1/Tab2 时复用同一条配置，并在项目模板就绪后同步开卡表单。

**Architecture:** 复用 MemberCardConfigNotify RPC，在 Service 按配置类型分流。MP 使用聚焦保存流程辅助类确保模板先保存、配置后保存、表单最后同步。数据库与 OP 使用函数边界替身验证真实业务流程。

**Tech Stack:** .NET 6、MongoDB Repository、HTTP RPC、xUnit。

## Global Constraints

- AliPayConfigType 默认 0 保持原多渠道等级通知；1 仅同步支付宝表单；2 仅保存支付宝项目卡模板。
- Act 保留 1 新增、2 修改含义；项目请求 MemberCardConfigID=0，内外 MallID 一致。
- 以存储生效版本分流；生效版本 30 的商场保持原有升级规则和开卡行为。
- 新配置显式 CardVersion=31、UpgradeStatus=0；ID=0 查当前商场，ID>0 不存在时拒绝。
- Tab2 模板成功后才持久化，任一 Tab 持久化成功后同步表单；同步失败保留配置并允许再次保存重试。
- 表单查询严格限定 MallID、AliPay、CardVersion=31、MemberCardConfigID=0、IsDeleted=false。
- 手机号固定必填；仅开启的其他字段参与，必填优先、去重，生日使用 OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR。
- 升级任务重写、全局首次插入并发治理、后台扫描不在本次范围。保持静态 Service、现有 Repository 和 RPC 路由。

### Task 1: 保存流程与首次模板准入

**Files:**
- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.Business/AliPay/AliPayConfigSaveBusiness.cs`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/AliPayProjectTemplateService.cs`
- Test: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/AliPayConfigSaveBusinessTests.cs`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayProjectTemplateServiceTests.cs`

**Interfaces:**
- `ResolveAsync(AliPayCRMConfig model, Func<long,long,Task<AliPayCRMConfig>> load)` 返回 `(AliPayCRMConfig Config,string Error)`，第二参数为提交 ID。
- `SaveAsync(AliPayCRMConfig config,int tab,SaveAliPayProjectTemplateRequest template,Func<Task<string>> persist,Func<MemberCardConfigNotifyRequest,Task<ResponseModel>> notify)` 返回错误字符串或 null。
- `SaveProjectTemplate` 增加接收 load/save 函数的本地重载，正式入口传 Repository 和 Saver；无配置合法，已有配置保留原检查。

- [x] 先写行为测试：无配置创建、Tab1→Tab2、Tab2→Tab1、旧 ID=0 回填、不存在 ID 拒绝、模板失败不落库、配置失败不推表单、表单失败保留及重试、生效 30 不走新增表单。
  ```csharp
  var (config, error) = await AliPayConfigSaveBusiness.ResolveAsync(submitted, Load);
  Assert.Null(error);
  var result = await AliPayConfigSaveBusiness.SaveAsync(config ?? submitted, tab, template, Persist, Notify);
  Assert.Null(result);
  Assert.Equal(new[] { "template", "persist", "form" }, calls);
  ```
- [x] 首次实现时运行 `dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --filter 'FullyQualifiedName~AliPayConfigSaveBusinessTests|FullyQualifiedName~AliPayProjectTemplateServiceTests' --verbosity quiet`，记录缺失流程导致的 RED。此处为迁移前的原始命令；模板测试现归属 Service.Tests。
- [x] 实现 Resolve：ID>0 使用 ID+MallID；ID=0 使用 MallID，回填 ID；拒绝不匹配数据与禁止保存状态。新建时固定 31/0。
  ```csharp
  if (model.ID > 0 && existing == null) return (null, "配置不存在，请刷新页面后重试");
  if (existing != null) model.ID = existing.ID;
  else { model.CardVersion = 31; model.UpgradeStatus = 0; }
  ```
- [x] 保存流程先 type2（仅新版详情），再 persist，再 type1（仅生效31）。null/非1/异常均返回失败；表单错误前缀为“配置已保存，但开卡表单同步失败：”。
- [x] Controller 两入口使用 Resolve 和 Save；保留现有字段合并、CAS、日志、旧版通知；3.1 提前结束旧等级循环。
- [x] 模板 Service 重载允许 storedConfig=null；已有配置执行 IsNewUi/IsSaveBlocked，原 RPC 不增加路由。
- [x] 重跑覆盖测试，记录 GREEN 和任务评审结果。

### Task 2: 通知兼容契约、3.1 表单及等级通知版本分流

**Files:**
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Service.ContractModel/MemberCardConfigCModel.cs`
- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayProjectFormSynchronizer.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs`
- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/AliPayProjectFormSynchronizerTests.cs`

**Interfaces:**
- 请求增加 `int AliPayConfigType` 和 `SaveAliPayProjectTemplateRequest AliPayProjectTemplate`。
- `AliPayProjectFormSynchronizer.SyncAsync(long mallId)` 返回 `Task<ResponseModel>`；可用接收数据库读取和 OP 发送函数的重载测试。
- `AlipayObserver.MemberCardConfigUpdate` 读取存储版本；31 使用项目 Saver；30 保留原等级流程。

- [x] 写并运行失败测试：无模板延期成功、null 字段必填 Mobile、禁用 Mobile 仍必填、必填/选填去重、生日键、旧版本跳过、错误码/null/异常失败及 retry。使用真实 SyncAsync，仅替换 DB/OP。
  ```csharp
  var response = await AliPayProjectFormSynchronizer.SyncAsync(mallId, LoadConfig, LoadTemplate, Send);
  Assert.Equal(1, response.Code);
  Assert.Contains("OPEN_FORM_FIELD_MOBILE", sent.BizContent);
  ```
- [x] 实现契约和同步器：读取最新 config，只31；精确查询项目，缺模板成功；有模板读取存储开卡字段并发送，OP 非成功与异常记录 MallID/template 并返回失败。
- [x] Observer 普通等级通知：31 使用项目模板 Saver 并同步表单，失败抛给旧广播记录；不改变30生效版本及其流程。不要按 request 的版本组包，也不向31模板发送旧 DTO。
- [x] Service/Online 测试归入 Service 测试项目，仅直接引用 Service；测试框架沿用现有包版本。MP 测试不引用服务实现。
- [x] 重跑覆盖测试并提供 RED/GREEN 命令与输出、变更文件和自审报告。

### Task 3: Service 分流与整体评审验证

**Files:**
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MemberCardConfigSerivce.cs`
- Test: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/AliPay/MemberCardConfigNotifyTests.cs`

**Interfaces:**
- 正式 `MemberCardConfigNotify(request)` 转交重载，函数边界分别为 broadcast、syncForm、saveTemplate。

- [x] 写并运行 RED：默认0只 broadcast；1只 form；2只 template；非法类型、非零项目ID、内外MallID不一致拒绝；保留返回错误及异常日志。
  ```csharp
  var result = await MemberCardConfigSerivce.MemberCardConfigNotify(request, Broadcast, Sync, Save);
  Assert.Equal(new[] { "form" }, calls);
  Assert.Equal(-1, result.Code);
  ```
- [x] 实现 type0/1/2 switch；类型1/2绕过吞异常的广播，校验后返回同步器/模板 Service 响应。
- [x] 执行 MP、Service、组合测试及 Alipay Util 回归；首次实现时另构建 MP.WebSite、Service.HostWeb。
  ```sh
  dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --filter 'FullyQualifiedName~AliPay|FullyQualifiedName~MemberCardConfigNotify' --verbosity quiet -m:1
  dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --verbosity quiet -m:1
  dotnet test source/tests/Mc.ClientUser.Integration.Tests/Mc.ClientUser.Integration.Tests.csproj --no-restore --verbosity quiet -m:1
  dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --no-restore --verbosity quiet --filter FullyQualifiedName~AliPay
  dotnet build source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Mc.ClientUser.MP.WebSite.csproj --no-restore --verbosity quiet
  dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Mc.ClientUser.Service.HostWeb.csproj --no-restore --verbosity quiet
  ```
- [x] 独立评审 diff 对照设计，修复重要问题，更新本计划验证证据。交付工作区结果，不推送或部署；真实 OP 联调尚未执行时如实说明。

## 实施补充与验证证据（2026-10-22）

本节为首次实现的验证记录。测试项目按职责拆分后的路径和重新验证结果见 Task 4。

- Task1 的生产保存编排和模板准入首次行为 RED：18 例中 10 失败、8 通过。覆盖无配置首次模板准入、两个保存顺序、ID=0 复用、无效 ID、表单失败/重试；修复后全部通过。
- Task3 的通知分流行为 RED：11 例中 10 失败、1 通过。原默认广播成功，新增项目类型尚未分流导致失败；修复后全部通过。
- Task2/旧模板过滤首先出现缺失接口的编译 RED；实现后正式生产表单组包、OP 错误返回及 BSON 查询契约用例通过。
- 补充 `AliPayConfigSaveFlowTests.cs`：实际串联保存编排、Service 分流、模板准入和表单同步，只在 Mongo 读写、远端模板保存及 OP 发送处使用替身。覆盖两种顺序、旧 ID=0、模板失败不落库、持久化失败保留模板并重试修改、表单失败后用 Tab1 重试。
- 补充 `MemberCardConfigNotifySerializationTests.cs`：使用项目的 `MsgPackCliSerializer` 验证旧请求不带新增字段时默认为广播，新项目通知内嵌模板字段完整往返。
- 修复有效版本30的通知/MP表单查询边界：`GetAliPayGradeTemplate` 严格使用旧版本等级记录，避免通用查询优先返回暂存31项目模板；原30回退复用同一过滤器。仅变更卡样通知查询，开卡和改卡查询不在本次修改内。
- 最终相关 MP 测试：61 通过、0 失败、0 跳过；公共 Alipay 规则回归：100 通过、0 失败、0 跳过。
- MP.WebSite 和 Service.HostWeb 构建退出0、无编译错误；仍有仓库既有依赖/框架等警告。`git diff --check` 通过。
- 本地测试没有连接真实 MongoDB、启动 RPC 网络或调用支付宝 OP。测试验证离线业务编排、查询契约和 MsgPack，不能替代真实模板/组件联调。
- 最终独立评审：Critical 0、Important 0。初审关于组合链路验证的缺口由 SaveFlow/MsgPack 测试及构建证据解决；交付状态已回填。保留一项非阻断审计表达问题：配置写入成功后若表单失败，同次提交分别记录配置成功和带“配置已保存”提示的同步失败日志；这不表示数据库回滚。
- 原始证据：`/tmp/alipay-task1-red.log`、`/tmp/alipay-task3-red.log`、`/tmp/alipay-save-green.log`、`/tmp/alipay-util-tests.log`、`/tmp/alipay-mp-build.log`、`/tmp/alipay-service-build.log`；最终评审报告：`/tmp/alipay-final-review.md`。临时日志不是持久化联调记录，本节结果为本次本地验证留档。

### Task 4: 测试职责与项目依赖调整（用户已确认）

**Goal:** 移除 MP 测试对服务实现的引用，保留现有全部支付宝用例及断言。

**Files:**
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj`
- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj`
- Create: `source/tests/Mc.ClientUser.Integration.Tests/Mc.ClientUser.Integration.Tests.csproj`
- Move: 模板、通知、同步器、旧模板查询、序列化测试至 Service.Tests/AliPay。
- Move: `AliPayConfigSaveFlowTests.cs` 至 Integration.Tests/AliPay。
- Modify: `source/Mc.ClientUser.Service.sln`、`.joycode/rules/architecture.md`、`AGENTS.md`。

**Constraints:** 生产代码和 RPC 行为不变；新测试项目使用 .NET 6 和现有 xUnit/Test SDK/coverlet 版本；不增加框架；保留暂存区，不执行提交或推送。

- [x] 保存迁移前测试清单与断言摘要，核验当前 MP 测试引用确实带入服务实现。
- [x] 迁移测试并仅调整命名空间，MP 保留编排测试；Service.Tests 只直接引用 Service；Integration.Tests 只直接引用 MP.Business 和 Service。
- [x] 将 Service.Tests 接入 Service 解决方案；更新架构与测试运行入口。
- [x] 检查直接及传递依赖、迁移用例完整性，分别运行三个项目的支付宝测试和公共支付宝规则回归。
- [x] 记录最新验证计数与限制，检查最终差异。

**拆分后验证（2026-10-22）：**

- 迁移前后 61 个支付宝用例的文件清单、用例数量及移除命名空间后的源码 SHA256 完全一致，没有删改断言；分布为 MP 27、Service 29、Integration 5。
- 三个项目分别重新构建并执行测试：27/27、29/29、5/5；公共支付宝规则回归 100/100。四次命令均退出0、无失败、无跳过；构建保留仓库已有警告。
- `.csproj` 直接及传递依赖、实际 NuGet 恢复后的 `project.assets.json` 均验证通过：MP 测试不带入 Service、Service Business 或 ThirdPartAgentOnline 实现；Service 测试不带入 MP 项目；组合测试不带入 MP.WebSite。
- `dotnet sln source/Mc.ClientUser.Service.sln list` 正常识别 Service.Tests；全部 Debug/Release、Any CPU/x64 配置已接入，组合测试单独运行。
- 本轮生产 `.cs` 文件没有未暂存差异；仅迁移测试、调整引用与方案配置、更新文档。保留原暂存区，本轮调整尚未暂存或提交。
- 证据：`/tmp/alipay-test-move-before.json`、`/tmp/alipay-split-mp-tests.log`、`/tmp/alipay-split-service-tests.log`、`/tmp/alipay-split-integration-tests.log`、`/tmp/alipay-split-util-tests.log`。
- 真实数据库、RPC 网络与支付宝组件联调限制仍适用；本次拆分没有增加真实环境覆盖。
- 独立依赖评审：Critical 0、Important 0、Minor 0，职责、引用路径、方案配置及 61 例迁移完整性符合要求；报告 `/tmp/alipay-test-dependency-review.md`。`git diff --check` 及新增文件空白检查通过。
