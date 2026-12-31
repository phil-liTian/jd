# 核销与撤销核销 领域知识库

## §0 目录索引

| § | 标题 | 定位 |
|---|------|------|
| §1 | 业务背景与核心概念 | 首次接触该域时读 |
| §1.5 | 架构概览 | 快速建立分层认知（mermaid 图） |
| §2 | 核心业务流程/状态机 | 理解主流程和状态枚举 |
| §2.5 | 物理路径速查 | 直接定位代码目录（可 glob/ls） |
| §3 | 代码入口索引 | 按任务场景找入口 |
| §4 | 表与字段入口索引 | 改表/字段/查询时 |
| §5 | 流程/组件/任务/MQ 入口索引 | 改流程编排/定时任务/消息时 |
| §6 | 核心业务规则与隐性约束 | 改代码前必扫的 AI 易错点 |
| §7 | 常见易忽略条件与验证路径 | 改完后如何验证正确性 |
| §8 | 关联文档 | 跨域联读指引 |
| §9 | 覆盖度与待补充项 | 了解文档置信度和缺口 |

主称谓：**核销**（UseCoupon、Verification、Verf）、**撤销核销**（CancelUse、CancelVerifi、Cancellation）、**核销检查**（CheckVCode/CouponCheck）。券操作 API 服务主称谓 **couponmc**（实现为 Mc.Coupon.API，SystemName「券系统接口服务2.0」）。

## §1 业务背景与核心概念

核销与撤销核销是券的消费闭环：用户领取的券（CardVoucherInfo，业务称「券明细」）在商场或商户端被验证使用后进入「已使用」状态，即核销；核销错了可以撤销核销回退到「未使用」。核销是券从「营销发放」转向「结算扣费」的唯一入口动作，下游联动结算任务、统计、生命周期记录和状态变更通知。

核心概念：

- **核销检查（CheckVCode）**：核销前校验——按券码取券及同模板下用户可用券列表，校验券状态、使用时间范围、参与商户等，返回给 POS/MP 后台展示。上限由 `CheckVCode_API_MAXData` 配置控制。
- **核销（UseCoupon）**：将券明细 UseState 从 Normal 变为 Used，写入核销方（商场/商户）与核销人信息；支持批量与「全部成功否则回滚」模式（IsAllSuccess）。
- **口令核销（PasswordUse）**：C 端凭商场或商户核销口令自助核销。
- **撤销核销（CancelVerifi）**：将已核销的券回退为 Normal（或已过期时回退为 Expire），记录撤销原因（CancelTypeList）、生成撤销核销结算任务、生命周期记录与状态变更通知。
- **券结算任务（CouponInfoCompleteTask）**：核销/撤销核销成功后落库的结算信息补全任务，SettlementStatus 区分 1|核销、2|撤销核销，任务记录核销商户信息供下游结算。
- **扫码状态（ScanCodeState）**：小票二维码/发券二维码的扫描状态（SendCouponInfo、SmallTicketQrCodeInfo 实体），本域核销检查不直接消费，属关联概念。
- **多币种（PayCurrenType，RMB/HKD）**：BanDaoHotel（邦泰/半岛酒店场景）定制——核销时传入支付方式与币种，把人民币/港币金额按配置汇率互算后写入券附属备注（CouponAffiliateV2.Remark1-4）。

服务分工：couponmc（Mc.Coupon.API.HostWeb）提供核销/撤销核销/核销检查的核心 API；MP 后台（Mc.CardVoucher.MP）的核销/撤销核销页面通过 Mc.Coupon.API.Client 调 couponmc；C 端（Mc.CardVoucher.ClientApp）提供核销检查（含距离校验）API。

## §1.5 架构概览

```mermaid
sequenceDiagram
    participant MP as MP后台(CardVoucherController.MallVerification/ShopVerification)
    participant CC as CancellationController.ResetCoupon(撤销核销页)
    participant APIV1 as OperatingV1Controller (couponmc)
    participant UCS as UseCouponService.UseCoupon()
    participant OCS as OperatingCouponService.CancelVerifi()
    participant CVI as CardVoucherInfoRepositoryAsync
    participant TASK as CouponInfoCompleteTaskRepository

    MP->>APIV1: POST Coupon/Operating/v1/Use/
    APIV1->>UCS: UseCoupon(param)
    UCS->>UCS: CheckUseRestrict() 核销前校验
    UCS->>CVI: Use(cvi) FindOneAndUpdate 条件更新 UseState=Used
    UCS->>UCS: SavenUseFollowUp() / SaveCouponInfoCompleteTask(SettlementStatus=1)
    CC->>APIV1: POST Coupon/Operating/v1/CancelVerifi/
    APIV1->>OCS: CancelVerifi(request)
    OCS->>OCS: UseStateCheck() + CouponConfigCheck()
    OCS->>CVI: UpdateUseState_API(cviID, Normal|Expire)
    OCS->>OCS: SaveCouponInfoCompleteTask(request, entity) SettlementStatus=2
    OCS->>OCS: 生命周期(CouponLifeCycle) + 通知任务(CouponUseStateNotifyTask)
```

## §2 核心业务流程 / 状态机

### 券使用状态 UseCouponState（真实枚举值）

| code | 枚举 | 含义 |
|------|------|------|
| 0 | None | 占位（防序列化报错） |
| 1 | Used | 已使用（核销后） |
| 2 | Expire | 已过期 |
| 3 | Normal | 未使用 |
| 4 | Donation | 转赠 |
| 5 | GroupbuyCancel | 领取撤销（券作废） |
| 6 | Abandoned | 废弃（发券部分失败时成功部分） |

### 领取状态 ReceiveState / 扫码状态 ScanCodeState

- ReceiveState：0 None / 1 Receive 已领取 / 2 NotReceive 未领取。核销前置条件 `ReceiveState == Receive`。
- ScanCodeState：0 None / 1 Scan 已扫描 / 2 NotScan 未扫描 / 3 Expire 已过期。用于 SendCouponInfo、SmallTicketQrCodeInfo（二维码领取场景），核销检查链路不直接读取。

### 状态机（以代码为准）

```mermaid
stateDiagram-v2
    [*] --> Normal: 发券/领取
    Normal --> Used: 核销 CardVoucherInfoRepositoryAsync.Use()
    Used --> Normal: 撤销核销(未过期) CardVoucherInfoRepositoryAsync.UpdateUseState_API()
    Used --> Expire: 撤销核销(已过期) 同上, 按OverdueTime判定
    Normal --> Expire: 过期任务/读取时动态判定 GetExpireState()
    Normal --> GroupbuyCancel: 领取撤销(券作废)
    Normal --> Donation: 转赠
```

### 核销前校验清单（UseCouponService.CheckUseRestrict()，逐条短路返回）

| # | 校验项 | 失败错误码 | 说明 |
|---|--------|-----------|------|
| 1 | 核销用户校验 | UseUserStatusError(681) | 用户不存在/状态异常；受 Apollo `Coupon_Use_CheckUser_Switch` 控制 |
| 2 | 订单门槛金额 | UseOrderAmountError(680) | 仅传入 OrderAmount 且券为代金券/折扣券时校验 Deductible |
| 3 | 核销渠道限制 | UseChangeChannelError(678) | affiliate.IsAllApplyBusiness=false 时须在 ApplyChannelList 内 |
| 4 | 商户核销参与校验 | UseShopError(641) | Verification=ShopVerification 时 useShopID 必须在 VerificationRule.JoinShopList |
| 5 | 券状态（删除/冻结） | CouponDelete(642) / CouponFreezed(672) | State 字段 |
| 6 | 领取状态 | NotReceive(615) | ReceiveState != Receive |
| 7 | 已核销（幂等返回） | Used(616) | 返回原核销信息（UseShopID/OperatorTime 等） |
| 8 | 已过期 | Expire(617) | UseState=Expire 或 Normal 但过 OverdueTime |
| 9 | 使用状态异常 | UseStateException(7004) | 其余非 Normal 状态兜底 |
| 10 | 使用时间范围 | NotWithinTheTimeOfUse(626) | PartTimeList 周几 + EnableTime/OverdueTime + DPTList 每日时段 |

批量核销入参不匹配（券码/数量对不上）返回 ParamError_Use(7002)；IsAllSuccess=true 部分失败回滚后整体返回 PartOfTheSuccessOfTheFailure(7003)；仓储层 Use() 条件更新未命中返回 UseFailure(7005)。

### 撤销核销校验清单（OperatingCouponService.UseStateCheck() + CouponConfigCheck()）

| # | 校验项 | 失败错误码 | 说明 |
|---|--------|-----------|------|
| 1 | 券数据存在 | DataIsNull(6) | 券码查不到 |
| 2 | 券状态正常 | StateException(7006) | State != Normal |
| 3 | 已核销 | StateNotUseException(7007) | UseState=Normal 时报「券尚未使用」 |
| 4 | 使用状态为已使用 | StateException(7006) | 非 Used 的其他状态兜底 |
| 5 | 撤销方=核销商场 | UseShopError(641) | operatorMallID != coupon.OperatorMallID |
| 6 | 撤销方=核销商户 | UseShopError(641) | 传了 ShopID>0 且不等 OperatorShopID |
| 7 | 商场允许撤销 | NotAllowCancelRecord(666) | CouponConfig.IsAllowCancelRecord，仅 IsAllowCouponConfig=true 时启用 |
| 8 | 撤销时限 | GtAllowRevokeHours(667) | 核销后超过 AllowRevokeHours 小时 |
| 9 | 撤销次数 | GtAllowRevokeCount(668) | CancelCount >= AllowRevokeCount（仅配置>0 时校验） |
| 10 | 批量上限 | DataOverflow(8) | CouponInfoList.Count > BatchAPIMaxCount |

### 核销接口入参（UseCouponParam，DTO/V1/OperatingCoupon/Param/）

| 字段 | 必填 | 业务语义 |
|------|------|---------|
| MallID / MallName | 是 | 核销商场 |
| UseShopID / UseShopName | 商户核销必填 | 核销商户（商场核销传 0） |
| IsAllSuccess | 是 | true=一张失败全部回滚（MP 后台固定传 true） |
| ChangeChannel / ChangePlatform | 是 | 核销来源渠道与平台（CouponChangeChannelV2/CouponChangePlatformV2） |
| UseInfoList | 是 | 核销券码集合（List&lt;UseCoupon_Input&gt;，每项含 VCode） |
| OperatorID / OperatorName | 是 | 核销人（开放平台渠道为开发者） |
| POSID / TradeSerialNo / OrderNo / ThirdOperator | 选填 | 第三方核销场景传入并冗余到券明细 |
| OrderAmount | 选填 | 订单门槛金额，传入才触发门槛校验 |
| PayWay / PayCurrency | 定制 | BanDaoHotel 多币种备注触发条件（均>0 才记录） |

### 本域关键错误码速查（APIClientCode，Mc.Coupon.API.ClientCode）

| code | 枚举 | 含义 |
|------|------|------|
| 1 | Success | 成功 |
| 3 | ParamError | 参数错误 |
| 6 | DataIsNull | 暂无数据（撤销核销失败兜底） |
| 8 | DataOverflow | 超出数量限制（BatchAPIMaxCount） |
| 615 | NotReceive | 券未领取，无法核销 |
| 616 | Used | 券已被核销（重复核销幂等返回） |
| 617 | Expire | 已过期 |
| 626 | NotWithinTheTimeOfUse | 不在使用时间范围内 |
| 633/634 | VerifyPasswordError / VerifyPasswordDisable | 核销口令错误 / 未启用口令核销 |
| 641 | UseShopError | 核销商户错误（含撤销核销方不一致） |
| 642 | CouponDelete | 券已被删除 |
| 666/667/668 | NotAllowCancelRecord / GtAllowRevokeHours / GtAllowRevokeCount | 撤销核销配置三重限制 |
| 672 | CouponFreezed | 券已被冻结 |
| 678/680/681 | UseChangeChannelError / UseOrderAmountError / UseUserStatusError | 渠道/门槛/用户校验失败 |
| 7002/7003/7004/7005/7006/7007 | ParamError_Use / PartOfTheSuccessOfTheFailure / UseStateException / UseFailure / StateException / StateNotUseException | 核销与撤销核销链路专用错误 |

### 关键流转语义

- **核销**：`CardVoucherInfoRepositoryAsync.Use()` 用 FindOneAndUpdate 带前置条件（State=Normal、ReceiveState=Receive、UseState=Normal 且 OverdueTime>Now，见 `GetUseStateFilter()`）原子更新为 Used；不满足返回 null，上层记 UseFailure。
- **撤销核销**：`CardVoucherInfoRepositoryAsync.UpdateUseState_API()` 前置条件 UseState=Used、State=Normal，再按 OverdueTime 与当前时间比较决定回退到 Normal（未过期）或 Expire（已过期）。
- **动态过期**：读取路径 `HandleCoupon()`/`HandleCouponList()` 调 `CouponBusiness.GetExpireState()` 把「Normal 但已过 OverdueTime」的券动态视为 Expire；「未使用」过滤条件始终是 `UseState=Normal && OverdueTime > Now`。
- **幂等/防重复**：
  - 重复核销：CheckUseRestrict 中 `cvi.UseState == Used` 返回 APIClientCode.Used（带原核销信息，近似幂等返回）；底层 Use() 的条件更新保证并发下只有一次成功。
  - 重复撤销核销：UseStateCheck 中 `UseState == Normal` 返回 StateNotUseException；UpdateUseState_API 前置 UseState=Used，不满足返回 null → 「撤销核销失败」。
  - 撤销次数：`IsAllowCouponConfig=true` 时每次撤销核销 `UpdateCancelCount()` 自增 CancelCount，并与商场配置 AllowRevokeCount 比较。
- **核销回滚**：批量核销 IsAllSuccess=true 时，任一张失败则 `cviRepAsync.CancelUse(cviIDList)` 撤销已核销部分并回滚邦泰备注（`CancelSaveBanDaoHotelRemarkNode()`）。
- **撤销核销方印证**：UseStateCheck 要求操作商场/商户与核销时记录的 OperatorMallID/OperatorShopID 一致，防止跨商场/跨商户撤销。

## §2.5 物理路径速查

| 目录（相对项目根） | 内容 | 关键类/文件数 |
|------|------|--------|
| source/Mc.Coupon.API/Mc.Coupon.API.HostWeb/Area/Coupon/Controllers/V1/ | couponmc 核销/撤销核销/核销检查 API 控制器 | OperatingV1Controller.cs、QueryController.cs |
| source/Mc.Coupon.API/Mc.Coupon.API.Service/Operating/ | 核销核心服务层 | UseCouponService.cs、OperatingCouponService.cs、CheckVCodeService.cs、FreezeAndThawService.cs、DonationService.cs |
| source/Mc.Coupon.API/Mc.Coupon.API.Repository/Record/ | 券明细仓储（核销/撤销核销的 Mongo 原子更新在此） | CardVoucherInfoRepository.cs |
| source/Mc.Coupon.API/Mc.Coupon.API.Repository/CouponSettlement/ | 结算任务仓储 | CouponInfoCompleteTaskRepository.cs |
| source/Mc.Coupon.API/Mc.Coupon.API.HostWeb/appsettings.json | 数量上限/汇率配置 | CheckVCode_API_MAXData、BatchAPIMaxCount、RMBTOHKDRate、HKDToRMBRate |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/ | MP 后台核销/撤销核销页面 | CardVoucherController.cs（MallVerification/ShopVerification）、CancellationController.cs、MPVerificationController.cs |
| source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/ | MP 服务层（转调 couponmc） | Use/UseCouponService.cs、Basic/CouponVerfService.cs |
| source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/Areas/API/Controllers/ | C 端核销检查 | CouponCheckController.cs |
| source/Mc.CardVoucher.Shared/Mc.CardVoucher.Enum/Basic/ | 状态枚举 | UseCouponState.cs、ScanCodeState.cs、ReceiveState.cs |
| source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/ | 实体 | Info/CardVoucherInfo.cs、CouponSettlement/CouponInfoCompleteTask.cs、Info/CouponLifeCycle.cs、Task/CouponUseStateNotifyTask.cs |
| source/Mc.CardVoucher.Shared/Mc.CardVoucher.ContractModel/DTO/Taskz/Coupon/ | 核销/撤销核销 MQ 通知 DTO | UseNotifyInfo.cs、UseCancelNotifyInfo.cs |

## §3 本域代码入口索引

| 场景 | 入口 | 类/方法/配置 | 说明 |
|---|---|---|---|
| couponmc 券核销 API | POST Coupon/Operating/v1/Use/ | OperatingV1Controller.UseCoupon() → UseCouponService.UseCoupon() | 批量核销，IsAllSuccess 支持整体回滚 |
| couponmc 口令核销 API | POST Coupon/Operating/v1/PasswordUse/ | OperatingV1Controller.PasswordUse() → UseCouponService.PasswordUse() | C 端口令核销（商场/商户口令校验） |
| couponmc 核销检查 API | POST Coupon/Operating/v1/CheckVCode/ | OperatingV1Controller.CheckVCode() → CheckVCodeService.CheckVCode() | 券码校验+可用券列表，上限 CheckVCode_API_MAXData |
| couponmc 撤销核销 API | POST Coupon/Operating/v1/CancelVerifi/ | OperatingV1Controller.CancelVerifi() → OperatingCouponService.CancelVerifi() | 批量撤销核销，上限 BatchAPIMaxCount |
| couponmc 撤销核销检查 | POST Coupon/Operating/v1/CancelVerifiCheck/ | OperatingV1Controller.CancelVerifiCheck() → OperatingCouponService.CancelVerifiCheck() | 撤销前校验并回显核销信息 |
| MP 后台核销（页面动作） | CardVoucherController.MallVerification() / ShopVerification() | → MP.Service.Use.UseCouponService.MallVerification()/ShopVerification() → Mc.Coupon.API.Client.V1.CouponAPIClient.Use() | MP 核销页（MPVerification/Index）数据与动作 |
| MP 后台撤销核销（页面动作） | CancellationController.CheckCoupon() / ResetCoupon() | → CouponAPIClient.CancelVerifiCheck() / CancelVerifi() | 撤销核销列表页 + 撤销动作 |
| MP 核销列表查询 | Areas/API/CouponVerfController.GetCouponVerfPageList() | → CouponVerfService.GetByCouponVerfPageList()（ES/Mongo 切换 CouponDbSwitchService） | 后台核销分页记录（默认时间窗近1个月，前端 Index.js） |
| MP 券生命周期（含核销动作记录） | Areas/API/CouponLifeController.GetLifeListByCoupon() | → CouponLifeService.GetLifeListByCoupon() | 券变更历史（CouponLifeCycle） |
| C 端核销检查 | ClientApp Areas/API/CouponCheckController.CheckUseDist() | → CouponAPIClient.CheckUseDistAsync() | 用户券与商场距离校验（核销前场景） |
| 核销统计 | UseCouponService（撤销核销统计） | Statistics.StatisticsService.VerifyStatistics_CancelCount()；TotalVerifyStatistics/DailyVerifyStatistics 仓储 | 核销/撤销核销量统计 |
| 客户端调用代码 | Mc.Coupon.API.Client / Mc.Coupon.API.ClientCode | CouponAPIClient.Use()/CancelVerifi()/CancelVerifiCheck()/CheckVCodeAsync() | 其他服务调用 couponmc 的封装 |

## §4 本域表与字段入口索引（MongoDB 集合）

### CardVoucherInfo（券明细主表，MongoDB_MP_Coupon）

| 字段 | Entity | 业务语义 | 改动注意 |
|---|---|---|---|
| ID | CardVoucherInfo | 券ID（long 自增） | 核销/撤销核销的 FindOneAndUpdate 主键 |
| UseState | CardVoucherInfo | 券使用状态（UseCouponState） | 核销写 Used；撤销核销写 Normal/Expire；读取时被 GetExpireState() 动态修正 |
| State | CardVoucherInfo | 券状态（Normal/Freezed/Deleted） | 核销与撤销核销都要求 State=Normal |
| ReceiveState | CardVoucherInfo | 领取状态 | 核销前置 Receive=1 |
| CancelCount | CardVoucherInfo | 撤销核销次数 | UpdateCancelCount() 原子自增，受 AllowRevokeCount 约束 |
| OperatorMallID/OperatorMallName | CardVoucherInfo | 核销商场 | 撤销核销方印证的基准字段 |
| OperatorShopID/OperatorShopName | CardVoucherInfo | 核销商户 | 商户核销时写入；撤销核销校验一致性 |
| OperatorID/OperatorName | CardVoucherInfo | 核销人（开放平台渠道时为开发者ID/名） | |
| OperatorTime | CardVoucherInfo | 核销时间 | 撤销核销时限（AllowRevokeHours）与统计时间基准 |
| VerificationSource | CardVoucherInfo | 核销来源渠道（CouponChangeChannelV2） | |
| ShopCompenScale / IsShopCompenScaleSet | CardVoucherInfo | 商户补差比例（75.0=75%）及是否已设置 | 老数据兼容：ShopCompenScale>0 视为已设置 |
| POSID/TradeSerialNo/OrderNo/OrderAmount/ThirdOperator | CardVoucherInfo | 第三方核销传入字段 | 核销时由 UseCouponParam 拼接写入 |
| VerifiRuleVersionID | CardVoucherInfo | 核销规则版本ID | 指向 VerificationRule（JoinShopList） |
| CAV2ID / CAV2IDHis | CardVoucherInfo | 券附属信息V2 当前/历史ID | 邦泰备注写入会克隆新记录并推进 CAV2ID |
| JoinMallIDList | CardVoucherInfo | 可核销商场集合 | GetListForUse() 按 `JoinMallIDList.Contains(mallID)` 查券 |
| OverdueTime / EnableTime | CardVoucherInfo | 过期/启用时间 | UseState 动态判定依据 |

### CouponInfoCompleteTask（券明细结算信息补全任务表，MongoDB_MP_CouponSettlement）

| 字段 | Entity | 业务语义 | 改动注意 |
|---|---|---|---|
| ID | CouponInfoCompleteTask | ObjectId 主键 | |
| SettlementStatus | CouponInfoCompleteTask | 结算状态：1=核销，2=撤销核销 | 判别任务类型的唯一依据 |
| MallID / CouponID | CouponInfoCompleteTask | 商场ID / 券ID | 核销与撤销核销均按券逐条落任务 |
| OperatorTime / OperatorName | CouponInfoCompleteTask | 核销时间 / 核销人（撤销核销任务记录撤销操作人） | |
| OperatorShopID / OperatorShopName / OperatorMallID / OperatorMallName | CouponInfoCompleteTask | 核销商户/商场信息 | 撤销核销任务记录的是原核销方（entity 上的值） |
| TaskStatus / Count / NextExecTime / Desc | CouponInfoCompleteTask | 任务状态（1=等待执行）、执行次数、下次执行时间、描述 | 任务执行细节属后台任务域 |

### CouponLifeCycle（券生命周期表）关键字段

| 字段 | Entity | 业务语义 | 改动注意 |
|---|---|---|---|
| ChangeType | CouponLifeCycle | 变更类型（核销=Use / 撤销核销=CancelVerification / 过期等） | 核销动作记录由后续任务补全，撤销核销在 CancelVerifi() 内同步批量写入 |
| ShopID | CouponLifeCycle | 核销时=核销商户ID；撤销核销时=**原核销方**商户ID（即使撤销方是商场） | 定死语义，见 UseStateCheck 注释；商户核销的券只能被该商户或该商场撤销 |
| OperationType | CouponLifeCycle | 操作方（撤销核销时记录撤销核销方：Mall/Shop） | 与 ShopID 语义区分 |
| OperatMallID / OperatMallName | CouponLifeCycle | 变更券生命的商场（核销时必传） | |
| CancelTypeList / CancelDesc | CouponLifeCycle | 撤销原因（1其他/2多核销一张/3核销错了应核销其他券）与描述 | 由 CancelVerifiParam 透传 |
| ChangeChannel / ChangePlatform / ChangePeopleID / ChangePeople | CouponLifeCycle | 变更渠道/平台/人 | MP 入口固定 MP/Web + CMS 用户 |

### VerificationRule（核销规则表，券中心库）

| 字段 | Entity | 业务语义 | 改动注意 |
|---|---|---|---|
| ID | VerificationRule | 核销规则版本主键 | 券明细通过 VerifiRuleVersionID 引用 |
| MallID / GroupID / PlatformID | VerificationRule | 商场/集团/券模块模板ID | 模板规则配置归券模板域 |
| JoinShopList | VerificationRule | 参与核销商户集合（JoinShop：ID、CompenScale 补差比例、IsCompenScaleSet） | 核销校验与补差比例取值来源 |
| JoinMallList | VerificationRule | 参与核销商场集合 | |
| PlatformType | VerificationRule | 券平台类别 | |

### CouponLifeCycle（券生命周期表）/ 通知与任务表

- CouponLifeCycle：撤销核销写 ChangeType=CancelVerification，ShopID 定死为原核销方商户（即使撤销方是商场），CancelDesc/CancelTypeList 记录撤销原因。
- ChangeCouponFollowUpTask（核销后续流程补全任务）：核销成功后 Add，CouponIDList 批量，ChangeType=Use，IsPressIn/IsLock 驱动后台消费。
- CouponUseStateNotifyTask（状态变更通知任务）：撤销核销成功后按 CancelVerification（及撤销导致过期场景再补 Expire）落任务。

## §5 本域流程 / 组件 / 任务 / MQ 入口索引

| 类型 | 标识 | 代码入口 | 适用场景 |
|---|---|---|---|
| 后续流程任务 | ChangeCouponFollowUpTask（ChangeType=Use） | UseCouponService.SavenUseFollowUp() → ChangeCouponFollowUpTaskRepositoryAsync.Add() | 核销成功后异步补全（通知等） |
| 结算任务 | CouponInfoCompleteTask（SettlementStatus=1/2） | UseCouponService.SaveCouponInfoCompleteTask()；OperatingCouponService.SaveCouponInfoCompleteTask() | 核销/撤销核销后结算记录，撤销核销也记录核销商户 |
| 状态通知任务 | CouponUseStateNotifyTask（CancelVerification/Expire） | TaskService.SaveCouponUseStateNotityTask() | 撤销核销后对外通知；任务细节属后台任务域 |
| 过期任务 | 券过期推送 | TaskService.SaveExpiredCouponTask(cviOK_Expire_List) | 撤销核销回退为 Expire 的券进过期推送 |
| MQ 通知 DTO | UseNotifyInfo / UseCancelNotifyInfo | source/Mc.CardVoucher.Shared/Mc.CardVoucher.ContractModel/DTO/Taskz/Coupon/ | 核销/撤销核销消息实体（含多币种定制字段 PayRMBAmount/PayHKDAmount） |
| 统计 | 核销统计 | StatisticsService.VerifyStatistics_CancelCount()；TotalVerifyStatistics(V2)/DailyVerifyStatistics(V2) 仓储 | 撤销核销按原核销时间/核销方冲减统计 |
| 查询切换 | ES/Mongo | CouponDbSwitchService.GetMPVerificationPageList() | MP 核销列表大数据量查询切换（appsettings OpenEs） |

## §6 核心业务规则与隐性约束

- 【隐性依赖】**AI 易错点** 核销/撤销核销/核销检查的数量上限不是写死的：核销检查返回量由 `CheckVCode_API_MAXData` 控制、撤销核销批量上限由 `BatchAPIMaxCount` 控制（couponmc HostWeb appsettings.json，当前均为 200；曾从 50 调整为 200，test/product 配置同步改）。改批量逻辑或压测前必须先看配置，勿在代码里另写常量。OperatingV1Controller.CancelVerifiCheck() 与 CancelVerifi() 超限返回 APIClientCode.DataOverflow。
- 【隐式语义】**AI 易错点** 撤销核销联动结算任务：OperatingCouponService.CancelVerifi() 每撤销一张券就 SaveCouponInfoCompleteTask()，SettlementStatus=2，且 OperatorShopID/OperatorMallID 取自券实体（即记录的是**原核销商户**，不是撤销操作人商户）。改撤销核销逻辑时漏掉或改错这个字段会导致下游结算冲减错商户。
- 【隐式语义】**AI 易错点** 多币种定制（BanDaoHotel 邦泰酒店）：UseCouponParam 带 PayWay/PayCurrency/OrderAmount 且均>0 时，核销会克隆 CouponAffiliateV2 记录写入 Remark1-4（支付方式/币种/人民币额/港币额），人民币↔港币按 appsettings `RMBTOHKDRate`(1.1)/`HKDToRMBRate`(0.9091) 互算保留2位，并推进券的 CAV2ID/CAV2IDHis。改核销主流程时若破坏该克隆链路，MP 端备注展示与 MQ UseNotifyInfo.PayRMBAmount/PayHKDAmount 都会失真。
- 【禁止】核销不可绕过 `CardVoucherInfoRepositoryAsync.Use()` 的条件更新（State=Normal + ReceiveState=Receive + UseState=Normal + OverdueTime>Now）直接 Update UseState——该 FindOneAndUpdate 是并发防重复核销的唯一防线；撤销核销同理必须走 `UpdateUseState_API()` 的前置条件（UseState=Used）。重复核销返回 APIClientCode.Used（幂等语义：返回原核销信息）；重复撤销返回 StateNotUseException（DataIsNull 报文）。
- 【隐性依赖】撤销核销受商场配置三重限制（仅 IsAllowCouponConfig=true 时，MP 后台入口为 true、部分内部入口为 false）：IsAllowCancelRecord 开关、AllowRevokeHours 核销后可撤销时限（按 OperatorTime 起算）、AllowRevokeCount 撤销次数上限（CancelCount 比较，仅 >0 时生效）。改撤销核销时新校验要放在 CouponConfigCheck() 同一环节，且撤销成功后 CancelCount 由 UpdateCancelCount() 自增。
- 【隐式语义】「未使用」查询语义是 `UseState=Normal && OverdueTime > DateTime.Now`（GetUseStateFilter()），读取路径 HandleCouponList() 会把 Normal 但已过期的券动态改为 Expire——新写核销检查/列表时禁止只判 UseState，否则已过期券可被核销。同时注意撤销核销后券可能直接进 Expire（UpdateUseState_API 按当前时间与 OverdueTime 判定回退目标态）。
- 【隐性依赖】撤销核销方必须与核销方一致：UseStateCheck() 校验 operatorMallID == coupon.OperatorMallID，传了 ShopID(>0) 时还须等于 OperatorShopID；CouponLifeCycle.ShopID 定死为原核销方商户。跨商户撤销会被拒。
- 【消歧】「撤销核销（CancelVerifi）」vs「领取撤销/券作废（CancelByBusinessID/CancelByVCodes，UseState→GroupbuyCancel）」：前者只针对已核销券回退 Used→Normal/Expire；后者作废未使用券。两者共用 OperatingCouponService 但入口、校验、落表完全不同，禁止混用。
- 【消歧】ScanCodeState 属发券二维码/小票二维码域（SendCouponInfo/SmallTicketQrCodeInfo），不参与券明细核销校验；核销检查相关的是 UseState/ReceiveState/State 三元组。
- 【隐性依赖】**AI 易错点** 核销用户校验受 Apollo 配置 `Coupon_Use_CheckUser_Switch` 控制：关闭时不再调用户中心（GetUsersByUseCoupons() 直接按券拼用户字典）。本地联调核销失败排查时先确认该开关与用户中心连通性。

## §7 常见易忽略条件与验证路径

- 改核销/撤销核销逻辑后（test 环境 couponmc）：核销一张未使用券，然后查结算任务是否成对出现：
  `db.CouponInfoCompleteTask.find({CouponID: <券ID>}).sort({CreateTime:-1}) -- 核销后 SettlementStatus=1 一条；撤销核销后 SettlementStatus=2 一条且 OperatorShopID 为原核销商户`
- API 验证（couponmc，替换 host 与有效 token）：核销
  `curl -s -X POST http://<couponmc-host>/Coupon/Operating/v1/Use/ -H 'Content-Type: application/json' -d '{"MallID":1,"MallName":"x","ChangeChannel":2,"ChangePlatform":1,"OperatorID":1,"OperatorName":"t","UseInfoList":[{"VCode":"<券码>"}],"IsAllSuccess":true}'`
  撤销核销
  `curl -s -X POST http://<couponmc-host>/Coupon/Operating/v1/CancelVerifi/ -H 'Content-Type: application/json' -d '{"CouponInfoList":[{"MallID":1,"VCode":"<券码>"}],"ChangeChannel":2,"ChangePlatform":1,"ChangePeopleID":1,"ChangePeople":"t","IsAllowCouponConfig":true}'`
- 券明细状态验证：`db.CardVoucherInfo.find({VCode:"<券码>"},{UseState:1,OperatorTime:1,CancelCount:1,OperatorShopID:1}) -- 核销后 UseState=1；撤销后 UseState=3（或已过期时=2），CancelCount+1`
- 生命周期验证：`db.CouponLifeCycle.find({CardVoucherInfoID:<券ID>}) -- 撤销核销后新增 ChangeType=CancelVerification 记录`
- 注意：本地可运行（用户确认），验证依赖 test 环境配置（Apollo FAT、Mongo/Redis test 连接串见 couponmc appsettings.json）；撤销核销需先核销且在 AllowRevokeHours 时限内（超时报 GtAllowRevokeHours）。以上 curl/SQL 为模板，标「待运行验证确认」。

## §8 关联文档

- `docs/COUPON_INFO_KNOWLEDGE_BASE.md`（券明细域）：核销/撤销核销变更 CardVoucherInfo 状态，V2 存储机制与分表归该域。【裁定】券明细读写已全部走 V2 表，V1 废弃，改核销代码无需 V1/V2 双写兼容（2026-09-15 用户确认）。
- `docs/COUPON_TEMPLATE_KNOWLEDGE_BASE.md`（券模板域）：核销校验读取 CouponAffiliateV2（使用条件/时段/参与渠道）与 VerificationRule（JoinShopList 参与商户）。
- `docs/COUPON_SEND_KNOWLEDGE_BASE.md`（发券域）：发放的券（含二维码扫码领取 ScanCodeState）进入核销流程；作废/冻结等相邻操作见 OperatingV1Controller 其他接口。
- 遗留：Mc.CardVoucher.Service（旧内部API）与 *.HostWins 已废弃，不作活跃入口。

## §9 覆盖度与待补充项

- 代码推断覆盖：核销/撤销核销/核销检查主链（API→Service→Repository→任务落库）已完整纵向追踪；口令核销、核销回滚、邦泰多币种、撤销核销配置三重限制均有代码证据。CouponSettlement 下游消费任务（谁执行 CouponInfoCompleteTask）、CouponUseStateNotifyTask 的 Hangfire/MQ 执行细节、UseNotifyInfo/UseCancelNotifyInfo 的具体投递 topic 未展开（属后台任务域/待补充）。
- 领域语言统一：主称谓「核销/撤销核销/核销检查/couponmc」已确认（用户补充）；CancelVerifi（撤销核销）与 CouponGetCancel（券作废）已消歧。
- 用户/资料补充：Q&A 确认 3 条（V2 单表裁定、数量上限 200 配置驱动、本地可运行验证靠 test）。
- Git 弱信号处置：上限 50→200（确认，appsettings 证据）；撤销核销结算任务记录核销商户（确认，OperatingCouponService.SaveCouponInfoCompleteTask()）；多币种汇率（确认，UseCouponService.ConvertRMBToHKD()/ConvertHKDToRMB()）；核销列表默认时间近1年→近1月（确认，MPVerification/Index.js 前端默认值）；「核销页面跳转集团层券模板查看报错修复」未在代码中定位到具体逻辑（视图层历史修复，无独立可引用入口，丢弃不写规则）。
- 待补充：CheckVCode 完整返回模型（CheckRule 分支细节未逐条展开）；UseStateNotifyQuickTask 等 MP 侧任务执行链；结算任务被哪个后台服务消费（本仓未见消费方）；真实 test 环境回归步骤。

<!-- 该文档由 doc-init 生成于 2026-09-15；定位：AI 修改本业务域前的快速参考文档 -->
