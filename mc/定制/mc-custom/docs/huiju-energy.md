# 荟聚绿能业务文档

## 业务背景

荟聚绿能（HJ Green Energy）是荟聚商场（IKEA 荟聚）面向会员的绿色低碳主题积分体系。用户通过完成各类环保任务（步行、绑定新能源车牌、绿色消费、自带杯、扫码打卡、阅读文章等）获取「绿色能量」，再将能量兑换为树苗、积分、碳减排值或公益金。

**核心设计理念：**
- 行为激励：将到店行为（步行来店、绿色消费、借还物品）与绿能奖励绑定，驱动到店频次
- 可视化成就：能量积累解锁「种子→树苗→幼树→大树」成长路径，增强用户粘性
- ESG 价值：碳减排值对接「绿豆芽」等第三方环保平台，实现公益闭环

**与其他荟聚服务的联动：**
- 物品租借（`huiju-lease.md`）：租借/归还物品触发绿能奖励（`leaseSuccessNotify` 事件）
- 月租车（`huiju-month-car.md`）：绑定/缴费新能源车牌触发绿能任务
- 荟聚办公：办公楼会员拥有独立分类（`HUIJU_OFFICE`），完成任务后映射到对应商场会员账户

---

## 涉及模块

| 模块 | 路径 | 说明 |
|------|------|------|
| C端 Controller | `mc-custom-host-api` → `HJEnergyController` | 小程序用户接口，路径前缀 `/HJEnergy` |
| MP端 Controller（主） | `mc-custom-host-mp` → `HuiJuEnergyController` | 后台管理接口，路径前缀 `/HJEnergy` |
| MP端 Controller（数据） | `mc-custom-host-mp` → `HuiJuEnergyDataController` | 数据导入/修复/预清零，路径前缀 `/HJEnergyData` |
| 内部服务 Controller | `mc-custom-host-service` → `HuiJuController` | 内部事件接口（租借归还通知、开放平台绿能增减） |
| C端 Service | `mc-custom-core` → `HJEnergyApiService` | C端核心业务逻辑 |
| C端 Service（开放平台） | `mc-custom-core` → `HJEnergyService` | 开放平台 API（绿能查询/增减） |
| C端 Service（排行榜） | `mc-custom-core` → `HJEnergyRankService` | 办公会员季度排行榜 |
| MP端 Service（主） | `mc-custom-mpcore` → `HuiJuEnergyService` | 后台管理业务逻辑 |
| MP端 Service（数据） | `mc-custom-mpcore` → `HuiJuEnergyDataService` | 数据导入/修复 |
| MP端 Service（预清零） | `mc-custom-mpcore` → `PreClearEnergyService` | 绿能预清零 |
| 实体 | `mc-custom-pojo` → `hj/energy/` | MongoDB 集合实体 |
| C端 DTO | `mc-custom-contract` → `hjEnergy/` | 小程序请求/响应 |
| MP端 DTO | `mc-custom-mpcontract` → `hjenergy/` | 后台请求/响应 |
| 公共枚举 | `mc-custom-common` → `enums/hj/` | 任务分类/形式/类型/审核/奖励/兑换 |

---

## 核心枚举

### TaskClassificationEnum（任务分类）

| Code | 名称 | 说明 |
|------|------|------|
| 1 | 拉新 | 新用户加入 |
| 2 | 邀请 | 邀请好友 |
| 3 | 绿色出行 | 步行、新能源车相关 |
| 4 | 绿色消费 | 消费行为 |
| 5 | 绿色生活 | 到店行为（打卡、拍照、阅读、循环使用等） |
| 6 | 宜家家居 | IKEA 联名任务 |
| 7 | 兑换 | 能量消耗兑换时写入明细 |
| 8 | 手动调整 | 客服/管理员调整 |
| 9 | 荟聚办公 | 办公楼会员专属 |
| 10 | 绿能奖励 | 系统奖励（树苗升级等） |
| 101 | 绿能清零 | 周期清零操作 |

### TaskFormEnum（任务形式）

| Code | 名称 | 完成方式 |
|------|------|---------|
| 2 | 邀请 | 邀请人完成任务，助力人获奖 |
| 3 | 步行 | 微信步数达标（WeChat 步数接口） |
| 4 | 绑定新能源车牌 | 绑定车牌事件触发 |
| 5 | 新能源车缴费 | 停车缴费事件触发 |
| 6 | 计时阅读 | 阅读指定页面，达时长后提交 |
| 7 | 参与活动 | 参与指定活动 |
| 8 | 拍照上传 | 上传照片 + 人工审核 |
| 9 | 扫码打卡 | 扫描二维码（验证 PointId + 时间戳） |
| 10 | 绿色消费 | 拍照 + 选择商户 + 人工审核 |
| 11 | 签到 | 每日签到，连续签到额外奖励 |
| 12 | 自带杯 | 拍照 + 人工审核 |
| 13 | 循环使用 | 物品租借成功事件触发 |
| 15 | 助力 | 被邀请人助力 |
| 18 | 绿能奖励 | 树苗/大树达成阈值系统下发 |

### TaskTypeEnum（任务类型）

| Code | 名称 | 说明 |
|------|------|------|
| 1 | 周期任务 | 每日可重复参与（步行、签到、消费等） |
| 2 | 单次任务 | 只能完成一次（绑车牌等） |

### TaskAuditStatusEnum（审核状态）

| Code | 名称 |
|------|------|
| 0 | 待审核 |
| 1 | 审核通过 |
| 2 | 审核失败 |
| 4 | 无需审核 |

### TaskRewardResultEnum（奖励领取状态）

| Code | 名称 | 说明 |
|------|------|------|
| 0 | 待激活 | 任务完成但未生成待领取记录（系统异常前置状态） |
| 1 | 激活失败 | 系统异常 |
| 2 | 待领取 | 用户可领取（有过期时间） |
| 3 | 已领取 | 用户已收取能量 |
| 4 | 已过期 | 超过过期时间未领取 |

### ExchangeTypeEnum（兑换类型）

| Code | 名称 | 说明 |
|------|------|------|
| 1 | 兑换树苗 | 消耗能量获得虚拟树苗 |
| 2 | 兑换碳 | 能量→碳减排值，推送绿豆芽平台 |
| 3 | 兑换积分 | 能量→会员积分（ClientUser.ModifyVipBonus） |
| 4 | 兑换礼品 | 能量→发放优惠券（ClientCoupon） |
| 5 | 兑换公益金 | 能量→公益金 |

---

## 数据实体

### HJGreenEnergyConfig（绿能基础配置）

MongoDB 集合，每个商场一条记录，后台统一维护。

| 字段 | 含义 | 备注 |
|------|------|------|
| `MallID` | 商场ID | |
| `HomeBanners` / `CenterBanners` / `ADBanners` | Banner 配置 | 首页/个人中心/遮罩广告 |
| `EnergySkinType` | 皮肤类型 | EnergySkinTypeEnum |
| `SeedImage` / `SaplingImage` / `TreeImage` | 植物成长图片 | 种子→树苗→大树 |
| `SaplingEnergy` / `TreeEnergy` | 解锁阈值 | 累积能量达到此值解锁对应形态 |
| `TreeSaplingModelList` | 树苗奖励配置（嵌入） | 不同阈值对应不同奖励 |
| `EnergyLife` | 能量有效期（天） | 任务完成后待领取能量的有效期 |
| `ExpirationReminder` | 过期提醒时效（小时） | |
| `UnitBonus` / `UnitEnergy` | 能量→积分换算率 | N能量兑换M积分 |
| `UnitFundEnergy` / `UnitFund` | 能量→公益金换算率 | |
| `SaplingRedemption` | 树苗兑换所需能量值 | |
| `PhotoShopList` / `BonusShopList` | 联盟商户配置（嵌入） | 拍照消费商户列表、积分商户列表 |
| `GPSRadius` | GPS 定位半径（米） | 场内验证范围 |
| `ActivityGuide` | 活动攻略 | 富文本 |
| `ShareImage` / `ShareTitle` / `ShareContent` | 全局分享配置 | |

---

### HJTaskConfig（任务配置）

MongoDB 集合，每个商场可配多个任务，由后台管理员维护。

| 字段 | 含义 | 备注 |
|------|------|------|
| `TaskNo` | 任务编号 | 唯一标识，与进度表关联 |
| `TaskClassification` | 任务分类 | TaskClassificationEnum |
| `TaskForm` | 任务形式 | TaskFormEnum |
| `TaskType` | 任务类型 | 周期/单次 |
| `TaskName` / `TaskTitle` / `TaskSubTitle` | 任务展示文案 | |
| `TaskIcon` | 任务图标 | |
| `RuleTitle` / `RuleDes` | 规则标题/描述 | |
| `TaskEnergy` | 单次/单日可获能量上限 | 消费任务为每日绿能限额 |
| `TaskLimit` | 每日参与次数上限 | |
| `WeekLimit` | 每周参与次数上限 | |
| `TaskConditions` | 任务条件值 | 如步行任务的达标步数 |
| `HasGPS` | 是否开启 GPS 场内验证 | |
| `HasShare` | 是否开启分享功能 | |
| `AmountRatios` / `EnergyLimit` | 非积分商户消费比例和能量上限 | 绿色消费任务 |
| `ShopAmountRatios` / `ShopEnergyLimit` | 积分商户消费比例和能量上限 | 绿色消费任务 |
| `ShopLimit` | 门店每日单人次数限制 | 绿色消费任务 |
| `ContinuousSignIn` / `ExtraEnergy` | 连续签到天数和额外奖励 | 签到任务 |
| `CheckInPointList` | 打卡点列表（嵌入） | 扫码打卡任务，含 PointId + 时间戳防重放 |
| `PageInfoList` | 阅读文章列表（嵌入） | 计时阅读任务 |
| `ActivityInfoList` | 活动列表（嵌入） | 参与活动任务 |
| `BeInviteEnergy` / `BeInviteLimit` | 被邀请人奖励能量及次数上限 | 邀请任务 |
| `TaskStatus` | 任务状态 | TaskStatusEnum（正常/禁用） |
| `Rank` | 任务排序权重 | |
| `Url` / `SysID` / `SysDesc` | 跳转链接/组件描述 | 任务关联外部页面 |

---

### HJTaskProgress（任务进度/完成记录）

MongoDB 集合，用户每次完成任务写入一条记录，是审核和发放的核心流水表。

| 字段 | 含义 | 备注 |
|------|------|------|
| `RecordNo` | 进度记录唯一编号 | 与 HJGreenEnergyDetail.TaskRecordNo 关联 |
| `TaskNo` | 任务编号 | 关联 HJTaskConfig |
| `UserId` / `Mobile` | 用户信息 | |
| `TaskClassification` / `TaskForm` | 任务分类/形式快照 | |
| `AchievementValue` | 达成值 | 邀=UID；步行=步数；车牌=车牌号；文章=文章ID；消费=商户名；打卡=打卡点名称 |
| `AchievementValueDes` | 达成值描述 | 昵称/文章标题/商户ID/照片地址等 |
| `EnergyValue` | 待发放能量值 | |
| `AuditStatus` | 审核状态 | TaskAuditStatusEnum |
| `RewardResult` | 领取状态 | TaskRewardResultEnum |
| `ConsumptionAmount` | 消费金额 | 绿色消费任务专用 |
| `ExpirationTime` | 待领取能量过期时间 | 基于 EnergyLife 计算 |
| `RefID` | 外部单号 | 防重幂等键（消息订阅触发时） |
| `DataSource` | 数据来源 | EnergyDataSourceEnum |
| `Auditor` / `AuditorID` / `AuditTime` | 审核人信息 | |

---

### HJUserEnergy（用户绿能账户）

MongoDB 集合，每个用户在每个商场一条记录，存储能量余额和碳统计。

| 字段 | 含义 | 备注 |
|------|------|------|
| `UserId` / `Mobile` / `NickName` | 用户信息 | |
| `TotalEnergyValue` | 历史累积能量 | 只增不减，用于排行榜和成就解锁 |
| `RemainingEnergyValue` | 当前剩余能量 | 领取增加，兑换减少 |
| `TotalCarbonValue` | 碳总值（kg） | |
| `WalkingCarbonValue` / `WalkingCount` | 步行产生的碳值/次数 | 固定系数 0.0001666 kg/步 |
| `CupCarbonValue` / `CupCount` | 自带杯产生的碳值/次数 | 固定系数 0.0948 kg/次 |
| `ExchangeCarbonValue` / `ExchangeCount` | 兑换碳的值/次数 | |
| `ExchangeSapling` | 兑换树苗数量 | |
| `ExchangePoints` / `ExchangeFund` | 兑换积分/公益金数量 | |
| `ActivationTime` / `ActivationSource` | 账户激活时间/来源 | EnergyActivationSourceEnum |
| `OfficeMember` | 是否办公楼会员 | `leaseSuccessNotify` 验证后更新 |

---

### HJGreenEnergyDetail（绿能明细）

MongoDB 集合，记录所有能量增减流水，是能量账本。

| 字段 | 含义 | 备注 |
|------|------|------|
| `EnergyNo` | 明细编号 | 自增生成 |
| `TaskNo` | 任务编号 | 特殊值：9998=树苗奖励, 9999=历史绿能, 10000=第三方增减 |
| `TaskName` / `TaskIcon` | 任务名称/图标快照 | 兑换时记为"兑换树苗/积分/碳"等 |
| `TaskClassification` / `TaskForm` | 分类/形式 | |
| `ExchangeType` | 兑换类型 | ExchangeTypeEnum，兑换时填写 |
| `TaskRecordNo` | 关联任务进度编号 | 关联 HJTaskProgress.RecordNo |
| `UserId` / `Mobile` | 用户信息 | |
| `EnergyValue` | 能量变更值 | **正数=增加，负数=扣减** |
| `RefID` | 外部单号 | 兑换订单编号 / 第三方操作幂等号 |
| `CollectTime` | 能量收集时间 | 领取时记录，不是任务完成时间 |
| `Creator` / `CreatorID` | 操作人 | 管理员调整时填写 |
| `Reason` | 手动调整原因 | |

---

### HJCarbonDetail（碳明细）

MongoDB 集合，记录碳减排值的产生和发放流水。

| 字段 | 含义 | 备注 |
|------|------|------|
| `CarbonNo` | 碳明细编号 | |
| `RefOrderID` | 绿豆芽平台唯一单号 | 对接第三方环保平台 |
| `TaskNo` / `TaskRecordNo` | 关联任务信息 | |
| `TaskForm` | 任务形式 | 步行=0.0001666 kg/步，自带杯=0.0948 kg/次 |
| `AchievementValue` | 达成值（步数等） | |
| `CarbonValue` | 碳值（kg） | |
| `GrantStatus` | 发放状态 | CarbonDetailStatusEnum |

---

### HJExchangeDetail（兑换记录）

MongoDB 集合，记录每笔能量兑换订单。

| 字段 | 含义 | 备注 |
|------|------|------|
| `ExchangeNo` | 兑换编号 | 关联 HJGreenEnergyDetail.RefID |
| `ExchangeType` | 兑换类型 | ExchangeTypeEnum |
| `ExchangeContent` | 兑换内容描述 | |
| `EnergyValue` | 消耗能量值 | |
| `ExchangeValue` | 获得值（积分数/碳值/公益金等） | |
| `ExchangeTime` | 兑换时间 | |
| `ExchangeStatus` | 兑换状态 | |

---

### HJTreeSaplingRewardRecord（树苗奖励记录）

MongoDB 集合，记录用户解锁树苗/大树成就并获得奖励的流水。

| 字段 | 含义 | 备注 |
|------|------|------|
| `RecordNo` | 记录编号 | |
| `TreeNo` / `TreeLevel` | 树苗编号/等级 | |
| `TreeState` | 树苗形态 | 1=树苗, 2=幼树, 3=大树 |
| `TreeName` / `TreeImage` | 展示信息 | |
| `UserID` | 用户ID | |

---

### HJUserWeekEnergy（用户周能量）

MongoDB 集合，用于周排行榜统计（每周累积能量）。

| 字段 | 含义 |
|------|------|
| `UserId` | 用户ID |
| `TotalEnergyValue` | 本周累积能量 |
| `Year` / `WeekOfYear` | 年份/第几周（周一开始） |

---

### HJEnergyQuarterlyRanking（季度排行榜）

MongoDB 集合，专供「荟聚办公」会员季度排行榜使用（`HJEnergyRankService`）。

---

### HJPreClearEnergy（预清零记录）

MongoDB 集合，绿能周期清零前的快照数据，用于预清零任务追踪和数据导出。

---

## 实体关联关系

```
HJGreenEnergyConfig（基础配置，1:1 商场）
  ├─ TreeSaplingModelList（树苗阶段配置，嵌入）
  ├─ PhotoShopList / BonusShopList（联盟商户，嵌入）
  └─ 全局参数：EnergyLife / UnitBonus / GPSRadius 等

HJTaskConfig（任务配置，N:1 商场）
  ├─ CheckInPointList（打卡点，嵌入）
  ├─ PageInfoList（阅读文章，嵌入）
  └─ ActivityInfoList（关联活动，嵌入）

HJTaskProgress（任务进度，N:1 用户，N:1 任务）
  ├─ TaskNo → HJTaskConfig.TaskNo
  ├─ RecordNo → HJGreenEnergyDetail.TaskRecordNo（领取时关联）
  └─ RecordNo → HJCarbonDetail.TaskRecordNo

HJGreenEnergyDetail（绿能明细，N:1 用户）
  ├─ TaskNo → HJTaskConfig.TaskNo
  ├─ TaskRecordNo → HJTaskProgress.RecordNo
  └─ RefID → HJExchangeDetail.ExchangeNo（兑换时）

HJCarbonDetail（碳明细，N:1 用户）
  ├─ TaskRecordNo → HJTaskProgress.RecordNo
  └─ RefOrderID → 绿豆芽平台单号（外部系统）

HJExchangeDetail（兑换记录，N:1 用户）
  └─ ExchangeNo → HJGreenEnergyDetail.RefID

HJUserEnergy（绿能账户，1:1 用户×商场）
  ├─ UserId → 用户服务
  └─ 汇总统计：TotalEnergyValue / RemainingEnergyValue / 各类碳值

HJTreeSaplingRewardRecord（树苗奖励，N:1 用户）
HJUserWeekEnergy（周能量，N:1 用户）
```

---

## 核心业务流程

### 1. 任务完成流程（CompleteTask）

`CompleteTask` 接口处理可在小程序前端直接提交的任务（form=6阅读、8拍照、9打卡、10消费、11签到、12自带杯）。

```
1. 参数校验：mallID / userId / taskForm
2. 查基础配置（HJGreenEnergyConfig）
3. 查会员卡（非会员不可用绿能）
4. 分布式锁防并发（HJ_Energy_CompleteTask:{MallID}_{UserID}）
5. 查任务配置（HJTaskConfig，Status=正常，TaskForm匹配）
6. 按任务形式做前置校验：
   ├── 计时阅读：校验文章ID，查是否已阅读过
   ├── 扫码打卡：校验 PointId + 时间戳防重放攻击
   ├── 拍照上传/自带杯：校验图片URL不为空
   └── 绿色消费：校验商户存在 + 门店每日单人次数限制
7. 查重/限额校验：
   ├── 单次任务：全局查是否已完成
   ├── 周期任务：查当日完成次数 vs TaskLimit
   ├── 步行/签到：每日只能一次
   └── 每周次数上限：WeekLimit
8. 创建 HJTaskProgress 记录，写入不同审核状态：
   ├── 需审核（拍照/消费/自带杯）→ AuditStatus=待审核, RewardResult=待激活
   └── 无需审核 → AuditStatus=无需审核, RewardResult=待领取
9. 返回能量值（待领取/审核中）
```

### 2. 能量领取流程（ReceiveEnergy）

任务完成后，能量处于「待领取」状态，用户需主动领取（或批量领取）。

```
单条领取（指定 RecordNo）：
  1. 分布式锁（HJ_Energy_Receive:{MallID}_{UserID}_{RecordNo}）
  2. 查 HJTaskProgress（RewardResult=待领取）
  3. 校验 ExpirationTime（超过则标记已过期）
  4. 更新用户绿能账户（HJUserEnergy.RemainingEnergyValue += EnergyValue）
  5. 更新 HJTaskProgress → 已领取
  6. 写 HJGreenEnergyDetail 明细记录
  7. 检查是否解锁树苗弹框（checkUserEnergyUnlockSapling）

批量领取（ReceiveAll=true）：
  - 查所有待领取记录，过滤已过期的
  - 批量更新账户和进度，批量写明细
  - 汇总返回收取总能量
```

### 3. 审核流程（AuditTaskProgress）

需人工审核的任务（拍照上传、自带杯、绿色消费）在 MP 后台操作。

```
MP管理员审核：
  审核通过：HJTaskProgress.AuditStatus → 1(通过), RewardResult → 2(待领取)
  审核拒绝：HJTaskProgress.AuditStatus → 2(拒绝), RewardResult → 1(激活失败)
  → 审核通过后用户可在小程序领取能量
```

### 4. 能量兑换流程

用户消耗剩余能量，兑换不同权益。

**兑换树苗（ExchangeSapling）：**
```
1. 校验剩余能量 >= 所需值（SaplingRedemption）
2. 扣减 HJUserEnergy.RemainingEnergyValue
3. 写 HJGreenEnergyDetail（EnergyValue 为负）
4. 写 HJExchangeDetail（type=SAPLING）
5. 写 HJTreeSaplingRewardRecord
```

**兑换积分（ExchangeBonus）：**
```
按 UnitBonus/UnitEnergy 换算 → 调 ClientUser.ModifyVipBonus 增加积分 → 扣减能量写明细
```

**兑换碳（ExchangeCarbon）：**
```
换算碳值 → 推送第三方绿豆芽平台 → 写 HJCarbonDetail → 扣减能量写明细
```

**兑换公益金（ExchangeFund）：**
```
按 UnitFundEnergy/UnitFund 换算 → 更新 HJUserEnergy.ExchangeFund → 扣减能量写明细
```

### 5. 事件驱动触发（被动任务）

部分任务由其他业务事件触发，不走 CompleteTask 接口：

| 触发事件 | 触发接口 | TaskForm |
|---------|---------|---------|
| 物品租借/归还 | `POST /HJLease/LeaseSuccessNotify` | 13（循环使用） |
| 新能源车绑牌 | 停车系统回调 | 4（绑定新能源车牌） |
| 新能源车缴费 | 停车系统回调 | 5（新能源车缴费） |
| 消费积分到账 | MQ 消费消息 | 10（绿色消费） |
| 步数上报 | 微信步数接口 | 3（步行） |

**租借事件特殊处理（leaseSuccessNotify）：**
```
1. 判断 MallID 是否为办公楼 ID（读取 HuiJu_Energy_OfficeMall 配置）
2. 若为办公楼 MallID：
   - 查询对应主商场的会员信息
   - 替换 request 中的 MallID 和 UserId 为主商场维度
   - 标记 HJUserEnergy.OfficeMember = true
3. 任务分类：
   - 办公楼触发 → HUIJU_OFFICE(9) 分类
   - 商场触发 → GreenLiving(5) 分类
4. 按循环使用任务（form=13）创建 TaskProgress
```

### 6. 树苗解锁检测（checkUserEnergyUnlockSapling）

每次用户成功领取能量后，自动检查是否触发树苗弹框：

```
读取 TreeSaplingModelList（各阶段阈值）
比较用户 TotalEnergyValue 是否越过新阈值
若有新解锁：
  1. 写 HJTreeSaplingRewardRecord
  2. 根据奖励类型发放奖励（绿能/优惠券等）
  3. 返回 hasPop=true，前端展示弹框
```

---

## C端接口清单

路径前缀：`/HJEnergy`，均需 `ALWAYS` 或 `ON_DEMAND` 登录。

| 接口 | 认证 | 功能 |
|------|------|------|
| `POST /GetOfficeMember` | ALWAYS | 查询是否为办公会员 |
| `POST /GetUserEnergyInfo` | ALWAYS | 查询用户绿能账户（能量余额、碳值、兑换统计） |
| `POST /GetGreenEnergyConfig` | ON_DEMAND | 查询绿能基础配置（Banner、成长图、规则） |
| `POST /GetEnergyTreeConfig` | ON_DEMAND | 查询树苗配置列表 |
| `POST /GetAvailableEnergy` | ALWAYS | 查询待领取能量列表 |
| `POST /ReceiveEnergy` | ALWAYS | 领取单条能量（V1，返回文字消息） |
| `POST /ReceiveEnergyV2` | ALWAYS | 领取单条能量（V2，返回对象含弹框标记） |
| `POST /GetTreeSaplingPop` | ALWAYS | 查询树苗解锁弹框列表 |
| `POST /PopConfirm` | ALWAYS | 弹框已确认 |
| `POST /GetTaskList` | ON_DEMAND | 任务列表（分页） |
| `POST /GetConsumptionTaskList` | ON_DEMAND | 消费任务列表 |
| `POST /GetTaskDetail` | ON_DEMAND | 任务详情 |
| `POST /GetInviteTaskDetail` | ON_DEMAND | 邀新任务详情 |
| `POST /GetTaskAssociationList` | ON_DEMAND | 任务关联的活动/文章列表 |
| `POST /CompleteTask` | ALWAYS | 完成任务（阅读/签到/打卡/拍照/消费/自带杯） |
| `POST /GetTaskProgressList` | ALWAYS | 我的任务记录列表 |
| `POST /GetEnergyRankList` | ALWAYS | 绿能排行榜（支持办公季度排行） |
| `POST /GetMyEnergyRank` | ALWAYS | 我的排名 |
| `POST /GetActivityGuide` | ON_DEMAND | 活动攻略 |
| `POST /GetUserCarbonList` | ALWAYS | 减碳明细 |
| `POST /GetUserEnergyList` | ALWAYS | 能量明细（流水） |
| `POST /GetUserEnergyDetail` | ALWAYS | 能量明细详情 |
| `POST /ExchangeSapling` | ALWAYS | 兑换树苗 |
| `POST /ExchangeBonus` | ALWAYS | 兑换积分 |
| `POST /ExchangeCarbon` | ALWAYS | 兑换碳 |
| `POST /ExchangeFund` | ALWAYS | 兑换公益金 |
| `POST /GetExchangeList` | ALWAYS | 兑换记录 |
| `POST /GetInvitedUser` | ON_DEMAND | 查询邀新信息 |
| `POST /InviteNewHelp` | ALWAYS | 助力邀请 |
| `POST /HasHelp` | ALWAYS | 查询是否已助力 |
| `POST /GetInviteList` | ALWAYS | 邀请好友记录 |
| `POST /GetWeChatStepInfo` | ALWAYS | 获取微信步数 |
| `POST /certificateInterfacesMK` | ALWAYS | 认证接口（墨客） |

---

## MP后台接口清单

### HuiJuEnergyController（`/HJEnergy`）

| 接口 | 权限点 | 功能 |
|------|--------|------|
| `POST /GetGreenEnergyConfig` | `HJ_ENERGY_BASE_CONFIG` | 查基础配置 |
| `POST /UpdateExtendConfig` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新推广配置 |
| `POST /UpdateSkinConfig` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新皮肤 |
| `POST /UpdateShareConfig` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新分享配置 |
| `POST /UpdateActivityGuide` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新活动攻略 |
| `POST /UpdateBaseConfig` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新基础规则（能量有效期、换算率等） |
| `POST /UpdateEnergyShop` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新联盟商户 |
| `POST /UpdateGPSConfig` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新 GPS 半径 |
| `POST /UpdateSaplingConfig` | `HJ_ENERGY_BASE_CONFIG_EDIT` | 更新树苗配置 |
| `POST /GetTaskList` | `HJ_ENERGY_TASK_CONFIG_LIST` | 任务配置列表 |
| `POST /GetTaskDetail` | `HJ_ENERGY_TASK_CONFIG_DETAIL` | 任务配置详情 |
| `POST /UpdateTaskDetail` | `HJ_ENERGY_TASK_CONFIG_EDIT` | 新建/更新任务配置 |
| `POST /ChangeTaskStatus` | `HJ_ENERGY_TASK_CONFIG_CHANGE_STATUS` | 任务上/下架 |
| `POST /ChangeTaskRank` | `HJ_ENERGY_TASK_CONFIG_EDIT` | 调整任务排序权重 |
| `POST /UpdateTaskCheckInPoint` | `HJ_ENERGY_TASK_CONFIG_EDIT` | 刷新打卡点时间戳（防重放） |
| `POST /GetTaskProgressList` | `HJ_ENERGY_TASK_PROGRESS_LIST` | 任务进度列表 |
| `POST /GetTaskAuditList` | `HJ_ENERGY_TASK_PROGRESS_LIST` | 待审核任务列表 |
| `GET /ExportTaskAuditList` | `HJ_ENERGY_TASK_PROGRESS_LIST_EXPORT` | 导出审核列表 |
| `POST /GetTaskProgressDetail` | `HJ_ENERGY_TASK_PROGRESS_LIST` | 任务进度详情 |
| `POST /AuditTaskProgress` | `HJ_ENERGY_TASK_AUDIT_STATUS` | 审核任务（通过/拒绝） |
| `POST /GetExchangeOrderList` | `HJ_ENERGY_TASK_EXCHANGE_LIST` | 兑换订单列表 |
| `GET /ExportExchangeOrderList` | `HJ_ENERGY_TASK_EXCHANGE_LIST_EXPORT` | 导出兑换列表 |
| `POST /GetEnergyList` | `HJ_ENERGY_TASK_ENERGY_DETAIL_LIST` | 绿能明细列表 |
| `GET /ExportEnergyList` | `HJ_ENERGY_TASK_ENERGY_DETAIL_LIST_EXPORT` | 导出绿能明细 |
| `POST /GetCarbonList` | `HJ_ENERGY_TASK_CARBON_LIST` | 碳明细列表 |
| `GET /ExportCarbonList` | `HJ_ENERGY_TASK_CARBON_LIST_EXPORT` | 导出碳明细 |
| `POST /CarbonRetry` | `HJ_ENERGY_TASK_CARBON_RETRY` | 碳发放重试 |
| `POST /GetUserEnergyList` | `HJ_ENERGY_TASK_USER_ENERGY` | 绿能账户列表 |
| `GET /ExportUserEnergyList` | `HJ_ENERGY_TASK_USER_ENERGY_EXPORT` | 导出绿能账户 |
| `POST /ExportUserEnergyListV2` | `HJ_ENERGY_TASK_USER_ENERGY_EXPORT` | 导出绿能账户 V2（异步） |
| `POST /ModifyEnergyByID` | `HJ_ENERGY_TASK_USER_ENERGY_MODIFY` | 管理员手动增减绿能 |

### HuiJuEnergyDataController（`/HJEnergyData`）

| 接口 | 权限点 | 功能 |
|------|--------|------|
| `POST /ImportUpdateData` | `HJ_ENERGY_UPDATE_DATA` | 导入绿能数据文件（Excel） |
| `POST /UpdateData` | `HJ_ENERGY_UPDATE_DATA` | 导入一期历史绿能数据 |
| `POST /TestCheckData` | `HJ_ENERGY_UPDATE_DATA` | 检查绿能证书数据 |
| `POST /UpdateCarData` | `HJ_ENERGY_UPDATE_DATA` | 处理历史车牌绑定数据 |
| `POST /UpdateWalkingCarbon` | `HJ_ENERGY_UPDATE_DATA` | 补录步行碳明细数据 |
| `POST /UpdateAuditStatusData` | `HJ_ENERGY_UPDATE_DATA` | 修复审核异常数据 |
| `POST /StartPreClearTask` | `HJ_ENERGY_UPDATE_DATA` | 启动绿能预清零任务 |
| `GET /GetTaskProgress` | `HJ_ENERGY_UPDATE_DATA` | 查询预清零任务进度 |
| `POST /ExportPreClearData` | `HJ_ENERGY_UPDATE_DATA` | 导出预清零数据 |
| `GET /StopTask` | `HJ_ENERGY_UPDATE_DATA` | 停止预清零任务 |
| `POST /ReCalculatePreClearEnergy` | `HJ_ENERGY_UPDATE_DATA` | 重新计算预清零绿能值 |
| `POST /ReCalculateAndClearEnergy` | `HJ_ENERGY_UPDATE_REST_DATA` | 重新计算并执行清零 |

---

## 外部依赖

| 依赖服务 | 接口/方法 | 用途 |
|---------|---------|------|
| 用户服务 `ClientUser` | `getMallCard` | 校验会员身份（非会员不可用绿能） |
| 用户服务 `ClientUser` | `ModifyVipBonus` | 兑换积分时增加会员积分 |
| 停车服务 `ClientPark` | 停车事件回调 | 新能源车绑牌/缴费触发绿能任务 |
| 微信服务 `LiteAppClient` | `DecryptWeChatData` | 获取微信步数（步行任务） |
| 商场服务 `MallClient` | `getShopListByIDs` | 查询商户信息（绿色消费） |
| 促销服务 `PromotionClient` | `getActivityBatchByID` | 查询关联活动信息 |
| 优惠券服务 `ClientCoupon` | `sendCoupon` | 树苗奖励/兑换礼品时发放优惠券 |
| 消息中心 `MessageCenterClient` | `sendMessage` | 任务到账通知 / 过期提醒 |
| 第三方 `ThirdApi.AnyMallCard` | 绑牌/缴费事件 | 新能源车任务触发 |
| 绿豆芽平台 | 碳发放 API | 兑换碳时推送碳减排记录 |
| 自定义配置 `customExtConfigClient` | `GetMallExtentionConfig` | 读取办公楼商场映射（key: `HuiJu_Energy_OfficeMall`） |
| Redis | `getLock / remove` | 分布式锁防并发 |
| 自增ID | `AutoIncrementedStringRepository` | 生成 EnergyNo 等编号 |

**分布式锁 Key 格式：**

| 场景 | Key 格式 |
|------|---------|
| 初始化绑能账户 | `HJ_Energy_User_Lock:{MallID}_{UserID}` |
| 第三方增减 | `HJ_Energy:{MallID}_{OrderNo}` |
| 完成任务 | `HJ_Energy_CompleteTask:{MallID}_{UserID}` |
| 单条领取 | `HJ_Energy_Receive:{MallID}_{UserID}_{RecordNo}` |
| 批量领取 | `HJ_Energy_Receive:{MallID}_{UserID}` |
| 租借事件 | `HJ_Energy_Lease:{MallID}_{OrderNo}` |

---

## 关键设计说明

**「完成任务」与「领取能量」两步分离**
任务完成后能量进入「待领取」池，用户需主动点击领取。目的：(1) 拍照类任务需审核通过才能领取；(2) 前端展示「N 个能量待领取」增强参与感；(3) 能量有过期时间，增加用户活跃。

**扫码打卡时间戳防重放**
扫码打卡二维码中包含 `PointId + TimeStamp`，后台 MP 可主动刷新时间戳（`UpdateTaskCheckInPoint`），使旧二维码失效，防止截图重复打卡。

**办公楼会员映射机制**
荟聚园区内的办公楼有独立的商场 MallID，但绿能账户需统一在主商场维度管理。系统通过 `HuiJu_Energy_OfficeMall` 配置建立「办公 MallID → 主商场 MallID」的映射，在 `leaseSuccessNotify` 等事件中自动切换维度，同时在用户绿能账户打上 `OfficeMember=true` 标记，用于单独的季度排行榜统计（`HJEnergyRankService`）。

**绿能预清零**
绿能能量有有效期配置，到期后需批量清零。`PreClearEnergyService` 提供预览、导出、执行、停止等完整操作，并通过 `taskId` 跟踪异步任务进度，防止大批量操作无法管控。

**碳值发放重试**
碳对接第三方绿豆芽平台，网络失败时 `HJCarbonDetail.GrantStatus` 标记为失败，MP 后台提供 `CarbonRetry` 接口手动重试，确保碳值最终落账。

**`TotalEnergyValue` 与 `RemainingEnergyValue` 双轨记账**
`TotalEnergyValue` 只增不减（历史累积），用于排行榜和成就解锁阈值判断；`RemainingEnergyValue` 随领取/兑换动态变化，用于实际余额展示。两者分开设计避免兑换后排名下降影响用户激励。