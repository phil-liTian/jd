# 支付宝会员卡 3.1 运营层升级与存量卡重推 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在用户管理后台落地「研发配置 → 支付宝会员卡升级」，点击开始后分页生成明细，并由 TaskService.WebApi 的 TSP Enqueue / Dequeue 对存量支付宝会员卡按新模板幂等重推，未解决失败为 0 后切到 3.1。

**Architecture:** 纯规则（明细终态判定、白名单解析、添加商场校验）先用 xUnit 锁住。MP 只做手动控制与分页生成明细；推送与切版本在 `AliPayCardUpgradeTspService` 中完成，模式对齐现有 `MemberUpgradeService` / `TSPMallCardUpdateTaskService`。配置检查复用已有 `AliPayCardConfigChecker`。

**Tech Stack:** .NET 6、MongoDB、Redis 不用于限流、TSP Staging、xUnit、MP MVC + jQuery、现有 `AliPayCardBusiness.AliPayCardUpdate`。

## Global Constraints

- 升级状态值域与【A】一致：`0/10/11/12/20/21/22/30/90`
- 任务表 `Status` 与 `AliPayCRMConfig.UpgradeStatus` 必须同步
- 状态更新使用 `ID + 期望当前 Status` 原子条件更新
- 明细只冻结身份；执行一律 `AliPayCardUpdate(Act = 2)`
- 不新建独立 Worker；不在研发配置页配置 QPS
- Enqueue 只推 `Status=20` 且 `DetailGenerated=true` 的待处理未锁定明细
- 失败自动重试上限 3 次；未解决失败数不为 0 不切 `CardVersion=31`
- 全部终态且未解决失败数为 0 → `30` + `CardVersion=31`；未解决失败数 > 0 → `22`
- 从 `21/22` 续跑不重新扫卡
- 双重权限：权限点 `DevConfig` + 配置白名单，默认含 `mc_sj610348`
- 依赖【A】已具备项目级模板与 `AliPayCardConfigChecker`
- 取消不自动删合并模板

---

## 文件结构

新建：

- `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeDetailStatus.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeStep.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardUpgradeFinishRules.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayDevConfigWhitelist.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardUpgradeAddMallRules.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeTask.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeDetail.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeLog.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardUpgradeTaskRepo.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardUpgradeDetailRepo.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardUpgradeLogRepo.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Business/AliPay/AliPayCardUpgradeBusiness.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/AliPayCardUpgradeTspService.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/Controllers/AliPayCardUpgradeController.cs`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Filters/CheckDevConfigAttribute.cs`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/DevConfigController.cs`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/Index.cshtml`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeList.cshtml`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeListView.cshtml`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeDetail.cshtml`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/devconfig/alipaycardupgrade.js`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardUpgradeFinishRulesTests.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayDevConfigWhitelistTests.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardUpgradeAddMallRulesTests.cs`
- `docs/alipay/3.1/alipay-card-upgrade-indexes.md`

修改：

- `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/PermissionList.cs` 追加 `DevConfig`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.json`（及 Development / test / product）追加白名单键
- `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/appsettings.*.json` 追加 `TSP.AppID.AliPayCardUpgrade`（值由运维在各环境配置，开发环境可先占位空串或复用测试 AppID，上线前必须换成真实值）

---

### Task 1: 明细终态与收尾规则

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeDetailStatus.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeStep.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardUpgradeFinishRules.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardUpgradeFinishRulesTests.cs`

**Interfaces:**

- Produces: `AliPayCardUpgradeDetailStatus`、`AliPayCardUpgradeStep`、`AliPayCardUpgradeFinishRules.ResolveTaskOutcome`、`CanAutoRetry`、`ShouldSkipCardAsSuccess`

- [ ] **Step 1: 写失败测试**

```csharp
using Mc.ClientUser.Enum;
using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayCardUpgradeFinishRulesTests
{
    [Theory]
    [InlineData(0, 3, true)]
    [InlineData(2, 3, true)]
    [InlineData(3, 3, false)]
    public void CanAutoRetry_uses_max_retry(int retryCount, int maxRetry, bool expected)
    {
        AliPayCardUpgradeFinishRules.CanAutoRetry(retryCount, maxRetry).ShouldBe(expected);
    }

    [Theory]
    [InlineData(true, true, 0, 30)]
    [InlineData(true, true, 2, 22)]
    [InlineData(true, false, 0, null)]
    [InlineData(false, true, 0, null)]
    public void ResolveTaskOutcome_only_when_generated_and_no_inflight(
        bool detailGenerated, bool noPendingOrLocked, int unresolvedFail, int? expectedStatus)
    {
        AliPayCardUpgradeFinishRules
            .ResolveTaskOutcome(detailGenerated, noPendingOrLocked, unresolvedFail)
            .ShouldBe(expectedStatus);
    }

    [Fact]
    public void ShouldSkipCardAsSuccess_when_local_card_missing()
    {
        AliPayCardUpgradeFinishRules.ShouldSkipCardAsSuccess(localCardExists: false).ShouldBeTrue();
        AliPayCardUpgradeFinishRules.ShouldSkipCardAsSuccess(localCardExists: true).ShouldBeFalse();
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter FullyQualifiedName~AliPayCardUpgradeFinishRulesTests`

Expected: FAIL（类型不存在）

- [ ] **Step 3: 最小实现**

`AliPayCardUpgradeDetailStatus.cs`：

```csharp
namespace Mc.ClientUser.Enum
{
    public enum AliPayCardUpgradeDetailStatus
    {
        Pending = 0,
        Locked = 1,
        Succeeded = 2,
        Failed = 3
    }
}
```

`AliPayCardUpgradeStep.cs`：

```csharp
namespace Mc.ClientUser.Enum
{
    public enum AliPayCardUpgradeStep
    {
        GeneratingDetails = 1,
        Pushing = 2,
        Finished = 3
    }
}
```

`AliPayCardUpgradeFinishRules.cs`：

```csharp
namespace Mc.ClientUser.Util.AliPay
{
    public static class AliPayCardUpgradeFinishRules
    {
        public static bool CanAutoRetry(int retryCount, int maxRetry) => retryCount < maxRetry;

        public static int? ResolveTaskOutcome(bool detailGenerated, bool noPendingOrLocked, int unresolvedFailCount)
        {
            if (!detailGenerated || !noPendingOrLocked)
            {
                return null;
            }

            return unresolvedFailCount == 0 ? 30 : 22;
        }

        public static bool ShouldSkipCardAsSuccess(bool localCardExists) => !localCardExists;
    }
}
```

- [ ] **Step 4: 运行测试确认通过**

Run: 同 Step 2  
Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeDetailStatus.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeStep.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardUpgradeFinishRules.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardUpgradeFinishRulesTests.cs
git commit -m "feat(支付宝3.1): 增加升级明细终态规则"
```

---

### Task 2: 白名单与添加商场校验规则

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayDevConfigWhitelist.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardUpgradeAddMallRules.cs`
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/PermissionList.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayDevConfigWhitelistTests.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardUpgradeAddMallRulesTests.cs`

**Interfaces:**

- Produces: `PermissionList.DevConfig`、`AliPayDevConfigWhitelist.IsAllowed`、`AliPayCardUpgradeAddMallRules.Validate`

- [ ] **Step 1: 写失败测试**

```csharp
using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayDevConfigWhitelistTests
{
    [Theory]
    [InlineData("mc_sj610348", "mc_sj610348", true)]
    [InlineData("mc_sj610348,other", "other", true)]
    [InlineData("mc_sj610348", "nobody", false)]
    [InlineData("", "mc_sj610348", false)]
    [InlineData(null, "mc_sj610348", false)]
    public void IsAllowed_parses_csv_accounts(string csv, string account, bool expected)
    {
        AliPayDevConfigWhitelist.IsAllowed(csv, account).ShouldBe(expected);
    }
}

public class AliPayCardUpgradeAddMallRulesTests
{
    [Fact]
    public void Validate_rejects_missing_config()
    {
        AliPayCardUpgradeAddMallRules.Validate(
            hasConfig: false, cardVersion: 30, upgradeStatus: 0, hasActiveTask: false)
            .ShouldBe("商场不存在支付宝会员卡配置");
    }

    [Fact]
    public void Validate_rejects_v31()
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 31, 0, false)
            .ShouldBe("商场已是3.1版本");
    }

    [Fact]
    public void Validate_rejects_active_task()
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 30, 20, true)
            .ShouldBe("商场存在进行中的升级任务");
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(30)]
    public void Validate_rejects_illegal_status(int status)
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 30, status, false)
            .ShouldNotBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(90)]
    public void Validate_allows_none_or_canceled(int status)
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 30, status, false).ShouldBeNull();
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter "FullyQualifiedName~AliPayDevConfigWhitelistTests|FullyQualifiedName~AliPayCardUpgradeAddMallRulesTests"`

Expected: FAIL

- [ ] **Step 3: 最小实现**

在 `PermissionList.cs` 的 `AliPayMemberCardConfigEdit` 后追加：

```csharp
/// <summary>
/// 研发配置
/// </summary>
DevConfig,
```

`AliPayDevConfigWhitelist.cs`：

```csharp
using System;
using System.Linq;

namespace Mc.ClientUser.Util.AliPay
{
    public static class AliPayDevConfigWhitelist
    {
        public static bool IsAllowed(string csv, string account)
        {
            if (string.IsNullOrWhiteSpace(csv) || string.IsNullOrWhiteSpace(account))
            {
                return false;
            }

            return csv.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Any(x => string.Equals(x, account.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}
```

`AliPayCardUpgradeAddMallRules.cs`：

```csharp
namespace Mc.ClientUser.Util.AliPay
{
    public static class AliPayCardUpgradeAddMallRules
    {
        public static string Validate(bool hasConfig, int cardVersion, int upgradeStatus, bool hasActiveTask)
        {
            if (!hasConfig)
            {
                return "商场不存在支付宝会员卡配置";
            }

            if (cardVersion != 30)
            {
                return "商场已是3.1版本";
            }

            if (hasActiveTask || (upgradeStatus >= 20 && upgradeStatus < 30))
            {
                return "商场存在进行中的升级任务";
            }

            if (upgradeStatus != 0 && upgradeStatus != 90)
            {
                return "当前升级状态不允许重新加入名单";
            }

            return null;
        }
    }
}
```

- [ ] **Step 4: 运行测试确认通过**

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/PermissionList.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayDevConfigWhitelist.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardUpgradeAddMallRules.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayDevConfigWhitelistTests.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardUpgradeAddMallRulesTests.cs
git commit -m "feat(支付宝3.1): 增加研发配置白名单与加商场校验"
```

---

### Task 3: 实体与 Repository

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeTask.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeDetail.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgradeLog.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardUpgradeTaskRepo.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardUpgradeDetailRepo.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardUpgradeLogRepo.cs`
- Create: `docs/alipay/3.1/alipay-card-upgrade-indexes.md`

**Interfaces:**

- Produces: 三个实体与三个 Repo（空壳继承 `ClientUserBaseRepository_Mongo<T, long>`，与 `AliPayCardConfigChangeLogRepo` 相同）
- Consumes: Task 1 的枚举值作为字段注释中的值域

- [ ] **Step 1: 写实体**

`AliPayCardUpgradeTask` 字段按 spec：`ID, MallID, FromVersion, ToVersion, Status, CurrentStep, CurrentStepName, TotalCount, SuccessCount, FailCount, RetryCount, UnresolvedFailCount, Checkpoint, DetailGenerated, LastError, StartTime, EndTime, ElapsedMs, CreatorID, Creator, CreateTime, UpdateTime`。构造函数：`FromVersion=30`、`ToVersion=31`、`Status=10`、`CurrentStep=1`、`CurrentStepName="生成明细"`、`DetailGenerated=false`、时间取 `DateTime.Now`。加 `[BsonIgnoreExtraElements]`。

`AliPayCardUpgradeDetail`：`ID, TaskID, MallID, MallCardSNSID, UserID, RefID, OpenID, Status, LockState, RetryCount, MaxRetry, LastError, CreateTime, UpdateTime, StartTime, EndTime`。构造函数：`Status=0`、`LockState=0`、`RetryCount=0`、`MaxRetry=3`。

`AliPayCardUpgradeLog`：`ID, MallID, TaskID, LogType, Level, Step, Message, Detail, OperatorID, Operator, CreateTime`。

- [ ] **Step 2: 写 Repo**

三个 Repo 均为：

```csharp
public class AliPayCardUpgradeTaskRepo : ClientUserBaseRepository_Mongo<AliPayCardUpgradeTask, long>
{
}
```

（Detail / Log 同理。）

- [ ] **Step 3: 写索引文档**

`docs/alipay/3.1/alipay-card-upgrade-indexes.md`：

```markdown
# AliPayCardUpgrade 索引（上线脚本，应用启动不建）

## AliPayCardUpgradeTask
- `{ MallID: 1, Status: 1 }`
- `{ CreateTime: -1 }`

## AliPayCardUpgradeDetail
- unique `{ TaskID: 1, MallCardSNSID: 1 }`
- `{ Status: 1, LockState: 1, TaskID: 1 }`  // Enqueue 捞取
- `{ TaskID: 1, Status: 1 }`

## AliPayCardUpgradeLog
- `{ TaskID: 1, CreateTime: -1 }`
- `{ MallID: 1, CreateTime: -1 }`
```

- [ ] **Step 4: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardUpgrade*.cs \
  source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardUpgrade*.cs \
  docs/alipay/3.1/alipay-card-upgrade-indexes.md
git commit -m "feat(支付宝3.1): 增加升级任务与明细实体"
```

---

### Task 4: 升级业务核心（加商场 / 检查 / 开始生成明细 / 暂停 / 取消 / 重推）

**Files:**

- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.Business/AliPay/AliPayCardUpgradeBusiness.cs`

**Interfaces:**

- Consumes: `AliPayCardUpgradeAddMallRules`、`AliPayCardConfigChecker`、`AliPayCardRules`、三个 Repo、`AliPayCRMConfigRepo`、`MallCardSNSRepo`、`MemberCardConfigSNSRepo`（项目级模板计数）、`MallConfigRepo`
- Produces:
  - `AddMallsAsync(IEnumerable<long> mallIds, long operatorId, string operatorName)`
  - `CheckConfigAsync(long taskId, long operatorId, string operatorName)`
  - `StartAsync(long taskId, long operatorId, string operatorName)`
  - `PauseAsync(long taskId, long operatorId, string operatorName)`
  - `CancelAsync(long taskId, long operatorId, string operatorName)`
  - `RetryFailedDetailsAsync(long taskId, IEnumerable<long> detailIds, long operatorId, string operatorName)`
  - `WriteLogAsync(...)`（内部统一写日志，失败吞掉）

- [ ] **Step 1: 实现 `WriteLogAsync`**

try/catch 包装 `AliPayCardUpgradeLogRepo.InsertAsync`；失败只打 NLog。

- [ ] **Step 2: 实现 `AddMallsAsync`**

对每个 mallId：

1. 读 `AliPayCRMConfig`、是否存在活跃任务（Status 不在 30/90）。
2. `AliPayCardUpgradeAddMallRules.Validate`；失败记入结果列表，继续下一个。
3. 插入 Task（Status=10），原子更新配置 `UpgradeStatus=10`（仅当当前为 0 或 90）。
4. 写日志 LogType=4。

返回逐条成功/失败原因。

- [ ] **Step 3: 实现 `CheckConfigAsync`**

仅当任务 Status ∈ {10,11,12}：组装 `AliPayCardCheckInput`（背景图可达性用带超时的 HEAD/GET，失败则 `BackgroundReachable=false` 且不阻塞），调 `AliPayCardConfigChecker.Check`。全部通过 → 任务与配置置 12；否则置 11。写日志。

项目级模板计数条件：`MallID` + `SNSType=AliPay` + `CardVersion=31` + `MemberCardConfigID=0` + `IsDeleted=false`。

- [ ] **Step 4: 实现 `StartAsync`**

分支：

- Status=12：再跑 `CheckConfig`；不通过则置 11 并返回失败；通过则 `ID+Status=12` 原子改为 20，配置同步 20，`CurrentStep=1`，`DetailGenerated=false`，`StartTime=Now`，然后分页生成明细。
- Status=21 或 22：`ID+期望Status` 原子改为 20，配置同步；**不扫卡**；确保 `DetailGenerated` 保持 true。

分页生成（pageSize 默认 500）：

```text
checkpoint = parse task.Checkpoint as long? (empty => 0)
loop:
  page = MallCardSNS where MallID && SNSType=AliPay && Status=Normal && ID > checkpoint order by ID asc limit pageSize
  if empty: break
  bulk insert Detail (TaskID, MallID, MallCardSNSID=ID, UserID, RefID, OpenID); ignore duplicate key
  checkpoint = page.Last().ID
  update task Checkpoint = checkpoint.ToString(), UpdateTime
after loop:
  TotalCount = count details by TaskID
  DetailGenerated = true
  CurrentStep = 2
  CurrentStepName = "推送中"
```

生成中途异常：保持 Status=20 与 Checkpoint，写 LastError 与日志，返回失败提示「可再次开始续插」。

- [ ] **Step 5: 实现 `PauseAsync` / `CancelAsync` / `RetryFailedDetailsAsync`**

- Pause：仅 20 → 21（任务+配置），写日志。
- Cancel：仅 10/11/12/21/22 → 90，`CardVersion` 不变；二次确认由前端完成，后端再校验状态。写日志。
- Retry：将选中且 Status=Failed 的明细改为 Pending、LockState=0；每成功一条对父任务 `UnresolvedFailCount` `$inc -1`（用 `UpdateOne` 条件 `UnresolvedFailCount > 0`）。若任务为 22，不自动改回 20（需运营再点开始）。

- [ ] **Step 6: 手工或集成冒烟**

在可连测试库环境调用 `AddMallsAsync` → `CheckConfigAsync` → `StartAsync`（小商场），确认明细行数与 `MallCardSNS` 正常支付宝卡数一致。

- [ ] **Step 7: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Business/AliPay/AliPayCardUpgradeBusiness.cs
git commit -m "feat(支付宝3.1): 实现运营层升级任务业务"
```

---

### Task 5: TSP Enqueue / Dequeue

**Files:**

- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/AliPayCardUpgradeTspService.cs`
- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/Controllers/AliPayCardUpgradeController.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/appsettings.Development.json`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/appsettings.test.json`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/appsettings.product.json`

**Interfaces:**

- Consumes: Detail/Task/CRMConfig Repo、`AliPayCardBusiness.AliPayCardUpdate`、`AliPayCardUpgradeFinishRules`、`StagingServiceFactory`
- Produces: `EnqueueAsync(int batchLimit)`、`DequeueAsync(long detailId)`、Controller 路由 `/AliPayCardUpgrade/Enqueue`、`/AliPayCardUpgrade/Dequeue`

- [ ] **Step 1: 实现 `AliPayCardUpgradeTspService`**

对齐 `TSPMallCardUpdateTaskService`：

```csharp
private readonly string _defaultRouteUrl = "/AliPayCardUpgrade/Dequeue";
// AppID from ctor: ConfigurationManager.AppSettings["TSP.AppID.AliPayCardUpgrade"]
```

`EnqueueAsync`：

1. 查出 `DetailGenerated=true` 且父任务 `Status=20` 的 TaskID 集合（可先查任务再查明细，或 `$lookup`；实现用两次查询即可）。
2. 取明细：`TaskID in (...) && Status=Pending && LockState=0`，`limit=batchLimit`。
3. `SendBatchWithParallelAsync`，`Data=detail.ID`，`MallID=detail.MallID`，`RouteUrl=_defaultRouteUrl`。
4. 成功：`LockState=1`、`Status=Locked`、`StartTime=Now`。
5. 失败：保持未锁定，打 Error 日志。

`DequeueAsync`：

1. 读明细；不存在 → ParamsError。
2. 若 `Status=Succeeded` → 直接 Success（幂等）。
3. 读父任务；若 `Status != 20` → 明细解锁回 Pending（`LockState=0, Status=Pending`），返回成功说明已跳过。
4. 查本地 `MallCardSNS`（MallID+UserID+AliPay+Normal）。不存在 → 按 `ShouldSkipCardAsSuccess` 标成功，父任务 `SuccessCount` `$inc` 1，写 Warn 日志，然后走收尾。
5. 否则 `await AliPayCardBusiness.AliPayCardUpdate(new AliPayCardNotifyRequest { MallID, UserID, Act = 2 })`。
6. 成功：明细 Succeeded，`SuccessCount` `$inc` 1。
7. 失败且 `CanAutoRetry(RetryCount, MaxRetry)`：`RetryCount+1`，父任务 `RetryCount` `$inc` 1，解锁回 Pending，记 `LastError`。
8. 失败且不可重试：明细 Failed，`FailCount` 与 `UnresolvedFailCount` `$inc` 1。
9. 收尾：统计该 Task 是否仍有 Pending/Locked；`ResolveTaskOutcome`：
   - 30：原子更新任务 Status=30、CurrentStep=3、CurrentStepName="完成"、EndTime；配置 `CardVersion=31`、`UpgradeStatus=30`；写版本切换日志。
   - 22：原子更新任务与配置为 22；写日志。

所有计数用 `UpdateOne` + `$inc`，禁止先读后写覆盖。

- [ ] **Step 2: 写 Controller**

```csharp
[ApiController]
[Route("[controller]/[action]")]
public class AliPayCardUpgradeController : ControllerBase
{
    private readonly AliPayCardUpgradeTspService _service;

    public AliPayCardUpgradeController()
    {
        var appID = ConfigurationManager.AppSettings["TSP.AppID.AliPayCardUpgrade"];
        _service = new AliPayCardUpgradeTspService(appID);
    }

    [HttpPost]
    public async Task<JobResponse<string>> Enqueue(int limit = 200)
    {
        var result = await _service.EnqueueAsync(limit);
        return JobResponse<string>.Create("", result.Code, result.Message);
    }

    [HttpPost]
    public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
    {
        if (request == null || request.Data <= 0)
        {
            return JobResponse.Bad("请求参数失败");
        }

        var result = await _service.DequeueAsync(request.Data);
        return JobResponse<string>.Create("", result.Code, result.Message);
    }
}
```

- [ ] **Step 3: 配置键**

在三个 appsettings 中追加：

```json
"TSP.AppID.AliPayCardUpgrade": ""
```

开发联调前向运维申请真实 AppID；空串时 `EnqueueAsync` 返回明确错误「未配置TSP.AppID.AliPayCardUpgrade」。

- [ ] **Step 4: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Service/TaskService/AliPayCardUpgradeTspService.cs \
  source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/Controllers/AliPayCardUpgradeController.cs \
  source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/appsettings.Development.json \
  source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/appsettings.test.json \
  source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/appsettings.product.json
git commit -m "feat(支付宝3.1): 增加升级明细 TSP Enqueue/Dequeue"
```

---

### Task 6: MP 双重权限过滤器与 DevConfig 控制器

**Files:**

- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Filters/CheckDevConfigAttribute.cs`
- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/DevConfigController.cs`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.json`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.Development.json`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.test.json`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.product.json`

**Interfaces:**

- Consumes: `PermissionList.DevConfig`、`AliPayDevConfigWhitelist`、`AliPayCardUpgradeBusiness`、`CheckLoginUtil.GetLoginUser()`
- Produces: 页面与 JSON 操作接口（见下）

- [ ] **Step 1: 配置白名单键**

各环境 appsettings 追加（热更新依赖现有配置刷新机制；若项目用 Apollo，同步加 Apollo 键，键名保持一致）：

```json
"DevConfig.AccountWhitelist": "mc_sj610348"
```

- [ ] **Step 2: `CheckDevConfigAttribute`**

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class CheckDevConfigAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!CheckLoginUtil.IsHasPermission(PermissionList.DevConfig))
        {
            context.Result = new JsonResult(new { Code = -1, Message = "无研发配置权限" });
            return;
        }

        var user = CheckLoginUtil.GetLoginUser();
        var account = user?.UserName; // 若 CMSUserSModel 字段名为 Account，实现时改用实际属性
        var csv = ConfigurationManager.AppSettings["DevConfig.AccountWhitelist"];
        if (!AliPayDevConfigWhitelist.IsAllowed(csv, account))
        {
            context.Result = new JsonResult(new { Code = -1, Message = "账号不在研发配置白名单" });
        }
    }
}
```

页面 Action 若返回 View，无权限时改为 Redirect 或返回简单错误页；JSON Action 用上面 JsonResult。实现时按现有 `CheckPermissionAttribute` 对 View/Ajax 的分支方式对齐。

- [ ] **Step 3: `DevConfigController` 接口清单**

全部带 `[CheckLogin]` + `[CheckDevConfig]`：

| Action | 方法 | 说明 |
| --- | --- | --- |
| `Index` | GET | 研发配置入口页 |
| `AliPayCardUpgradeList` | GET | 升级列表页 |
| `AliPayCardUpgradeListView` | POST | 分页列表 Partial |
| `AliPayCardUpgradeDetail` | GET | 详情页（taskId） |
| `AddMalls` | POST | mallIds |
| `CheckConfig` | POST | taskId |
| `Start` | POST | taskId |
| `Pause` | POST | taskId |
| `Cancel` | POST | taskId |
| `RetryFailed` | POST | taskId + detailIds |
| `UpgradeLogListView` | POST | 升级日志分页 |
| `ConfigChangeLogListView` | POST | 配置变更日志分页（读 `AliPayCardConfigChangeLogRepo`） |
| `FailedDetailListView` | POST | 失败明细分页（供重推勾选） |

列表查询：关联 Task + CRMConfig + MallConfig 名称；筛选商场关键词（ID 精确或名称模糊）、Status 多选、CreateTime 范围。

操作人从 `CheckLoginUtil.GetLoginUser()` 取 ID 与 UserName，传入 Business。

- [ ] **Step 4: Commit**

```bash
git add source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Filters/CheckDevConfigAttribute.cs \
  source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/DevConfigController.cs \
  source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.json \
  source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.Development.json \
  source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.test.json \
  source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/appsettings.product.json
git commit -m "feat(支付宝3.1): 增加研发配置控制器与双重权限"
```

---

### Task 7: MP 页面与脚本

**Files:**

- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/Index.cshtml`
- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeList.cshtml`
- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeListView.cshtml`
- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig/AliPayCardUpgradeDetail.cshtml`
- Create: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/devconfig/alipaycardupgrade.js`

**Interfaces:**

- Consumes: Task 6 的全部 Action URL
- Produces: 可操作的运营层 UI

- [ ] **Step 1: 入口页 `Index.cshtml`**

卡片式入口，首个卡片标题「支付宝会员卡升级」，描述「旧商场支付宝会员卡3.0升级3.1」，链接 `/DevConfig/AliPayCardUpgradeList`。

- [ ] **Step 2: 列表页**

按 `.joycode/rules/mp-development.md`：`AliPayCardUpgradeList.cshtml` + `ListView` Partial + Revealing Module `alipaycardupgrade.js`。

列表列：商场 ID/名称、当前版本（30→3.0，31→3.1）、升级状态中文、当前步骤、进度 `SuccessCount/TotalCount`、失败数、未解决失败数（>0 红色）、加入/开始/完成时间、操作人、操作按钮。

按钮显隐：

- 检查配置：Status 10/11/12
- 开始：12/21/22
- 暂停：20
- 取消：10/11/12/21/22（二次 confirm，文案含「已创建的合并模板需人工清理」）
- 详情：全部

添加商场：弹层支持多个商场 ID（逗号分隔或多选控件，沿用项目现有商场选择组件若有；否则 textarea 填 ID 列表），调用 `AddMalls`。

- [ ] **Step 3: 详情页**

区块：基本信息、统计、步骤、升级日志表、配置变更日志表（字段中文名 / 前 / 后）、失败明细表（checkbox + 「重推选中」）。

- [ ] **Step 4: 菜单说明**

在 `docs/alipay/3.1/alipay-card-upgrade-indexes.md` 末尾追加「菜单与权限配置」小节：需在权限系统配置 `DevConfig` 权限点，并在用户管理后台菜单挂「研发配置」→ `/DevConfig/Index`。应用代码不自动写菜单库。

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/DevConfig \
  source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/devconfig/alipaycardupgrade.js \
  docs/alipay/3.1/alipay-card-upgrade-indexes.md
git commit -m "feat(支付宝3.1): 增加研发配置升级页面"
```

---

### Task 8: 联调验收清单

**Files:** 无新文件；更新本 plan 勾选与必要时补日志

- [ ] **Step 1: 权限**

用无 `DevConfig` 账号、有权限但不在白名单账号、`mc_sj610348` 各测一次列表与接口；前两者拒绝，后者可进。

- [ ] **Step 2: 主路径**

1. 添加一个测试 3.0 商场 → Status=10  
2. 检查配置（缺项 → 11；补齐项目层配置后再检查 → 12）  
3. 开始 → 明细生成完成，`DetailGenerated=true`，Status=20  
4. 调 `Enqueue?limit=10` → 明细锁定  
5. 模拟或真实 TSP 回调 `Dequeue` → 成功数增加  
6. 全部成功后 `CardVersion=31`、`UpgradeStatus=30`

- [ ] **Step 3: 失败与重推**

人为让 `AliPayCardUpdate` 失败（错误 Auth 或 mock）→ 重试 3 次后 Failed → 任务变 22 → 详情重推 → 再开始 → Enqueue 继续 → 成功后切 31。

- [ ] **Step 4: 暂停 / 取消**

升级中暂停后 Enqueue 不再推该商场；取消后 Status=90、CardVersion 仍为 30。

- [ ] **Step 5: Commit（若有修 bug）**

按实际修复提交；无代码变更则跳过。

---

## Spec Coverage Self-Review

| Spec 项 | Task |
| --- | --- |
| 研发配置入口 + 列表 + 详情 | 6, 7 |
| 添加商场 / 检查 / 开始 / 暂停 / 取消 | 4, 6, 7 |
| 分页生成身份明细 + 唯一键 + Checkpoint | 3, 4 |
| TSP Enqueue/Dequeue + 幂等 + $inc | 5 |
| Act=2 实时组包 | 5 |
| 重试 3 次 / 未解决失败 / 重推 | 1, 4, 5 |
| 切 30 或落 22 | 1, 5 |
| 21/22 续跑不扫卡 | 4 |
| 双重权限 + 白名单热配置键 | 2, 6 |
| 升级日志 + 配置变更日志只读 | 3, 4, 6, 7 |
| 不建 Worker、不配页面 QPS | 全局约束 |
| 索引上线脚本 | 3 |

无占位符「TBD / 类似 Task N」。CMSUser 账号字段名在 Task 6 注明以实际 `CMSUserSModel` 属性为准（常见为 `UserName`）。
