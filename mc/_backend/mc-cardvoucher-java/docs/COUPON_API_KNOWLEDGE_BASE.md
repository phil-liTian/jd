# 优惠券 API 核心（coupon-api）领域知识库

> 适用任务：改、新建、评审或排查 coupon-api 域内任意功能（发券、核销、撤销、冻结/解冻、查询、第三方券码、转赠、日志、统计）时必读。

---

## §1 业务范围与边界

**本域职责**：mc-cardvoucher 项目内部核心服务接口，向其他业务模块（clientapp、mp 管理端、taskservice 等）提供优惠券全生命周期能力。

**包含**：
- 优惠券操作：发放、核销、撤销核销、领取撤销（作废）、退还、冻结/解冻
- 优惠券查询：券模板查询、第三方券码查询、转赠信息查询
- 三方核销码（ThirdPartyVCode）导入与绑定
- 转赠/捐赠（Donation）：创建转赠、领取转赠
- 操作日志（ElapsedTimeLog）
- 核销/发券统计（StatisticsService）
- 批量发券辅助（Staging）

**不包含**：
- 客户端 App 的 API 接入 → clientapp 域
- 后台管理平台功能 → mp 管理端域
- 定时任务执行（过期推送、状态通知等）→ taskservice/ts 域

**已废弃的旧入口**：
- `mc-cardvoucher-service-hostweb`：已废弃，coupon-api 是唯一存活的内部券服务接口
- `CatManager` 相关回调（`CallbackToCatManagerParam`、`WXCallbackToCatManagerParam`、`CatSendCouponRepository` 等）：历史遗留，勿在新代码中使用

---

## §2 核心状态机与枚举

### 2.1 券使用状态（UseCouponState）

```
mc-cardvoucher-enum/.../enums/Basic/UseCouponState.java
```

| code | 枚举名 | 说明 |
|------|--------|------|
| 0 | None | 占位，防序列化报错 |
| 1 | Used | 已使用（核销后） |
| 2 | Expire | 已过期 |
| 3 | Normal | 未使用（正常可用状态） |
| 4 | Donation | 转赠中 |
| 5 | GroupbuyCancel | 已作废（领取撤销） |
| 6 | Abandoned | 废弃（发券要求全部成功但部分失败时，已成功的券被废弃） |

**状态流转规则**（来自代码逻辑）：
- 撤销核销（CancelVerifi）要求当前状态必须是 `Used(1)`，否则拒绝
- 领取撤销（Cancel）不能操作 `Used(1)` 或 `Donation(4)` 状态的券
- `GroupbuyCancel(5)` 重复撤销时返回成功（幂等设计）
- `Abandoned(6)` 由 `SendCouponService.abandonedCoupon()` 写入，配合 `SendAbandonedTask` 任务表后续清理

### 2.2 券变更类型（CouponChangeType）

```
mc-cardvoucher-enum/.../enums/Basic/CouponChangeType.java
```

| code | 枚举名 | 触发场景 |
|------|--------|---------|
| 1 | Receive | 领取 |
| 2 | Use | 核销 |
| 3 | Expire | 过期 |
| 4 | CancelVerification | 撤销核销 |
| 5 | ReturnCoupon | 领取撤销（作废） |
| 6 | Freezed | 冻结 |
| 7 | Deleted | 逻辑删除（接口已废弃） |
| 8 | Donation | 转赠 |
| 9 | Restore | 解冻 |
| 10 | Merge | 用户账号合并 |

每次状态变更均向 `CouponLifeCycleRepository` 写入一条生命周期记录。

### 2.3 领取状态（ReceiveState）

```
mc-cardvoucher-enum/.../enums/Basic/ReceiveState.java
```

| code | 枚举名 | 说明 |
|------|--------|------|
| 1 | Receive | 已领取 |
| 2 | NotReceive | 未领取（待领取） |

发券时若 `AllSuccess=true`，强制设置为 `NotReceive`；后续由 `receiveCVI()` 批量更新。

### 2.4 冻结任务状态（GrantStatus）

```
mc-cardvoucher-enum/.../enums/Task/GrantStatus.java
```

| code | 枚举名 | 说明 |
|------|--------|------|
| 1 | FrozenIn | 冻结中 |
| 2 | Thawing | 解冻中 |
| 3 | Normal | 已解冻 |

### 2.5 发券历史状态（CatSendStatus）—— 已废弃

```
mc-cardvoucher-enum/.../enums/CatManager/CatSendStatus.java
```

此枚举属于已废弃的 CatManager 体系，新代码中禁止参考使用。

### 2.6 主操作流程图

```mermaid
stateDiagram-v2
    [*] --> Normal : 发券成功 (UseCouponState=3)
    Normal --> Used : 核销 (Use)
    Normal --> Expire : 到期 (Expire)
    Normal --> GroupbuyCancel : 领取撤销 (Cancel)
    Normal --> Donation : 创建转赠
    Normal --> Freezed_State : 冻结 (Freeze)
    Freezed_State --> Normal : 解冻 (Thaw)
    Used --> Normal : 撤销核销 (CancelVerifi，未过期)
    Used --> Expire : 撤销核销 (CancelVerifi，已过期)
    Donation --> Normal : 转赠失败/超时回收
    [*] --> Abandoned : 发券AllSuccess失败回滚
```

---

## §3 代码入口索引

### 3.1 Controller 层

| 类名 | 路由前缀 | 职责 |
|------|---------|------|
| `OperatingV1Controller` | `Coupon/Operating/v1/` | 发券、核销、撤销核销、领取撤销、冻结/解冻、转赠、第三方券码导入等主要操作 |
| `OperatingV2Controller` | `Coupon/Operating/v2` | 仅包含支持部分成功的冻结/解冻接口（V2 版） |
| `QueryController` | `Coupon/Query/v1` | 券模板查询、第三方券码查询、转赠信息查询 |

**OperatingV1Controller 完整接口清单**：

| HTTP 路径 | 方法 | 说明 | 可能的 Code |
|-----------|------|------|-------------|
| `POST Coupon/Operating/v1/Send` | `SendCouponService.sendCoupon()` | 发券 | 1,3,7,625,638,670,671,70001 |
| `POST Coupon/Operating/v1/Use` | `UseCouponService.useCoupon()` | 券核销 | 1,3,7,615,616,617,626,641,7002-7004 |
| `POST Coupon/Operating/v1/CheckVCode` | `CheckVCodeService.checkVCode()` | 校验 VCode | 1,3,7,616,617,626,642,7500-7503 |
| `POST Coupon/Operating/v1/Merge` | `OperatingCouponService.merge()` | 账号合并 | 1,3 |
| `POST Coupon/Operating/v1/PasswordUse` | `UseCouponService.passwordUse()` | 口令核销 | 1,2,3,7,615-617,626,633,634,641,7002,7004-7006 |
| `POST Coupon/Operating/v1/Delete` | `OperatingCouponService.delete()` | **已废弃**，逻辑删除 | 1,2,3 |
| `POST Coupon/Operating/v1/FreezeAndThaw` | `FreezeAndThawService.freezeAndThawAllSuccess()` | 冻结/解冻，要求全部成功 | 1,2,3,6,649 |
| `POST Coupon/Operating/v1/Receive/ByVCode` | `OperatingCouponService.receiveByVCode()` | **已废弃**，领取指定券 | - |
| `POST Coupon/Operating/v1/CancelVerifi` | `OperatingCouponService.cancelVerifi()` | 撤销核销（批量） | - |
| `POST Coupon/Operating/v1/CancelVerifiCheck` | `OperatingCouponService.cancelVerifiCheck()` | 撤销核销前 Check | - |
| `POST Coupon/Operating/v1/CancelByBusinessID` | `OperatingCouponService.cancelByBusinessID()` | 按 BusinessID 作废券 | - |
| `POST Coupon/Operating/v1/Cancel/ByVCodes` | `OperatingCouponService.cancelByVCodes()` | 按 VCode 集合批量作废 | - |
| `POST Coupon/Operating/v1/CheckCancelByBusinessID` | `OperatingCouponService.checkCancelByBusinessID()` | 检查是否可作废（单 BusinessID） | - |
| `POST Coupon/Operating/v1/CheckCancel/ByBusinessIDs` | `OperatingCouponService.checkCancelByBusinessIDs()` | 检查是否可作废（多 BusinessID） | - |
| `POST Coupon/Operating/v1/ThirdVCode/BatchAdd` | `ThirdPartyVCodeService.thirdVCodeBatchAdd()` | 批量导入第三方券码 | - |
| `POST Coupon/Operating/v1/Donation/Create` | `DonationService.createDonation()` | 创建转赠 | - |
| `POST Coupon/Operating/v1/Donation/Receive` | `DonationService.receiveDonation()` | 领取转赠 | - |

**OperatingV2Controller 接口**：

| HTTP 路径 | 方法 | 说明 | 可能的 Code |
|-----------|------|------|-------------|
| `POST Coupon/Operating/v2/FreezeAndThaw` | `FreezeAndThawService.freezeAndThaw()` | 冻结/解冻，支持部分成功 | 1,2,3,6,649,677 |

**QueryController 接口**：

| HTTP 路径 | 方法 | 说明 |
|-----------|------|------|
| `POST Coupon/Query/v1/GetRuleList/ByIDs` | `CardVoucherRuleService.getListByIDs()` | 按模板 ID 批量查模板 |
| `POST Coupon/Query/v1/GetRules` | `CardVoucherRuleService.getRules()` | 按条件查模板 |
| `POST Coupon/Query/v1/GetTPVCodeInfoList/ByVCodes` | `ThirdPartyVCodeService.getTPVCodeInfoList()` | 按第三方券码查券 ID |
| `POST Coupon/Query/v1/Donation/GetInfo/ByNo` | `DonationService.getDonationInfoByNo()` | 查转赠信息 |
| `POST Coupon/Query/v1/Rule/GetDistributionForGroupRule` | `CardVoucherRuleService.getDistributionForGroupRule()` | 查集团券在商场的分配信息 |

### 3.2 Service 层

| 类名 | 包路径 | 核心职责 |
|------|--------|---------|
| `SendCouponService` | `service.send` | 发券主流程：参数校验、库存扣减、领取限制、生成券实体、保存、任务写入 |
| `OperatingCouponService` | `service.operating` | 撤销核销、领取撤销（作废）、账号合并、逻辑删除 |
| `UseCouponService` | `service.operating` | 核销、口令核销 |
| `CheckVCodeService` | `service.operating` | VCode 校验 |
| `FreezeAndThawService` | `service.operating` | 冻结/解冻，V1 全部成功语义 vs V2 部分成功语义 |
| `DonationService` | `service.operating` | 转赠创建与领取，依赖 Redis 分布式锁防并发 |
| `ThirdPartyVCodeService` | `service.rule` | 第三方券码批量导入、查询 |
| `CardVoucherRuleService` | `service.rule` | 券模板查询 |
| `StatisticsService` | `service.statistics` | 核销/发券统计数据维护 |
| `LogService` | `service.log` | 耗时日志写入（ElapsedTimeLog） |
| `LifeCycleService` | `service.lifecycle` | 生命周期记录（CouponLifeCycle）辅助 |

### 3.3 Repository 层

**核心数据存储 Repository**（位于 `mc-coupon-api-repository/src/main/java/.../repository/`）：

| 类名 | 子包 | 说明 |
|------|------|------|
| `CardVoucherInfoRepository` | `record` | 券明细热表，主要 CRUD 操作入口 |
| `CardVoucherInfoHistoryRepository` | `record` | 券明细冷表（历史归档） |
| `CouponLifeCycleRepository` | `record` | 券操作生命周期记录 |
| `ThirdPartyVCodeRepository` | `rule` | 第三方券码管理 |
| `CardVoucherRuleRepository` | `rule` | 本系统券模板 |
| `PutInCouponManageRepository` | `putin` | 投放管理（库存、每日/每人领取限制） |
| `UserGetCouponRecordRepository` | `record` | 每人领取数量统计 |
| `EDGetCouponRecordRepository` | `record` | 每日领取数量统计 |
| `UserEDGetCouponRecordRepository` | `record` | 每人每日领取数量统计 |
| `CouponRuleRepository` | `couponcenter` | 券中心券模板（外部中心） |
| `CouponAffiliateRepository` | `couponcenter` | 券附属模板信息 |
| `CouponDonationInfoRepository` | `couponcenter` | 转赠信息 |
| `CouponConfigRepository` | `config` | 商场撤销核销配置 |
| `ElapsedTimeLogRepository` | `log` | 耗时日志 |
| `ShopConfigRepository` | `othersys` | 商户配置（来自 SP_Mall MongoDB） |
| `CouponExpireTaskRepository` | `taskr` | 券过期任务表 |
| `SendCouponFollowUpTaskRepository` | `taskr` | 发券后续补全任务表 |
| `ChangeCouponFollowUpTaskRepository` | `taskr` | 核销/作废后续补全任务表（含核销方节点快照 NodeType/NodeID/NodeName） |
| `SendAbandonedTaskRepository` | `taskr` | 废弃券清理任务表 |
| `CouponUseStateNotifyTaskRepository` | `taskr` | 状态变更通知任务表 |

---

## §4 主要数据表与字段（从代码推断）

### 4.1 CardVoucherInfo（券明细热表）

主集合，存储活跃券。Repository：`CardVoucherInfoRepository`。

| 字段名 | 类型 | 业务含义 |
|--------|------|---------|
| `_id` | Long | 券 ID，由 MongoDB Sequence 生成 |
| `VCode` | String | 券码（唯一标识，用于核销） |
| `MallID` | Long | 所属商场 ID |
| `UserID` | Long | 持券用户 ID |
| `CardVoucherRuleID` | Long | 关联本系统券模板 ID |
| `PutInCouponManageID` | Long | 关联投放 ID |
| `UseState` | Integer | 使用状态（参见 §2.1 UseCouponState） |
| `State` | Integer | 数据状态（State 枚举：Normal/Deleted/Freezed） |
| `ReceiveState` | Integer | 领取状态（参见 §2.3） |
| `TraceID` | String | 幂等 key，发券接口防重复发放 |
| `BussinessID` | String | 三级渠道 ID（用于按业务维度作废） |
| `OperatorMallID` | Long | 核销商场 ID |
| `OperatorShopID` | Long | 核销商户 ID |
| `OperatorTime` | DateTime | 核销时间 |
| `EnableTime` | DateTime | 券生效时间 |
| `OverdueTime` | DateTime | 券过期时间 |
| `CancelCount` | Integer | 撤销核销次数（配合 CouponConfig 限制） |
| `IsDonation` | Boolean | 是否允许转赠 |
| `IsThirdVCode` | Boolean | 是否使用第三方券码 |
| `GroupID` | Long | 集团 ID |
| `GroupRuleID` | Long | 集团券模板 ID |

### 4.2 CouponLifeCycle（券操作生命周期记录）

每次状态变更写入一条，Repository：`CouponLifeCycleRepository`。

| 字段名 | 说明 |
|--------|------|
| `CardVoucherInfoID` | 关联券 ID |
| `ChangeType` | 变更类型（参见 §2.2 CouponChangeType） |
| `ChangeTime` | 变更时间 |
| `ChangePeople` / `ChangePeopleID` | 操作人名称/ID |
| `ChangeChannel` / `ChangePlatform` | 变更渠道/平台 |
| `OperateNodeType` / `OperateNodeID` / `OperateNodeName` | 操作方节点（核销时由 `ChangeCouponFollowUpTask.NodeType/NodeID/NodeName` 快照写入） |
| `MallID` / `OperatMallID` | 所属商场/操作商场（已废弃） |

### 4.3 ThirdPartyVCode（第三方券码）

| 字段名 | 说明 |
|--------|------|
| `VCode` | 第三方券码原始值 |
| `CardVoucherInfoID` | 绑定的券 ID（发券后赋值） |
| `CardVoucherRuleID` | 关联券模板 |
| `MallID` | 商场 ID |
| `BatchNumber` | 导入批次号 |
| `UseState` | 使用状态（复用 UseCouponState） |
| `State` | 数据状态 |

### 4.4 CardVoucherInfoHistory（券明细冷表）

结构与 `CardVoucherInfo` 基本一致，存储历史归档数据。账号合并时同时操作热表和冷表。

---

## §5 多存储架构

coupon-api 使用 **5 个独立数据源**，配置类均在 `mc-coupon-api-service/.../service/config/` 目录：

| 数据源名 | 配置类 | 配置 key 前缀 | 用途 |
|---------|--------|--------------|------|
| coupon（主 MongoDB） | `CouponMongoConfig` | `spring.data.mongodb.coupon` | 券明细热表、生命周期记录、规则等主要数据，**@Primary**，默认读从库 |
| couponext（扩展 MongoDB） | `CouponExtMongoConfig` | `spring.data.mongodb.couponext` | 扩展券数据（如历史表），默认读从库 |
| spmall（商场 MongoDB） | `SpMallMongoConfig` | `spring.data.mongodb.spmall` | 商户配置（ShopConfig）等外部商场数据 |
| couponcenter（券中心 MongoDB） | `CouponCenterMongoConfig` | `spring.data.mongodb.couponcenter` | 券中心模板（CouponRule）、附属信息、转赠信息等 |
| Redis | `RedissonConfig` | - | 分布式锁（如 DonationService 防并发）、缓存 |
| ElasticSearch | `ElasticSearchConfig` | - | 券数据检索（具体场景待确认） |

**路由原则**：Repository 类通过继承不同的 BaseRepository（`CardVoucherBaseRepository`、`ExtCardVoucherBaseRepository`、`MallBaseRepository` 等）区分数据源，新增 Repository 时须选择正确的父类，否则会读写到错误的 MongoDB 实例。

---

## §6 隐性约束与 AI 易错点

### 约束 1：CatManager 相关代码已完全废弃，禁止在新功能中使用

**证据**：`catmanager` 子包下仍存在 `CatSendCouponRepository`、`CatOptCouponRepository`、`ReceiveOrderRepository` 等类，以及枚举 `CatSendStatus`，均为历史遗留。`mc-cardvoucher-service-hostweb` 模块也已废弃。

**规则**：新功能、新接口、新 Bug 修复中，一律不得引用 `CatManager`、`CatSendStatus`、`CallbackToCatManagerParam` 等历史类。

### 约束 2：V1 和 V2 冻结/解冻接口语义不同，不可混淆

**证据**：
- `OperatingV1Controller.freezeAndThaw()` 调用 `FreezeAndThawService.freezeAndThawAllSuccess()`，语义为"要么全部成功要么全部失败"
- `OperatingV2Controller.freezeAndThaw()` 调用 `FreezeAndThawService.freezeAndThaw()`，语义为"支持部分成功"，Code 范围多出 677

**规则**：调用方（clientapp、mp）需明确选择语义，不能将 V2 接口当 V1 的升级版无差别替换。

### 约束 3：软删除 Status=-1，不是 State 枚举中的 Deleted

**证据**：`ShopConfigRepository.getForPasswordUse()` 中有 `.and("Status").ne(-1)` 注释 `// 3 = Deleted`。

**规则**：ShopConfig（来自 SP_Mall MongoDB）使用 `Status=-1` 表示删除，与 coupon 主数据库中 `State` 枚举（使用独立 `State.Deleted` 枚举值）的删除表示方式不同。跨集合查询时注意区分，不能用同一套过滤条件。

### 约束 4：发券接口的 TraceID 是幂等 key，重复发券返回已发券记录而非报错

**证据**：`SendCouponService.repeatSendCheck()` — 若 `checkList`（按 mallID+userID+traceID 查到已发券）命中，直接将已有券追加到 `successList` 中返回，不新建券。

**规则**：调用发券接口时必须传入唯一的 `TraceID`；如果想重发同一用户同一批次，需使用新 TraceID。

### 约束 5：第三方券码（ThirdPartyVCode）在撤销核销/作废时需二次查找

**证据**：`OperatingCouponService.thirdCodeConduct()` 和 `OperatingCouponService.getListForCancel()` — 当按 VCode 查不到券时，会自动在 `ThirdPartyVCodeRepository` 中以第三方码换取 `CardVoucherInfoID`，再查主表。最终返回的 `VCode` 字段会被替换为第三方码格式（避免前缀 `9570X` 被业务误判）。

**规则**：操作接口若传入第三方券码，不能仅查主表；务必经过 `thirdCodeConduct()` / `getListForCancel()` 的二次兜底逻辑。

### 约束 6：AllSuccess 模式下发券失败需回滚已成功的券

**证据**：`SendCouponService.failBack()` — 若 `param.getAllSuccess()==true` 且存在 `failureList`，则调用 `abandonedCoupon()` 将已成功券的 `UseState` 改为 `Abandoned(6)`，同时恢复库存和领取统计，并写入 `SendAbandonedTask` 待清理。

**规则**：不能假设 AllSuccess 模式下"发了就是好的"，失败回滚后券明细仍存在于数据库（状态为 Abandoned），后续任务会清理。统计数据已提前恢复，不会造成超发。

### 约束 7：撤销核销须校验核销方身份（商场/商户 ID 必须一致）

**证据**：`OperatingCouponService.useStateCheck()` — `operatorMallID` 和 `operatorShopID` 与券上记录的核销方信息做比对，不一致返回 `UseShopError`。

**规则**：调用 `CancelVerifi` 接口时，传入的 `MallID`/`ShopID` 必须与当初核销时记录的一致，否则报错。

### 约束 8：冻结操作只能作用于 UseState=Normal(3) 或 Expire(2) 的券

**证据**：`FreezeAndThawService.freezeAndThawConduct()` 中 `ucsListForThaw` 只含 `Normal` 和 `Expire`，超出范围的券进入 `failList`，不阻塞其他券（V2）或导致全部失败（V1）。

### 约束 9：多 MongoDB 实例路由通过继承关系确定，不能随意切换父类

**证据**：`CardVoucherInfoRepository` 继承 `ExtCardVoucherBaseRepository`（路由到 coupon 主库），`ShopConfigRepository` 继承 `MallBaseRepository`（路由到 spmall 库）。

**规则**：新增 Repository 时，根据数据存放的 MongoDB 实例选择对应父类；不能为了方便直接注入 `MongoTemplate` 绕过约定路由。

### 约束 10：LogService 使用单例模式但通过 Spring 注入，勿手动 new

**证据**：`LogService` 中有 `private static LogService instance` 字段和 `private LogService()` 构造器，但类本身是 `@Service`，实际由 Spring 容器管理。

**规则**：调用 `LogService` 时通过 `@Autowired` 注入，不得调用静态方法或手动实例化。

---

## §7 验证路径

### 7.1 核销/作废操作验证（curl 模板）

```bash
# 检查是否可以做领取撤销操作
curl -X POST http://<host>/Coupon/Operating/v1/CheckCancelByBusinessID \
  -H "Content-Type: application/json" \
  -d '{"mallID": 12345, "bussinessID": "BUSI_001", "uid": 0}'

# 撤销核销前 Check
curl -X POST http://<host>/Coupon/Operating/v1/CancelVerifiCheck \
  -H "Content-Type: application/json" \
  -d '{
    "couponInfoList": [{"mallID": 12345, "vCode": "VCODE123"}],
    "changeChannel": 1,
    "changePlatform": 1,
    "changePeopleID": 999,
    "changePeople": "操作员"
  }'

# 券冻结（V2，支持部分成功）
curl -X POST http://<host>/Coupon/Operating/v2/FreezeAndThaw \
  -H "Content-Type: application/json" \
  -d '{
    "mallID": 12345,
    "bussinessID": "BUSI_001",
    "isFreeze": true,
    "changeChannel": 1,
    "changePlatform": 1,
    "changePeopleID": 999,
    "changePeople": "操作员",
    "isAllSuccess": false
  }'
```

### 7.2 数据库状态查询（MongoDB 查询模板）

```javascript
// 查指定 VCode 的券状态（coupon 主库）
db.CardVoucherInfo.find(
  { VCode: "VCODE123", MallID: 12345 },
  { UseState: 1, State: 1, ReceiveState: 1, OperatorTime: 1, CancelCount: 1 }
)

// 查券生命周期（操作历史）
db.CouponLifeCycle.find(
  { CardVoucherInfoID: NumberLong("77777777") },
  { ChangeType: 1, ChangeTime: 1, ChangePeople: 1 }
).sort({ ChangeTime: -1 })

// 查未绑定的第三方券码库存
db.ThirdPartyVCode.find(
  { MallID: 12345, CardVoucherRuleID: 888, CardVoucherInfoID: null, UseState: 3, State: 1 }
).count()
```

### 7.3 日志查询模板

```
# 查发券失败日志（以 TraceID 过滤）
grep "TraceID=<traceID>" <app_log> | grep -E "ERROR|sendCoupon|SaveCouponFail"

# 查第三方券码绑定异常
grep "第三方券码导入异常" <app_log>

# 查冻结/解冻操作记录
grep "FreezeAndThawService" <app_log> | grep "MallID=<mallID>"
```

---

## §8 关联域已知接口

| 调用方域 | 调用入口 | 说明 |
|---------|---------|------|
| clientapp 域 | `SendCouponService`、`UseCouponService`、查询 Service | 用户端发券、核销、查券 |
| mp 管理端域 | `QueryController`、`OperatingV1Controller` | 规则查询、发券管理、撤销操作 |
| taskservice/ts 域 | `OperatingCouponService`（间接，通过任务表） | 过期处理（读 `CouponExpireTask`）、状态通知（读 `CouponUseStateNotifyTask`） |

**多存储公共 Guide 候选**：本域使用 MySQL + MongoDB×4 + ES + Redis 共 6 个存储，若其他域（如 clientapp、mp）也有类似多存储路由模式，可提取为 `MULTI_STORAGE_GUIDE.md`。

---

## §9 热点文件（改动风险较高）

| 文件 | 位置 | 原因 |
|------|------|------|
| `LogService` | `service/log/LogService.java` | Git 提交热点，耗时日志逻辑频繁调整 |
| `CancelByBusinessIDParam` | DTO 参数类 | Git 提交热点，撤销操作是高频改动区，参数字段易变 |
| `OperatingCouponService` | `service/operating/OperatingCouponService.java` | 包含撤销核销全流程，逻辑最复杂，改动影响范围最广 |
| `SendCouponService` | `service/send/SendCouponService.java` | 发券主流程，涉及库存/限额/幂等多个关键点 |
