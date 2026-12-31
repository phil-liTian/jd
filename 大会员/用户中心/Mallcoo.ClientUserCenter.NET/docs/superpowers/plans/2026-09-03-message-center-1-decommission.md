# 消息中心 1.0 依赖下线 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 清除 Mallcoo.ClientUserCenter.NET 仓库对消息中心 1.0 服务（`msg.service.mallcoo.cn`）的全部依赖，单 MR 一次性完成。

**Architecture:** 纯删除型重构。MC1 承担三类能力：① 模板推送（与 MC2 双写，删 1.0 留 2.0）；② App 消息读取（保端点返回空）；③ UpdateUserInfo 资料同步（整块删）。删完代码再删 NuGet 包引用（`ThirdPartAgent` 是共享 ProjectReference，必须全仓 MC1 代码清干净后才能删包，否则破编译）。

**Tech Stack:** .NET 6 / C# / Raven.Rpc.HttpProtocol（HTTP RPC）。三个解决方案：`source/Mc.ClientUser.Service.sln`、`source/Mc.ClientUser.MP.sln`、`source/Mc.ClientUser.WebApp.sln`。

**Spec:** `docs/superpowers/specs/2026-09-03-message-center-1-decommission-design.md`

## Global Constraints

- 仅删 MC1（`msg.service.mallcoo.cn` / `Mc.MessageCenter.*` 非 2.0），**保留 MC2**（`msg2.dispatcher.mallcoo.cn` / `Mc.MessageCenter2.*` / `messagecenterV2` 配置键）。
- MC1 客户端两类：`Mc.MessageCenter.Client.Std.*`（大多数）与 `Mc.MessageCenter.Client.*`（非 Std，少量：`LocalCRMService.cs:1206`、`UpdateMobileSub` CRM2/CRM3）。
- MC1 Protocol 类型：`TemplateMessage`、`MemberInfoRequest`、`AppPushMessageModel`、`MsgInfoRequest`、`MsgInfo`。删调用后这些 using 若文件内无其他引用则一并删。
- `CodeEnum` 来自 NuGet `Mc.Mall.Code`，成员有 `DataIsNull`（已确认，用于 `GetByID` 返回空）。
- 无单元测试覆盖这些 `try/catch` 外部 RPC 调用路径。验证靠 `dotnet build`（0 error）+ grep 残留扫描，不靠 TDD。
- 提交：每个 Task 结束 commit 一次。commit message 末尾加 `Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>`。

## 验证命令（每个代码 Task 结束后运行）

```bash
# 构建对应解决方案（见各 Task）
dotnet build <sln> 2>&1 | tail -5   # 预期 0 error

# 残留扫描（每个 Task 后跑对应范围）
grep -rn "Mc.MessageCenter.Client\b\|Mc.MessageCenter.Protocol\b\|TemplateMessageService\|AppPushConsumerService" --include="*.cs" <改动目录>
# 预期：仅剩 MessageCenter2（2.0）
```

---

### Task 1: 清理 Shared 库 ThirdPartAgent 的 MC1 推送块

**Files:**
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Agent/CRM0_Agent.cs`（2 个 1.0 块：`:1169`、`:1229`）
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Agent/CRM1_Agent.cs`（1 个 1.0 块：`:497`）

**Interfaces:** ThirdPartAgent 是 ProjectReference，被 Service/MP/Consume 多处引用。本 Task 只删 1.0 推送块，**不删 csproj 包引用**（Task 11 统一删），故改完仍可编译。

**删法（适用于所有 ① 双写块）：** 删除从 `#region 消息中心推送1.0` 到其 `#endregion` 的整块（含 `try/catch`、`TemplateMessage` 构造、`TemplateMessageService.Instance.Send/SendAsync/SendAt`）。紧跟的 `#region 消息中心推送2.0 ... #endregion` 原样保留。删除后两块之间不留空行堆积（保留 1 个空行分隔即可）。

- [ ] **Step 1: CRM1_Agent.cs 删 1.0 块**

删除 `:497` 起的块（从 `#region 消息中心推送1.0` 到对应 `#endregion`，约 `:497-524`）。该块内 `TemplateMessageService.Instance.SendAsync(templateMessage);` 是 1.0 调用。保留紧随的 `#region 消息中心推送2.0` 块（`:526` 起）。

定位方式：在文件中搜索 `#region 消息中心推送1.0`，删到下一个 `#endregion`（含）。CRM1_Agent 只有一处。

- [ ] **Step 2: CRM0_Agent.cs 删 2 个 1.0 块**

两处 `#region 消息中心推送1.0`：`:1169` 和 `:1229`。每处删到对应 `#endregion`。两处后面都紧跟 `#region 消息中心推送2.0`，保留。块内含 `MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync` 与 `TemplateMessageService.Instance.SendAsync` 两种写法，都删。

- [ ] **Step 3: 清理 CRM0_Agent / CRM1_Agent 的 MC1 using**

CRM0_Agent usings（`:19-20`、`:34-35`，共 4 行）：
```
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;
```
删除这 4 行（删 1.0 块后文件内只剩 `MessageCenter2.*`，均用全限定名，不需要这些 using）。

CRM1_Agent usings（`:21-22`、`:27-28`，共 4 行）：
```
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;
```
删除这 4 行。

- [ ] **Step 4: 构建验证**

Run: `dotnet build source/Mc.ClientUser.Service.sln 2>&1 | tail -5`
Expected: 0 error。若有 `TemplateMessage`/`AppPushConsumerService` 未定义错误，说明有遗漏的 1.0 调用，按报错定位补删。

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Agent/CRM0_Agent.cs source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Agent/CRM1_Agent.cs
git commit -m "refactor: 移除 ThirdPartAgent 对消息中心1.0的推送依赖

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 2: 清理 Service.Business 的 MC1 推送块

**Files（9 个，全部双写、删 1.0 留 2.0）：**
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MallCardBusiness.cs`（2 个 1.0 块 `:691`、`:741`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MallCardUpDeCenter/MallCardUpDeManager.cs`（1 个 1.0 块 `:742`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MQSubscribe/GradeChangeSub.cs`（块含 `SendAt`+`SendAsync` 两次调用，整块删）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MQSubscribe/ModifyVipBonusSub.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MQSubscribe/ConsumeBonusSub.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MemberOpenCenter/MemberOpenManage.cs`（2 块 `:812`、`:1062`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/BonusTacticCenter/BonusTacticContext.cs`（2 块 `:264`、`:318`；`:264` 为 `var aa = ...Send(...)`，`aa` 未被使用，整块删）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/BonusTacticCenter/Tactics/ConsumeTac/CRM1_ConsumeTac.cs`（2 块 `:400`、`:638`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/BonusTacticCenter/Tactics/ConsumeTac/CRM0_CosumeTac.cs`

**删法：** 同 Task 1 — 每处删 `#region 消息中心推送1.0` 到 `#endregion` 整块，保留紧跟的 2.0 块。部分文件 1.0 块内是 `MessageCenter.Client.Std.TemplateMessageService.Instance.SendAt(...)` 全限定写法，同样整块删。

**注意 `var aa = ...` 场景：** `BonusTacticContext.cs:264`、`MemberUpRemindSub.cs`、`MemberDeRemindSub.cs`、`TSPCRMBonusClearRemindTaskService.cs`、`TSPCRMBonusClearTaskService.cs` 里有 `var aa = TemplateMessageService.Instance.Send(...)` 或 `SendAt(...)`。`aa` 仅接收返回值、从未被后续读取（已核实 `BonusTacticContext`、`MemberUpRemindSub`）。删整个 `try/catch` 块即可，无需保留 `aa`。

- [ ] **Step 1: 逐文件删除 1.0 推送块**

对上述 9 个文件，每个文件执行：搜索 `#region 消息中心推送1.0`，删除该 region 到对应 `#endregion`（含），保留紧跟的 2.0 region。`MemberOpenManage.cs`、`MallCardBusiness.cs`、`BonusTacticContext.cs`、`CRM1_ConsumeTac.cs` 各有 2 处，不要漏删。

- [ ] **Step 2: 清理这些文件的 MC1 using**

逐文件检查 `using Mc.MessageCenter.*;`（非 2.0）。删 1.0 块后若文件内只剩 `MessageCenter2.*`（全限定，无需 using）或无 MC 引用，则删除这些 using 行。典型：`MallCardBusiness.cs`、`MallCardUpDeManager.cs`、`MemberOpenManage.cs`、`BonusTacticContext.cs`、`CRM1_ConsumeTac.cs`、`CRM0_CosumeTac.cs`、`GradeChangeSub.cs`、`ModifyVipBonusSub.cs`、`ConsumeBonusSub.cs` 顶部若有 `using Mc.MessageCenter.Client.Std;` / `using Mc.MessageCenter.Protocol.Std;` 等行则删。**删前确认文件内无 `MessageCenter.` 开头但非 `MessageCenter2.` 的类型引用**（grep `MessageCenter\.` 排除 `MessageCenter2`）。

- [ ] **Step 3: 构建验证**

Run: `dotnet build source/Mc.ClientUser.Service.sln 2>&1 | tail -5`
Expected: 0 error。

- [ ] **Step 4: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Business/
git commit -m "refactor: 移除 Service.Business 对消息中心1.0的推送依赖

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 3: 清理 Service.Service 的 MC1 推送块 + UpdateUserInfo

**Files:**
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MallCardService.cs`（2 个 1.0 推送块 `:1180`、`:2255`；1 处 UpdateUserInfo `:913`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/LocalCRMService.cs`（多处 1.0 推送块 `:744`、`:1568`、`:1619`、`:1679`、`:1980`；3 处 UpdateUserInfo `:791`、`:1206`、`:1842`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/BonusService.cs`（4 个 1.0 推送块 `:1867`、`:1983`、`:2036`、`:2102`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/UserService.cs`（3 处 UpdateUserInfo `:842`、`:1229`、`:4911`；无 1.0 推送块——本文件只有 UpdateUserInfo）

**③ UpdateUserInfo 删法：** 删除整个 `try { ... MemberInfoRequest ... AppPushConsumerService.Instance.UpdateUserInfo(...) } catch {}` 块（含前面的 `//通知消息中心变更` 或 `//消息中心信息变更埋点` 注释）。注意 `LocalCRMService.cs:1206` 是非 `.Std` 写法 `Mc.MessageCenter.Client.AppPushConsumerService.Instance.UpdateUserInfo`，同样整块删。

**① 推送块删法：** 同 Task 1，删 `#region 消息中心推送1.0` 到 `#endregion`，留 2.0。

- [ ] **Step 1: LocalCRMService.cs — 删 3 处 UpdateUserInfo + 5 处 1.0 推送块**

UpdateUserInfo 三处：`:786-794`（`//MallID` 注释 + `MemberInfoRequest` + `UpdateUserInfo` + `try/catch`）、`:1200-1208`（非 Std `MessageCenter.Protocol.MemberInfoRequest` + `Mc.MessageCenter.Client.AppPushConsumerService`）、`:1837-1844`。每处删整个 `try { ... } catch {}`（含前导注释 `//通知消息中心变更` 或 `//消息中心信息变更埋点`）。

1.0 推送块五处：`:744`（`SendAt`）、`:1568`（`SendAsync`，块内全限定 `MessageCenter.Client.Std.TemplateMessageService`）、`:1619`、`:1679`、`:1980`（`SendAt`+`SendAsync` 两个调用在一个 try 内）。每处删 `#region 消息中心推送1.0` 到 `#endregion`，保留紧跟 2.0 region。

- [ ] **Step 2: LocalCRMService.cs — 清理 4 行 MC1 using**

`:21-24`：
```
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Protocol.Std;
```
全删（删完 1.0 后文件内只剩 `MessageCenter2.*` 全限定调用，不需要这些 using）。

- [ ] **Step 3: MallCardService.cs — 删 2 处 1.0 推送块 + 1 处 UpdateUserInfo**

推送块 `:1180`（`MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync`）和 `:2255`（`MessageCenter.Protocol.Std.TemplateMessage templateMessage` + `MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync`）。每处删 `#region 消息中心推送1.0` 到 `#endregion`，保留 2.0。

UpdateUserInfo `:913`：删 `try { MemberInfoRequest ... UpdateUserInfo } catch {}`（含前导注释）。本文件无 MC1 using（已核实全限定调用）。

- [ ] **Step 4: BonusService.cs — 删 4 处 1.0 推送块**

`:1867`、`:1983`、`:2036`、`:2102`，均 `MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync`。同删法。检查并删除文件顶部 MC1 using（若有）。

- [ ] **Step 5: UserService.cs — 删 3 处 UpdateUserInfo**

`:836-843`、`:1225-1231`、`:4905-4912`。每处删整个 `try { MemberInfoRequest ... UpdateUserInfo } catch {}`。本文件无 MC1 using（已核实，全限定调用，`using Mc.ClientUser.ThirdPartAgent;` 保留）。

- [ ] **Step 6: 构建验证**

Run: `dotnet build source/Mc.ClientUser.Service.sln 2>&1 | tail -5`
Expected: 0 error。

- [ ] **Step 7: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Service/
git commit -m "refactor: 移除 Service.Service 对消息中心1.0的推送与资料同步依赖

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 4: 清理 Service.Business 剩余 UpdateUserInfo + Service.EBService 推送块

**Files:**
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/UserBunisess.cs`（UpdateUserInfo `:1544`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MallCardBusiness.cs`（UpdateUserInfo `:786`；1.0 推送块已在 Task 2 处理）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/MallCardUpDeCenter/MallCardUpDeManager.cs`（UpdateUserInfo `:568`、`:621`；注释行 `:263`；1.0 推送块 `:742` 已在 Task 2 处理）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/MemberUpgradeService.cs`（UpdateUserInfo `:189`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/MallCardUpDeTask/MallCardUpService.cs`（UpdateUserInfo `:128`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/UpdateMobileSub.cs`（UpdateUserInfo `:125`，非 Std）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/UpdateMobileSub.cs`（UpdateUserInfo `:128`，非 Std）
- `source/Mc.ClientUser.Service/Mc.ClientUser.EBService/TaskService/TSPCRMMallCardAddTaskService.cs`（1.0 推送块 `:283`、`:638`；UpdateUserInfo `:320`、`:676`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.EBService/TaskService/TSPCRMBonusClearRemindTaskService.cs`（1.0 推送块，多处 `var aa = Send/SendAt`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.EBService/TaskService/TSPCRMBonusClearTaskService.cs`（1.0 推送块，多处）
- `source/Mc.ClientUser.Service/Mc.ClientUser.EBService/ConsumeBonusCallBackTacticCenter/Tactics/PhotoBonusTac.cs`（1.0 推送块 `:88`）

- [ ] **Step 1: 删 Business 层剩余 UpdateUserInfo**

`UserBunisess.cs:1544`、`MallCardBusiness.cs:786`、`MallCardUpDeManager.cs:568` 与 `:621`：每处删整个 `try { MemberInfoRequest ... UpdateUserInfo } catch {}`（含前导注释）。`MallCardUpDeManager.cs:263` 是注释行 `//    Mc.MessageCenter.Client.AppPushConsumerService...`，连注释删。

- [ ] **Step 2: 删 Service 层 TaskService 与 MQSubscribe 的 UpdateUserInfo**

`MemberUpgradeService.cs:189`、`MallCardUpService.cs:128`、`UpdateMobileSub.cs`(CRM2 `:125`、CRM3 `:128`，均非 Std `Mc.MessageCenter.Client.AppPushConsumerService`)。同删法。

- [ ] **Step 3: 删 EBService 1.0 推送块 + UpdateUserInfo**

`TSPCRMMallCardAddTaskService.cs`：2 个 1.0 推送块（`:283` `SendAt`、`:638` `SendAt`）删 region 留 2.0；2 处 UpdateUserInfo（`:320`、`:676`）删 try/catch 块。

`TSPCRMBonusClearRemindTaskService.cs`、`TSPCRMBonusClearTaskService.cs`：删所有 `#region 消息中心推送1.0` 到 `#endregion`（含 `var aa = ...Send/SendAt`），留 2.0。

`PhotoBonusTac.cs:88`：删 1.0 推送 region，留 2.0。

- [ ] **Step 4: 清理这些文件的 MC1 using**

逐文件检查删除 `using Mc.MessageCenter.*;`（非 2.0），删前 grep 确认无残留 `MessageCenter.` 非 2.0 引用。

- [ ] **Step 5: 构建验证**

Run: `dotnet build source/Mc.ClientUser.Service.sln 2>&1 | tail -5`
Expected: 0 error。

- [ ] **Step 6: 残留扫描**

Run: `grep -rn "AppPushConsumerService\|TemplateMessageService\|MemberInfoRequest" --include="*.cs" source/Mc.ClientUser.Service/`
Expected: 无输出（或仅注释行，连注释也清掉）。

- [ ] **Step 7: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Business/ source/Mc.ClientUser.Service/Mc.ClientUser.Service/ source/Mc.ClientUser.Service/Mc.ClientUser.EBService/
git commit -m "refactor: 移除 Service 层剩余消息中心1.0推送与UpdateUserInfo依赖

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 5: 清理 Service 层 MQSubscribe CRM2/CRM3 剩余 1.0 推送块 + 注释行

**Files（双写推送块，删 1.0 留 2.0）：**
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/MemberDeRemindSub.cs`（`var aa = Send/SendAt`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/BonusClearRemindSub.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/GradeRetainSub.cs`（`SendAt`+`SendAsync`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/MemberUpRemindSub.cs`（`var aa = Send/SendAt`，3 处调用在一个 try 内）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/BonusClearInformSub.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/MallCardAddSub.cs`（含注释行 `:338`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM2/BonusVerifySub.cs`（2 块 `:234`、`:286`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/MemberDeRemindSub.cs`（`var aa`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/MemberUpRemindSub.cs`（`var aa = Send` `:59`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/MemberRetainSub.cs`（`SendAt`+`SendAsync`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/Bus/BonusClearRemindSub.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/BonusClearInformSub.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/BonusVerifySub.cs`（2 块 `:257`、`:309`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/CRM3/MallCardAddSub.cs`（含注释行 `:360`）

- [ ] **Step 1: 逐文件删 1.0 推送 region 留 2.0**

对 14 个文件，每个搜索 `#region 消息中心推送1.0`，删到 `#endregion`，保留紧跟 2.0 region。`BonusVerifySub.cs`（CRM2/CRM3）各 2 处。`MallCardAddSub.cs`（CRM2 `:338`、CRM3 `:360`）的注释行 `//Mc.MessageCenter.Client.AppPushConsumerService...UpdateUserInfo` 连注释删。

- [ ] **Step 2: 清理 MC1 using**

逐文件删 `using Mc.MessageCenter.*;`（非 2.0），删前 grep 确认。

- [ ] **Step 3: 构建验证**

Run: `dotnet build source/Mc.ClientUser.Service.sln 2>&1 | tail -5`
Expected: 0 error。

- [ ] **Step 4: 残留扫描**

Run: `grep -rn "TemplateMessageService\|AppPushConsumerService\|MemberInfoRequest\|Mc.MessageCenter.Protocol\|Mc.MessageCenter.Client" --include="*.cs" source/Mc.ClientUser.Service/ | grep -v MessageCenter2`
Expected: 无输出。

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Service/MQSubscribe/
git commit -m "refactor: 移除 MQSubscribe CRM2/CRM3 对消息中心1.0的推送依赖

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 6: 清理 Service 层客户端初始化（Init 调用）+ 配置项

**Files:**
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Config/ServiceConfig.cs`（`:42-52`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service.StandardHostWeb/Config/ServiceConfig.cs`（`:42-51`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.ReceiptVerifyService.Worker/GlobalService.cs`（`:8-12`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.SyncMemberService.Worker/GlobalService.cs`（`:9-13`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/GlobalService.cs`（`:18-20`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.Worker/GlobalService.cs`（`:8-11`）
- `source/Mc.ClientUser.Service/Mc.ClientUser.BatchBonusService.HostApi/GlobalService.cs`（`:32-35`）

**删法：** 删除 `//初始化消息中心服務端` 注释 + `messagecenter` 配置读取 + 为 MC1 创建的 `RpcHttpClient` 局部变量（`rpcClient_templateMessage`、`rpcClient_appPush`、`rpcClient_MessageService`）+ `TemplateMessageService.Init` / `AppPushConsumerService.Init` 调用 + `RegistTracing`。保留 2.0 的 `messagecenterV2` 读取与 `MessageCenter2...Init`。

- [ ] **Step 1: Service.HostWeb/ServiceConfig.cs `:42-52`**

删除：
```csharp
            //初始化消息中心服務端
            string messagecenterUrl = System.Configuration.ConfigurationManager.AppSettings["messagecenter"];
            //Mc.MessageCenter.Client.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            //模板消息初始化
            var rpcClient_templateMessage = new RpcHttpClient(messagecenterUrl, timeout: 6000);
            rpcClient_templateMessage.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MessageCenter.Client.Std.TemplateMessageService.Init(rpcClient_templateMessage);
            //app消息初始化
            var rpcClient_appPush = new RpcHttpClient(messagecenterUrl, timeout: 6000);
            rpcClient_appPush.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MessageCenter.Client.Std.AppPushConsumerService.Init(rpcClient_appPush);
```
保留紧跟的 `//3rd` 与后续 `messagecenterV2` 块。

- [ ] **Step 2: StandardHostWeb/ServiceConfig.cs `:42-51`**

删除同 Step 1 结构的块（`Mc.MessageCenter.Client.Std.TemplateMessageService.Init` + `AppPushConsumerService.Init` + 2 个 RpcHttpClient + tracing + `messagecenter` 读取 + 注释）。保留 `messagecenterV2` 块。

- [ ] **Step 3: 4 个 Worker 的 GlobalService.cs**

`ReceiptVerifyService.Worker/GlobalService.cs:8-12`、`SyncMemberService.Worker/GlobalService.cs:9-13`、`TaskService.Worker/GlobalService.cs:8-11`、`BatchBonusService.HostApi/GlobalService.cs:32-35`：删除 `//初始化消息中心服務端` + `messagecenter` 读取 + 2 行 Init（TemplateMessage + AppPush）+ 注释行 `//Mc.MessageCenter.Client.AppPushConsumerService.Init(...)`。保留 2.0 Init 与其他客户端 Init。

`TaskService.WebApi/GlobalService.cs:18-20`：删除：
```csharp
            // 初始化消息中心服务端
            //ClientInit("messagecenter", (client) => MessageCenter.Client.TemplateMessageService.Init(client));
            ClientInit("messagecenter", MessageCenter.Client.Std.TemplateMessageService.Init);
```
保留其余 `ClientInit` 调用（opservice 等）。

- [ ] **Step 4: 构建验证**

Run: `dotnet build source/Mc.ClientUser.Service.sln 2>&1 | tail -5`
Expected: 0 error。若有 `messagecenter` 配置键未使用警告，忽略；若报 `SiteDomain_MessageSevice` 等 WebConfig 错误，说明 MP 层未改（Task 7 处理）。

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Config/ServiceConfig.cs source/Mc.ClientUser.Service/Mc.ClientUser.Service.StandardHostWeb/Config/ServiceConfig.cs source/Mc.ClientUser.Service/Mc.ClientUser.ReceiptVerifyService.Worker/GlobalService.cs source/Mc.ClientUser.Service/Mc.ClientUser.SyncMemberService.Worker/GlobalService.cs source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/GlobalService.cs source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.Worker/GlobalService.cs source/Mc.ClientUser.Service/Mc.ClientUser.BatchBonusService.HostApi/GlobalService.cs
git commit -m "refactor: 移除 Service 层消息中心1.0客户端初始化

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 7: 清理 MP 层（WebSite + HostApi + MP.Service）

**Files:**
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/PosController.cs`（2 个 1.0 推送块 `:929`、`:1329`）
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/OutSourceController.cs`（1 个 1.0 推送块 `:470`）
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MemberController.cs`（注释块 `:337-349` + 活跃 UpdateUserInfo `:466-476`）
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/GlobalService.cs`（Init `:20-21`）
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/WebConfig.cs`（`SiteDomain_MessageSevice` `:88-90`）
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.HostApi/GlobalService.cs`（Init `:20-21`）
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.HostApi/WebConfig.cs`（`SiteDomain_MessageSevice` `:88-90`）
- `source/Mc.ClientUser.MP.Service/MemberService.cs`（UpdateUserInfo `:219-229`）

- [ ] **Step 1: PosController.cs 删 2 个 1.0 推送块**

`:929`、`:1329`，删 `#region 消息中心推送1.0` 到 `#endregion`，保留 2.0。删完后删文件 `:16-17` 的 `using Mc.MessageCenter.Client.Std;` + `using Mc.MessageCenter.Protocol.Std;`（确认无其他 MC1 引用）。

- [ ] **Step 2: OutSourceController.cs 删 1.0 推送块 + using**

`:470` 删 region 留 2.0。删 `:20-21` 的 MC1 using。

- [ ] **Step 3: MemberController.cs 删注释块 + 活跃 UpdateUserInfo**

`:337-349` 注释块（`////消息中心信息变更埋点` 到 `//catch { }`）整块删除。`:466-476` 活跃 `try { MemberInfoRequest ... AppPushConsumerService.Instance.UpdateUserInfo } catch {}` 整块删除（含 `//消息中心信息变更埋点` 注释）。MemberController 无 MC1 using（已核实）。

- [ ] **Step 4: MP.Service/MemberService.cs 删 UpdateUserInfo**

`:219-229`：删 `//消息中心信息变更埋点` + `try { MessageCenter.Protocol.Std.MemberInfoRequest ... Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo } catch {}`。本文件无 MC1 using（已核实，全限定调用）。

- [ ] **Step 5: MP.WebSite/GlobalService.cs 删 Init**

`:19-21`：
```csharp
            //初始化消息中心服務端
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_MessageSevice, timeout: 3000));
            Mc.MessageCenter.Client.Std.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_MessageSevice, timeout: 3000));
```
删除这 3 行。保留 `:67` 起的 2.0 Init 块。

- [ ] **Step 6: MP.HostApi/GlobalService.cs 删 Init**

同 Step 5 结构，删 `:19-21` 的 3 行。保留 2.0 Init。

- [ ] **Step 7: WebConfig.cs 删 SiteDomain_MessageSevice（WebSite + HostApi 各一处）**

两文件 `:86-90`：
```csharp
        /// <summary>
        /// 消息中心服务
        /// </summary>
        public static string SiteDomain_MessageSevice = ConfigurationManager.AppSettings["Service_MessageCenter"];
```
删除这 4 行（含注释）。注意 `SiteDomain_MessageSevice` 拼写（Sevice 非 Service）——删前 grep 确认无其他引用：`grep -rn "SiteDomain_MessageSevice" source/`，预期仅 GlobalService（已删）。

- [ ] **Step 8: 构建验证**

Run: `dotnet build source/Mc.ClientUser.MP.sln 2>&1 | tail -5`
Expected: 0 error。

- [ ] **Step 9: Commit**

```bash
git add source/Mc.ClientUser.MP/ source/Mc.ClientUser.MP.Service/
git commit -m "refactor: 移除 MP 层对消息中心1.0的依赖

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 8: 清理 WebApi + ReceiptDiscern 层（含 App 端点降级）

**Files:**
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Controllers/MsgInfoController.cs`（`GetByID` 端点降级 `:17-42`）
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Controllers/UserController.cs`（`GetNoticeFavoriteAndCheckinCount` 删未读数块 `:4536-4553`）
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/App_Start/ServiceConfig.cs`（Init `:66-69`）
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Filters/UserRiskControlAttribute.cs`（stale using `:4`）
- `source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/GlobalService.cs`（Init `:50-53`）
- `source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/App_Start/ServiceConfig.cs`（Init `:62-65`）
- `source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/Controllers/ReceiptDiscernV2Controller.cs`（stale using `:11`）

- [ ] **Step 1: MsgInfoController.GetByID 降级为返回空**

将 `:17-42` 的方法体（`MsgInfoRequest` 构造 + `GetMessage` 调用 + `res.Code` 判断 + `ModelConverter.ConvertObject`）替换为直接返回 `DataIsNull`。改后完整方法：

```csharp
        [HttpPost]
        public async Task<GetMsgInfoByIDResponse> GetByID(GetMsgInfoByIDRequest request)
        {
            GetMsgInfoByIDResponse result = new GetMsgInfoByIDResponse();
            if (request == null || string.IsNullOrWhiteSpace(request.MsgID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            // 消息中心1.0已下线，消息详情不再提供
            result.Code = CodeEnum.DataIsNull.GetValue();
            result.Message = "消息服务已下线";
            return result;
        }
```

删除文件 `:4` 的 `using Mc.MessageCenter.Protocol.Std;`（确认 `MsgInfo`/`MsgInfoRequest` 不再使用）。`using Mc.ClientUser.Util;`、`using Mc.Mall.Code;` 保留。

- [ ] **Step 2: UserController.GetNoticeFavoriteAndCheckinCount 删未读数块**

删除 `:4536-4553` 的 `#region 获取当前未读消息条数 ... #endregion` 整块（`AppPushMessageModel` 构造 + `GetUnReadCount` 调用 + `if (resMsg.Code == 1) { ... UnReadNoticeCount = resMsg.Data; }`）。删除后方法直接返回 `res`（`UnReadNoticeCount` 保持 `NoticeFavoriteAndCheckinCountCModel` 默认值 `0`，字段类型 `long`）。

`UserController.cs` 无 `using Mc.MessageCenter.*;`（已核实，全限定 `MessageCenter.Protocol.Std.AppPushMessageModel` 调用），无需删 using。

- [ ] **Step 3: WebApi/ServiceConfig.cs 删 Init**

`:66-69`：
```csharp
            //消息中心服务
            var rpcClient_MessageService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MessageService"], timeout: 3000);
            rpcClient_MessageService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MessageCenter.Client.Std.AppPushConsumerService.Init(rpcClient_MessageService);
```
删除这 4 行。保留前后其他客户端 Init。

- [ ] **Step 4: ReceiptDiscern/GlobalService.cs 删 Init**

`:50-53`：同 Step 3 结构（`RpcHttpClient` 不带 `Raven.` 前缀），删 4 行。

- [ ] **Step 5: ReceiptDiscern/ServiceConfig.cs 删 Init**

`:62-65`：同 Step 3 结构，删 4 行。

- [ ] **Step 6: 删 2 处 stale using**

`UserRiskControlAttribute.cs:4`：删 `using Mc.MessageCenter.Protocol.Std;`。
`ReceiptDiscernV2Controller.cs:11`：删 `using Mc.MessageCenter.Protocol.Std;`。
（两文件已核实仅 using 不调用。）

- [ ] **Step 7: 构建验证**

Run: `dotnet build source/Mc.ClientUser.WebApp.sln 2>&1 | tail -5`
Expected: 0 error。

- [ ] **Step 8: Commit**

```bash
git add source/Mc.ClientUser.WebAPP/
git commit -m "refactor: 移除 WebApi/ReceiptDiscern 对消息中心1.0的依赖,App端点降级返回空

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 9: 清理 stale using（MallPermissionAttribute）

**Files:**
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Filters/MallPermissionAttribute.cs:6`

- [ ] **Step 1: 删 stale using**

删 `:6` 的 `using Mc.MessageCenter.Protocol.Std;`（文件内仅 using 不调用，已核实）。

- [ ] **Step 2: 构建验证**

Run: `dotnet build source/Mc.ClientUser.MP.sln 2>&1 | tail -5`
Expected: 0 error。

- [ ] **Step 3: Commit**

```bash
git add source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Filters/MallPermissionAttribute.cs
git commit -m "chore: 移除 MallPermissionAttribute 无效的MessageCenter using

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 10: 清理配置项（36 个 appsettings + testsettings）

**Files:** 全仓 appsettings（3 套环境 × 12 站点）+ testsettings，见 spec 附录。

**删法：** 每个文件删除 `messagecenter` / `Service_MessageCenter` / `MessageService` 三个键及其上的 `// <!--消息中心-->` / `// <!-- 消息中心服务 -->` 注释行。**保留** `messagecenterV2` 与 `// <!--消息中心2.0-->`。

键与文件对应：
- `Service_MessageCenter`：MP.WebSite、MP.HostApi（各 test/Development/product）
- `MessageService`：WebApi、ReceiptDiscern（各 3 套）
- `messagecenter`：Service.HostWeb、StandardHostWeb、TaskService.WebApi、TaskService.Worker、CRMEventBusTaskService、SyncMemberService.Worker、ReceiptVerifyService.Worker、BatchBonusService.HostApi（各 3 套）
- testsettings：`Mc.ClientUser.MP.WebSite.Tests/testsettings.json` 的 `Service_MessageCenter`

- [ ] **Step 1: 删 MP 站点配置**

`Mc.ClientUser.MP.WebSite/appsettings.{test,Development,product}.json`、`Mc.ClientUser.MP.HostApi/appsettings.{test,Development,product}.json`：删 `Service_MessageCenter` 行 + 上方 `// <!--消息中心-->` 与 `// <!-- 消息中心-->` 两行注释（MP.WebSite/HostApi 有两行注释，都删）。保留 `messagecenterV2` 块。

- [ ] **Step 2: 删 WebApi/ReceiptDiscern 配置**

`Mallcoo.ClientUser.WebApi/appsettings.{test,Development,product}.json`、`Mallcoo.ReceiptDiscern.WebApi/appsettings.{test,Development,product}.json`：删 `MessageService` 行 + `// <!-- 消息中心服务 -->` 注释。

- [ ] **Step 3: 删 Service 站点配置**

对 8 个 Service 站点（HostWeb、StandardHostWeb、TaskService.WebApi、TaskService.Worker、CRMEventBusTaskService、SyncMemberService.Worker、ReceiptVerifyService.Worker、BatchBonusService.HostApi）各 3 套环境：删 `messagecenter` 行 + `// <!--消息中心-->` 注释。保留 `messagecenterV2` 块。

- [ ] **Step 4: 删 testsettings**

`Mc.ClientUser.MP.WebSite.Tests/testsettings.json:73`：删 `Service_MessageCenter` 行 + 上方注释。

- [ ] **Step 5: 残留扫描**

Run: `grep -rn "\"messagecenter\"\|Service_MessageCenter\|\"MessageService\"" --include="*.json" source/ | grep -v messagecenterV2`
Expected: 无输出（`messagecenterV2` 被排除）。

Run: `grep -rn "msg.service.mallcoo.cn\|msg.service-t.mallcoo.cn" --include="*.json" source/`
Expected: 无输出。

- [ ] **Step 6: Commit**

```bash
git add -A source/
git commit -m "chore: 移除消息中心1.0配置项(messagecenter/Service_MessageCenter/MessageService)

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

### Task 11: 删除 NuGet 包引用 + 全量验证

**Files:**
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Mallcoo.ClientUser.WebApi.csproj:25`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/Mallcoo.ReceiptDiscern.WebApi.csproj:16`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Mc.ClientUser.ThirdPartAgent.csproj:42`

**前提：** Task 1-10 全部完成且全仓无 MC1 代码残留。删包后编译不应再依赖 `Mc.MessageCenter.*`（非 2.0）类型。

- [ ] **Step 1: 删 3 处 PackageReference**

每个 csproj 删一行：
```xml
		<PackageReference Include="msg.service.mallcoo.cn" Version="1.1.5" />
```
保留 `msg2.dispatcher.mallcoo.cn` 引用（ThirdPartAgent.csproj `:43`）。

- [ ] **Step 2: 全量构建三个解决方案**

Run:
```bash
dotnet build source/Mc.ClientUser.Service.sln 2>&1 | tail -5
dotnet build source/Mc.ClientUser.MP.sln 2>&1 | tail -5
dotnet build source/Mc.ClientUser.WebApp.sln 2>&1 | tail -5
```
Expected: 三个 sln 均 0 error。若报 `Mc.MessageCenter.*`（非 2.0）类型未找到，说明 Task 1-10 有遗漏调用点，按报错回补。

- [ ] **Step 3: 全仓残留扫描**

Run:
```bash
grep -rn "msg.service.mallcoo.cn" --include="*.cs" --include="*.csproj" --include="*.json" source/
grep -rn "Mc.MessageCenter.Client\b\|Mc.MessageCenter.Protocol\b" --include="*.cs" source/ | grep -v MessageCenter2
grep -rn "TemplateMessageService\|AppPushConsumerService" --include="*.cs" source/
grep -rn "\"messagecenter\"\|Service_MessageCenter\|\"MessageService\"" --include="*.json" source/ | grep -v messagecenterV2
grep -rn "msg.service" --include="*.cs" --include="*.csproj" --include="*.json" source/
```
Expected: 全部无输出（或仅 `MessageCenter2` 2.0 命中、`docs/` 下 spec/plan 文档命中）。`UserCModel.cs:1919` 的 `#region 消息中心，支付中心使用` 注释是业务领域注释，不指向 1.0 服务，保留——若 grep 命中此行，确认是注释即可。

- [ ] **Step 4: Commit**

```bash
git add source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Mallcoo.ClientUser.WebApi.csproj source/Mc.ClientUser.WebAPP/Mallcoo.ReceiptDiscern.WebApi/Mallcoo.ReceiptDiscern.WebApi.csproj source/Mc.ClientUser.Shared/Mc.ClientUser.ThirdPartAgent/Mc.ClientUser.ThirdPartAgent.csproj
git commit -m "refactor: 移除 msg.service.mallcoo.cn NuGet包引用,消息中心1.0依赖下线完成

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
```

---

## 运行验证（部署后，非本 MR 范围）

无单元测试覆盖。测试环境部署后人工验证：
- MP 后台触发积分变更推送，确认 MC2 推送仍送达（1.0 块已删，不影响 2.0）。
- App 端调用 `GetByID`（消息详情）与 `GetNoticeFavoriteAndCheckinCount`（未读数），确认端点不 404、返回 `DataIsNull`/未读数 0。
- 触发会员资料变更（改手机、开卡、升级），确认无 `UpdateUserInfo` 报错日志（调用已删）。
