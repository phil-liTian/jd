# 消息中心 1.0 依赖下线设计

- 日期：2026-09-03
- 范围：Mallcoo.ClientUserCenter.NET 仓库
- 目标：消息中心 1.0 服务（`http://msg.service-t.mallcoo.cn/` / `http://msg.service.mallcoo.cn/`）即将下线，清除本项目对它的全部依赖（代码调用、客户端初始化、配置项、NuGet 包引用、stale using）。消息中心 2.0（`msg2.dispatcher`）保持不动。
- 提交策略：单个 MR 一次性完成全部清理。

## 背景与现状

消息中心在本仓库有两代客户端：

| 代 | NuGet 包 | 客户端类型 | 配置键 | 状态 |
|---|---|---|---|---|
| 1.0 | `msg.service.mallcoo.cn` 1.1.5 | `Mc.MessageCenter.Client.Std.AppPushConsumerService` / `TemplateMessageService` | `messagecenter` / `Service_MessageCenter` / `MessageService` | 本次下线 |
| 2.0 | `msg2.dispatcher.mallcoo.cn` 1.0.17 | `Mc.MessageCenter2.Client.Std.MessageService` | `messagecenterV2` | 保留 |

MC1 在本仓库承担三类能力：

| 类别 | MC1 方法 | 2.0 是否有对应 | 处理 |
|---|---|---|---|
| ① 模板消息推送 | `TemplateMessageService.Send/SendAsync/SendAt` | 有，已双写并存 | 删 1.0 块，保留 2.0 块 |
| ② App 消息读取 | `AppPushConsumerService.GetMessage` / `GetUnReadCount` | 无 | 保端点、返回空 |
| ③ 用户资料同步 | `AppPushConsumerService.UpdateUserInfo` | 无 | 整块删除 |

### 包引用拓扑

`msg.service.mallcoo.cn` 直接引用在 3 个 csproj：

- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Mallcoo.ClientUser.WebApi.csproj`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/Mallcoo.ReceiptDiscern.WebApi.csproj`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Mc.ClientUser.ThirdPartAgent.csproj`

`Mc.ClientUser.ThirdPartAgent` 是 ProjectReference，被 `Mc.ClientUser.MP.WebSite`、`Mc.ClientUser.MP.HostApi`、`Mc.ClientUser.MP.Service`、`Mc.ClientUser.Business`、`Mc.Consume.Business`、`Mc.ClientUser.ThirdPartAgentOnline` 等项目引用。删 `ThirdPartAgent.csproj` 的 `msg.service` 包引用，要求全仓 MC1 代码已清干净，否则引用 `TemplateMessage`/`AppPushConsumerService` 的文件编译失败。这是选「单 MR 一次性」而非分批的核心原因：分批删包会破中间状态编译。

`Mc.ClientUser.Service.Client`（NuGet）的 nuspec 不依赖 `msg.service.mallcoo.cn`，不构成传递引用。

## 变更清单

### A. 调用点清理（业务代码）

#### A1. ① 双写推送块 — 删 1.0 块、保留 2.0 块

下列文件中 `#region 消息中心推送1.0` 整块（含 `TemplateMessage` 构造 + `TemplateMessageService.Instance.Send/SendAsync/SendAt` 调用 + `try/catch`）删除，紧跟其后的 `#region 消息中心推送2.0` 块原样保留。共 34 个文件，清单见附录 1。

删除后该 `try/catch` 区域若变为空块或仅剩无关代码，一并清理，避免留下空 `#region`/空 `try`。

特殊场景：
- `BonusTacticContext.cs:264` 有 `var aa = TemplateMessageService.Instance.Send(templateMessage);`（同步发送、赋值给 `aa`）。检查 `aa` 是否被后续使用；若未使用则连同整块删除，若使用则需在确认后处理（实现阶段核实）。
- `TSPCRMBonusClearRemindTaskService.cs`、`TSPCRMBonusClearTaskService.cs`、`MemberUpRemindSub.cs`、`MemberDeRemindSub.cs` 等存在 `var aa = ...Send(...)` / `...SendAt(...)` 写法，同上处理。

#### A2. ① MC1-only 推送文件 — 整块删除（无 2.0 兜底）

- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MemberController.cs`：`:374`、`:383` 两处已是注释（`//TemplateMessage...`），连注释一并删除。

#### A3. ② App 读取端点 — 保端点、返回空

**`source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Controllers/MsgInfoController.cs`** — `GetByID` 方法：
- 保留参数校验（`request == null || IsNullOrWhiteSpace(MsgID)` 返回 `ParamsError`）。
- 删除 `MsgInfoRequest reqMsg = new MsgInfoRequest() { MsgId = request.MsgID };` 及 `var res = await Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.GetMessage(reqMsg);` 调用。
- 删除 `if (res.Code != CodeEnum.Success.GetValue()) { result.Code = res.Code; result.Message = res.Message; return result; }` 分支。
- 替换为：`result.Code = CodeEnum.DataIsNull.GetValue();`、`result.Message = "消息服务已下线";`、`return result;`。
- 删除 `using Mc.MessageCenter.Protocol.Std;`（若该 using 仅服务于已删代码；实现阶段确认文件内无其他 MC1 类型引用后移除）。
- `ModelConverter.ConvertObject<MsgInfo, MsgInfoCModel>` 引用随 `MsgInfo` 一并失效，移除。

**`source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Controllers/UserController.cs:4540`** — `GetNoticeFavoriteAndCheckinCount` 方法：
- 删除 `#region 获取当前未读消息条数` 整块（`AppPushMessageModel` 构造 + `GetUnReadCount` 调用 + `if (resMsg.Code == 1) { ... res.Data.UnReadNoticeCount = resMsg.Data; }`）。
- `res.Data.UnReadNoticeCount` 保持默认值（`NoticeFavoriteAndCheckinCountCModel` 的 `UnReadNoticeCount` 默认 0 或 null，实现阶段确认字段类型；若为 `int` 默认 0）。
- 删除 `using Mc.MessageCenter.Protocol.Std;`（确认无其他 MC1 类型后）。

#### A4. ③ UpdateUserInfo 资料同步 — 整块删除

19 处活跃调用 `try { new MemberInfoRequest{...}; Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(...); } catch {}`（部分为非 `.Std` 写法 `Mc.MessageCenter.Client.AppPushConsumerService`）整块删除，连同 `MemberInfoRequest` 构造；另 4 处已是注释行，连注释一并删除。清单见附录 2。

注意：`MallCardUpDeManager.cs:263`、`MemberController.cs:346`、`MallCardAddSub.cs`（CRM2/CRM3）已是注释行 `//    ...AppPushConsumerService...`，连注释一并删除。

### B. 客户端初始化清理

删除所有 `TemplateMessageService.Init` 与 `AppPushConsumerService.Init` 调用，连带为 MC1 创建的 `RpcHttpClient` 局部变量与 `messagecenter`/`MessageService` 配置读取。11 处：

| 文件 | 行 | 删除内容 |
|---|---|---|
| `Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/GlobalService.cs` | 20-21 | 2 行 Init + 注释 `//初始化消息中心服務端` |
| `Mc.ClientUser.MP/Mc.ClientUser.MP.HostApi/GlobalService.cs` | 20-21 | 同上 |
| `Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/App_Start/ServiceConfig.cs` | 66-69 | 注释 + `messagecenter` 读取 + `rpcClient_MessageService` 创建 + `Init` + tracing |
| `Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/GlobalService.cs` | 50-53 | 同上 |
| `Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/App_Start/ServiceConfig.cs` | 62-65 | 同上 |
| `Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Config/ServiceConfig.cs` | 42-52 | 注释 + `messagecenter` 读取 + `rpcClient_templateMessage`/`rpcClient_appPush` 创建 + 2 个 Init + tracing |
| `Mc.ClientUser.Service/Mc.ClientUser.Service.StandardHostWeb/Config/ServiceConfig.cs` | 42-51 | 同上 |
| `Mc.ClientUser.Service/Mc.ClientUser.ReceiptVerifyService.Worker/GlobalService.cs` | 8-12 | 注释 + Init x2 |
| `Mc.ClientUser.Service/Mc.ClientUser.SyncMemberService.Worker/GlobalService.cs` | 9-13 | 同上 |
| `Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/GlobalService.cs` | 19-20 | `ClientInit("messagecenter", MessageCenter.Client.Std.TemplateMessageService.Init);` + 注释行 |
| `Mc.ClientUser.Service/Mc.ClientUser.TaskService.Worker/GlobalService.cs` | 9-11 | 注释 + Init x2 |
| `Mc.ClientUser.Service/Mc.ClientUser.BatchBonusService.HostApi/GlobalService.cs` | 33-35 | 注释 + Init x2 |

`Service.HostWeb/ServiceConfig.cs:44` 的注释行 `//Mc.MessageCenter.Client.AppPushConsumerService.Init(...)` 一并删除。

### C. 配置项清理

删除 36 个 appsettings 中的 `messagecenter` / `Service_MessageCenter` / `MessageService` 三个键（保留 `messagecenterV2`）。每个站点 3 套环境（`test.json` / `Development.json` / `product.json`）。涉及站点：

- `Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite`（键 `Service_MessageCenter`）
- `Mc.ClientUser.MP/Mc.ClientUser.MP.HostApi`（键 `Service_MessageCenter`）
- `Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi`（键 `MessageService`）
- `Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi`（键 `MessageService`）
- `Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb`（键 `messagecenter`）
- `Mc.ClientUser.Service/Mc.ClientUser.Service.StandardHostWeb`（键 `messagecenter`）
- `Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi`（键 `messagecenter`）
- `Mc.ClientUser.Service/Mc.ClientUser.TaskService.Worker`（键 `messagecenter`）
- `Mc.ClientUser.Service/Mc.ClientUser.CRMEventBusTaskService.WebApi`（键 `messagecenter`）
- `Mc.ClientUser.Service/Mc.ClientUser.SyncMemberService.Worker`（键 `messagecenter`）
- `Mc.ClientUser.Service/Mc.ClientUser.ReceiptVerifyService.Worker`（键 `messagecenter`）
- `Mc.ClientUser.Service/Mc.ClientUser.BatchBonusService.HostApi`（键 `messagecenter`）

同步删除：

- `Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/testsettings.json` 的 `Service_MessageCenter` 键。
- 每个文件中 `// <!--消息中心-->` 与 `// <!-- 消息中心服务 -->` 注释行（仅删 1.0 的，保留 `// <!--消息中心2.0-->`）。

`Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Controllers/UserController.cs:168` 的注释 `nc|未读消息数字` 与 `MallCardController.cs:130` 的 `（消息中心，支付中心）` 属于业务说明文字，不指向 1.0 服务，保留。

### D. WebConfig 静态字段清理

- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/WebConfig.cs:88-90`：删除 `/// 消息中心服务` 注释 + `public static string SiteDomain_MessageSevice = ConfigurationManager.AppSettings["Service_MessageCenter"];` 字段。
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.HostApi/WebConfig.cs:88-90`：同上。

### E. using 与 NuGet 包清理

#### E1. stale using 清理

从所有改动文件移除 `using Mc.MessageCenter.Client.Std;` / `using Mc.MessageCenter.Protocol.Std;` / `using Mc.MessageCenter.Client;` / `using Mc.MessageCenter.Protocol;`（仅在文件内 MC1 类型已全部清除后移除，避免误删仍需保留的）。

3 处 stale using（文件内仅 using 不调用）一并删除：

- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Filters/MallPermissionAttribute.cs:6`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Filters/UserRiskControlAttribute.cs:4`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/Controllers/ReceiptDiscernV2Controller.cs:11`

#### E2. NuGet 包引用移除

从 3 个 csproj 删除：

```xml
<PackageReference Include="msg.service.mallcoo.cn" Version="1.1.5" />
```

- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Mallcoo.ClientUser.WebApi.csproj:25`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/Mallcoo.ReceiptDiscern.WebApi.csproj:16`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Mc.ClientUser.ThirdPartAgent.csproj:42`

保留 `msg2.dispatcher.mallcoo.cn` 引用。

### F. 文档同步

- `AGENTS.md` 与 `.joycode/rules/*.md`：不直接提及 MC1 服务地址或 `messagecenter`（非 V2）键，无需改。
- teamstudio 托管的 `architecture.md` / `data-and-infrastructure.md`：仅列 `messagecenterV2`（2.0，保留），未列 1.0 键，无需改；且为托管投影，不直接改。
- 本次不新增 `docs/` 下线说明（用户未要求；如后续需要可补）。

## 验证

### 编译验证

全量构建受影响解决方案，确认无残留 MC1 引用：

```
dotnet build source/Mc.ClientUser.Service.sln
dotnet build source/Mc.ClientUser.MP.sln
dotnet build source/Mc.ClientUser.WebApp.sln
```

预期：0 error。若失败，多为遗漏的 MC1 类型引用或 using 未清，按报错定位补删。

### 残留扫描

构建后 grep 确认全仓无 MC1 残留：

```
grep -rn "msg.service.mallcoo.cn" --include="*.cs" --include="*.csproj" --include="*.json" source/
grep -rn "Mc.MessageCenter.Client\|Mc.MessageCenter.Protocol" --include="*.cs" source/
grep -rn "TemplateMessageService\|AppPushConsumerService" --include="*.cs" source/
grep -rn "\"messagecenter\"\|Service_MessageCenter\|\"MessageService\"" --include="*.json" source/
```

预期：仅剩 `messagecenterV2`、`msg2.dispatcher` 与 `MessageCenter2.*`（2.0，保留）。`Mc.ClientUser.Service.ContractModel/UserCModel.cs` 的注释 `#region 消息中心，支付中心使用` 是业务领域注释，不指向 1.0 服务，保留。

### 运行验证

无单元测试覆盖 MC1 调用路径（均为 `try/catch` 吞异常的外部 RPC）。运行验证依赖测试环境部署后：

- MP 后台触发积分变更推送，确认 2.0 推送仍送达（1.0 块已删，不影响 2.0）。
- App 端调用 `GetByID`（消息详情）与 `GetNoticeFavoriteAndCheckinCount`（未读数），确认端点不 404、返回空/0。
- 触发会员资料变更（改手机、开卡、升级），确认无 `UpdateUserInfo` 报错日志（调用已删）。

## 附录 1：① 双写推送文件清单（34 文件，删 1.0 块、保留 2.0 块）

MP 层：
- `Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/PosController.cs`（2 块：`:929`、`:1329`）
- `Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/OutSourceController.cs`（1 块：`:470`）

Shared：
- `Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Agent/CRM0_Agent.cs`（2 块：`:1169`、`:1229`）
- `Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Agent/CRM1_Agent.cs`（1 块：`:497`）

Service.Business：
- `Mc.ClientUser.Business/MallCardBusiness.cs`（2 块）
- `Mc.ClientUser.Business/MallCardUpDeCenter/MallCardUpDeManager.cs`（1 块 `:742`）
- `Mc.ClientUser.Business/MQSubscribe/GradeChangeSub.cs`
- `Mc.ClientUser.Business/MQSubscribe/ModifyVipBonusSub.cs`
- `Mc.ClientUser.Business/MQSubscribe/ConsumeBonusSub.cs`
- `Mc.ClientUser.Business/MemberOpenCenter/MemberOpenManage.cs`（2 块）
- `Mc.ClientUser.Business/BonusTacticCenter/BonusTacticContext.cs`（2 块）
- `Mc.ClientUser.Business/BonusTacticCenter/Tactics/ConsumeTac/CRM1_ConsumeTac.cs`（2 块）
- `Mc.ClientUser.Business/BonusTacticCenter/Tactics/ConsumeTac/CRM0_CosumeTac.cs`

Service.EBService：
- `Mc.ClientUser.EBService/TaskService/TSPCRMBonusClearRemindTaskService.cs`
- `Mc.ClientUser.EBService/TaskService/TSPCRMBonusClearTaskService.cs`
- `Mc.ClientUser.EBService/TaskService/TSPCRMMallCardAddTaskService.cs`
- `Mc.ClientUser.EBService/ConsumeBonusCallBackTacticCenter/Tactics/PhotoBonusTac.cs`

Service.Service：
- `Mc.ClientUser.Service/MallCardService.cs`（2 块）
- `Mc.ClientUser.Service/LocalCRMService.cs`（多处）
- `Mc.ClientUser.Service/BonusService.cs`（4 块）
- `Mc.ClientUser.Service/MQSubscribe/CRM2/MemberDeRemindSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM2/BonusClearRemindSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM2/GradeRetainSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM2/MemberUpRemindSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM2/BonusClearInformSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM2/MallCardAddSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM2/BonusVerifySub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM3/MemberDeRemindSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM3/MemberUpRemindSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM3/MemberRetainSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM3/Bus/BonusClearRemindSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM3/BonusClearInformSub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM3/BonusVerifySub.cs`
- `Mc.ClientUser.Service/MQSubscribe/CRM3/MallCardAddSub.cs`

## 附录 2：③ UpdateUserInfo 调用点清单（19 处活跃 + 4 处注释）

活跃调用（整块删除 `try/catch` + `MemberInfoRequest` 构造）：

- `Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MemberController.cs:474`
- `Mc.ClientUser.MP.Service/MemberService.cs:227`（MP.Service 项目内 `MemberService.cs`）
- `Mc.ClientUser.Service/Mc.ClientUser.Business/UserBunisess.cs:1544`
- `Mc.ClientUser.Service/Mc.ClientUser.Business/MallCardBusiness.cs:786`
- `Mc.ClientUser.Service/Mc.ClientUser.Business/MallCardUpDeCenter/MallCardUpDeManager.cs:568`
- `Mc.ClientUser.Service/Mc.ClientUser.Business/MallCardUpDeCenter/MallCardUpDeManager.cs:621`
- `Mc.ClientUser.Service/Mc.ClientUser.EBService/TaskService/TSPCRMMallCardAddTaskService.cs:320`
- `Mc.ClientUser.Service/Mc.ClientUser.EBService/TaskService/TSPCRMMallCardAddTaskService.cs:676`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/MallCardService.cs:913`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/UserService.cs:842`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/UserService.cs:1229`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/UserService.cs:4911`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/LocalCRMService.cs:791`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/LocalCRMService.cs:1206`（非 `.Std`）
- `Mc.ClientUser.Service/Mc.ClientUser.Service/LocalCRMService.cs:1842`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/MemberUpgradeService.cs:189`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/MallCardUpDeTask/MallCardUpService.cs:128`
- `Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/UpdateMobileSub.cs:125`（非 `.Std`）
- `Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/UpdateMobileSub.cs:128`（非 `.Std`）

注释行（连注释一并删除）：
- `MemberController.cs:346`
- `MallCardUpDeManager.cs:263`
- `MallCardAddSub.cs`（CRM2 `:338`、CRM3 `:360`）
