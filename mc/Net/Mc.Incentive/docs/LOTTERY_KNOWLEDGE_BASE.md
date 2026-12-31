# 抽奖业务域知识库

满赠激励系统中「抽奖」作为一种发放奖励，涉及两个外部抽奖服务版本（V1/V2）。本文记录版本区分、客户端路由、以及 V1 下线后的现状，供定位抽奖发放 / 查询代码时使用。

## 一、版本与客户端（核心）

抽奖分 V1、V2 两个版本，**本质区别是调用不同的外部服务客户端、连不同域名**。`LotteryVersionType` 字段（`Mc.Incentive.Enum.Other.LotteryVersionType`：`None=0 / V1=1 / V2=2`）只是路由开关。

| 版本 | 客户端 | 域名（配置键） | 状态 |
|------|--------|---------------|------|
| **V1（老版）** | `Mc.Lottery.Service.Client.APIClient`（发放）/ 项目自封装 `LotteryServiceClient`（查询） | `lottery.service.mallcoo.cn`（`Service_Lottery`） | **已下线**（2026-09，无存量） |
| **V2（新版）** | `Mallcoo.Fun.Service.Client.APIClient` | `fun.service.mallcoo.cn`（`Service_LotteryV2`） | 现役 |

> 判断某个抽奖调用属于哪个版本，**看它打到哪个域名/用哪个客户端**，不要仅靠 `Version` 字段推断——`Version=None(0)` 在旧逻辑里也会落到 V1 分支。

## 二、V1 下线后的现状（2026-09）

V1（旧域名 `lottery.service.mallcoo.cn`）全部下线，`None`/`V1` 均已无业务存量。处理策略：

- **发放侧**（`Mc.Incentive.Service`）：`IncentiveOrderService.CallSendLottery` 遇 `Version != V2` 直接返回失败（`Code=Failure, Message="老版抽奖(V1)已下线，不支持发放"`），不再调用旧域名。
- **查询侧**（`Mc.Incentive.MP`）：`IncentiveAdvancedRuleService.GetLotteryList` 移除 V1/V2 分流，所有输入统一走 V2（`GetV2LotteryList`）；空入参返回空成功结果。

已删除的 V1 相关代码/配置：
- `Mc.Lottery.Service.Client.APIClient` 的初始化与调用（`ServiceConfig.cs` 初始化块、`IncentiveOrderService.CallSendLotteryV1`）。
- 各项目自封装 `LotteryServiceClient` 类（MP / ClientApp / Task 三处，含 ClientApp/Task 原为死代码）。
- 已排除编译的死文件 `OrderSendBusiness.cs`。
- 全部 `Service_Lottery` 配置项（Service/MP 各 3 个 appsettings + WebConfig 字段）与两处客户端 `Init`。

## 三、保留项（勿误删）

- **`Mc.Lottery.Client` NuGet 包**（v3.0.8）：V2 逻辑仍依赖其 DTO/枚举——`Mc.Lottery.ContractModel.DTO.BasicInformationModel`、`Mc.Lottery.ContractModel.APIResponse`、`Mc.Lottery.Enum.*`。该包同时提供已废弃的 `Mc.Lottery.Service.Client` 客户端，但**只废弃客户端调用，不能移除包引用**。
- **`LotteryVersionType` 枚举**：`Version` 字段仍被 Controller/Model 读写用于展示（如 `IncentiveController.cs`），保留。
- **`Service_LotteryV2` / `fun.service.mallcoo.cn`**：V2 现役，全部不动。

## 四、关键代码位置

- V2 发放：`Mc.Incentive.Service\...\Record\IncentiveOrderService.cs` → `CallSendLotteryV2`（调 `Mallcoo.Fun.Service.Client.APIClient...SendUserChance`）。
- V2 查询：`Mc.Incentive.MP\...\Service\IncentiveAdvancedRuleService.cs` → `GetV2LotteryList`（调 `...GetLotteryInfoByIDList`）。
- 版本路由入口：`IncentiveOrderService.CallSendLottery`（发放）、`IncentiveAdvancedRuleService.GetLotteryList`（查询）。
- 客户端初始化：`Mc.Incentive.Service\...\WebApp\Core\ServiceConfig.cs`、`Mc.Incentive.MP\...\WebApp\GlobalService.cs`。
