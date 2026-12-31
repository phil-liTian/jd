# 管理后台运营 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触 MP |
| §1.5 | 架构总览 | 需要看请求进入 Controller 前后的链路 |
| §2 | 核心业务流程 / 状态机 | 改运营页面、权限、补发、导出 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改配置、导出任务、参与记录字段 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改编排与权限组件 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

MP（管理后台）是运营配置满赠活动、查看参与记录、补发失败赠品、导出数据的入口。它不是 C 端页面：所有请求都经过登录、权限、插件（租户）三道门禁，页面是 ASP.NET Core MVC + Razor 视图。

核心概念：

- **MP 用户身份**（`Mc.MPUserIdentity`）：当前登录的运营用户，含 `CMSUser`、商场 / 集团上下文、权限列表。
- **登录门禁**（`BasicAttribute`）：`Identity.CMSUser == null` 时跳转登录回调；登录成功把用户放进 `ViewBag.user`。
- **权限门禁**（`CheckPermissionAttribute`）：按 `PermissionList` 中的权限码校验；无权限时，JSON 请求返回 `{Code=PermissionDenied, Message=...}`，页面请求跳转错误页 / 登录页。
- **插件 / 租户门禁**（`CheckMaint("YYSCIncentive")` / `CheckPluginAttribute`）：判断当前商场是否开通满赠插件；未开通不能访问。
- **商场 / 集团维度**：MP 控制器有商场版与 `Areas/Group` 集团版；同一业务动作在两个区域各有一套入口，但底层服务共用。
- **参与记录**：满赠订单在运营端的视图，可按活动、档位、时间、用户筛选，查看详情、补发、导出。
- **补发**：运营对发放失败的积分 / 券 / 抽奖重新调用发放接口；入口与 C 端补发共用 Service 逻辑。
- **导出**：运营按筛选条件创建导出任务，异步生成 Excel、压缩、上传，再在执行页下载；不是同步返回文件。
- **隐私脱敏**：手机号等敏感字段按 `PrivacyDataBusiness.ReplaceMobile(cmsUser, ..., DataPermissionType.Query)` 处理，是否有权看明文由权限中心决定。

## §1.5 架构总览

```mermaid
graph TD
    A[Browser] --> B[BasicAttribute 登录]
    B --> C[CheckMaint / CheckPlugin 插件门禁]
    C --> D[CheckPermission 权限]
    D --> E[IncentiveController / GiveGiftController / ExtraChanceController]
    E --> F[MP Service]
    F --> G[MP Repository]
    G --> H[(MongoDB)]
    E --> I[Service.Client.APIClient]
    I --> J[Incentive Service WebApp]
    E --> K[Views/Incentive, Views/GiveGift, Views/ExtraChance]
    E --> L[ExportExcel Queue]
    L --> M[Task JoinRecordListTask]
    M --> N[Excel + Zip + Upload]
```

## §2 核心业务流程 / 状态机

### 2.1 请求门禁顺序

1. `BasicAttribute`：未登录 → 跳转 `WebConfig.Site_Passport` 登录；登录后设置 `ViewBag.user`。
2. `CheckMaint("YYSCIncentive")` / `CheckPluginAttribute`：当前商场未开通满赠插件 → 拒绝。
3. `CheckPermissionAttribute(PermissionList.*)`：无权限 → JSON 返回 `PermissionDenied`，页面跳转错误页。
4. `ValidateInputAttribute`：对入参做基础校验，避免明显非法请求进入业务层。

改任何 MP 接口时，不要只改 Controller 方法体而漏掉这些特性；权限码和插件码是业务边界的一部分。

### 2.2 活动运营

- 列表：`IncentiveController.List` / `ListView`，按商场 / 集团、名称、时间筛选。
- 新建 / 编辑：`Edit` → `PostEdit`；已展示 / 已开始活动只能延长窗口、加星期、加时段（详见 `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`）。
- 档位：`GetRuleList`、`GetRuleById`、`PostRuleAdd`、`DelAdvancedRule`；名额与券库存联动。
- 状态：`ModifyStatus` 切换 `Normal` / `Freezed` / `Deleted`。
- 概要：`Synopsis` 展示活动配置摘要。
- 排序：`UpdateRank` 修改档位 `Rank`。
- 商场配置：`GetConfig` / `SaveConfig` 读写 `IncentiveConfig`（如 `CantStackConsume`）。

### 2.3 满赠复制

`GiveGiftController` 的页面标题是“满赠复制”，不是赠品发放：

- `Edit(mallID, baseId)` 打开复制页；
- `GetRuleList` 取源活动档位；
- `ReturnData(List<IncentiveAdvancedRule>)` 回填前端；
- `SeniorPostEdit` 执行复制：复制基础规则 + 档位、补齐商场、过滤异常商户、重新生成券 `GUID`、投放券库存；失败回滚已插入数据。

集团版在 `Areas/Group/Controllers/GiveGiftController`。

### 2.4 参与记录与补发

- `PartakeList(mallId, ibirId)`：参与记录页面；
- `PartakeListView(SelOrderParam)`：分页数据；
- `PartakeEdit(orderId)`：订单详情；
- `SupplementScore(GetScoreOneParam)`：补发单积分；
- `SupplementLottery(GetLotteryOneParam)`：补发单抽奖；
- `SupplementCoupon(GetCouponOneParam)`：补发单券；
- `SupplementAll(GetAllBySendParam)`：补发全部失败赠品；
- 补发成功后返回 `{ success, mess }`，失败时把各赠品的 `SendMsg` 拼接返回。

补发门禁与 C 端一致：订单必须 `OrderState=Success`、不是 `SendSuccess`、退单状态允许；单个赠品必须 `SendFail`。详见 `docs/REWARD_SEND_KNOWLEDGE_BASE.md`。

### 2.5 额外机会查询

- `ExtraChanceController.List` / `ListView`：按商场 / 集团、用户、活动、时间筛选；
- `UseInfoView(eciID)`：查看某条机会的使用记录；
- MP 没有发放入口，机会由外部渠道通过 Service API 发放；
- 手机号在列表输出前脱敏。

### 2.6 导出参与记录

1. 运营在参与记录页点导出，`IncentiveController.ExportJoinRecord(SelOrderParam)`；
2. `ExtraChanceService.ExportJoinRecord` 校验：必须有商场或集团、`IBIRID > 0`、时间间隔配置是整数；
3. 用 `orderRepAsync.Render(orderRepAsync.GetListFilter(param))` 生成 Mongo 查询条件；
4. `SearchByTimeSlot(cmsUserID, conditions, minute)` 判断同一用户、同一查询条件在 N 分钟内是否已导出过；是则直接返回“N 分钟内已下载过”；
5. 否则插入 `ExportExcel` 记录：`ExportExcelStatus=Queue`、`ExportExcelType=IncentiveList`、`FilterExp=条件`、`MallID` 或 `GroupID`、`UID=当前运营用户`；
6. 返回“请等待一段时间后去下载页面下载”；
7. Task Host 的 `JoinRecordListTask` 异步处理：取一条排队记录 → 解析 `FilterExp` → 计数 → 超 `MaxExportCount` 失败 → 分页查订单 → 生成多个 `.xls` → 压缩 → 上传 → 更新导出记录状态 / 下载地址。

### 2.7 导出任务状态机

```mermaid
stateDiagram-v2
    [*] --> Queue: 创建导出
    Queue --> Exporting: Task 取出处理
    Exporting --> ExportSuccess: 生成 / 压缩 / 上传成功
    Exporting --> Failure: 条件为空 / 无数据 / 超限 / 异常
    ExportSuccess --> [*]
    Failure --> [*]
```

具体枚举来自 `Mc.Mall.Enum.ExportExcelStatus`（`Queue`、`ExportSuccess`、`Failure` 等），不是本仓库自定义枚举。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Controllers/` | 商场版活动、复制、额外机会、服务、错误控制器 | `IncentiveController`、`GiveGiftController`、`ExtraChanceController` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Areas/Group/Controllers/` | 集团版活动、复制、额外机会控制器 | `IncentiveController`、`GiveGiftController`、`ExtraChanceController` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Filters/` | 登录、权限、插件、入参校验特性 | `BasicAttribute`、`CheckPermissionAttribute`、`CheckPluginAttribute` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Core/` | 登录工具、权限码、分页、Web 配置 | `CheckLoginUtil`、`PermissionList`、`Pager`、`WebConfig` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Views/Incentive/` | 活动列表 / 编辑 / 概要 / 参与记录页面 | `List.cshtml`、`Edit.cshtml`、`Synopsis.cshtml`、`PartakeEdit.cshtml` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Views/GiveGift/` | 满赠复制页面 | `Edit.cshtml` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Views/ExtraChance/` | 额外机会列表 / 使用记录 | `List.cshtml`、`UseInfoView.cshtml` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/` | 活动、复制、参与记录、额外机会、导出 | `IncentiveBaseRuleService`、`IncentiveAdvancedRuleService`、`ExtraChanceService`、`IncentiveOrderService` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Repository/` | MP 侧 MongoDB 仓储 | `IncentiveBaseRuleRepositoryAsync`、`ExportExcelRepository` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/GlobalService.cs` | MP RPC 客户端初始化 | ClientUser、Coupon、Fun、Incentive Service |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/UserExportTask/JoinRecordListTask.cs` | 导出任务执行 | `ExportJoinRecordList` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 活动列表 | `/Incentive/List`、`/Incentive/ListView` | `IncentiveController.List` | 商场版 |
| 集团活动列表 | `/Group/Incentive/List` | `Areas/Group/Controllers/IncentiveController` | 集团版 |
| 编辑活动 | `/Incentive/Edit`、`/Incentive/PostEdit` | `IncentiveController.Edit` / `PostEdit` | 时间只能延长 |
| 档位维护 | `/Incentive/PostRuleAdd`、`/Incentive/DelAdvancedRule` | `IncentiveController` | 券库存联动 |
| 活动状态 | `/Incentive/ModifyStatus` | `IncentiveController.ModifyStatus` | 软删除 |
| 商场配置 | `/Incentive/GetConfig`、`/Incentive/SaveConfig` | `IncentiveController` | `IncentiveConfig` |
| 满赠复制 | `/GiveGift/Edit`、`/GiveGift/SeniorPostEdit` | `GiveGiftController` | 不是发赠品 |
| 参与记录 | `/Incentive/PartakeList`、`/Incentive/PartakeListView` | `IncentiveController` | 分页 |
| 参与详情 | `/Incentive/PartakeEdit` | `IncentiveController.PartakeEdit` | 订单详情 |
| 补发 | `/Incentive/SupplementScore` 等 | `IncentiveController.Supplement*` | 调 Service |
| 导出 | `/Incentive/ExportJoinRecord` | `IncentiveController.ExportJoinRecord` | 异步任务 |
| 额外机会列表 | `/ExtraChance/List`、`/ExtraChance/ListView` | `ExtraChanceController` | 手机号脱敏 |
| 额外机会使用记录 | `/ExtraChance/UseInfoView` | `ExtraChanceController.UseInfoView` | 按机会 ID |
| 登录门禁 | Filter | `BasicAttribute` | 未登录跳转 |
| 权限门禁 | Filter | `CheckPermissionAttribute` | `PermissionList` |
| 插件门禁 | Filter | `CheckMaint` / `CheckPluginAttribute` | 商场插件 |
| 入参校验 | Filter | `ValidateInputAttribute` | 基础校验 |

## §4 本域集合与字段索引

### 4.1 `IncentiveConfig`（商场满赠配置）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `MallID` | `long` | 商场 | 按商场读写 |
| `CantStackConsume` | `bool` | 禁止同商场小票叠加多个满赠 | 缺省 `false` |

### 4.2 `ExportExcel`（导出任务，来自 `Mc.Mall.Entity`）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | 任务主键 | 导出文件名 / 上传 key 用它 |
| `UID` | `long` | 创建导出的运营用户 | 限频按它判断 |
| `MallID` / `GroupID` | `long` | 商场 / 集团 | 二选一 |
| `ExportExcelType` | enum | `IncentiveList` 等 | 本域固定满赠参与记录 |
| `FilterExp` | `string` | Mongo 查询条件 JSON | 任务执行时解析 |
| `ExportExcelStatus` | enum | `Queue` / `ExportSuccess` / `Failure` | 队列状态 |
| `DownloadUrl` | `string` | 下载地址 | 上传成功后回填 |
| `Desc` | `string` | 成功 / 失败说明 | 失败原因 |
| `CreateTime` / `ExportInTime` | `DateTime` | 创建 / 处理时间 | — |

### 4.3 参与记录字段（`IncentiveOrder` 视图）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `OrderNumber` | `string` | 订单号 | 页面主键 |
| `CardNo` / `Mobile` | `string` | 会员卡 / 手机号 | 列表展示，手机号脱敏 |
| `IARName` | `string` | 档位名称 | 快照 |
| `SendIARCount` | `int` | 领取份数 | — |
| `OrderState` | `OrderStateType` | 下单状态 | 页面中文描述 |
| `SendState` | `OrderSendStateType` | 发放状态 | 页面中文描述 |
| `ReturnOrderState` | `ReturnOrderStateType` | 退单状态 | `None` 显示 `--` |
| `CreateTime` | `DateTime` | 参与时间 | 筛选 / 导出 |

### 4.4 权限与配置

| Item | Location | Meaning |
|---|---|---|
| `PermissionList.Incentive_Edit` | `Core/PermissionList.cs` | 活动编辑权限码 |
| `CheckPermissionAttribute` | `Filters/` | 权限校验特性 |
| `CheckMaint("YYSCIncentive")` | Controller / Action | 满赠插件开通校验 |
| `WebConfig.Site_Passport` | `Core/WebConfig.cs` | 登录跳转地址 |
| `WebConfig.Search_Minute` | `Core/WebConfig.cs` | 导出限频分钟数 |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 活动运营 | `IncentiveController` | 配置 / 编辑 / 状态 |
| Flow | 满赠复制 | `GiveGiftController.SeniorPostEdit` | 复制活动 |
| Flow | 参与记录 | `IncentiveController.Partake*` | 查询 / 详情 |
| Flow | 补发 | `IncentiveController.Supplement*` | 失败赠品 |
| Flow | 导出 | `IncentiveController.ExportJoinRecord` → `ExportExcel` | 异步导出 |
| Component | 登录 | `BasicAttribute` | 请求入口 |
| Component | 权限 | `CheckPermissionAttribute` | 请求入口 |
| Component | 插件 | `CheckMaint` / `CheckPluginAttribute` | 请求入口 |
| Component | 脱敏 | `PrivacyDataBusiness.ReplaceMobile` | 手机号输出 |
| Job | 导出执行 | `JoinRecordListTask.ExportJoinRecordList` | 队列处理 |
| MQ | 无 MP 专用 MQ | — | 导出走集合队列 |

## §6 核心业务规则与隐藏约束

- 【Forbidden】不要绕过 `CheckPermissionAttribute` / `CheckMaint` 直接暴露 MP 业务接口 -> 必须保留登录、权限、插件三道门禁（原因：MP 接口能改活动、补发奖品，绕过会造成越权与资损）。
- 【AI pitfall】`CheckPermissionAttribute` 对 JSON 请求和页面请求的失败处理不同：JSON 返回 `{Code=PermissionDenied}`，页面跳转登录 / 错误页。改接口返回类型时，如果只按页面逻辑处理，前端 AJAX 会拿到登录页 HTML 而不是 JSON。
- 【Disambiguation】“GiveGift” 是满赠复制，不是赠品发放。`GiveGiftController` 只复制活动配置；真正的发放在 `IncentiveOrderService` 与 Task Host。按名字找发放入口会走错模块。
- 【Hidden dependency】导出不是同步下载：`ExportJoinRecord` 只创建 `ExportExcel` 队列记录并返回提示；文件由 Task Host 的 `JoinRecordListTask` 异步生成。改导出接口时不能直接返回文件流，也不能假设记录创建后立即可下载。
- 【Hidden dependency】导出有限频：同一运营用户、同一查询条件在 `WebConfig.Search_Minute` 分钟内重复导出会直接被拒（返回“N 分钟内已下载过”），且不会创建新任务。改限频逻辑要同时考虑商场 / 集团两种条件。
- 【AI pitfall】导出任务执行时用 `FilterExp` 重新解析 Mongo 查询条件；如果创建时条件渲染与实际查询字段不一致（例如新增筛选项只改了页面没改 `GetListFilter`），导出结果会和页面列表不一致。改筛选项必须同时改 `GetListFilter` 与导出。
- 【Hidden dependency】手机号脱敏在 MP Service 输出层完成，不在 Controller；新增列表接口如果直接返回实体，会绕过脱敏。必须走 `ExtraChanceService.SearchList` 这类已脱敏的服务方法，或显式调用 `PrivacyDataBusiness`。
- 【Low confidence】`ExportExcelStatus` 的完整枚举值、下载页路由和文件保留时长由 `Mc.Mall` 模块决定；本仓库只看到 `Queue` / `ExportSuccess` / `Failure` 的使用（证据：`JoinRecordListTask`；待补：Mall 模块导出规范）。

## §7 常见易漏条件与验证路径

- 改 MP 后，编译 MP 解决方案：
  - `dotnet build source\Mc.Incentive.MP.sln`
- 用无权限账号访问活动编辑接口，确认 JSON 请求返回 `PermissionDenied`，页面请求跳转错误页，而不是 500。
- 用未开通满赠插件的商场访问 `/Incentive/List`，确认被 `CheckMaint` 拦截。
- 创建一次导出后立刻重复同样条件导出，确认返回限频提示且 `ExportExcel` 没有新增记录；等待超过 `Search_Minute` 再导出，确认新任务入队。
- 导出条件包含“活动 + 时间 + 档位”时，对比页面列表与导出文件行数，确认 `FilterExp` 与 `GetListFilter` 一致。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7284/Incentive/ExportJoinRecord -H 'Content-Type: application/json' -d '{"MallID":1,"IBIRID":1,"StartTime":"2026-01-01","EndTime":"2026-12-31"}'`；需要 MP 登录态与权限。

## §8 关联文档

- `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`：活动 / 档位配置、复制、名额与券库存。
- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：参与记录、订单状态、补发门禁。
- `docs/REWARD_SEND_KNOWLEDGE_BASE.md`：补发与发放状态。
- `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md`：额外机会列表与使用记录。
- `docs/STATISTICS_EXPORT_KNOWLEDGE_BASE.md`：导出任务执行与文件生成。

## §9 覆盖度与待补充

- 代码推断覆盖：MP 控制器、过滤器、权限 / 插件门禁、活动运营、复制、参与记录、补发、导出、脱敏均已读代码确认。
- 领域语言统一：本域统一使用“运营 / 参与记录 / 补发 / 导出任务 / 插件门禁”；代码别名 `GiveGift`、`Partake`、`Supplement` 保留在索引。
- 用户 / 材料：产品口径已由用户确认（后台配置活动、失败补偿、统计）；未提供 MP 菜单权限矩阵、运营 SOP、历史越权 / 导出事故。
- 多源证据：已读 MP WebApp、MP Service、Filters、Views 文件名、导出任务；未登录真实 MP，未验证权限中心返回值。
- 问答补充：确认了 GiveGift 语义、三道门禁、导出异步与限频、脱敏位置、补发入口；隐藏约束 8 条，消歧 1 条，验证路径 5 条。
- 待补充：完整权限码清单、插件开通判断的租户规则、导出文件保留策略、MP 页面与后端字段的逐项映射、集团版与商场版行为差异清单。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes MP operations, permissions, and export -->
