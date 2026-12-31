# 发券与投放渠道 领域知识库

> 覆盖：把券发到用户手上的全链路——后台发券（MPPutInCoupon）、营销发券（MPSend）、投放渠道配置（ChannelController/PutInChannel）、外部渠道对接（微信券/邦泰酒店/宜家/科传等）、TS 发送任务（Mc.CardVoucher.TS.MpSend）、couponmc 发券接口（Mc.Coupon.API SendCoupon）、C端发起领券（ClientApp SendCouponController）。
> 不覆盖：券模板配置（券模板域）、券明细存储与多存储机制（券明细域）、核销（核销域）、券码/PDF生成（backlog）。

## §0 目录索引

- §1 业务背景与核心概念（业务主链 / 用户录入形态 / 主称谓表 / 概念澄清 / 渠道与平台枚举 / 术语速查）
- §1.5 架构概览（mermaid）
- §2 核心流程/状态机（MPPutInState 状态机 + 状态迁移明细 + 阶段0-5 主流程 + 用户校验与去重 + 分组算法 + 券中心内部步骤 + FollowUp + SCIID 链 + 第三方类型分支）
- §2.5 物理路径速查（解决方案目录 + 关键文件）
- §3 代码入口索引（MP API/页面/Service/Repository、TS、券中心、C端、Shared）
- §4 表与字段入口索引（Rule/Info/RequestTask/InfoTRuleInfo/MsgTask/FollowUpTask/UseChannel/MallNews/PutInChannel + 只读引用）
- §5 流程/组件/任务/MQ入口索引
- §6 核心业务规则与隐性约束（21 条）
- §7 常见易忽略条件与验证路径（8 条）
- §8 关联文档
- §9 覆盖度与待补充项（弱信号处置 + 待补充清单）

## §1 业务背景与核心概念

### 业务主链

运营在 MP 后台创建「后台发券」任务：选券模板（可多张）→ 圈人（手工录入/文件导入/会员条件）→ 保存（校验库存与用户）→ 点投放入队 → TS 定时任务分解为小批次 → 逐批调券中心发券接口 → 券明细落库 → 任务终态后给用户发小消息。C端用户也可经扫码（SCIID）主动领券。营销发券（Marketing）与 BI 发券历史上是第三方借道后台发券通道的扩展（BI 站点 2023-02-16 下线后为遗留死链路）。

### 用户录入形态（Edit 页面）

- 手工逐行添加：UserID（仅正整数，maxlength=12）/ 手机号（国际格式，maxlength=25）/ 会员卡号（maxlength=20），三列可任填其一以上。
- 文件导入与手工添加互斥展示（全部删光后才允许重新上传，`Edit.getPeopleCount()`）。
- 同一行内三键组合判重（后端 `SaveMPPutInCoupon()` 与 TS 分解阶段多重去重，见 §2）。

### 主称谓表

| 业务概念 | 主称谓 | 实现别名 | 说明 |
|---------|--------|---------|------|
| 运营后台手动发券 | 后台发券 | MPPutInCoupon | 运营在 MP 后台圈选/导入用户，异步批量发券到用户账户 |
| 营销活动发券 | 营销发券 | MPSend、MpPutInCouponType.Marketing | 营销计划驱动的发券，历史上经 BI 推送圈人数据（BI 站点 2023-02 已下线） |
| 投放渠道 | 渠道 | Channel、PutInChannel | 券的投放渠道（PutInCouponManage.PutInChannelID 挂接）；另有核销渠道 UseChannel 由 ChannelController 管理 |
| 公司级券平台 | 券中心 | CouponCenter | Mc.Coupon.API 即券中台（couponmc.service），所有发券最终经其 `SendCoupon` 落库 |
| 券明细（用户券实例） | 券明细 | CardVoucherInfo | 发券产物，存储与查询机制归券明细域 |
| 券模板投放 | 投放 | PICM、PutInCouponManage | 券模板在渠道上的库存投放记录，控制库存/每人限领（EPMaxGet）/每日限领（EDMaxGet） |

**关键概念澄清**：
- 「后台发券」是运营动作（MpPutInCouponType.MP=2），BI=1、营销计划 Marketing=3 是第三方借后台发券通道的扩展类型（`MPPutinCouponType.cs`）。BI 分支代码 2023-11 已注释下线。
- 「渠道」在本域有两层：**投放渠道**（PutInChannel，券从哪个投放来，如微信卡券、宜家、科传）与**核销渠道**（UseChannel，券在哪核销）。ChannelController 管理的是核销渠道页面；投放渠道编辑在 `CardVoucherController.PostPutInChannelEdit()`。
- 外部渠道对接靠 **PlatformType**（券平台类别）与 **CouponChangeChannelV2**（领取变更渠道）区分，路由配置在各站点 `WebConfig.Site_MP_*`。

### 券平台类别 PlatformType（`Mc.CardVoucher.Enum.Basic.PlatformType`，与 Mc.CouponCenter.Enum 保持一致）

| code | 枚举 | 含义 |
|------|------|------|
| 0 | None | 占位 |
| 1 | Mallcoo | 商场券（原名猫酷券） |
| 3 | Weixin | 微信券（对应后台站点 WebConfig.Site_MP_WXCoupon） |
| 5 | WuShang | 武商券（Site_MP_CouponWuShang） |
| 6 | YunShanFu | 云闪付券（Site_MP_CouponYunShanFu） |
| 7 | Enjoyit | 昂捷券（Site_MP_CouponEnjoyit） |
| 8 | KeChuan | 科传券（Site_MP_CouponKeChuan） |
| 9 | Ikea | 宜家券 |

### 发券相关 CouponChangeChannelV2（`Mc.CardVoucher.Enum.Basic.CouponChangeChannelV2`，节选）

| code | 枚举 | 含义 |
|------|------|------|
| 14 | MPSendCoupon | 后台发券（后台发券链固定传此值） |
| 77 | 宜家券系统 | 宜家渠道发券 |

### 微信券状态 WXCouponState（`Mc.CardVoucher.Enum.Basic.WXCouponState`）

微信卡券同步回来的状态：NORMAL=1 正常 / CONSUMED=2 已核销 / EXPIRE=3 已过期 / GIFTING=4 转赠中 / GIFT_SUCC=5 转赠成功 / GIFT_TIMEOUT=6 转赠超时 / DELETE=7 已删除 / UNAVAILABLE=8 已失效。当前发券主链未直接消费该枚举（核销/状态同步域使用），作渠道状态对照参考。

### 邦泰（半岛）酒店渠道常量 BanDaoHotelConstant（`Mc.CardVoucher.Enum.Custom.BanDaoHotelConstant`）

定制项目的扩展字段名：PayWayName="PayWay"（支付方式）、PayCurrencyName="PayCurrency"（支付币种，配合 `PayCurrenType` 做人民币/港币汇率转换）、PayRMBName="PayRMB"、PayHKDName="PayHKD"。写入点在 `UseCouponService`（核销时组装 Remark）与 `UseStateNotifyQuickTask`（读取判断），发券侧不直接使用——跨域引用时注意这组 OriginalName 是硬编码字符串匹配。

### 术语速查（发券域黑话）

| 术语 | 含义 |
|------|------|
| 入队 | `JoinQueue()`：Ready→Queue，运营确认开始投放 |
| 分解/Disassemble | TS 把整任务切成 ≤20 张券/批的 `MPSendRequestTask` |
| 抢锁 | `FindOneAndUpdate` 原子翻转状态/IsLock，防并发重复执行 |
| 解禁 | `LiftBanUserTask()`：任务终态后把 MpSendUserMsgTask 从禁用改为可发送 |
| HFError | 推 Hangfire 失败标记，由 RetryFailTask 周期重推 |
| 三查 | 手机号/会员卡号/UserID 三路调用户中心 `GetUserBatch()` 校验用户 |
| 退库存/回滚库存 | 以负 StoreCount 增量调 `PutInCouponBatch` 还原投放库存 |
| 小消息 | 发券成功后经 MessageCenter2（couponmpsend 节点）发的用户通知 |
| 锁定（Lock 状态） | 保存校验失败/投放创建失败的任务状态，可修复后回 Ready，不是终态 |

## §1.5 架构概览

后台发券异步链（页面→API→任务表→TS 执行→券中心落库→小消息）：

```mermaid
sequenceDiagram
    participant MP as MP.WebSite<br/>MPPutInCouponController(API)
    participant Svc as MPPutInCouponService
    participant Rule as MPPutInCouponRule<br/>(Mongo)
    participant TD as TS.MpSend.HostWeb<br/>MpSendController
    participant Dis as MpSendDisassembleService
    participant RT as MPSendRequestTask<br/>(Mongo)
    participant HF as Hangfire(Staging)
    participant Exe as TS.HostWeb MPSendController<br/>+MPSendCouponService
    participant CC as Mc.Coupon.API<br/>SendCouponService
    participant Msg as MpSendMsgService

    MP->>Svc: JoinQueue() 状态 Ready→Queue
    TD->>Dis: DisassembleToHangire() 定时触发
    Dis->>Rule: FindAndUpdate() Queue→HaveInHand(原子抢占)
    Dis->>Dis: 分页校验用户(手机号/卡号/UserID 三查+多重去重)
    Dis->>RT: AddBatch() 入参/用户/投放 JSON 落任务表
    Dis->>HF: MpSendCommon.AddToHangfire() 批量推送
    HF->>Exe: 触发 SendCoupon(job)
    Exe->>RT: GetByLock() 抢锁(30s超时)
    Exe->>CC: CouponAPIClient.SendCoupon()
    CC->>CC: 限领校验→扣库存→生成券/券码→落 CardVoucherInfo+CouponAffiliateV2
    CC-->>Exe: 每张券成败(SendCouponModel)
    Exe->>Exe: 写 MPPutInInfoTRuleInfo 明细、失败退库存
    Exe->>Rule: UpdateSend() 累计 SuccessCount/FailCount→终态
    Exe->>Msg: 任务终态时 Add MpSendMsgGroupTask
    Msg->>Msg: 解禁 MpSendUserMsgTask→调 MessageCenter2 发小消息
```

## §2 核心流程/状态机

### MPPutInState（后台发券状态，`Mc.CardVoucher.Enum.SendCoupon.MPPutInState`）

| code | 枚举 | 含义 |
|------|------|------|
| 0 | None | 占位，防序列化报错 |
| 1 | Success | 全部成功（终态） |
| 2 | PartSuccess | 部分成功（终态） |
| 3 | AllFail | 全部失败（终态） |
| 4 | Queue | 排队中（运营点投放后） |
| 5 | Ready | 待投放（保存校验通过后） |
| 6 | HaveInHand | 投放中（TS 分解任务抢占后） |
| 7 | Lock | 锁定（投放创建失败/库存不足等，修复后可回 Ready） |
| 8 | ThirdMPFail | 处理失败（BI 导出数据失败） |
| 9 | ThirdMPLoading | 处理中（BI 处理中） |
| 10 | ThirdMPWaitLoad | 待处理（BI 待处理） |

状态机（以代码为准）：

```
保存校验通过(Ready) ←→ Lock(校验失败:无用户/投放异常/库存不足)
    │ JoinQueue(): 仅 Ready 可进
    ▼
Queue(排队中)
    │ MpSendDisassembleService.StartDisassemble()
    │ → MPPutInCouponRuleRepositoryAsync.FindAndUpdate() 原子抢占
    ▼
HaveInHand(投放中)
    │ 分解完成、逐批调券中心 SendCoupon
    │ 每批 MPPutInCouponRuleRepositoryAsync.UpdateSend() Inc 计数
    │ 终态判定: ExceptionCount+FailCount+SuccessCount >= SumSendCount
    ├──► Success(全部成功)   SuccessCount>0 且无失败
    ├──► PartSuccess(部分成功) SuccessCount>0 且 Fail/Exception>0
    └──► AllFail(全部失败)   SuccessCount==0（含无有效用户时分解阶段直接置 AllFail）
```

**要点**：
- 只有 `Ready` 与 `Lock` 状态允许编辑/删除用户（`MPPutInCouponService.JoinQueue()`、`DeleteMPPutInCouponInfoByID()` 中校验）。
- `UpdateSendState()`（MPPutInCouponRuleRepositoryAsync）在到达终态时同时写 `PutInTimeEnd=Now`。
- 终态任务不可再投放（`JoinQueue()` 拦截"已经投放完成"）。
- 每张券的成功判定含 `APIClientCode.CouponReceive`（已领取过视为成功，幂等重发不报错，见 `MPSendCouponService.HandCouponResult()`）。

状态迁移明细：

| from | to | 触发（代码证据） |
|------|----|----------------|
| （新建） | Lock | `MPPutInCouponService.AddMPPutInCouponRule()` 固定置 Lock |
| Lock/Ready | Ready | `UpdatePutInStateToSave()`：用户数>0 且所有 Normal 投放 StoreCount≥人数×EPMaxGet |
| Lock/Ready | Lock | `UpdatePutInStateToSave()` 校验不通过；`AddCouponPutInNew()`/`UpdateCouponPutInNew()` 调券中心失败时置 Lock |
| Ready | Queue | `JoinQueue()`（运营点"投放"） |
| Queue | HaveInHand | TS `MPPutInCouponRuleRepositoryAsync.FindAndUpdate()` FindOneAndUpdate 原子抢占 |
| HaveInHand | AllFail | `UpdatePutInStopInfo(AllFail)`：分解后无任何有效发券任务/用户 |
| HaveInHand | Success/PartSuccess/AllFail | `UpdateSendState()`：ExceptionCount+FailCount+SuccessCount ≥ SumSendCount 时按 `GetPutInState()` 判定 |
| （第三方） | ThirdMPWaitLoad | `UpdateMPPutInStateToWait()`（ThirdType=BI/Marketing 保存时） |

### 券中心单次发券内部步骤（`SendCouponService.SendCoupon()`，couponmc）

1. `SendCouponParamCheck()`：TraceID/UserID/PICMID 任一非法或 ChangeChannel/ChangePlatform=None → ParamError(.01)；SendType=Shop 时 SendShopID 必填；UserList.Count > sendMax（`WebConfig.SendCouponMaxCount`）→ DataOverflow；`GetListForSend()` 必须全部命中投放 ID。
2. `GetCVRListBySend()`：取 CardVoucherRule + 券中心 CouponRule 双模板。
3. `SendDataComparison()`：请求参数与库中实际数据（投放时间窗等）比对。
4. `BatchCheckSend()`：按 MallID+UserID+TraceID 预查本批已发放券，供 `RepeatSendCheck()` 命中后直接返回 `GetCouponReceiveModel()`（Code=CouponReceive，计成功不重发）。
5. 循环 UserList（`IsAllSuccess=true` 时首张失败即 break）：
   - `MaxGetInfiniteCheck()`：每日限领（EDMaxGet，`EDGetCouponRecordRepositoryAsync.UpdateGetCount()` 原子自增）、每人限领（EPMaxGet）、每人每日（`UserEDGetCouponRecordRepository`）三层校验；
   - `IsThirdVCode` 券先 `ThirdPartyVCodeRepositoryAsync.GetVCode()` 取码，失败/库存扣减失败 → `RestoreGetCount()` 三还原 + `RestoreThirdVCode()` 后报 StockNotEnough；
   - `PutInCouponManageRepositoryAsync.OperatingStoreOverCount(PICMID, MallID, GroupID, -1)` 原子扣库存；
   - `GetCouponEntity()` + `CreateIncIDAsync()` 生成券实体。
6. `SetVCodeBatch()`：批量生成猫酷券码；空券码 → `FailRestoreBase()`（三还原+库存+1）。
7. `CreateCoupon()`：`CouponBusiness.BuildUniqueId()` 算附属唯一 ID → `couponAffiliateV2RepAsync.GetByUniqueID()` 查重（批内 `affiliateV2Cache` 缓存）→ 新增时 `ConvertV1ToV2()` + 写 `CouponAffiliateV2`，`coupon.CAV2ID` 关联 → `cviRepAsync.Add(coupon)`；try-catch 捕获唯一索引冲突（并发重发兜底），`CheckSend` 反查命中则按 CouponReceive 处理。
8. 收尾：`FailBack()`（IsAllSuccess 要求下的整批退券）、`ReceiveCVI()`（未领取→已领取）、`AddCouponExpireTask()`（入 `CouponExpireTask` 待过期表）、`SavenSendFollowUp()`（落 `SendCouponFollowUpTask`）。
9. 返回：successList +（IsAllSuccess=false 时）failureList，逐张带 Code/CodeMsg/CVIID/VCode。

### 发券后续补全（TS 侧两段）

- 周期任务 `SendCouponService.SendCouponSyncHangfire()`：取 `SendCouponFollowUpTask`（500/批），同批均分两组并发推 Hangfire，等待两组完成后统一 `PressIn()` 标记成功任务；并发边界与 SDK 依据见 `docs/COUPON_TASK_KNOWLEDGE_BASE.md` §6.13。
- 执行任务 `SendCouponFollowUp()`：`GetByLock()` 抢锁 → `GetListByFollowUp()` 取本批券 → 发券统计+券生命周期（`CouponLifeCycle`）、领取通知（`SendCouponNoticeTask`）、券状态变更通知（`TaskService.SaveCouponUseStateNotityTask()` 含定制即时通知）、即将过期记录、**发放即过期兜底**（`CouponExpiredTask.CouponExpireFollowHandle()`，因过期服务不再处理此类券）、模板维度领取统计（`UserGetRuleStatistics`）→ `Finish()` 删除。

### 用户校验与去重（分解阶段，`MpSendDisassembleService.Disassemble()`）

按 100 用户/页分页处理 MPPutInCouponInfo，每页依次执行：

1. **页内初次去重**：三键 `(PhoneNumber, UserID, CardNumber)` 组合判重；重复项 `HandleRepeatData()` 标记 + `DataProcessing()` 写 MPPutInInfoTRuleInfo（Desc="重复用户"，IsEnable=false）+ `ResetStoreCount()` 回滚库存 + 计入 `UpdateFailCount()`。
2. **三路有效性校验**（`CheckPhoneNumber()` / `CheckCardNumber()` / `CheckUserID()` → 统一 `Check()`）：按有值字段分组调用户中心 `GetUserBatch()`（ParaType：1=UserID/2=手机号/3=会员卡号）；命中则回填完整用户信息（以详情 ID 为 Key 进 checkUserDic），未命中进 checkFailList（"用户不存在或已冻结"）；接口异常全页进 fail（"调用用户接口超时[Code:001]"/"接口繁忙请等待[Code:002]"）。失败项 `HandleFailData()` + `DataProcessing1()` 写明细 + 计入 `UpdateExceptionCount()`。
3. **校验后本地去重**：checkUserDic 内按 UserID 单键判重（同一用户手机号/卡号两路命中算重复），重复处理同 1。
4. **再次去重**：对剩余集合再按三键判重。
5. **跨页汇总去重**：所有页结果合并后再按三键全局判重。

注意：多轮去重的**判重键不一致**（三键组合 vs UserID 单键），保证"一个用户在一个任务里只发一次"，但同一手机号对应多 UserID 时以先通过校验者为准。

### 发券分组算法（分解阶段）

- 每张待发券生成独立 `TraceID`（`Mc.Util.GUDIHelper.GetBy16()`），与用户/投放组成 `TupleUserItem` 快照。
- `everyUserCouponCount = Σ(各投放 EPMaxGet)`：
  - **≤ 20（SendPageSize）**：按用户分组——`userNumber = 20 / everyUserCouponCount`（向下取整），每 userNumber 个用户拼一次发券调用（一次调用内含每人全组券）；
  - **> 20**：按数量分组——跨用户累加，每满 20 张切一次发券调用（同一用户的券可能跨调用）。
- 每次 `SendCouponParam` 固定：`ChangeChannel=MPSendCoupon(14)`、`ChangePlatform=Web`、`SendType=Mall`、`ReceiveState=Receive`、`IsAllSuccess=false`（允许部分成功）。

### 主流程分阶段

**阶段0 保存（`MPPutInCouponController.SaveMPPutInCoupon()`，MP 后台）**

1. 参数校验：投放列表非空；每人限领 EPMaxGet≤100（"每人领取量超出限制[100]"）；编辑时任务须为 Ready/Lock；上传累计用户数≤10000（DataOverflow，仅 None/MP 类型）；同任务券模板不重复（对 PutInInfoList 内 CVRID 及已有投放查重）。
2. 用户三键去重：`InfoList` 按 `(PhoneNumber, UserID, MenberCard)` 判重后与库中 `MPPutInCouponInfo` 比对（UserID/手机号/卡号任一命中即跳过），新增去重后行。
3. 新增任务：`AddMPPutInCouponRule()` 固定 PutInState=Lock；详情行 IsSend=false/IsSuccess=false/IsEnable=null。
4. 建投放：`AddCouponPutInNew()` → 券中心 `PutInCouponBatch`（**PutInChannelID=9 硬编码**、ThirdPartyID=mppicrID、ThirdPartyItemID=Guid、StoreCount=人数×EPMaxGet、EPMaxGet=EDMaxGet 且每日不限）；失败 → 任务置 Lock。
5. 多张券（PutInInfoList.Count>1）时按 Rank 复制用户行（首张 Rank=1，后续 `_rank++`），每张券对应一组 MPPutInCouponInfo。
6. 修改回滚：券投放更新失败（isReset）时按"新增用户数"重算库存并 `DelAddUser()` 删除本次新增用户。
7. 收尾：`Thread.Sleep(1000)`（主从延迟规避，见 §6）→ `UpdatePutInStateToSave()` 置 Ready/Lock。

**阶段1 提交投放（`JoinQueue()`）**：Ready→Queue，等 TS 定时任务接管。

**阶段2 任务分解（`MpSendDisassembleService.Disassemble()`）**：抢占 Queue→HaveInHand → 分页(100/页)校验用户（用户中心 `GetUserBatch` 三查：UserID ParaType=1 / 手机号 ParaType=2 / 会员卡号 ParaType=3）→ 去重/无效用户写 `MPPutInInfoTRuleInfo` 并回滚库存、计入 FailCount/ExceptionCount → 按「每批20张券」切组，生成 `MPSendRequestTask`（含 CouponRequestJson/UserItemListJson/PICMListJson）→ 批量入 Mongo → 推 Hangfire（失败标 IsHFError 由 `MPSendRequestTaskRetryService.Retry()` 重推）。

**阶段3 发券执行（`MPSendCouponService.SendCoupon()`）**：`GetByLock()` 抢锁 → 调券中心 `SendCoupon` → 逐券写 `MPPutInInfoTRuleInfo` 成败明细 → 失败券调 `PutInCouponBatch` 退库存（StoreCount=-1 增量）→ `UpdateSend()` 累计并判终态 → 终态时入 `MpSendMsgGroupTask`。

**阶段4 券中心发券（`SendCouponService.SendCoupon()`，couponmc）**：参数校验（TraceID/UserID/PICMID 必填、数量≤SendCouponMaxCount）→ 模板/投放数据获取 → 限领校验（每日 EDMaxGet、每人 EPMaxGet、每人每日）→ 第三方券码获取（IsThirdVCode）→ 原子扣库存 `OperatingStoreOverCount(-1)` → 生成券实体+券码 → 落 `CardVoucherInfo` + `CouponAffiliateV2`（唯一附属信息，UniqueID 缓存去重）→ 失败逐项还原（限领统计/第三方券码/库存）→ `SendCouponFollowUpTask` 异步补全（生命周期、统计、通知、过期任务）。

**阶段5 小消息通知（`MpSendMsgService`）**：解禁任务 `LiftBanUserTask()`（每批2000）→ `SendUserMsgTask()`（每批1000、失败1分钟后重试、最多3次）→ 调 MessageCenter2（Module=cardvoucher, Event=couponmpsend），参数含 mallId/puttitle/sendtime/successcount。定时发送配置已去掉，任务实体 ID 自增。

### 第三方类型分支（MpPutInCouponType，`Mc.CardVoucher.Enum.SendCoupon.MPPutinCouponType`）

| code | 枚举 | 含义 |
|------|------|------|
| 0 | None | 非第三方 |
| 1 | BI | BI 筛选发券（BI 站点 2023-02-16 下线，代码已注释） |
| 2 | MP | 后台（运营手动） |
| 3 | Marketing | 营销计划发券（同依赖 BI 推送，已随 BI 下线失效） |

分支行为（`MPPutInCouponController.SaveMPPutInCoupon()`）：
- ThirdType 为 None/MP：走完整保存链（用户数上限 10000、状态 Ready 校验、库存联动、`UpdatePutInStateToSave()`）。
- ThirdType 为 BI/Marketing：用户数据由第三方后续导入，保存时只建投放、不更新用户行，状态走 `UpdateMPPutInStateToWait()`（ThirdMPWaitLoad）；`GetMPPutInForThird()` 已标 `[Obsolete]`。
- BI 拉取入口 `MpSendController.ImportForBI()`（`MpSendImportBIUserService.ImportBIMPPutInCouponUserInfo()`）保留但无数据源。

### MP API 营销发券控制器现状

`Areas/API/Controllers/MPSendCouponController.cs` 的 `SaveMPPutInCoupon()` 仅做入参非空与"修改项必须有 PICMID"的预校验，无落库实现——营销发券实际复用后台发券链路（MpPutInCouponType.Marketing），该控制器是历史遗留半成品，**不要在此扩展功能**。

### C端发起领券（SCIID 链）

`ClientApp SendCouponController.Send(id, type)`：`GetCardVoucherRuleBySCIIDAsync()`（type=1 猫管家发券信息；幂等：已领返回 CouponReceive → 页面"亲，这张券已经被领取过了哦"；SCIID 无效 → "数据不存在"）。渲染领券页后由前端调券中心接口完成领取（`ReceiveCVI` 状态翻转），不走 MPPutInCoupon 任务表。

## §2.5 物理路径速查

| 目录 | 内容 |
|------|------|
| `D:\work\git\Mallcoo.CardVoucher\source\Mc.CardVoucher.MP\` | 运营后台站点（Controllers、Service、Repository） |
| `D:\work\git\Mallcoo.CardVoucher\source\Mc.CardVoucher.TS\` | 任务执行站点（TS.HostWeb 主任务、TS.MpSend.HostWeb 后台发券专用） |
| `D:\work\git\Mallcoo.CardVoucher\source\Mc.Coupon.API\` | 券中心（couponmc.service）：HostWeb 控制器 + Service + Repository |
| `D:\work\git\Mallcoo.CardVoucher\source\Mc.CardVoucher.ClientApp\` | C端领券站点 |
| `D:\work\git\Mallcoo.CardVoucher\source\Mc.CardVoucher.Shared\` | 跨解决方案共享的 Entity/Enum/ContractModel |
| `D:\work\git\Mallcoo.CardVoucher\source\Mc.CardVoucher.Service\` | 遗留站点（SendCouponsController 已废弃，不作活跃入口） |

关键文件速查（发券主链）：

| 文件 | 作用 |
|------|------|
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Areas/API/Controllers/MPPutInCouponController.cs` | 后台发券 API（保存/入队/查询/删除/导出） |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/wwwroot/assets/scripts/MPPutInCoupon/Edit.js` | 录入页脚本（手机号过滤/手工行/提交拼参） |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/SendCoupon/MPPutInCouponService.cs` | 后台发券编排服务（MP 侧） |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Service/MpSend/MpSendDisassembleService.cs` | 任务分解（校验/去重/分组/推 Hangfire） |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Service/MpSend/MPSendCouponService.cs` | 单批发券执行（调券中心/写明细/退库存/终态） |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Service/MpSend/MpSendMsgService.cs` | 发券后小消息（解禁+发送） |
| `source/Mc.Coupon.API/Mc.Coupon.API.Service/Send/SendCouponService.cs` | 券中心发券核心（限领/扣库存/落库/还原/后续任务） |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Service/SendCouponService.cs` | 发券后续补全（FollowUp 执行） |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Task/MPSendRequestTask.cs` | 发券请求任务实体 |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/SendCoupon/MPPutInCouponRule.cs` | 后台发券任务实体（含 MPPutInInfo 内嵌类） |

## §3 代码入口索引

**MP 后台发券（API）** — `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Areas/API/Controllers/MPPutInCouponController.cs`
- `SaveMPPutInCoupon()` 保存任务；`JoinQueue()` 提交投放；`GetCouponCountByMPPICR()` 预估券量；`GetMPPutInCouponRulePageList()` / `GetByMPPutInCouponInfoPageList()` / `GetMPPutInCouponRule()` 查询；`DeleteMPPutInCouponInfoByID()` / `DeleteMPPutInCouponInfoAll()` / `DeleteCouponRulePutIn()` / `QuitMPPutInCoupon()` 删除；`Export()` 导出（UserExportTask 异步）。

**MP 页面控制器**
- `Controllers/MPSendCouponController.cs`：`Edit()` 后台发券编辑页（路由 `/MPSendCoupon/Edit`）。
- `Controllers/CardVoucherController.cs`：`PutInChannelEdit()` / `PostPutInChannelEdit()` / `PutInChannelDisable()` 投放渠道管理（权限 cv_PutInChannelEdit）。
- `Controllers/ChannelController.cs`：`UseChannelList()` / `UseChannelEdit()` / `PostUseChannelEdit()` 核销渠道管理（UseChannelService）。
- 前端脚本：`wwwroot/assets/scripts/MPPutInCoupon/Edit.js`（手工录入用户、手机号校验、提交）；视图 `Views/MPPutInCoupon/Edit.cshtml`、`Views/CardVoucher/PutInChannelEdit.cshtml`。

**MP Service/Repository**
- `MP.Service/SendCoupon/MPPutInCouponService.cs`：核心编排（AddCouponPutInNew/UpdateCouponPutInNew 调券中心建投放、UpdatePutInStateToSave 状态判定、JoinQueue、删除回滚库存）。
- `MP.Repository/SendCoupon/MPPutInCouponRuleRepository.cs`：Rule 表仓储。
- `MP.Repository/Basic/PutInChannelRepository.cs` + `MP.Service/Basic/PutInChannelService.cs`：投放渠道。
- `MP.Repository/Task/MPSendRequestTaskRepository.cs`：发券请求任务（MP 侧定义，TS 侧另有同名仓储承担执行）。
- `MP.Repository/Task/MallNewsMessageSendTaskRepositoryAsync.cs`：微信带参二维码小消息任务。
- `MP.Repository/Task/MakeCouponUserTaskRepository.cs`、`MP.Repository/Task/SendCouponNoticeTaskRepository.cs`：卡券用户补全/领取通知任务（当前 Coupon.API 发券主链中对应写入已注释，经 FollowUp 链路演进，见 §5）。

**契约与枚举（Shared）**
- `Mc.CardVoucher.ContractModel/DTO/Taskz/`：SendNotifyInfo 等发券通知 DTO（MPSend 命名空间，`MpSendDisassembleService` 使用的 TupleUserItem/SendCouponUserInfo 亦在此族）。
- `Mc.CardVoucher.Enum/SendCoupon/`：MPPutInState、MPPutinCouponType、MPSendCouponObject。
- `Mc.CardVoucher.Enum/Basic/`：WXCouponState、PlatformType、CouponChangeChannelV2。
- `Mc.CardVoucher.Enum/Custom/`：BanDaoHotelConstant、PayCurrenType（人民币/港币币种）。

**TS 发送任务**
- `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.MpSend.HostWeb/Controllers/MpSendController.cs`：`DisassembleToHangire()` 分解入口、`ImportForBI()` BI 用户导入、`RetryFailTask()` 推送失败重试。
- `TS.MpSend.HostWeb/Controllers/MpSendMsgController.cs`：`LiftBanUserTask()` / `SendUserMsgTask()` 小消息两段任务。
- `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.HostWeb/Controllers/MPSendController.cs`：`SendCoupon()` Hangfire 回调执行单批发券。
- `TS.Service/MpSend/`：`MpSendDisassembleService.cs`（分解）、`MPSendCouponService.cs`（执行）、`MpSendCommon.cs`（推 Hangfire）、`MpSendMsgService.cs`（小消息）、`MPSendRequestTaskRetryService.cs`（重推）、`MpSendImportBIUserService.cs`（BI 导入）。

**TS Repository（发券域相关）**
- `TS.Repository/MPSendCoupon/MPPutInCouponRuleRepository.cs`：任务抢占 `FindAndUpdate()`、计数累计 `UpdateSend()`、终态判定 `UpdateSendState()`/`GetPutInState()`、`RecordSumSendCount()`/`UpdateFailCount()`/`UpdateExceptionCount()`。
- `TS.Repository/MPSendCoupon/MPPutInCouponInfoRepository.cs` + `MPPutInInfoTRuleInfoRepository.cs`：用户名单与结果明细。
- `TS.Repository/TaskR/MPSendRequestTaskRepository.cs`：任务队列（GetByLock/Finish/Fail/PushToHFSuccess/PushToHFError/AddBatch/GetListByHFError）。
- `TS.Repository/TaskR/MpSendUserMsgTaskRepository.cs` + `MpSendMsgGroupTaskRepository.cs`：小消息两段任务。
- `TS.Repository/TaskR/SendCouponFollowUpTaskRepository.cs`：发券后续补全任务。
- `TS.Repository/TaskR/SendCouponNoticeTaskRepository.cs`、`MakeCouponUserTaskRepository`（经 MP.Repository/Task 提供同构定义）：通知/补全遗留任务表。

**券中心 Mc.Coupon.API（couponmc）**
- `HostWeb/Area/Coupon/Controllers/V1/OperatingV1Controller.cs`：`SendCoupon()` 发券（路由 `Coupon/Operating/v1/Send/`，上限 WebConfig.SendCouponMaxCount）、`PutInCouponBatch()` 投放批量（已标废弃，改券中心直接提供）、`ThirdVCodeBatchAdd()` 第三方券码导入。
- `V2/OperatingV2Controller.cs`：V2 券操作。
- `Service/Send/SendCouponService.cs`：发券核心实现（限领/扣库存/生成券/附属V2/失败还原/后续任务）。

**C端领券**
- `source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/Controllers/SendCouponController.cs`：`Send(id, type)` 按 SCIID（猫管家/发券信息）渲染领券页，已领过提示"已经被领取过了哦"。

## §4 表与字段入口索引

### MPPutInCouponRule（后台发券模板表，`Entity/SendCoupon/MPPutInCouponRule.cs`，Mongo，IAutoIncr<long>）
| 字段 | 含义 |
|------|------|
| ID (MPPICRID) | 任务主键，任务对外标识即此 ID |
| MallID / Title / Desc | 商场 / 标题 / 备注 |
| PutInObject | 投放对象（MPSendCouponObject：会员卡级别1/消费金额2/积分3/自定义4） |
| CardTypeIDList / Sex / isAllAge / AgeBeng~AgeEnd | 按会员对象圈人时的筛选参数 |
| IsRightAway / RightAwayTime | 是否立刻发送 / 定时时间 |
| PICMList | 投放信息集合（MPPutInInfo：PutInCouponManageID/CardVoucherID/CouponName/CouponRuleNo/State） |
| PutInState | 状态机（§2） |
| PutInTimeBegin / PutInTimeEnd | 投放开始/结束时间（终态时 PutInTimeEnd=Now） |
| SumSendCount / SuccessCount / FailCount / ExceptionCount | 总量/成功/失败/异常（去重无效）计数，终态判定=三者之和≥总量 |
| ThirdCode / ThirdType | 第三方关联 Code / 渠道分类（MpPutInCouponType：BI=1/MP=2/Marketing=3） |
| CreateID/Name/Time、UpdateID/Name/Time | 审计 |

### MPPutInCouponInfo（后台发券详情表，`Entity/SendCoupon/MPPutInCouponInfo.cs`，Mongo，IEntity<string>）
| 字段 | 含义 |
|------|------|
| ID | ObjectId |
| MallID / MPPutInCouponRuleID | 归属 |
| UserID / PhoneNumber / CardNumber / NickName | 用户三要素（可仅填其一，TS 阶段三查补全） |
| IsEnable | 校验失败（重复/无效）置 false，不再发送 |
| IsSend / IsSuccess | 是否已发送 / 是否成功 |
| Desc | 异常描述（重复用户、无效用户） |
| CardVoucherInfoID / CardVoucherRuleID | 发放后回填的券 ID / 模板 ID |
| Rank | 多券时分组排序（首组 Rank=1，逐券递增） |

使用要点：
- Mongo 字段名是 `MPPICRID`（`BsonElement(MPPutInCouponRule.MPPICRID)`），与 `MPPutInInfoTRuleInfo`/`MPSendRequestTask` 一致——直接查库时用 MPPICRID 而非属性名。
- 多张券时用户行按 Rank 复制多份，统计"任务用户数"须按 UserID 去重（`CountUser()` 即如此），不能直接 Count 文档。
- `GetByMPPutInCouponInfoPageList()` 后台分页查询按 Rank 顺序，删除单用户 `Delete()` 以 UserID/手机号/卡号三元定位。

### MPSendRequestTask（发券请求任务表，`Entity/Task/MPSendRequestTask.cs`，Mongo，IEntity<string>，执行完删除）
| 字段 | 含义 |
|------|------|
| ID | ObjectId，Hangfire job 的 Data |
| MallID / MPPutInCouponRuleID | 归属 |
| CouponRequestJson / CouponResponseJson | 发券接口入参/回参 JSON（回参含异常堆栈） |
| UserItemListJson / PICMListJson | 用户/投放快照 JSON |
| IsSuccess / IsLock / LockTime | 成功标记 / 执行锁（锁超 30s 可被重抢）/ 锁定时间 |
| IsHFError / PushHFCount | 推 Hangfire 失败标记 / 推送次数（Retry 服务据此重推） |
| CreateTime | 创建时间 |

使用要点：
- 查库排障口诀：`IsLock=true 且 LockTime 超过 30 秒` 的行是"执行中挂死"的批次，可人工评估解锁重推；`IsHFError=true` 的行等 `RetryFailTask` 自动重推（每轮取前 300 条）。
- 一行 = 一次券中心发券调用（≤20 张券），不是一行一个用户。
- `CouponResponseJson` 在 `Fail()` 时会写异常堆栈字符串——排查"调用发券接口失败"优先看该字段。

### MPPutInInfoTRuleInfo（发券结果明细表，`Entity/SendCoupon/MPPutInInfoTRuleInfo.cs`，Mongo，IAutoIncr<long>）
逐张券的发放结果：MallID/MPPutInCouponRuleID/UserID/PhoneNumber/CardNumber/NickName/CardVoucherInfoID/CouponRuleNo/CouponName/CardVoucherRuleID/IsEnable/IsSend/IsSuccess/Desc（"成功"/"重复用户"/"用户不存在"/"返回失败+CodeMsg"）/CreateTime。导出发券详情（`MPPutInCouponController.Export()`）即查此表。

### MpSendUserMsgTask / MpSendMsgGroupTask（小消息任务表，`Entity/Task/`）
- MpSendUserMsgTask：MallID/MPPutInCouponRuleID/UserID/Mobile/SuccessCount/TaskStatus/Count(执行次数)/Desc/ExecTime(下次执行时间)。发券成功即逐条写入但处于"禁用"，等任务终态后解禁。
- MpSendMsgGroupTask：任务级聚合，终态时写入一条驱动解禁（字段含 MPPutInCouponRuleID、执行次数上限 3、每批解禁 2000）。

### SendCouponFollowUpTask（发券后续补全任务表，`Entity/Task/SendCouponFollowUpTask.cs`）
| 字段 | 含义 |
|------|------|
| ID | 主键（Hangfire job Data） |
| ChangeChannel / ChangePlatform / ChangePeople / ChangePeopleID | 发券渠道/平台/操作人快照（来自 SendCouponParam） |
| CouponIDList | 本批成功券 ID 集合，执行时 `GetListByFollowUp()` 批量取回 |

执行内容（`TS.Service/SendCouponService.SendCouponFollowUp()`）：发券统计+券生命周期（CouponLifeCycle）、领取通知任务（SendCouponNoticeTask）、券状态变更通知任务（含定制即时通知）、即将过期时间记录、发放即过期兜底处理（`CouponExpiredTask.CouponExpireFollowHandle()`）、用户领取券数量统计（UserGetRuleStatistics）。

### UseChannel（核销渠道表，`Entity/`，ChannelController 管理）
投放渠道的姊妹概念：券在哪些渠道可核销。页面 `ChannelController.UseChannelEdit()` / `PostUseChannelEdit()` 编辑（权限 cv_PutInChannelEdit），分页 `UseChannelService.GetPage()`。发券链不直接消费，核销域主用。

### MallNewsMessageSendTask（微信带参二维码消息任务表，`Entity/Task/MallNewsMessageSendTask.cs`）
字段：ID/MallID/QrID(带参二维码唯一ID，必传)/UserID/OpenID/MiniProgrameAppId/MiniProgramePagePath/Title/PicUrl/IsProcess/ExecuteCount/Request/Response。服务"扫码关注后发券+小消息"场景（`MallNewsMessageSendTaskRepositoryAsync`），与 §2 阶段6 的 MpSendUserMsgTask（MessageCenter2 渠道）是两条不同的小消息链路，排查"发券后没收到消息"先确认走的是哪条。

### PutInChannel（投放渠道表，`Entity/Basic/PutInChannel.cs`，Mongo，IAutoIncr<long>）
ID(PICID)/ChannelNo/Name/ChannelEnumValue(CouponChangeChannelV2)/ChannelType/MallIDList(ChannelType==Custom 时有效)/Desc/State/审计。

使用要点：
- 渠道编辑入口 `CardVoucherController.PostPutInChannelEdit()`：名称查重（`IsNameExists()`，"渠道名称重复"）、Custom 类型才写 MallIDList；停用走 `PutInChannelDisable()`。
- 发券侧不直接读 PutInChannel 表——后台发券投放固定 `PutInChannelID=9`（`AddCouponPutInNew()` 硬编码），渠道语义主要体现在券中心 PutInCouponManage 与变更记录 CouponChangeChannelV2 上。
- 同名仓储在多个解决方案重复定义（MP.Repository、TS.Repository、Coupon.API.Repository、ControlSystem.Repository 各有一份 PutInChannelRepositoryAsync），改字段须全仓同步。

### 相关只读引用
- PutInCouponManage（券模板投放，券模板域）：发券时 `GetPutListByIDsAsync` 取 EPMaxGet/StoreCount/State；`OperatingStoreOverCount` 原子扣/退库存。发券视角关键字段：EPMaxGet（每人限领）/ EDMaxGet（每日限领）/ IsEPMaxGetInfinite / IsEDMaxGetInfinite（无限开关，后台发券建投放固定 IsEDMaxGetInfinite=true）/ StoreCount（库存）/ State（仅 Normal 参与发券）/ Type（投放类型，回滚时透传）。
- CardVoucherInfo（券明细，券明细域）：发券产物。发链写入的相关字段：TraceID（幂等键）、CAV2ID（附属 V2 关联）、PutInCouponManageID、EnableTime/OverdueTime、VCode。
- CouponAffiliateV2（券中心附属信息）：发券时按 UniqueID 去重建档（`CouponBusiness.BuildUniqueId()`，批内 `affiliateV2Cache` 缓存）；**CouponAffiliate V1 表写入已移除（提交 a70552a8f），改发券代码不需要 V1/V2 双写兼容（来源：用户补充，2026-09-15 裁定）**。
- ThirdPartyVCode：第三方券码，发放时 GetVCode→BindCoupon，失败还原。

## §5 流程/组件/任务/MQ入口索引

| 入口 | 位置 | 触发方式 |
|------|------|---------|
| 后台发券分解任务 | `TS.MpSend/MpSendController.DisassembleToHangire()`（MPSend/v1/Disassemble/ToHangire） | Hangfire 周期 |
| BI 用户导入（遗留） | `TS.MpSend/MpSendController.ImportForBI()` | Hangfire 周期（BI 已下线，实际无数据） |
| 推送失败重试 | `TS.MpSend/MpSendController.RetryFailTask()` → `MPSendRequestTaskRetryService.Retry()`（取 IsHFError=true 前 300 条） | Hangfire 周期 |
| 单批发券执行 | `TS.HostWeb/MPSendController.SendCoupon()`（MPSend/v1/SendCoupon） → `MPSendCouponService.SendCoupon()` | Hangfire（MpSendCommon 推入，AppID=Hangfire_AppID_MPSendRequestTask） |
| 小消息解禁 | `TS.MpSend/MpSendMsgController.LiftBanUserTask()` | Hangfire 周期 |
| 小消息发送 | `TS.MpSend/MpSendMsgController.SendUserMsgTask()` | Hangfire 周期（失败 +1min 重试，最多 3 次） |
| 发券后续补全 | `SendCouponFollowUpTask` → `TS.Service/SendCouponService.SendCouponSyncHangfire()` 周期推 Hangfire → `SendCouponFollowUp()` 执行（生命周期/统计/通知/过期任务/即将过期记录/模板维度领取统计） | Hangfire 两段 |
| 消息推送 | MessageCenter2（Module=cardvoucher, Event=couponmpsend） | RPC |
| MQ 客户端 | `TS.Service/Core/MQClientTopic.cs`（RabbitMQ Topic exchange "CouponTopic"，Durable）——本域发券主链未直接使用，券状态通知等使用 | RabbitMQ |
| 用户三查 | `Mc.ClientUser.Service.Client.APIClient.GetUserBatch()`（ParaType：1=UserID/2=手机号/3=会员卡号） | RPC（分解阶段批量校验用户存在性，接口异常记"调用用户接口超时[Code:001]"/"接口繁忙请等待[Code:002]"） |
| 发券 RPC（券中心） | `Mc.Coupon.API.Client.V1.CouponAPIClient`：`SendCoupon()`、`PutInCouponBatch()`、`GetPutListByIDsAsync()`、`GetCouponRuleListAsync()`、`GetCardVoucherRuleBySCIIDAsync()`（C端） | RPC（TS.MpSend/MP/ClientApp 各站点 GlobalService 初始化） |
| Hangfire 配置键 | `ServiceConfig.Hangfire_AppID_MPSendRequestTask` / `Hangfire_Route_MPSendRequestTask`；`Hangfire_AppID_SendCouponFollowUpTask` 等 | 站点配置（cron/路由在部署配置，代码仅读键） |
| 领取通知任务 | `SendCouponNoticeTaskRepository`（TS） | FollowUp 链落任务，由通知域消费 |
| 卡券用户补全任务 | `MakeCouponUserTaskRepository`（MP/TS） | Coupon.API 主链中 `AddMakeCouponUserTask()` 调用已注释（改经 FollowUp），遗留任务表仍在 |
| 导出发券详情 | `UserExportTask`（ExportTaskType.MPPutInCouponList，限 Search_Minute 分钟内重复） | 异步任务 |
| RPC 初始化 | `TS.MpSend.HostWeb/GlobalService.Init()`：ClientUser、CouponAPI、MessageCenter2 三客户端（BI 客户端已注释下线） | 站点启动 |
| 发券查询入口 | `Mc.Coupon.API.HostWeb/Area/Coupon/Controllers/V1/QueryController.cs`（注入 SendCouponService） | 券中心查询面 |

## §6 核心业务规则与隐性约束

1. **手机号格式仅前端校验，后端不复查**：手工录入手机号允许国际格式（数字、短横线、加号、空格），由 `Edit.js` 的 `ValidatePhone()`（`obj.value.replace(/[^\d\-\+\s]/g,'')`）onkeyup/onblur 过滤，maxlength=25；后端 `SaveMPPutInCoupon()` 无对应格式校验，提交时空格被去掉（`replace(/\s/g,"")`）。**AI 易错点**：直接调 API 保存可绕过格式约束；且 UserId 框只允许正整数（`PositiveInteger()`，maxlength=12），测试造数须模拟前端过滤后的值。
2. **备注（Desc）传递链在 MP 侧多处断裂**：`MPPutInCouponRule.Desc` 由前端 `$("#txt_Desc")` 提交（限 20 字，`Edit.js` 提交前校验），但 TS 分解/执行链（`MpSendDisassembleService`、`MPSendCouponService`）不消费该字段；券上的备注是 `SendCoupon_UserInfo.RemarkNodeList`（经 CouponAffiliate 的 Remark 结构）。**AI 易错点**：历史上「后台发券备注是 undefind」三连修复说明曾把 Rule.Desc 与券备注混用——改备注相关功能时先分清是任务备注还是券备注，前者在 MP 保存链，后者在券中心 SendCoupon 链。
3. **异步任务链的幂等与防重发**：整条链靠四处锁/幂等兜底——(a) `MPPutInCouponRuleRepositoryAsync.FindAndUpdate()` 原子把 Queue→HaveInHand，防止分解任务并发重复处理；(b) `MPSendRequestTaskRepositoryAsync.GetByLock()`（IsLock=true 且 LockTime 超 30 秒可重抢）防 Hangfire 重复触发；(c) 券中心 `CreateCoupon()` try-catch 捕获唯一索引冲突，`CheckSend` 反查已发券返回 `CouponReceive`（视为成功）；(d) `RepeatSendCheck()` 以 MallID+UserID+TraceID 预查 `BatchCheckSend`。**AI 易错点**：`SendCouponParam.IsAllSuccess=true` 时遇首张失败即 break（要求全成功），但后台发券链传的是 `IsAllSuccess=false`（部分成功可继续）；TraceID 是幂等主键，改造分解逻辑时必须保证同一用户同一券 TraceID 稳定（当前为分解时 `GUDIHelper.GetBy16()` 生成一次并存 UserItemListJson，重试复用）。
4. **状态门禁只有 Ready/Lock 可编辑**：`JoinQueue()`、`DeleteMPPutInCouponInfoByID()`、`DeleteMPPutInCouponInfoAll()`、`DeleteCouponRulePutIn()`、`SaveMPPutInCoupon()` 全部校验 `PutInState` 必须是 Ready 或 Lock，Queue/HaveInHand/终态一律拒绝（"已经在投放中"）。修改状态相关代码时注意 `UpdatePutInStateToSave()` 判定 Ready 的条件是「用户数>0 且所有 Normal 投放 StoreCount≥人数×EPMaxGet」。
5. **失败必退库存（负增量协议）**：券中心退库存走 `PutInCouponBatch` 传 **StoreCount 为负数**的增量（`MpSendDisassembleService.ResetStoreCount()` 用 `0 - (EPMaxGet*人数)`，`MPSendCouponService.GetResetPutEntity()` 用 -1 逐张累减）；发券失败券中心内 `OperatingStoreOverCount(+1)` 回补。修改库存逻辑必须保持"负数=回滚"约定，且 AddCouponPutInNew 失败会把任务置 Lock。
6. **数量硬限制**：每人每券限领 EPMaxGet≤100（MP 保存校验）；上传用户数≤10000（超限报 DataOverflow）；券中心单次发券 ≤ `WebConfig.SendCouponMaxCount`（couponmc 配置）；TS 分组分页 100 用户/页、每组发券调用 20 张券/批；小消息解禁 2000/批、发送 1000/批。
7. **CouponReceive 视为成功**：后台发券把「已领取过」计为成功（`HandCouponResult()` 中 `Code == APIClientCode.CouponReceive` 分支），保证任务重跑不把幂等命中算失败。改统计口径时须同步 `UpdateSend()` 的计数终态判定。
8. **第三方渠道差异**：第三方券（IsThirdVCode）发放时须先 `ThirdPartyVCodeRepositoryAsync.GetVCode()` 取码并 `BindCoupon` 绑定，取码失败还原限领统计并报 StockNotEnough；`CouponChangeChannelV2` 必填（None 直接 ParamError），后台发券固定 MPSendCoupon=14、ChangePlatform=Web。平台差异（微信券/宜家9/科传8 等 PlatformType）只影响模板来源与后台跳转 URL（`SiteUtils.GetCouponDetailListToRuleUrl()`），发券主链不分支。
9. **主从延迟坑**：`SaveMPPutInCoupon()` 保存后有 `Thread.Sleep(1000)` 再 `UpdatePutInStateToSave()`——因券中心建投放走从库可能读不到新投放导致误判 Lock；`UpdatePutInStateToSave()` 内 `GetAsync(readPreference: Primary)` 强制主库。排查"保存后状态异常"类问题先想到这两处。
10. **TS.MpSend 的 MPPutInCouponService 是 MP 同名类的手工拷贝**（`UpdatePutInStateToSave()`，文件内注释"从 Mc.CardVoucher.MP.Service.MPPutInCouponService 中完整 copy 而来"）。**AI 易错点**：改 MP 侧该方法不会自动同步 TS 侧，两处需同步改。
11. **picmEpMaxGet 值 -1 的语义**：`UpdateCouponPutInNew()` 的 picmEpMaxGet 字典传 -1 表示"不修改每人领取量"（`DeleteMPPutInCouponInfoByID()` 删部分用户后回写库存时就传 -1 只调库存不动限领）。storeCount 计算式 `EpMaxGet * userCount - putManage.StoreCount` 为差值增量，0 则跳过不发请求。
12. **`GetResetPutEntity()` 存在字段错位**：`MPSendCouponService.GetResetPutEntity()` 中 `ThirdPartyItemID = mppicr.Title`、`ThirdPartyName = new Guid().ToString()`（且是空 Guid），与 `MpSendDisassembleService.ResetStoreCount()` 的正确顺序（ThirdPartyID=ID/ThirdPartyName=Title/ThirdPartyItemID=Guid）相反。仅影响投放审计字段不影响库存金额，但排查"退库存记录 Third 方信息错乱"时根源在此；重构退库存时应统一走一个构造函数。
13. **MPSendRequestTask 是滚动队列不是流水表**：`Finish()` 即 `DeleteOneAsync` 删除任务行；执行失败 `Fail()` 只解锁不删除。排查历史发券问题只能靠 `MPPutInInfoTRuleInfo`（结果明细）和 `CouponResponseJson`（执行中才可见），任务表里查不到已完成批次属正常。
14. **Hangfire 推送失败有独立重试通道**：`MpSendCommon.AddToHangfire()` 推送失败标 `IsHFError=true` 并 `PushHFCount+1`，由 `MpSendController.RetryFailTask()` 周期重推（`GetListByHFError()` 每次取 300 条）。**AI 易错点**：任务推送失败 ≠ 发券失败，重推前须确认该批未发过（代码注释明确记录过 MPPICRID 138151/138353/152947 因商场缺失不重试，防止重发或券已过期——人工裁定先例）。
15. **导出发券详情有防刷窗口**：`MPPutInCouponController.Export()` 以「查询条件 JSON + 用户」在 `WebConfig.Search_Minute` 分钟内重复提交直接拒绝（"X分钟内已下载过"），导出走 `UserExportTask` 异步任务（ExportTaskType.MPPutInCouponList）。
16. **JoinQueue 非即时执行**：`JoinQueue()` 只做 Ready→Queue 状态翻转并立即返回，无实时回调；实际执行节奏由 TS.MpSend 的 Hangfire 周期任务 `DisassembleToHangire()` 决定。前端提示"任务提交成功"≠已发券，用户问"怎么还没到账"时先查 Rule 状态与 `MPSendRequestTask` 残留。
17. **用户校验失败不阻断任务**：`Check()` 的 catch 与非 1 返回只把该批用户记为失败（"调用用户接口超时[Code:001]"等），不会中断整个分解任务，也不回滚整个任务——失败用户后续靠 `MPPutInCouponInfo.IsEnable=false` 排除。改用户中心接口超时配置时注意此处批量放大效应（每页 100 个用户同时判失败）。
18. **发券金额/审计快照全在 JSON 任务里**：`MPSendRequestTask.UserItemListJson/PICMListJson` 是发券时的用户与投放快照（含 EPMaxGet、券名券号），执行侧 `HandCouponResult()` 按快照回填明细——券模板事后改名/改库存不影响历史批次；排障"当时发的是什么"看任务 JSON 与 `MPPutInInfoTRuleInfo`，不要按当前模板配置推断。
19. **C端 SCIID 领券是另一条入口**：ClientApp `SendCouponController.Send()` 只渲染领券页（`GetCardVoucherRuleBySCIIDAsync()`，type=1 猫管家），幂等判断（已领 CouponReceive）由券中心完成；该链不走 MPPutInCoupon 任务表。**AI 易错点**：把 C端领券和后台发券的幂等键混为一谈——前者按发券信息（SCIID）判，后者按 TraceID 判。
20. **`UpdatePutInStateToSave()` 存在两份且已被拆用**：MP 侧 `MPPutInCouponService.UpdatePutInStateToSave()` 与 TS 侧拷贝 `Mc.CardVoucher.TS.Service.MpSend.MPPutInCouponService.UpdatePutInStateToSave()`（见 §6.10），且函数内 `GetAsync(readPreference: Primary)` 强制主库读——分析状态误判问题时别只看从库数据。
21. **只有 Normal 状态的投放参与发券**：分解、保存、删除、执行各阶段均按 `State == State.Normal` 过滤 PICMList（`MpSendDisassembleService.Disassemble()` 的 `normalPicmList`、`UpdatePutInStateToSave()` 的 `FindAll(x => x.State == State.Normal)`）。券模板侧停用投放后，未执行完的任务批次会因取不到投放而失败——改投放状态前先确认无 HaveInHand 任务。
22. **Hangfire 推送结果两分支幂等**：`MpSendCommon.AddToHangfire()` 对 `SendBatchAsync` 整体成功调 `PushToHFSuccess()`（仅更新 IsHFError=true 的行，PushHFCount+1），失败行调 `PushToHFError()`（IsHFError=true，PushHFCount+1）。推送结果为 null 视为全部失败。注意 Staging 批量推送是"整体结果+失败清单"语义，不是逐条确认。
23. **失败重试的推送与执行是两个独立通道**：`MPSendRequestTaskRetryService.Retry()` 只负责把 IsHFError 的任务重新推 Hangfire（不执行发券）；真正执行仍由 Hangfire 回调 `MPSendController.SendCoupon()` 走 `GetByLock()`。排查"任务卡住"先分清是没推上去（IsHFError）还是推了没执行（IsLock 挂死）。

## §7 常见易忽略条件与验证路径

前置说明：本项目本地可运行，功能验证依赖 test 环境（来源：用户补充）。

1. **后台发券全链验证**（本地可运行，验证靠 test 环境——来源：用户补充）：test 环境造一条后台发券（手工录入 1 用户+1 券）→ JoinQueue → 手动/等待触发 `MpSendController.DisassembleToHangire()` → 查 Mongo：`MPPutInCouponRule.PutInState` 应走 Queue→HaveInHand→Success；`MPPutInCouponInfo` 该用户 IsSend/IsSuccess=true；`MPPutInInfoTRuleInfo` 应有一条 Desc="成功"；券中心 `CardVoucherInfo` 有对应券、`CouponAffiliateV2` 有附属记录；终态后 `MpSendMsgGroupTask`→`MpSendUserMsgTask`（可手动调 `MpSendMsgController.LiftBanUserTask()`/`SendUserMsgTask()` 验证 MessageCenter2 调用）。
2. **幂等/重发验证**：把一条已成功的 `MPSendRequestTask` 手工复制（同 CouponRequestJson，IsLock=false）再触发 `MPSendController.SendCoupon()`，预期券中心返回 CouponReceive、任务计 SuccessCount 而非新增券；同时验证 `GetByLock()` 30 秒锁超时行为（锁定未完成的任务，30 秒后可被再次抢到）。
3. **失败退库存验证**：造一个库存不足的投放（StoreCount < 人数×EPMaxGet）跑分解，预期用户被标记、`ResetStoreCount()` 以负增量调 PutInCouponBatch、Rule.ExceptionCount/FailCount 增加且终态为 PartSuccess/AllFail。
4. **状态门禁验证**：对 Queue 状态任务分别调 `SaveMPPutInCoupon()` / `DeleteMPPutInCouponInfoAll()`，预期均返回"已经在投放中，不能修改/删除"。
5. **C端领券页验证**：ClientApp `/SendCoupon/Send?id={SCIID}&type=1` 已领过返回 `APIClientCode.CouponReceive`（页面文案"亲，这张券已经被领取过了哦"）；id 不存在返回 ParamError（"数据不存在"）——可验证 SCIID 领券链与幂等文案。
6. **退库存字段错位复现**：构造一张失败券触发 `MPSendCouponService.GetResetPutEntity()`，查券中心 PutInCouponManage 变更记录，ThirdPartyItemID 会是任务 Title、ThirdPartyName 是空 Guid 字符串——确认 §6.12 所述错位后再决定是否顺手修复。
7. **每人限领/总量上限验证**：保存时传 EPMaxGet=101 → 返回"每人领取量超出限制[100]"；非第三方任务用户总数超 10000 → DataOverflow"上传失败，最多只可上传10000条数据！"。
8. **重复券模板验证**：同任务 PutInInfoList 内放两个相同 CVRID →"存在选择相同的券"。

## §8 关联文档

- `docs/COUPON_TEMPLATE_KNOWLEDGE_BASE.md`（券模板域）：发券读取券模板配置——衔接点 `CouponAPIClient.GetCouponRuleListAsync()`（按 CVRID+PutInID 取模板/投放）、`GetPutListByIDsAsync()`（取 EPMaxGet/StoreCount/State）；投放管理（PutInCouponManage/CouponRulePutInService）属其管理。
- `docs/COUPON_INFO_KNOWLEDGE_BASE.md`（券明细域）：发券产生的 `CardVoucherInfo` 落库与多存储机制归该域；V1 已废弃、全部走 V2（同 §4 裁定）。发券侧写入点：`SendCouponService.CreateCoupon()`（`cviRepAsync.Add(coupon)`，发券相关字段：TraceID/CAV2ID/PutInCouponManageID/EnableTime/OverdueTime/VCode）。
- `docs/COUPON_VERIFICATION_KNOWLEDGE_BASE.md`（核销域）：发放后的券进入核销流程（UseCoupon/CheckVCode/PasswordUse）；邦泰（半岛）酒店币种常量 `BanDaoHotelConstant` 的实际消费方在其核销 Remark 链。
- 遗留：`source/Mc.CardVoucher.Service/Mc.CardVoucher.Service.HostWeb/Controllers/SendCouponsController.cs`（旧内部发券 API）已废弃，不作活跃入口；`*.HostWins` 已废弃。

## §9 覆盖度与待补充项

**覆盖度**：后台发券纵向链（页面/API→Service→Rule/Info→TS 分解→MPSendRequestTask→Hangfire→券中心→明细→小消息）已全部代码走读；状态机、三张任务表字段、幂等/锁/库存回滚协议均有代码证据。

**Git 弱信号处置**：
- 采纳：「备注 undefind bug」→ §6.2 备注传递链；「国际手机号格式」→ §6.1；「宜家/科传渠道」→ §1 概念澄清（PlatformType/CouponChangeChannelV2）；「小消息去掉定时配置/ID自增」→ §2 阶段6；「couponmc 双写 V2」→ §4 裁定（V1 废弃）；「PutInChannelEdit 配置 bug」→ §3 入口（PostPutInChannelEdit 有渠道名称重复校验）。
- 丢弃：无（全部信号均找到代码证据）。CouponAffiliate 残留核实：`Mc.Coupon.API.Service/Send/SendCouponService.cs` 中 V1 附属仓储已注释，仅 `TS.Service/UseStateNotifyService/NotifyProvider/SendNotify.cs` 残留一处 V1 只读查询（`CouponAffiliateRepositoryAsync.GetForUseStateNotify()`），无写入残留，符合"写入已去掉"的裁定。

**待补充（未找到代码证据或未深入）**：
- Hangfire 各任务的 cron 配置（部署配置，代码内仅见 AppID/Route 读取，`TS.Service/Config/ServiceConfig.cs`）——待补充。
- `MpSendImportBIUserService.ImportBIMPPutInCouponUserInfo()` 的 BI 拉取细节（BI 站点已下线，未深入走读）——遗留链路，待补充。
- V2/OperatingV2Controller 发券 V2 接口与 V1 的路由差异细节——本轮仅确认存在，未逐接口走读——待补充。
- 旧 BI 分支（ThirdType=BI/Marketing）激活时的状态 ThirdMPWaitLoad/ThirdMPLoading/ThirdMPFail 流转的完整链路——BI 下线后为死链路，按需再补。
- 宜家（PlatformType.Ikea=9）/科传（KeChuan=8）券的外部对接协议细节：本仓只见站点跳转配置（`WebConfig.Site_MP_CouponKeChuan` 等 `Site_MP_*`）与 `SiteUtils.GetCouponDetailListToRuleUrl()` 的 case 分支，外部发券同步逻辑在其后台站点，不在本仓——待补充。
- `PayCurrenType` 枚举的人民币/港币汇率转换具体算法（消费方在核销域 `UseCouponService`）——待补充。
- `CouponChangeChannelV2` 全量渠道枚举值表（本域只核对 14/77 两个，完整表在 `Mc.CardVoucher.Enum.Basic.CouponChangeChannelV2.cs`，约 77+ 值）——按需展开。
- MPPutInCouponInfo 导入（Excel 上传）的服务端解析入口（前端 `a_file_upload` 相关，本轮未走读服务端）——待补充。
