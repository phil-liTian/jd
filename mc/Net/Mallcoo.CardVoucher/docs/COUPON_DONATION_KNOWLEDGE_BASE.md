# 券转赠知识库

> 本文是**券转赠（donation）域的权威文档**：转赠三接口（发起/领取/查询）、DonationState 状态机、1 个月有效期与「发起即续期」规则、对外手机号隐私规则、MP 转赠记录列表/导出、TS 领取后续任务。
>
> 触发场景：改、评审或排查转赠接口、领取流程、有效期/续期、DonationState、转赠记录列表/导出前**必读**。跳过会踩的硬约束：`CreateDonation` 永不返回过期（超期旧单靠再次发起续期复活）、有效期只在领取/查询校验、MP「赠与发起时间」会被续期刷新。

## §0 目录（导航）

| 章节 | 内容 |
|------|------|
| §1 | 业务背景与域边界（链路、产品线分工） |
| §2 | 核心流程与状态机（发起/领取/查询/校验/H5/后续任务） |
| §3 | 物理路径速查 |
| §4 | 数据模型与错误码 |
| §5 | 接口清单 |
| §6 | 核心业务规则与隐性约束（AI 易错点） |
| §7 | 常见易忽略条件与验证路径（含手工验证清单） |
| §8 | 关联文档 |
| §9 | 覆盖度与待补充项 |

## §1 业务背景与域边界

### 1.1 一条链路

C 端用户在小程序券详情页点击「送给我的好友/复制赠送链接」→ couponmc 发起转赠、生成 DonationNo 分享链接 → 好友打开 H5 领取页 → 领取转赠 → 券归属转移给领取人 → 记录券生命周期 → TS 异步补全用户信息并发送 MQ 通知；后台（MP）可查转赠记录列表与导出。

```mermaid
graph LR
    A[赠与人：C端券详情<br/>Details.js 点击赠送] -->|donation/Create| B[couponmc DonationService]
    B -->|DonationNo| C[分享链接<br/>{域名}/{mallID}/donation/receive?donationno=GUID]
    C -->|打开领取页 GetByNo| D[受赠人 H5 领取页 receive.js]
    D -->|donation/Receive| B
    B --> E[(Coupon_Ext<br/>CardVoucherInfo 归属转移<br/>+ CouponDonationInfo 记录)]
    B -->|入队| F[TS ReceiveDonationFollowUp<br/>补用户信息 + MQ Coupon.Donation]
```

### 1.2 产品线分工

| 产品线 | 角色 | 关键入口 |
|--------|------|----------|
| couponmc（Mc.Coupon.API） | 转赠三接口 + 全部业务校验与数据写入（唯一权威） | `Mc.Coupon.API.Service/Operating/DonationService.cs` |
| ClientApp | C端 API 封装（小程序调用）与 H5 领取页 | `ClientApp.WebSite/Areas/API/Controllers/DonationController.cs`、`Views/Donation/Receive.cshtml` |
| MP 管理后台 | 转赠记录列表 + 导出（只读，直连 Mongo，不调 couponmc） | `Mc.CardVoucher.MP.WebSite/Controllers/CouponDonationController.cs` |
| TS（ts-couponmc） | 领取后续任务（用户信息补全 + MQ 通知） | `Mc.CardVoucher.TS.Service/DonationService.cs` |
| 券模板（MP） | 转赠配置来源（是否可转赠 / 可转赠次数） | 券模板编辑页 CardVoucherEdit |

### 1.3 域边界

- **包含**：转赠三接口；CouponDonationInfo 记录生命周期（待领取 → 已领取 / 回滚）；1 个月有效期与续期；对外手机号规则；MP 转赠列表/导出业务规则；领取后续任务与 MQ。
- **不包含**：券状态机与多存储分工（见 `COUPON_INFO_KNOWLEDGE_BASE.md`，本文引用其结论）；券模板转赠配置的编辑流程（见券模板域文档，本文只消费配置值）；`Coupon.Donation` MQ 的消费端（在仓外）。
- 记录存储：`Coupon_Ext` 库 `CouponDonationInfo` 集合（基类 `Ext_CardVoucherBaseRepositoryAsync_Mongo`，多库分工见 INFO 知识库 §1.2/§6.6）。

## §2 核心流程与状态机

### 2.1 发起转赠（CreateDonation，DonationService L69）

1. **参数校验**：`MallID>0 && UserID>0 && (CouponID>0 || VCode 非空)`；只传 VCode 时先 `GetIDByVCode` 换 CouponID。不合法 → `3 ParamError`。
2. **Redis 锁**：`CouponDonationInfo_Redis.LockeTake(UserID, CouponID)`（单用户单券串行，防重复点击）；拿不到 → `7508 数据处理中，请勿重复操作`；`try/finally` 释放。
3. **已有待领取记录 → 复用 + 续期**（`GetProcessingByCouponID`：MallID + 赠与人 + CVIID + `UnReceive` + `State.Normal`）：不新建记录，调用 `Renew()` 把 `CreateTime/UpdateTime` 刷为当前时间（**发起即续期**），返回原 DonationNo。
4. **否则走校验**（`CheckDonation_Create`）：
   - `CheckCoupon`（见 §2.4）；
   - **转赠次数上限**：`GetReceiveCountByCouponID`（只统计已领取）`>= CouponAffiliateV2.DonationCount` → `7510 券已达到转赠次数上限`。
5. **创建记录**：`ModelConverter` 从券实体同名快照（MallID/PlatformType/层级字段/Type 等）+ `CVIID`、`CVRID=coupon.CouponCenterRuleID`、`BestowUserID/Name/Mobile = 券的 UserID/NickName/Mobile`；`Add()` 生成 `DonationNo=Guid("N")`、`DonationState=UnReceive`、`State=Normal`、`CreateTime=UpdateTime=Now`。Add 失败（DonationNo 唯一索引冲突）→ `Failure「创建转赠失败[99]」`。

### 2.2 领取转赠（ReceiveDonation，L202）

1. **参数校验**：MallID / UserID / DonationNo → `3`。
2. **记录校验**（`CheckDonationByReceive`，与查询共用，L386）：见 §2.3。
3. **券校验**：`CheckCoupon(donation.BestowUserID, donation.CVIID, null)`——要求券**仍在赠与人名下**且可转赠（见 §2.4）。
4. **记录占位（防并发）**：`donationRepAsync.Receive(MallID, DonationNo, UserID)` = FindOneAndUpdate `UnReceive → Receive`（写 AcceptUserID/AcceptTime/UpdateTime）；返回 null（被并发领走）→ `7507`。
5. **券归属转移**：`cviRepAsync.Donation(CVIID, UserID)`（`CardVoucherInfoRepository.cs` L512）：filter `ID + State=Normal + ReceiveState=Receive + UseState=Normal 且未过期`；update `UserID=领取人`，`UserName/NickName/Mobile/CardNo=null`，`UpdateTime=Now`。返回 null（券已被处理）→ `ReceiveRollBack` 回滚记录为待领取 + `Failure`。
6. **生命周期**：`AddLifeCycleForDonation` 写一条 `CouponLifeCycle`（ChangeType=Donation，渠道 ClientUser，平台 Web，变更人=赠与人）。
7. **后续任务入队**：`PutInHangfire(donation.ID, WebConfig.Hangfire_AppID/Route_ReceiveDonationFollowUpTask)`（Staging/Hangfire；**异常被吞**，入队失败不影响领取结果）。

### 2.3 记录校验 CheckDonationByReceive（领取/查询共用）

| 顺序 | 条件 | 返回 |
|------|------|------|
| 1 | `GetByDonationNo`（DonationNo + MallID + State.Normal）查无 | `6 DataIsNull` |
| 2 | `DonationState == Receive` | `7507 券转赠已被领取` |
| 3 | `CreateTime < DateTime.Now.AddMonths(-1)` | `7511 券转赠已过期` |

顺序固定：**已领取优先于过期**（已领取超期记录返回 7507）。

### 2.4 券校验 CheckCoupon（发起/领取/查询共用，L422）

| 顺序 | 条件 | 失败返回 |
|------|------|----------|
| 1 | `GetByUserAndIdOrVCode(userID, couponID, vcode)`：filter 仅 `UserID + （ID 或 VCode）`（隐含归属校验，无 MallID/State 条件；读时 `HandleCoupon` 会对过期券兜底改判 UseState=Expire） | null 或 `State != Normal` → `7 DataError` |
| 2 | `coupon.IsDonation`（发券时从模板快照） | `7509 券不支持转赠` |
| 3 | `UseState == Normal` | Used → `616「券已被使用，无法转赠」`；Expire → `617「券已过期，无法转赠」`；其他 → `UseStateException「券使用状态异常，无法转赠」` |

### 2.5 DonationState 状态机

```mermaid
stateDiagram-v2
    [*] --> UnReceive_待领取: Add() 创建记录
    UnReceive_待领取 --> Receive_已领取: Receive() 原子占位（领取）
    Receive_已领取 --> UnReceive_待领取: ReceiveRollBack()（券转移失败，同请求内回滚）
    note right of UnReceive_待领取
        有效期=CreateTime 起 1 个月；
        过期不落状态位，读取时判定 → 7511；
        再次发起 Renew() 刷新 CreateTime 复活；
        回滚不刷新 CreateTime（有效期仍按原起点）
    end note
```

- `None=0` 占位（后台筛选传 None 表示「全部」，见 MP 过滤 `!= None`）。
- 记录没有独立「过期」状态：**过期是时间判定**，过期记录仍是「待领取」。

### 2.6 查询转赠信息（GetDonationInfoByNo，L468）

1. 参数校验：MallID / DonationNo → `3`。
2. `CheckDonationByReceive`（§2.3，含过期 7511）。
3. `CheckCoupon(donation.BestowUserID, donation.CVIID, null)`（§2.4）。
4. 组装（`PackageGetInfoResponse`）：记录 → 出参模型；附属信息按 `coupon.CAV2ID` 取 `CouponAffiliateV2`（CouponID/Name/RuleNo/EnableTime/OverdueTime/ValidityPeriodDesc/VCode(按 ShowType)/UseState/Verification/JoinShopList）；商场名/Logo（Mc.Mall.Client，异常吞掉）；赠与人头像 BestowLogo（ClientUser，异常吞掉）。

### 2.7 H5 页面链路（ClientApp）

- 入口：券详情 `wwwroot/assets/js/coupon/Details.js`（`IsDonation` 才显示赠送入口）→ `donation/Create` → 生成分享链接（复制/微信分享）。
- 分享链接：`{SiteDomain}{mallID}/donation/receive?donationno={DonationNo}`；路由 `{mid}/{controller}/{action}`。
- 领取页：`Views/Donation/Receive.cshtml` + `wwwroot/assets/js/donation/receive.js`：进页 `donation/GetByNo` 展示；点击领取 `donation/Receive`；**专有错误文案仅 7507/616/617**，其余（含 7511）展示服务端 Message。

### 2.8 领取后续任务（TS ReceiveDonationFollowUp）

路由 `Donation/v1/ReceiveDonation/FollowUp`（couponmc WebConfig 中的 appid/route 入队；test 与 product 的 appid 不同）。

1. 按 ID 取转赠记录（读 PrimaryPreferred）→ 无记录返回 Bad「未获取到对应券转赠记录」。
2. ClientUser `GetUserBatchAsync(ParaType=1 userid)` 取受赠人 → 失败 Bad「用户信息获取失败」。
3. 回填：转赠记录 `AcceptName/AcceptMobile`；券 `NickName/Mobile/CardNo`。
4. MQ：`DonationNotifyModel`（MallID/DonationNo/CVIID/BestowUserID/AcceptUserID/AcceptTime）发到 exchange `Coupon.Notify`、routing key `Coupon.Donation`（消费端在仓外）。

## §3 物理路径速查

| 模块 | 文件 |
|------|------|
| couponmc 服务 | `source/Mc.Coupon.API/Mc.Coupon.API.Service/Operating/DonationService.cs` |
| couponmc 仓储 | `source/Mc.Coupon.API/Mc.Coupon.API.Repository/CouponCenter/CouponDonationInfoRepository.cs` |
| couponmc 错误码 | `source/Mc.Coupon.API/Mc.Coupon.API.ClientCode/APIClientCode.cs`（7507-7511） |
| couponmc 路由 | `Mc.Coupon.API.HostWeb/Area/Coupon/Controllers/V1/OperatingV1Controller.cs`（Create/Receive）、`QueryController.cs`（GetInfo/ByNo） |
| couponmc 契约 | `Mc.Coupon.API.ContractModel/DTO/V1/Donation/`（Param/Model） |
| ClientApp API | `ClientApp.WebSite/Areas/API/Controllers/DonationController.cs` |
| ClientApp 契约 | `Shared/Mc.CardVoucher.ClientApp.ContractModel/DTO/V1/Lapp/Donation/` |
| ClientApp H5 | `ClientApp.WebSite/Views/Donation/Receive.cshtml`、`wwwroot/assets/js/donation/receive.js`、`wwwroot/assets/js/coupon/Details.js` |
| MP 列表 | `MP.WebSite/Controllers/CouponDonationController.cs`、`Views/CouponDonation/List.cshtml`、`ListView.cshtml`、`wwwroot/assets/scripts/Donation/list.js` |
| MP 服务/仓储 | `MP.Service/Info/CouponDonationService.cs`、`MP.Repository/CouponCenter/CouponDonationInfoRepository.cs` |
| MP 导出 | `MP/Mc.CardVoucher.TaskService/Export/CouponDonationExportService.cs` |
| TS 后续任务 | `Mc.CardVoucher.TS.Service/DonationService.cs`、`Mc.CardVoucher.TS.Repository/Coupon/CouponDonationInfoRepository.cs` |
| 实体/枚举 | `Shared/Mc.CardVoucher.Entity/CouponCenter/CouponDonationInfo.cs`、`Shared/Mc.CardVoucher.Enum/Info/DonationState.cs` |
| 券转移 | `Mc.Coupon.API.Repository/Record/CardVoucherInfoRepository.cs` `Donation()`（L512） |
| Hangfire 配置 | `Mc.Coupon.API.HostWeb/Core/WebConfig.cs`（`Hangfire_AppID/Route_ReceiveDonationFollowUpTask`）+ `appsettings*.json` |

## §4 数据模型与错误码

### 4.1 CouponDonationInfo（Coupon_Ext 库，DonationNo 唯一索引）

| 字段 | 类型 | 说明/来源 |
|------|------|-----------|
| ID | string | ObjectId 主键 |
| DonationNo | string | 分享标识，`Guid("N")`，全表唯一索引 |
| MallID | long | 发起请求 |
| CVRID | long | 券中心模板 ID（`coupon.CouponCenterRuleID`） |
| CVIID | long | 券 ID（`coupon.ID`） |
| Type | CardVoucherType | 券类型快照 |
| BestowUserID / BestowName / BestowMobile | long/string/string | 发起时从券快照（UserID/NickName/Mobile） |
| AcceptUserID | long | 领取时写入 |
| AcceptName / AcceptMobile | string | 领取时为空，TS FollowUp 补全 |
| AcceptTime | 本地 DateTime | 领取时间（未领取为 `DateTime.MinValue`） |
| DonationState | enum | UnReceive=1 / Receive=2 / None=0 |
| PlatformType / GroupID / GroupRuleID / LevelType / CreateLevelType | | 券快照（渠道/层级，后台筛选用） |
| State | enum | State.Normal（接口与列表均过滤 Normal） |
| CreateTime / UpdateTime | 本地 DateTime | 发起时间（**Renew 会刷新 CreateTime**） |

### 4.2 转赠配置来源

- `CardVoucherRule.IsDonation / DonationCount`：MP 券模板编辑页配置（仅非集团券；开启转赠必须填「可转赠次数」1–99999，服务端校验「开启转赠后必须要填写可转赠次数」）。
- 发券时快照：券明细 `CardVoucherInfo.IsDonation`；附属信息 `CouponAffiliateV2.DonationCount`（由 `CouponBusiness.GetCA2EntityForSend` 同步，调用方在仓外 ts-coupon2）。
- **转赠次数检查读的是 `CouponAffiliateV2.DonationCount`**（不是规则表）；`0` 表示不可转赠（首次发起即 7510）。

### 4.3 错误码（APIClientCode；APIResponse 自动取 Description 作 Message）

| Code | 枚举 | 场景 |
|------|------|------|
| 3 | ParamError | 参数校验失败 |
| 6 | DataIsNull | 转赠记录不存在 |
| 7 | DataError | 券不存在/State 非 Normal |
| 616 | Used | 券已被使用，无法转赠 |
| 617 | Expire | 券已过期，无法转赠 |
| 7507 | DonationReceived | 券转赠已被领取 |
| 7508 | DataProcessing | 数据处理中，请勿重复操作（Redis 锁未拿到） |
| 7509 | DoNotSupportDonation | 券不支持转赠 |
| 7510 | DonationCountToMax | 券已达到转赠次数上限 |
| 7511 | DonationExpire | 券转赠已过期（2026-10-15 新增） |
| — | UseStateException / Failure | 券使用状态异常 / 异常与创建失败（消息自定义） |

## §5 接口清单

### 5.1 couponmc（HostWeb 路由）

| 路由 | 入参（ContractModel） | 出参 | 说明 |
|------|----------------------|------|------|
| `Coupon/Operating/v1 Donation/Create` | MallID / UserID / CouponID / VCode | `CreateDonationModel{DonationNo}` | 复用旧单并续期；永不返回 7511 |
| `Coupon/Operating/v1 Donation/Receive` | MallID / UserID / DonationNo | 无 Data | 领取；7511/7507 等见 §2 |
| `Coupon/Query/v1 Donation/GetInfo/ByNo` | MallID / DonationNo | `GetDonationInfoByNoModel`（**内部模型，含 BestowMobile**） | 查询；7511/7507 等见 §2 |

全仓调用方只有 ClientApp（已核）；MP 不调该 API（直连 Mongo 只读）。

### 5.2 ClientApp 对外（`api/{controller}/{action}`）

| 接口 | 入参 | 出参 | 调用方 |
|------|------|------|--------|
| `api/donation/Create` | CouponID / VCode（+MallID） | DonationNo | 小程序券详情（Details.js） |
| `api/donation/Receive` | DonationNo（+MallID） | — | H5 领取页 receive.js |
| `api/donation/GetByNo` | DonationNo（+MallID） | `GetDonationInfoByNoModel`（**无 BestowMobile**，补 TypeDesc/IsLogin） | H5 领取页 receive.js |

- Code/Message 透传 couponmc（`(ClientCode.Code)` 强转，未知码合法）。
- H5 页面路由：`GET {mid}/donation/receive?donationno=`。

## §6 核心业务规则与隐性约束

1. **转赠有效期 1 个月，发起即续期**。【裁定】2026-10-15：待领取转赠自 `CreateTime` 起 1 个月内有效（自然月 `AddMonths(-1)`）；超期后**领取/查询**返回 7511；再次发起不新建记录，`Renew()` 刷新 CreateTime 后返回原 DonationNo。
2. **CreateDonation 永不返回 7511**：超期旧单只能靠再次发起续期复活；若 Create 报过期会形成死锁（无入口续期）。**不要给 `GetProcessingByCouponID` 加时间过滤**。
3. **时间基准是记录 `CreateTime`（本地时间）**：实体 `[BsonDateTimeOptions(Kind=Local)]`，写入与判定均用 `DateTime.Now`。
4. **对外不暴露赠与人手机号**：ClientApp 出参模型 `GetDonationInfoByNoModel` 已删除 `BestowMobile`（2026-10-15）；couponmc 内部模型仍保留（内部接口不处理）。MP 列表/导出对**双方手机号**按隐私权限脱敏（`PrivacyDataBusiness.ReplaceMobile`，Query/Export 两档），**姓名不脱敏**。
5. **次数上限只统计「已领取」**：待领取/回滚不占额度；`affiliate` 无判空——券 `CAV2ID` 指向的附属记录缺失时 `CheckDonation_Create` 会 NRE（500），排查时注意（存量风险，未修）。
6. **领取并发**：`Receive()` 原子占位保证同一单只被领一次，失败方得 7507；券转移失败才回滚（`ReceiveRollBack`），**回滚不刷新 CreateTime**——回滚后有效期仍按原起点。
7. **Redis 锁只在发起接口**（key：UserID+CouponID）；领取无锁，靠 Mongo 原子更新。
8. **券转移只写 Mongo（Coupon_Ext）**：不写 ES/Doris（由外部同步链路负责，见 INFO KB §2.3/§6.3）；MP 列表查 Mongo、券明细列表查 ES/Doris，二者可能短暂不一致。
9. **转赠不修改券 UseState**：`Donation()` 不写 `UseCouponState.Donation(=4)`；本仓 `4` 只见于读侧过滤（`OperatingCouponService.cs:900/1183`、`CardVoucherInfoRepository.cs:365`），未见写入方——不要以为转赠会把券置为「转赠中」状态。
10. **生命周期记录**：ChangeType=Donation、渠道 C端、平台 Web、变更人=赠与人；`CouponLifeCycle.UserID` 取 `Donation()` 返回的券实体 UserID（驱动 FindOneAndUpdate 返回更新前/后文档的语义未在本仓验证，核对生命周期数据时注意）。
11. **老数据容忍**（沿用 INFO KB）：券被冷表切割 → 列表/导出判空（INFO KB §6.2）；VCode 查无 → `CouponID=-1` 空结果哨兵（INFO KB §6.10）。
12. **MP「赠与发起时间」= CreateTime**（列表列与导出列均叫「赠与发起时间」，不叫「创建时间」）；续期会刷新它，列表排序 `CreateTime desc` 随之变化（已接受）。复现问题时不要惊讶时间「变新」。
13. **MP List 表单里的「商场券模板编号/券名称」不参与过滤**（`DonationPageListView` 无 RuleNo/Name 字段）——改筛选逻辑别以为它们在生效。

## §7 常见易忽略条件与验证路径

### 7.1 手工验证清单（本层无自动化测试，改动后按此清单在 test 环境过一遍）

a) 把某条待领取转赠的 `CreateTime` 改到 1 个月前 → 调用领取/查询 → 返回 `7511 券转赠已过期`；
b) 对该券再次发起转赠 → 返回同一 `DonationNo` 且 `CreateTime` 已刷新为当前时间 → 再领取成功；
c) 已领取且超 1 个月的记录 → 返回 `7507`（不是 7511）；
d) MP 转赠列表/导出的「赠与发起时间」显示续期后的时间；
e) ClientApp `GetByNo` 返回 JSON 中不含 `BestowMobile`。

### 7.2 Mongo 查询模板（test 环境，`Coupon_Ext` 库）

```js
// 按转赠单号查记录
db.CouponDonationInfo.find({ DonationNo: "…" })
// 复现过期（把待领取记录时间改到 40 天前）
db.CouponDonationInfo.updateOne({ DonationNo: "…" }, { $set: { CreateTime: new Date(Date.now() - 40*24*3600*1000) } })
```

### 7.3 常见排查路径

| 现象 | 先查 |
|------|------|
| 领取/查询报 7511 | 记录 CreateTime 是否超 1 个月；如需继续转赠让赠与人再发起（续期） |
| 领取报 7507 | 记录已被领取（并发或重复点击） |
| 领取/查询报 616/617/7509 | 券侧：已使用/已过期/模板未开转赠 |
| 发起报 7510 | `CouponAffiliateV2.DonationCount` 配小或为 0；「创建转赠失败[99]」= DonationNo 唯一索引冲突 |
| 发起报 7508 | Redis 锁未释放/高并发重复点击 |
| 发起报 500 | 券 `CAV2ID` 附属缺失 NRE（见 §6.5） |
| H5 领取页无专属文案 | 仅 7507/616/617 有专有文案，7511 走服务端 Message 兜底 |
| 领取后用户信息为空 | TS FollowUp 未执行/失败（§2.8）；MQ 是否发出（Coupon.Notify / Coupon.Donation） |
| 导出无反应 | 导出限流 `search_minute`（INFO KB §7.7） |

### 7.4 构建验证

`dotnet build source\Mc.Coupon.API.sln`（couponmc 侧）、`dotnet build source\Mc.CardVoucher.ClientApp.sln`（C端）、`dotnet build source\Mc.CardVoucher.MP.sln`（后台）。本层无自动化测试，运行时验证以 test 环境为准。

## §8 关联文档

| 域 | 文档 | 关系 |
|----|------|------|
| 券明细 | `COUPON_INFO_KNOWLEDGE_BASE.md` | 券状态机/多存储权威源；转赠涉及的券状态、冷表切割、-1 哨兵等以其为准 |
| 券模板 | `COUPON_TEMPLATE_KNOWLEDGE_BASE.md` | IsDonation/DonationCount 配置编辑与校验 |
| 发券 | `COUPON_SEND_KNOWLEDGE_BASE.md` | 发券时把转赠配置快照到券与附属信息 |
| 后台任务 | `COUPON_TASK_KNOWLEDGE_BASE.md` | Staging/Hangfire 双层调度机制（领取后续任务载体） |
| 导出 | `COUPON_EXPORT_KNOWLEDGE_BASE.md` | 转赠导出任务（类型 17 CouponDonationList） |

## §9 覆盖度与待补充项

**已确认覆盖**：转赠三接口全流程（发起/领取/查询）、复用与续期、有效期判定、DonationState 状态机、领取并发与回滚、生命周期记录、后续任务与 MQ、H5 领取页链路、MP 列表/导出（筛选、脱敏、排序、列名）、配置来源（模板 → 附属）、错误码。

**待补充（未见代码证据，不臆断）**：

- Mongo 驱动 `FindOneAndUpdateAsync` 返回文档为更新前/后的语义（影响生命周期 `CouponLifeCycle.UserID` 实际值）——如需要请连 test 环境实查。
- `Coupon.Donation` MQ 消息消费端（在仓外，未在本仓）。
- `GetCA2EntityForSend` 的调用方（发券时配置同步）在仓外 ts-coupon2。
- 历史数据中是否存在 `UseState=Donation(4)` 的券（读侧过滤暗示历史兼容；待实库抽样确认）。
- 转赠记录的清理/归档任务（当前未见；待确认）。
