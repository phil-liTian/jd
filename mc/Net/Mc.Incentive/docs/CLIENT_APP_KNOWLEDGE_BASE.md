# 客户端 H5 / API Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触 C 端 |
| §1.5 | 架构总览 | 需要看页面 / API / Service 的调用链 |
| §2 | 核心业务流程 / 状态机 | 改页面、API、登录态、参数 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域数据与字段索引 | 改 DTO、参数、返回模型 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改编排与外部依赖 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

客户端（ClientApp）是顾客看到的 H5 页面和给 H5 / 小程序调用的 API 层。它不持有满赠业务规则，也不直接写订单集合：页面通过 API Controller 收参，Controller 调 ClientApp Service，Service 再通过 `Mc.Incentive.Service.Client.APIClient` 转调核心 Service。真正的小票判断、下单、发奖都在 Service。

核心概念：

- **商场路由**（`mid`）：页面路由以商场 ID 开头，`{mid}/{controller=IncentiveInfo}/{action=Index}/{id?}`；同一套 H5 服务多个商场。
- **API 区域**（`Areas/API`）：路由 `api/{controller}/{action}/{id?}`，给 H5 / 小程序 AJAX 调用，全部 `[HttpPost]`。
- **用户令牌**（`CheckUserToken`）：API 上的登录态校验特性；通过后从 `UID` 取当前用户，Controller 把它写进请求的 `UserID`，Service 不再信任前端传的用户 ID。
- **薄 Controller**：ClientApp Controller 只做参数接收、用户注入、转调 Service；业务逻辑不在这一层。
- **Service 客户端**（`Service_Incentive`）：ClientApp 到核心 Service 的 RPC 客户端，超时 20000ms。
- **页面模型**：活动列表 / 详情 / 确认页 / 订单列表 / 订单详情，分别对应 `IncentiveInfo` 与 `Order` 控制器。
- **旧版页面**：`_201704Controller` 与 `201704/` 目录是历史版本，仍保留路由与部分服务；新功能不要往旧版堆。
- **错误页**：API 区域有 `ErrorController`，页面有统一错误处理；业务错误通常通过返回码 / 消息表达，不抛 500。

## §1.5 架构总览

```mermaid
graph TD
    A[H5 / 小程序] --> B[ClientApp WebApp]
    B --> C[Areas/API Controllers]
    B --> D[MVC Controllers + Views]
    C --> E[CheckUserToken 登录态]
    E --> F[ClientApp Service]
    D --> F
    F --> G[Mc.Incentive.Service.Client.APIClient]
    G --> H[Incentive Service WebApp]
    H --> I[IncentiveOrderService / IncentiveInfoService]
    F --> J[ClientUser.Service.Client.APIClient]
    F --> K[AppStore Client]
    D --> L[Views/IncentiveInfo, Views/Order]
```

## §2 核心业务流程 / 状态机

### 2.1 活动浏览

1. 用户进入 `/{mid}/IncentiveInfo/Index`；
2. 页面控制器调 Service `GetList` 取活动列表；
3. 进入详情 `/{mid}/IncentiveInfo/Detail`，调 `GetIncentiveBaseInfoByID` 取活动头、`GetIARListByIBRID` 取档位；
4. 详情页可展示 `DetailForShopList`（按商户维度）；
5. 活动是否可参与由 Service 判断，页面只负责展示。

### 2.2 参与确认

1. 用户在确认页选择小票与份数；
2. 页面 AJAX 调 `api/Order/GetCBHByPage` 取可用小票；
3. 调 `api/Order/GetIARInfoByID` 取档位与奖品；
4. 调 `api/Order/ConfirmCheck` 做下单前校验；
5. 校验通过后调 `api/Order/SubmitOrder` 创建订单；
6. 返回 `IsSuccess` 与订单信息，页面跳订单详情 / 列表。

### 2.3 订单查询与补发

- `api/Order/GetOrderList`：当前用户订单列表；
- `api/Order/GetOrderBaseInfo`：订单头 + 摘要；
- `api/Order/GetOrderSMTList`：订单使用的小票；
- `api/Order/GetOrderStateByID`：轮询订单状态；
- `api/Order/GetSendOneFail`：对单个失败赠品补发；
- `api/Order/GetSendAllFail`：对全部失败赠品补发；
- `api/User/GetRealBonus` / `GetLocalBonus`：展示用户积分。

### 2.4 登录态与用户注入

`Areas/API/Controllers/OrderController` 的每个 action 都标注 `[HttpPost]` + `[CheckUserToken]`，并通过 `UID` 取当前用户，然后执行 `request.UserID = UID`。这意味着：

- 前端传的 `UserID` 不可信，会被覆盖；
- 新增 API 时必须同样注入 `UserID`，否则 Service 会按 0 / 伪造 ID 查询；
- 页面控制器依赖 MP / C 端登录中间件，不能直接把页面 action 暴露成匿名 API。

### 2.5 路由

| Route | Controller | Purpose |
|---|---|---|
| `{mid}/{controller=IncentiveInfo}/{action=Index}/{id?}` | 页面控制器 | 活动列表 / 详情 |
| `{mid}/{controller=Order}/{action=...}` | 页面控制器 | 订单列表 / 详情 / 确认 |
| `api/{controller}/{action}/{id?}` | `Areas/API` | H5 / 小程序 API |
| `Test/{action}/{id?}` | `TestController` | 测试 / 调试，生产应关闭 |
| `{mid}/_201704/{action}` | `_201704Controller` | 历史版本页面 |

### 2.6 错误与降级

- Service RPC 返回业务码时，Controller 原样透传，不改成 500；
- `CheckUserToken` 失败时按框架约定返回未登录 / 重定向；
- 小票 RPC 失败时 `GetCBHByPage` 可能返回空列表而不是异常，前端要按“无可用小票”处理；
- 页面错误由 `ErrorController` / 统一异常处理兜底。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Areas/API/Controllers/` | H5 / 小程序 API | `OrderController`、`IncentiveInfoController`、`UserController`、`BaseApiController` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Controllers/` | 页面控制器 | `IncentiveInfoController`、`OrderController`、`_201704Controller` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Views/IncentiveInfo/` | 活动列表 / 详情页面 | `Index.cshtml`、`Detail.cshtml`、`DetailForShopList.cshtml` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Views/Order/` | 确认 / 详情 / 信息 / 列表页面 | `Confirm.cshtml`、`Detail.cshtml`、`Info.cshtml`、`List.cshtml` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Views/Template/` | 奖品 / 规则展示模板 | `GiftInfo.cshtml`、`RuleBaseInfo.cshtml` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.Service/Record/IncentiveOrderService.cs` | 订单服务，转调 Service | 方法名与 API 对应 |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.Service/Rule/IncentiveInfoService.cs` | 活动查询服务 | `GetList`、`GetIncentiveBaseInfoByID` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/GlobalService.cs` | RPC 客户端初始化 | ClientUser、Incentive Service、AppStore |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Program.cs` | 路由 / CORS / Swagger / DI | `ConfigureMallcooMvcHosting(EnableCors=true)` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.ContractModel/DTO/V1/Lapp/` | 客户端 DTO | 活动 / 订单 / 用户模型 |
| `source/Mc.Incentive.ClientApp/Mc.Incentive.ClientApp.Console/` | 控制台宿主 / 调试入口 | `WebConfig` 等 |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 活动列表 API | `api/IncentiveInfo/GetList` | `Areas/API/Controllers/IncentiveInfoController.GetList` | 转 Service |
| 活动详情 API | `api/IncentiveInfo/GetIncentiveBaseInfoByID` | 同上 | 活动头 |
| 档位列表 API | `api/IncentiveInfo/GetIARListByIBRID` | 同上 | 档位 |
| 达成条件 API | `api/IncentiveInfo/GetMeetConditionByIBRID` | 同上 | 聚合值 |
| 小票分页 API | `api/Order/GetCBHByPage` | `Areas/API/Controllers/OrderController.GetCBHByPage` | 转 Service |
| 确认校验 API | `api/Order/ConfirmCheck` | `OrderController.ConfirmCheck` | 不落库 |
| 提交订单 API | `api/Order/SubmitOrder` | `OrderController.SubmitOrder` | 注入 `UserID=UID` |
| 订单列表 API | `api/Order/GetOrderList` | `OrderController.GetOrderList` | — |
| 订单详情 API | `api/Order/GetOrderBaseInfo` | `OrderController.GetOrderBaseInfo` | — |
| 订单小票 API | `api/Order/GetOrderSMTList` | `OrderController.GetOrderSMTList` | — |
| 订单状态 API | `api/Order/GetOrderStateByID` | `OrderController.GetOrderStateByID` | 轮询 |
| 单赠品补发 API | `api/Order/GetSendOneFail` | `OrderController.GetSendOneFail` | 调 Service |
| 全部补发 API | `api/Order/GetSendAllFail` | `OrderController.GetSendAllFail` | 调 Service |
| 积分展示 API | `api/User/GetRealBonus` / `GetLocalBonus` | `UserController` | 用户中心 |
| 活动页面 | `/{mid}/IncentiveInfo/Index` | `Controllers/IncentiveInfoController` | Razor 视图 |
| 订单确认页 | `/{mid}/Order/Confirm` | `Controllers/OrderController` | Razor 视图 |
| 旧版页面 | `/{mid}/_201704/Index` | `_201704Controller` | 历史，不要扩展 |

## §4 本域数据与字段索引

### 4.1 API 入参（订单域）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `MallID` | `long` | 商场 | 页面路由 `mid` 也会带 |
| `UserID` | `long` | 用户 | API 层由 `UID` 覆盖，前端传值无效 |
| `IBRID` / `IARID` | `long` | 活动 / 档位 | 必填 |
| `SendIARCount` | `int` | 领取份数 | 不超过档位可领上限 |
| `SmallTicketIDList` | `List<long>` | 选择的小票 ID | 不能为空 |
| `SendState` | `OrderSendStateType` | 补发时筛选状态 | 自动发放传 `SendWait`，手动补发传 `SendFail` |
| `OrderID` / `SendID` | `long` / `string` | 订单 / 赠品 | 单赠品补发必填 |
| `PageIndex` / `PageSize` | `int` | 分页 | 非法页码自动纠正 |

### 4.2 返回模型

| Model | Key fields | Business meaning |
|---|---|---|
| `SubmitOrderResponse` | `Code`、`Message`、`Data.IsSuccess`、订单号 / 订单 ID | 下单结果 |
| `ConfirmCheckResponse` | `Code`、`Message`、`Data` | 确认页校验结果 |
| `GetCBHByPageResponse` | `Data[]`：`ID`、`CBHState`、`CBHStateDesc`、`DayString`、`RealAmount`、`TradeTime` | 可用小票 |
| `GetOrderListResponse` | `Data[]`：订单号、档位名、状态、时间 | 订单列表 |
| `GetOrderBaseInfoResponse` | 订单头 + 赠品摘要 | 订单详情 |
| `GetOrderSMTListResponse` | `OrderSMTList[]` | 小票快照 |
| `GetSendOneFailResponse` | `SendID`、`Success`、`Message` | 单赠品补发 |
| `GetSendAllFailResponse` | 处理结果 | 全部补发 |

### 4.3 关键常量 / 配置

| Item | Location | Meaning |
|---|---|---|
| `Service_Incentive` | `GlobalService` / 配置中心 | 核心 Service RPC 地址，超时 20000ms |
| `Service_User` | `GlobalService` | 用户中心 RPC |
| `Service_AppStore` | `GlobalService` | 应用商店 / 商场配置 |
| `EnableCors=true` | `Program.cs` | 允许 H5 / 小程序跨域 |
| `Swagger` | `Program.cs` | Development 开启 |
| `CheckUserToken` | API Filter | 登录态校验 |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 活动浏览 | `IncentiveInfoController` + Views | 页面 |
| Flow | 参与确认 | `OrderController.ConfirmCheck` / `SubmitOrder` | 页面 / API |
| Flow | 订单查询 | `OrderController.GetOrderList` 等 | 页面 / API |
| Flow | 补发 | `OrderController.GetSendOneFail` / `GetSendAllFail` | 页面 / API |
| Component | 登录态 | `CheckUserToken` | API 入口 |
| Component | Service RPC | `Service.Client.APIClient` | 所有业务调用 |
| Component | 用户中心 | `ClientUser.Service.Client.APIClient` | 积分 / 用户信息 |
| Job | 无本域定时任务 | — | 定时任务在 Task Host |
| MQ | 无本域 MQ | — | 通过 Service RPC 同步调用 |

## §6 核心业务规则与隐藏约束

- 【Forbidden】不要在 ClientApp 里重写满赠业务规则（小票判断、次数限制、发奖） -> 必须转调核心 Service（原因：C 端、MP、Task 共用一套规则，客户端重写会造成口径分叉）。
- 【AI pitfall】API 层会强制 `request.UserID = UID`，前端传的 `UserID` 会被覆盖。新增接口时如果忘了注入，Service 会按 0 / 伪造 ID 查询；如果自行信任前端 `UserID`，会产生越权查单。
- 【Disambiguation】页面路由的 `mid` 是商场 ID，不是会员 ID，也不是满赠活动 ID；API 入参里的 `MallID` 必须与页面 `mid` 对应，否则会查错商场活动。
- 【Hidden dependency】ClientApp 的活动 / 订单 Controller 只是薄封装，真正的错误码、状态、校验在 Service。改页面提示文案时不要只改前端，返回码对应的 Service 文案也要同步。
- 【Hidden dependency】`GetSendOneFail` / `GetSendAllFail` 最终仍走 Service 的补发门禁（订单成功、非全部成功、赠品失败）。C 端页面不能绕过这些条件直接调发放接口。
- 【AI pitfall】`api/` 区域和页面控制器是两套路由：页面 action 返回 View，API action 返回 JSON。把 API 方法放到页面控制器（或反之）会导致路由 404 / 返回 HTML，H5 AJAX 解析失败。
- 【Hidden dependency】`Service_Incentive` 超时为 20000ms；下单 / 发放在高并发或外部接口慢时可能超时。客户端不能假设一次超时就是失败，订单可能已落库，需通过订单列表 / 状态接口确认。
- 【Low confidence】`CheckUserToken` 的具体令牌来源（Cookie / Header / Query）由公共认证库决定，本仓库只看到特性标注；未读取认证库实现（证据：`Areas/API/Controllers` 特性；待补：统一认证接入文档）。

## §7 常见易漏条件与验证路径

- 改 ClientApp 后，编译客户端解决方案：
  - `dotnet build source\Mc.Incentive.ClientApp.sln`
- 用未登录请求调 `api/Order/GetOrderList`，确认返回未登录 / 重定向，而不是匿名数据。
- 用用户 A 的令牌传用户 B 的 `UserID` 调订单接口，确认返回的是 A 的订单（`UserID` 被 `UID` 覆盖）。
- 走一遍“活动列表 → 详情 → 选小票 → 确认 → 提交 → 订单列表 → 补发”的完整 H5 流程，确认页面与 API 返回码一致。
- 改路由后，分别访问页面路由与 `api/` 路由，确认没有互相污染；`Test` 路由在生产应关闭。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7153/api/Order/GetOrderList -H 'Content-Type: application/json' -d '{"MallID":1,"PageIndex":1,"PageSize":10}'`；需要有效用户令牌。

## §8 关联文档

- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：下单、确认、订单查询、补发的核心逻辑。
- `docs/CONSUME_TICKET_KNOWLEDGE_BASE.md`：小票分页与可用状态。
- `docs/REWARD_SEND_KNOWLEDGE_BASE.md`：补发与发放状态。
- `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`：活动 / 档位展示数据来源。
- `docs/MP_OPERATION_KNOWLEDGE_BASE.md`：运营端与 C 端的权限 / 接口差异。

## §9 覆盖度与待补充

- 代码推断覆盖：路由、API 控制器、页面控制器、视图、Service 转调、用户注入、补发入口、GlobalService 均已读代码确认。
- 领域语言统一：本域统一使用“页面 / API / 商场路由 / 用户令牌 / 薄 Controller”；代码别名 `mid`、`UID`、`Lapp` 保留在索引。
- 用户 / 材料：产品口径已由用户确认（C 端参与满赠）；未提供 H5 交互稿、小程序接入文档、历史前端故障记录。
- 多源证据：已读 ClientApp WebApp / Service / ContractModel、视图文件名、Program.cs；未启动站点，未做真实 H5 回归。
- 问答补充：确认了 `UserID=UID` 覆盖、页面 / API 双路由、补发仍走 Service 门禁、RPC 超时；隐藏约束 8 条，消歧 1 条，验证路径 5 条。
- 待补充：`CheckUserToken` 认证实现、`_201704` 旧版页面的下线计划、H5 各页面与 API 的逐项映射、CORS 允许域名清单、生产 Swagger 是否关闭。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes C-end pages and APIs -->
