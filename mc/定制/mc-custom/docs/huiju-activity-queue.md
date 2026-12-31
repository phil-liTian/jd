# 荟聚活动排队/排号业务文档

## 业务背景

荟聚活动排队/排号系统（HJ Online Queuing & Reservation System）是荟聚商场（IKEA 荟聚）面向到店顾客提供的线上取号服务，主要应用场景为儿童乐园（Kids IKEA）等热门活动区域的入场管理。

**核心诉求：**
- 用户通过小程序线上取号，排队等候进入活动区域，无需线下排队等候
- 员工（猫管家）通过后台或 OA 系统操作叫号、过号、入场，实时管理排队秩序
- 支持按场次管理库存，工作日/节假日分别配置不同的场次和名额
- 积分消费支持：排号可配置积分抵扣，取消或过号时自动退还
- 黑名单机制：过号次数超限自动拉黑，限制一定月数内的排号资格
- 支持线下代取号（猫管家代顾客操作，仅限非付费排号活动）

---

## 涉及模块

| 模块 | 路径 | 说明 |
|------|------|------|
| C端 Controller | `mc-custom-host-api` → `HJActivityController` | 小程序用户接口，路径前缀 `/HJActivity` |
| MP端 Controller | `mc-custom-host-mp` → `HuiJuActivityController` | 后台管理接口，路径前缀 `/HJActivity` |
| 内部服务 Controller | `mc-custom-host-service` → `HJActivityController` | 定时任务 + OA 操作接口，路径前缀 `/HJActivity` |
| C端 Service | `mc-custom-core` → `HJActivityService` | C端业务逻辑 + 定时任务 + 旧 OA 逻辑（已部分废弃） |
| OA Service | `mc-custom-core` → `HJActivityOAService` | OA/猫管家专用操作逻辑（从 HJActivityService 抽出） |
| MP端 Service | `mc-custom-mpcore` → `HuiJuActivityService` | 后台管理业务逻辑 |
| 实体 | `mc-custom-pojo` → `hj/OnlineQueuingReservationSystem/` | MongoDB 集合实体 |
| C端 DTO | `mc-custom-contract` → `hjactivity/` | 小程序请求/响应 |
| MP端 DTO | `mc-custom-mpcontract` → `hjactivity/` | 后台请求/响应 |
| 公共枚举 | `mc-custom-common` → `enums/hj/enums/` | 场次类型/违规类型/黑名单加入方式/限制状态 |

---

## 核心枚举

### SessionType（场次类型）

| Code | 名称 | 说明 |
|------|------|------|
| 1 | 工作日 | 周一至周五（由 CommonClient.GetHoliday 判断） |
| 2 | 节假日 | 周末及法定节假日 |
| 3 | 自定义时段 | 短期活动期间所有日期 |

### HJQueueInfo.Status（排号状态）

| Code | 名称 | 说明 |
|------|------|------|
| 1 | 已叫号 | 员工已叫号，顾客需在 CallAheadTime 内到场 |
| 2 | 排队中 | 用户已取号，等待叫号 |
| 3 | 已过号 | 超时未到场，自动或手动标记过号 |
| 4 | 已入场 | 已成功进入活动区域 |
| 5 | 已取消 | 用户主动取消或员工取消 |
| 6 | 已关闭 | 系统自动关闭（场次结束时未叫号的订单） |

### ViolationType（黑名单违规类型）

| Code | 名称 |
|------|------|
| 1 | 过号违规（系统自动触发） |
| 2 | 一般违规（手动添加） |
| 3 | 严重违规（手动添加） |
| 4 | 禁止排号（手动添加） |

### BlacklistAddType / RestrictionStatus

| 枚举 | Code | 名称 |
|------|------|------|
| BlacklistAddType | 1 | 自动加入 |
| BlacklistAddType | 2 | 手动加入 |
| RestrictionStatus | 1 | 限制中 |
| RestrictionStatus | 2 | 已解除（手动） |
| RestrictionStatus | 3 | 已解除（自动，定时任务到期释放） |

---

## 数据实体

### HJOnlineQueueActivity（线上排队活动配置）

MongoDB 集合，每个商场一条配置记录（1:1 商场），后台管理员维护。

| 字段 | 含义 | 备注 |
|------|------|------|
| `MallID` | 商场ID | |
| `Title` | 活动标题 | |
| `Image` | 活动图标 | |
| `ShopInfo` | 关联商户信息（嵌入） | 展示活动所在门店位置 |
| `Description` | 活动描述 | |
| `ActivityRule` | 活动规则（富文本） | C端「查询活动规则」返回此字段 |
| `Type` | 活动类型 | 1=长期/周期活动，2=短期/自定义时段活动 |
| `CycleTypes` | 周期类型列表 | `[1]`=仅工作日，`[2]`=仅节假日，`[1,2]`=均有 |
| `StartDate` / `EndDate` | 活动起止日期 | 短期活动有效期 |
| `DailyStartTime` / `DailyEndTime` | 每日开始/结束时间（已废弃） | 供 `syncStartActivity` 判断自动开启时机 |
| `EntryMethodType` | 入场方式 | 0=排队+预约，1=仅排队（预约功能已去除） |
| `QueueSetting` | 排队设置（嵌入 QueueSystemConfig） | 见下方详细字段 |
| `ApplicantSetting` | 申请人设置（嵌入） | 单次人数上限、每日取号次数上限 |
| `FeeSetting` | 付费设置（嵌入） | 积分抵扣配置、卡级差异化、联名会员首月免 |
| `ADImage` / `Url` | 广告图/跳转链接 | |

#### QueueSystemConfig（内嵌：排队设置）

| 字段 | 含义 | 备注 |
|------|------|------|
| `QueueDes` | 排队须知 | 前端展示 |
| `Remark` | 排队提示文案 | |
| `CallAheadTime` | 过号时效（分钟） | 叫号后顾客需在此时间内到场 |
| `AdvanceCall` | 超前叫号数量 | 叫号时提前通知前 N 个排队顾客 |
| `AllowAdvance` | 是否开启连续超前叫号 | true=每人都推进度，false=只推第 N 个人 |
| `AllowOffline` | 是否允许员工线下代取号 | |
| `EnableNoShowPenalty` | 是否开启过号惩罚 | |
| `NoShowPenaltyMoths` | 统计过号次数的时间窗口（月） | |
| `NoShowLimit` | 过号次数上限 | 超过后自动加入黑名单 |
| `NoShowPenaltyDurationMonths` | 黑名单限制月数 | |

---

### HJSessionInfo（场次信息）

MongoDB 集合，每个活动可配置多个场次（N:1 活动），区分工作日/节假日/自定义日期。

| 字段 | 含义 | 备注 |
|------|------|------|
| `ActivityId` | 关联活动ID | 关联 HJOnlineQueueActivity |
| `SessionNo` | 场次编号 | |
| `SessionTime` | 场次时间字符串 | 如 `"10:00 - 11:00"` |
| `StartTime` / `EndTime` | 场次开始/结束时间（LocalTime） | 仅时分秒 |
| `TotalQuota` | 场次总名额 | |
| `RemainingQuota` | 场次剩余名额 | 每晚 `blacklistRelease` 重置；取号时原子扣减 |
| `Type` | 场次类型 | SessionType 枚举 |

---

### HJQueueConfig（当日排号配置）

MongoDB 集合，每天营业时自动或手动创建一条记录，代表「当日当前场次」的实时排号状态。

| 字段 | 含义 | 备注 |
|------|------|------|
| `MallID` | 商场ID | |
| `ConfigNo` | 配置编号 | 自增生成，用于 SignNo 自增基础 |
| `OpenQueue` | 是否开放排号 | 猫管家可随时开关 |
| `MaxQueue` | 当前场次总名额（含已用） | |
| `QueueCount` | 当前排队中人数 | 原子增减（取号+，入场/过号/取消-） |
| `EntryCount` | 已入场人数 | 原子增加（入场+） |
| `SessionID` | 关联场次ID | 关联 HJSessionInfo |
| `SessionTime` | 场次时间字符串（冗余） | |
| `SessionStartTime` / `SessionEndTime` | 场次时间（冗余） | 用于判断当前是否在场次时间内 |

**剩余可用名额计算：**
```
remainCount = MaxQueue - QueueCount - EntryCount
```

---

### HJQueueInfo（排号记录）

MongoDB 集合，每次取号生成一条记录，是排号的全生命周期数据。

| 字段 | 含义 | 备注 |
|------|------|------|
| `RecordNo` | 记录编号 | 自增生成（前缀 `No{MallID}`） |
| `SignNo` | 号码（展示给顾客） | 基于 ConfigNo 自增，如「001」「002」 |
| `ActivityID` / `ActivityTitle` / `ActivityImage` | 活动快照 | |
| `ConfigID` / `ConfigNo` | 关联排号配置 | |
| `SessionID` / `SessionTime` | 关联场次 | |
| `EntryMethodType` | 入场类型 | 1=排队入场 |
| `Status` | 排号状态 | 见上方状态枚举 |
| `Number` | 参与人数 | 用户取号时填写的人数 |
| `QueueTime` | 取号时间 | 确认取号时记录 |
| `CallTime` | 首次叫号时间 | 叫号时设置 |
| `CallAheadTime` | 过号时效（分钟） | 从活动配置复制 |
| `UserID` / `Mobile` / `CardNo` / `CardTitle` | 用户信息 | |
| `CardTypeID` / `CardLevel` | 卡级快照 | 用于积分抵扣差异化计算 |
| `PayBonus` | 扣减积分值 | |
| `BonusStatus` | 积分状态 | -2=回退失败, -1=扣减失败, 1=成功, 2=已退回 |
| `BonusRefID` | 积分操作幂等ID | |
| `FirstQueuedOfMonth` | 是否享受首月免 | 联名会员当月首次排号免积分 |

---

### HJBlacklistConfig（黑名单规则配置）

MongoDB 集合，每个商场一条配置，定义触发黑名单的规则阈值。

| 字段 | 含义 |
|------|------|
| `CustomerService` | 客服联系方式（被拉黑用户查询时展示） |
| `MissedCallLimit` | 当月过号次数上限（超过则自动拉黑） |
| `QueueRestrictionCount` | 拉黑后限制的月数 |
| `MinorViolationLimit` | 一般违规限制次数（月） |
| `SeriousViolationLimit` | 严重违规限制次数（月） |

---

### HJBlacklistRecord（黑名单记录）

MongoDB 集合，记录每条黑名单条目的完整信息。

| 字段 | 含义 | 备注 |
|------|------|------|
| `RecordNo` | 记录编号 | 自增生成（前缀 `BN{MallID}`） |
| `Mobile` / `UserId` / `NickName` | 用户信息 | |
| `ViolationType` | 违规类型 | ViolationType 枚举 |
| `AddType` | 加入方式 | BlacklistAddType 枚举 |
| `RestrictionPeriod` | 限制月数 | null 或 0 表示永久 |
| `ReleaseTime` | 解除时间 | 当前时间 + N 个月的 23:59:59 |
| `RestrictionStatus` | 当前限制状态 | RestrictionStatus 枚举 |
| `Remarks` | 备注 | |

---

## 实体关联关系

```
HJOnlineQueueActivity（活动配置，1:1 商场）
  ├─ QueueSetting: QueueSystemConfig（排队设置，嵌入）
  ├─ ApplicantSetting（申请人限制，嵌入）
  └─ FeeSetting（付费设置，嵌入：通用积分、卡级差异化、联名免费）

HJSessionInfo（场次，N:1 活动）
  └─ ActivityId → HJOnlineQueueActivity

HJQueueConfig（当日排号配置，1:1 商场×当天×当前场次）
  └─ SessionID → HJSessionInfo（当前正在使用的场次）

HJQueueInfo（排号记录，N:1 用户）
  ├─ ActivityID → HJOnlineQueueActivity
  ├─ ConfigID → HJQueueConfig
  └─ SessionID → HJSessionInfo

HJBlacklistConfig（黑名单规则，1:1 商场）
HJBlacklistRecord（黑名单记录，N:1 用户×商场）
  └─ 通过 Mobile / UserId 关联用户
```

---

## 核心业务流程

### 1. 用户取号流程（ConfirmQueue）

```
1. 查活动配置（HJOnlineQueueActivity）
2. 短期活动校验 StartDate/EndDate 有效期
3. 查会员卡（必须是会员）
4. 黑名单校验（RestrictionStatus=RESTRICTING 则抛 10001，返回限制信息）
5. 查当日排号配置（HJQueueConfig，当天创建的记录）
6. 校验 OpenQueue=true 且有剩余名额（remainCount >= count）
7. 校验申请人限制（单次人数上限 LimitNumber、每日取号次数上限 LimitFrequency）
8. 原子扣减库存：
   ├─ QueueConfig.QueueCount += count
   └─ SessionInfo.RemainingQuota -= count
   （扣减后若 remainCount < 0 则立即回滚）
9. 计算积分费用：
   ├─ 基础：FeeSetting.Bonus（通用）
   ├─ 卡级差异化：按 SessionType 查 WorkdayBonusConfig/HolidayBonusConfig/CustomTimeBonusConfig
   └─ 联名会员（CardLevel=2）当月首次排号免积分（EnableMonthlyJointDiscount=true）
10. 若需扣积分 > 0：
    ├─ 调 ClientUser.ModifyVipBonus 扣积分（RefID=MallID_UID_RecordNo）
    └─ 失败则回滚库存，HJQueueInfo.BonusStatus=-1，抛出异常
11. 创建 HJQueueInfo（Status=2 排队中，记录 SignNo/SessionID/PayBonus 等）
12. 异步推送「HuiJuActivityConfirmQueueNotice」消息（含号码、等候人数）
```

### 2. 叫号/过号/入场流程（ChangeQueueStatus）

员工（猫管家）通过后台或 OA 接口操作：

```
状态流转规则（终态 3/4/5/6 不可再变更）：
  排队中(2) → 叫号(1)     ：记录 CallTime，推「已到号」通知
  已叫号(1) → 再次叫号(→1)：再次推「已到号」通知
  排队中(2) → 取消(5)     ：归还库存，退积分，推「已取消」通知
  已叫号(1) → 过号(3)     ：归还库存，退积分，检查黑名单，推「已过号」通知
  已叫号(1) → 入场(4)     ：EntryCount++，不还 SessionInfo 库存，推「已入场」通知

库存变更规则：
  过号(3) / 取消(5)：QueueCount -= number，SessionInfo.RemainingQuota += number
  入场(4)：QueueCount -= number，EntryCount += number（不还 SessionInfo 库存）

超前叫号推送（AdvanceCall 配置，叫号时触发）：
  AllowAdvance=true：向排在被叫号之后 AdvanceCall 个人内的所有人各推一次进度通知
  AllowAdvance=false：只向恰好排在第 AdvanceCall 位的那人推一次「即将到号」通知
```

### 3. 过号自动黑名单（checkMissedNumber）

```
触发时机：过号(Status=3)操作成功后，或场次结束时批量处理
流程：
  1. 查 HJBlacklistConfig（MissedCallLimit / QueueRestrictionCount）
  2. 统计用户当月 Status=3 的记录数
  3. 若 >= MissedCallLimit：
     ├─ 创建 HJBlacklistRecord
     │   ├─ ViolationType=1（过号违规）
     │   ├─ AddType=1（自动加入）
     │   ├─ RestrictionPeriod=QueueRestrictionCount 月
     │   └─ ReleaseTime=当前时间 + N 个月的 23:59:59
     └─ RestrictionStatus=1（限制中）
```

### 4. 线下代取号（OfflineQueue）

员工（猫管家）在前台代顾客取号，与 ConfirmQueue 类似，差异：
- 不验证 UserID，改用手机号识别顾客
- **付费排号活动禁止线下取号**
- 通过手机号查询会员信息并填充（查不到也允许取号，仅无会员信息）

### 5. 场次自动切换（syncSessionInfo，每秒执行）

```
对所有「当日排号配置」：
  若 SessionEndTime < 当前时间（场次已结束）：
    1. 查下一个可用场次（getNextSessionInfo，按时间排序找最近可用的）
    2. 更新 HJQueueConfig：新 SessionID/SessionTime/MaxQueue，重置 QueueCount=0/EntryCount=0
    3. 批量处理当前场次内未完结订单：
       ├─ Status=1（已叫号） → 3（自动过号）
       └─ Status=2（排队中） → 6（自动关闭）
    4. 对上述记录执行退积分（revokePayBonus）和检查黑名单（checkMissedNumber）
```

### 6. 每日自动开启排号（syncStartActivity，每分钟执行）

```
遍历所有活动配置（IsDeleted=false）：
  长期活动：直接处理
  短期活动：检查当前时间是否在 StartDate ~ EndDate 内
  若 DailyStartTime < 当前时间 且 当天无 HJQueueConfig：
    1. 查当日当前场次列表 getNowSessionInfo（按工作日/节假日过滤）
    2. 从场次列表中找当前时间适用的场次 getNowSessionInfo(nowTime, list)
    3. 新建 HJQueueConfig（MaxQueue=场次总名额，OpenQueue=true）
```

### 7. 每晚清零（blacklistRelease，每晚 0 点执行）

```
1. 黑名单释放：遍历 RestrictionStatus=RESTRICTING 的记录，
   若 ReleaseTime < 当前时间，设为 RELEASED_AUTO(3)
2. 场次库存还原：所有 HJSessionInfo.RemainingQuota 重置为 TotalQuota
```

### 8. 积分退还（revokePayBonus）

```
触发时机：用户取消(Status=5)、员工操作过号(Status=3)、场次结束批量处理
流程：
  若 PayBonus > 0 且 BonusStatus == 1：
    调 ClientUser.ModifyVipBonusRevoke（RefID=原 BonusRefID，RollBackRefID=原 RefID+_Revoke）
    成功：BonusStatus=2（已退回）
    失败：BonusStatus=-2（回退失败，需人工处理）
```

---

## C端接口清单

路径前缀：`/HJActivity`

| 接口 | 认证 | 功能 |
|------|------|------|
| `POST /GetQueueActivityDetail` | 无需登录 | 查活动详情（标题/图标/商户信息/当前剩余名额/开放状态） |
| `POST /GetQueueDetail` | ALWAYS | 获取排队信息（场次列表/付费配置/首次免费标记） |
| `POST /ConfirmQueue` | ALWAYS | 取号（黑名单校验→库存扣减→积分支付→创建排号记录） |
| `POST /GetQueueInfo` | ALWAYS | 查询当前排号详情（等位人数/等待时长） |
| `POST /CancelQueueInfo` | ALWAYS | 取消排号（归还库存 + 退积分 + 推送通知） |
| `POST /GetBlackInfo` | ALWAYS | 查询是否被限制排号及限制信息 |
| `POST /GetActivityConfig` | 无需登录 | 查询活动规则文案 |
| `POST /FillQueueInfo` | ALWAYS | **已废弃**（旧版两步取号第一步） |
| `POST /ConfirmQueueInfo` | ALWAYS | **已废弃**（旧版两步取号第二步） |

---

## MP后台接口清单

路径前缀：`/HJActivity`

### 活动配置（权限点 `HJActivityConfig`）

| 接口 | 功能 |
|------|------|
| `POST /GetQueueActivityList` | 活动配置列表 |
| `POST /GetQueueActivityDetail` | 活动配置详情 |
| `POST /UpdateQueueActivity` | 新建/更新活动配置（含场次、付费、申请人、排队设置） |
| `POST /DeleteSessionInfo` | 删除场次 |
| `POST /UpdateSessionQuota` | 修改场次库存 |

### 员工排号操作（权限点 `HJActivityQueue`）

| 接口 | 功能 |
|------|------|
| `POST /GetQueueConfig` | 查询当日排号配置（可用名额/开关状态） |
| `POST /ChangeQueueConfigStatus` | 开启/关闭排号 |
| `POST /UpdateQueueConfigV2` | 更新当日排队设置并初始化当前场次库存 |
| `POST /GetQueueList` | 当日排队列表（含已叫号等候时长） |
| `POST /GetQueueListV2` | 历史排队列表 V2 |
| `POST /GetQueueLogs` | 排号操作日志 |
| `POST /ChangeQueueStatus` | 叫号/过号/入场/取消（含超前叫号推送） |
| `POST /OfflineQueue` | 线下代取号 |

### 黑名单管理（权限点 `HJActivityBlacklist`）

| 接口 | 权限点 | 功能 |
|------|--------|------|
| `POST /GetBlacklistConfig` | `HJActivityBlacklist` | 查询黑名单规则 |
| `POST /UpdateBlacklistConfig` | `HJActivityBlacklist` | 更新黑名单规则 |
| `POST /AddBlacklist` | `HJActivityBlacklistAdd` | 手动添加黑名单 |
| `POST /RemoveBlacklist` | `HJActivityBlacklistReleased` | 手动移除黑名单 |
| `POST /GetBlacklistPage` | `HJActivityBlacklist` | 黑名单列表（分页） |
| `GET /ExportBlacklist` | `XH_StoreCardOrderExport` | 导出黑名单列表 |
| `POST /GetLogs` | `HJActivityBlacklist` | 黑名单操作日志 |

---

## 内部服务接口清单

路径前缀：`/HJActivity`，由定时任务触发或 OA 系统调用，不对外暴露。

| 接口 | 触发频率 | 功能 |
|------|---------|------|
| `POST /SyncSessionInfo` | 每秒 | 场次自动切换 + 历史场次未完结订单处理 |
| `POST /SyncStartActivity` | 每分钟 | 在营业时间自动开启排号（创建 HJQueueConfig） |
| `POST /BlacklistRelease` | 每晚 0 点 | 黑名单到期释放 + 场次库存还原 |
| `POST /QueueRecordExpire` | 已停止 | 超时关闭排号订单（旧逻辑，不再使用） |
| `POST /OA/GetQueueConfig` | 按需 | OA 系统查询排号配置 |
| `POST /OA/ChangeQueueConfigStatus` | 按需 | OA 修改排号开关 |
| `POST /OA/UpdateQueueConfig` | 按需 | OA 更新排号设置 |
| `POST /OA/GetQueueList` | 按需 | OA 查询排号列表 |
| `POST /OA/ChangeQueueStatus` | 按需 | OA 操作叫号/过号/入场 |
| `POST /OA/OfflineQueue` | 按需 | OA 线下代取号 |

---

## 外部依赖

| 依赖服务 | 接口/方法 | 用途 |
|---------|---------|------|
| 用户服务 `ClientUser` | `getMallCard` | 取号时查会员信息（积分余额、卡级、手机号） |
| 用户服务 `ClientUser` | `ModifyVipBonus` | 扣减积分（取号付费，action=2000） |
| 用户服务 `ClientUser` | `ModifyVipBonusRevoke` | 回滚积分（取消/过号退费） |
| 用户服务 `ClientUser` | `getUser` | 线下取号时查询用户昵称（填充黑名单记录） |
| 商场服务 `MallClient` | `GetShopInfo` | 查询活动关联门店信息（楼层/位置/图片） |
| 消息中心 `MessageCenterClient` | `sendMessage` | 推送取号/叫号/过号/入场/取消/超前通知 |
| 节假日服务 `CommonClient` | `GetHoliday` | 判断今天是工作日还是节假日（Redis 缓存 12h） |
| Redis | `set/get/exists` | 工作日/节假日判断缓存（Key: `{MallID}_{yyyyMMdd}`，TTL 12h） |
| 自增ID | `AutoIncrementedStringRepository` | 生成 RecordNo / ConfigNo / SignNo / BN 编号 |

**消息推送事件名称：**

| 事件 | 触发时机 |
|------|---------|
| `HuiJuActivityConfirmQueueNotice` | 取号成功（含号码、等候人数） |
| `HuiJuActivityQueueSuccessNotice` | 叫号/再次叫号（「已到号」） |
| `HuiJuActivityQueuePassNotice` | 过号（「已过号」） |
| `HuiJuActivityQueueInNotice` | 入场（「已入场活动」） |
| `HuiJuActivityQueueCancelNotice` | 取消排号（「已取消」） |
| `HuiJuActivityQueuingNotice` | 超前叫号进度通知（「即将到号请尽快前往」） |

---

## 关键设计说明

**场次驱动的两层库存管理**
库存由两层维护：
- `HJSessionInfo.RemainingQuota`：场次层面的剩余名额，每晚 `blacklistRelease` 重置为 `TotalQuota`
- `HJQueueConfig.QueueCount / EntryCount`：当日运行时的实时计数

取号时两层同时原子扣减，场次切换时 `HJQueueConfig` 计数清零但 `SessionInfo` 直到次日才重置，确保多场次之间库存独立不相互影响。

**工作日/节假日判断缓存**
每次取号或查询场次时需判断今天是工作日还是节假日，以加载对应场次配置。系统调用 `CommonClient.GetHoliday` 判断，结果缓存到 Redis（Key: `{MallID}_{yyyyMMdd}`，TTL 12h），避免频繁外部调用。

**积分抵扣三级优先级**
1. 卡级差异化配置（`WorkdayBonusConfig` / `HolidayBonusConfig` / `CustomTimeBonusConfig`）
2. 联名会员（CardLevel=2）当月首次排号免积分（`EnableMonthlyJointDiscount`）
3. 通用积分配置（`FeeSetting.Bonus`）

优先级由高到低，若配置了卡级差异化则不使用通用配置，联名会员首次免优先级最高。

**超前叫号两种模式**
- `AllowAdvance=false`（精准一次提醒）：只有恰好排在第 AdvanceCall 位的顾客收到「即将到号」通知，一次性触发
- `AllowAdvance=true`（持续进度提醒）：每当有人被叫号，排在其后面 AdvanceCall 人以内的所有顾客都收到进度通知，告知各自还需等待几号

**黑名单自动解除**
`ReleaseTime` 设定为「当前时间 + N 个月的当天 23:59:59」，由每晚 0 点 `blacklistRelease` 扫描到期记录并自动更新为 `RELEASED_AUTO`，无需人工干预。

**场次结束自动收尾**
`syncSessionInfo`（每秒执行）检测到场次结束后：已叫号→自动过号，排队中→自动关闭，批量退积分并检查黑名单，确保每个场次的排号记录都能完整收尾，不影响下一场次数据。