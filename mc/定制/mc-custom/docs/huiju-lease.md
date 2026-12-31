# 荟聚物品租借业务文档

## 业务背景

荟聚物品租借（HJ Lease）是荟聚商场（IKEA 荟聚）面向到店顾客提供的共享设备租用服务。用户扫描设备二维码，在小程序中完成付费后，物联网平台自动开锁出借；归还时设备回锁，系统结算使用费并退还押金。

**核心设备类型：**

| 类型 | DeviceTypeEnum | 描述 |
|------|---------------|------|
| 车（儿童车/购物车） | 1 | 无需归还（购物车），或需归还（儿童车） |
| 雨伞 | 2 | 需归还，有押金 |
| 轮椅 | 3 | 需归还，有押金 |
| 储物柜 | 4 | 分大/中/小柜（SubDeviceType: 1/2/3） |
| 纸巾机 | 5 | 无需归还，按次收费 |

**与月租车的区别：** 月租车（见 `huiju-month-car.md`）是停车包月服务；物品租借是到店短时硬件共享，围绕物联网设备（AnyMallCard 平台）实时开锁/还锁。

---

## 涉及模块

| 模块 | 路径 | 说明 |
|------|------|------|
| C端 Controller | `mc-custom-host-api` → `HJLeaseController` | 小程序用户接口，路径前缀 `/HJLease` |
| MP端 Controller | `mc-custom-host-mp` → `HuiJuLeaseController` | 后台管理接口，路径前缀 `/HJLease` |
| 内部服务 Controller | `mc-custom-host-service` → `HuiJuController` | 定时任务 + 物联网回调 + 支付回调 |
| C端 Service | `mc-custom-core` → `HJLeaseService` | C端全量业务逻辑 |
| MP端 Service | `mc-custom-mpcore` → `HuiJuLeaseService` | 后台管理业务逻辑 |
| 实体 | `mc-custom-pojo` → `hj/hj_lease/` | MongoDB 集合实体 |
| C端 DTO | `mc-custom-contract` → `hjLease/` | 小程序请求/响应 |
| MP端 DTO | `mc-custom-mpcontract` → `hjlease/` | 后台请求/响应 |
| 公共枚举 | `mc-custom-common` → `enums/hj/` | LeaseOrderStatusEnum、LeaseDeviceTypeEnum |

---

## 数据实体

### HJLeaseItem（物品配置）

MongoDB 集合，每个商场 × 设备类型一条配置记录，由后台管理员维护。

| 字段 | 含义 | 备注 |
|------|------|------|
| `MallID` | 商场ID | 继承自 BaseMallIdEntity |
| `DeviceType` | 设备类型 | 见 LeaseDeviceTypeEnum |
| `Image` | 封面图 | |
| `Title` | 物品名称 | |
| `ItemDes` | 物品介绍 | |
| `RentalTerms` | 租借协议/须知 | |
| `UsageInstructions` | 使用说明 | |
| `FeeDescription` | 费用说明 | |
| `RentalEndDescription` | 租借结束说明 | |
| `ReturnType` | 归还方式 | 0=无需归还, 1=需要归还 |
| `ServiceType` | 收费方式 | 0=按次, 1=按时长 |
| `DepositAmountConfigs` | 押金配置列表 | `List<CardDepositAmountConfig>`，按卡级匹配 |
| `ServiceChargeList` | 使用费配置列表 | `List<ServiceChargeConfig>`，支持按柜型/时段/上限 |
| `AllowDeductionPoints` | 是否允许积分抵扣 | |
| `DeductionBonus` / `DeductionAmount` | 积分抵扣比例 | N积分抵扣M元 |
| `AllowMemberLimit` | 是否限制会员权益次数 | |
| `CumulativeDays` / `MemberLimit` | 累积天数内最多抵扣次数 | |
| `Status` | 状态 | 1=上架, 2=下架 |

#### ServiceChargeConfig（内嵌：使用费配置）

| 字段 | 含义 |
|------|------|
| `LockerType` | 柜型（0=非柜子, 1=大柜, 2=中柜, 3=小柜） |
| `TimeMinute` | 计费单位时间（分钟） |
| `FreeTimeMinute` | 免费时长（分钟），在此之内不收费 |
| `MaxMoney` | 最大费用上限 |
| `Amount` | 单次/单位时间费用 |
| `ServiceAmountConfigs` | 会员卡级专属抵扣配置 `List<CardServiceAmountConfig>` |

---

### HJLeaseOrder（租借订单）

MongoDB 集合，记录每笔租借的全生命周期数据。

| 字段 | 含义 | 备注 |
|------|------|------|
| `OrderNo` | 系统订单号 | 格式 `ZJ{MallID}` + 8位自增数字 |
| `RefOrderNo` | 物联网平台订单号 | 对接 AnyMallCard |
| `UFOrderNo` | 使用费支付单号 | 格式 `U{OrderNo}` 或附加后缀防重 |
| `DeviceType` | 设备类型 | LeaseDeviceTypeEnum |
| `SubDeviceType` | 储物柜类型 | 1/2/3（大/中/小），仅 type=4 时有效 |
| `DeviceNo` | 设备编号 | 扫码获得 |
| `SubDeviceNo` | 子设备编号（柜门号） | 物联网平台返回 |
| `CabinetNo` | 柜子编号 | 物联网平台返回 |
| `ReturnType` | 归还方式（冗余自物品配置） | |
| `ServiceType` | 收费方式（冗余自物品配置） | |
| `ServiceChargeList` | 使用费配置快照 | 冗余自物品配置，防止配置变更影响历史计费 |
| `StartTime` / `EndTime` | 租借开始/结束时间 | 物联网平台返回 |
| `UseMinutes` | 使用时长（分钟） | 物联网平台返回 |
| `LeaseAddress` | 取借地址 | |
| `RemandAddress` | 归还地址 | |
| `OrderStatus` | 订单状态 | LeaseOrderStatusEnum，见状态机 |
| `UserID` / `Mobile` / `CardNo` | 用户信息（冗余） | |
| `CardTypeID` / `CardTitle` / `CardLevel` | 下单时卡级快照 | 用于会员权益计算 |
| `PayOrderID` / `PayAmount` / `PayTime` | 押金支付信息 | |
| `RefundOrderID` / `RefundTime` | 押金退款信息 | |
| `UFPayOrderID` / `UFPayAmount` / `UFOrderAmount` | 使用费支付信息 | |
| `UFRefundOrderID` | 使用费退款ID | |
| `HasMemberDiscount` | 是否使用了会员权益抵扣 | |
| `DiscountDuration` / `DiscountAmount` | 会员抵扣时长/金额 | |
| `UFPayBonus` / `BonusDeductionAmount` / `BonusRefID` | 积分抵扣信息 | |
| `BonusStatus` | 积分操作状态 | -1=失败, 1=成功, 2=已退回 |
| `UUID` | 客户端唯一ID | 未登录用户的设备标识 |
| `CreatePaymentTime` | 创建支付单时间 | 用于超时判断（15分钟） |

---

### HJLeaseDeductionRecord（抵扣记录）

MongoDB 集合，记录每笔积分或会员权益抵扣明细。

| 字段 | 含义 |
|------|------|
| `OrderNo` | 关联订单号 |
| `UserID` | 用户ID |
| `Type` | 抵扣类型：1=积分抵扣, 2=会员权益抵扣 |
| `Amount` / `TimeMinute` | 抵扣金额/抵扣时长 |
| `DeductionAmount` / `DeductionBonus` | 积分换算金额/消耗积分 |
| `RefID` | 积分抵扣幂等ID |
| `Status` | 状态：1=成功 |

---

### HJLeaseOrderTask（异步开锁任务）

当创建物联网订单超时，写入此集合，由定时任务轮询查询结果（最多重试 7 次，间隔约 3 秒）。

---

### HJLeaseOrderMsgTask（消息催付任务）

当用户归还物品后产生待付使用费，写入此集合。定时任务在 24 小时、72 小时后各推送一次催付消息（最多 2 次）。

---

## 实体关联关系

```
HJLeaseItem（物品配置，1:1 商场×设备类型）
  ├─ DepositAmountConfigs: List<CardDepositAmountConfig>（按卡级差异化押金）
  └─ ServiceChargeList: List<ServiceChargeConfig>（使用费，含按柜型/时长/上限）
       └─ ServiceAmountConfigs: List<CardServiceAmountConfig>（会员专属抵扣）

HJLeaseOrder（订单，N:1 用户，N:1 商场）
  ├─ MallID + DeviceType → HJLeaseItem        查物品配置（实时查+快照冗余）
  ├─ RefOrderNo → AnyMallCard.OrderNo         物联网平台订单
  ├─ PayOrderID → 支付中心.PayOrder           押金支付单
  ├─ UFPayOrderID → 支付中心.PayOrder         使用费支付单
  └─ UserID/UUID                               登录用户 or 匿名 UUID

HJLeaseDeductionRecord（抵扣记录，N:1 订单）
  └─ OrderNo → HJLeaseOrder.OrderNo

HJLeaseOrderTask（异步开锁任务，1:1 订单）
  └─ OrderNo → HJLeaseOrder.OrderNo

HJLeaseOrderMsgTask（催付消息任务，1:1 订单）
  └─ OrderNo → HJLeaseOrder.OrderNo

OrderConciseOperateLog（操作日志，共享集合）
  ├─ SourceTable = HJLeaseOrder 全类名
  └─ SourceNo = OrderNo
```

---

## 订单状态机

```
用户扫码发起租借
        │
        ▼
【需要归还 ReturnType=1】
        │
        ├── 押金 > 0 ──────────────► WAIT_PAY (3)：待支付押金
        │                                │
        │                   支付成功（回调/定时轮询）
        │                                ▼
        │                           WAIT_LEND (5)：待出借
        │                                │
        │                     调物联网平台创建订单
        │                      ┌──────────────────┐
        │                   成功                 超时/失败
        │                      │                    │
        │                      ▼           OPEN_DEVICE_TIMEOUT(13) / 退款
        │                 WAIT_REMAND (6)：已出借待归还
        │                      │
        │               物品归还（物联网回调）
        │                      ▼
        │                 WAIT_UF_PAY (7)：已归还待支付使用费
        │                      │
        │          使用费=0                 使用费>0
        │              │                      │
        │     REFUNDING(9)：退押金中    UF_PAYING(8)：使用费支付中
        │              │                      │
        │       退款回调成功            使用费支付成功
        │              ▼                      ▼
        │           SUCCESS(1)           REFUNDING(9)→SUCCESS(1)
        │
        └── 押金 = 0 ──────────────► WAIT_LEND(5) 直接开锁 → WAIT_REMAND(6)

【无需归还 ReturnType=0】
        │
        ├── 使用费 > 0 ─────────────► WAIT_PAY_USE_FEE (4)：待支付使用费
        │                                │
        │                   支付成功（回调/定时轮询）
        │                                ▼
        │                           WAIT_LEND (5)：待出借 → SUCCESS(1)
        │
        └── 使用费 = 0 ─────────────► WAIT_LEND(5) 直接开锁 → SUCCESS(1)

异常状态：
  CLOSE (2)：订单取消/超时关闭/开锁失败
  LOSS (11)：管理员标记遗失
  REFUND_FAILED (10)：押金退款失败
  CLOSE_REFUND_FAILED (12)：异常关单后押金退款失败
  OPEN_DEVICE_TIMEOUT (13)：开锁超时（写入 Task 表重试）
  PAYING_USE_FEE (14)：无需归还、使用费支付中（支付单已创建，前端轮询）
```

---

## C端接口清单

路径前缀：`/HJLease`，认证模式为 `ON_DEMAND`（有登录取登录信息，无登录取 UUID）。

| 接口 | 功能 | 关键逻辑 |
|------|------|---------|
| `POST /GetLeaseItemDetail` | 查询物品+设备状态 | 调 AnyMallCard.GetDeviceStatus，返回可用数量、区域、柜型库存 |
| `POST /GetCabinetInfo` | 查询储物柜各型可用数量 | 调 AnyMallCard.GetDeviceStatus |
| `POST /LeaseItem` | 发起租借 | 核心下单流程，见下方详细说明 |
| `POST /OpenCabinet` | 储物柜开锁/归还 | 调 AnyMallCard.DeviceOpen |
| `POST /ReturnUmbrella` | 雨伞归还开锁 | 调 AnyMallCard.ReturnUmbrella |
| `POST /CanUseNumber` | 各类设备可用数量 | 调 AnyMallCard.CanUseNumber |
| `POST /GetDeviceList` | 区域设备列表（已废弃） | |
| `POST /GetAreaDevices` | 按设备类型查区域设备 | 调 AnyMallCard.GetAreaDevices |
| `POST /GetAreaList` | 区域列表 | 调 AnyMallCard.GetAreaList |
| `POST /OrderCount` | 当前进行中订单数量 | 含 WAIT_PAY/WAIT_LEND/WAIT_REMAND/WAIT_UF_PAY |
| `POST /GetLeaseOrder` | 我的订单列表 | 分页；同时触发 UUID↔UserID 绑定 |
| `POST /GetLeaseOrderDetail` | 订单详情 | 实时计算使用时长和待付使用费 |
| `POST /CancelLeaseOrder` | 取消订单 | 仅限 WAIT_PAY / WAIT_PAY_USE_FEE |
| `POST /GetLeaseDescription` | 获取文案配置 | type: 1=介绍, 2=协议, 3=使用说明, 4=费用说明, 5=结束说明 |
| `POST /PayAmountByOrderNo` | 支付押金/使用费 | 核心支付流程，见下方详细说明 |
| `POST /PreUsageFee` | 预估使用费 | 含会员权益抵扣和积分抵扣预算 |

---

## 核心业务流程

### 1. 租借下单流程（LeaseItem）

```
1. 分布式锁防并发（key: HJ_Lease:{MallID}_{UserID}_{DeviceNo}）
2. 查询会员卡（有卡才可租借）
3. 防重校验：查是否存在 WAIT_PAY/WAIT_LEND/WAIT_REMAND 等进行中订单
4. 查物品配置（Status=1 上架）
5. 调 AnyMallCard.CheckCabinetCreateOrder 校验设备可租
6. 创建本地订单（OrderNo = ZJ{MallID} + 8位自增）
7. 分支处理：
   ├── 无需归还(ReturnType=0) + 按次收费
   │     ├── 使用费>0 → WAIT_PAY_USE_FEE，返回前端去支付
   │     └── 使用费=0 → WAIT_LEND → 调 AnyMallCard 创建订单
   │           ├── 成功 → SUCCESS
   │           └── 超时 → OPEN_DEVICE_TIMEOUT（写 Task 重试）
   └── 需归还(ReturnType=1) + 押金配置
         ├── 押金=0  → WAIT_LEND → 调 AnyMallCard 创建订单
         │     ├── 成功 → WAIT_REMAND
         │     └── 超时 → OPEN_DEVICE_TIMEOUT
         └── 押金>0  → 创建支付中心押金支付单（支付类型37，15分钟有效）
               ├── 成功 → WAIT_PAY，返回 PayOrderID
               └── 失败 → CLOSE
```

### 2. 支付押金/使用费流程（PayAmountByOrderNo）

```
押金支付（WAIT_PAY）：直接返回已有 PayOrderID

使用费支付（WAIT_UF_PAY / WAIT_PAY_USE_FEE）：
  1. 查支付中心：若已有有效支付单则复用
  2. 计算使用费：
     ├── ServiceType=0（按次）→ 直接取配置金额
     └── ServiceType=1（按时长）→ 向上取整计算 + MaxMoney 封顶 + FreeTimeMinute 免费
  3. 会员权益抵扣（可选）：
     ├── 按时长：抵扣 N 分钟，剩余时长重新计价
     └── 按次：直接减免固定金额
     └── 限次校验：CumulativeDays 内 HasMemberDiscount 订单数 < MemberLimit
  4. 积分抵扣（可选）：
     - 调用 ClientUser.ModifyVipBonus 扣积分
     - 失败则回滚，订单回到 WAIT_UF_PAY
  5. 使用费=0 → 直接完结（退押金 or SUCCESS）
  6. 使用费>0 → 创建使用费支付单
     ├── 无需归还订单 → PAYING_USE_FEE
     └── 已归还订单   → UF_PAYING
```

### 3. 归还完结流程（物联网回调 LeaseOrderNotify）

```
物联网平台 POST /HJLease/LeaseOrderNotify
  → 分布式锁
  → 校验订单状态 WAIT_REMAND
  → 更新 StartTime/EndTime/UseMinutes/RemandAddress
  → 计算 UFOrderAmount（同 PayAmountByOrderNo 中的计费逻辑）
  → 无需归还物品（ReturnType=0）→ SUCCESS
  → 需归还物品（ReturnType=1）：
      ├── 使用费=0 → REFUNDING → 退押金 → SUCCESS
      └── 使用费>0 → WAIT_UF_PAY + 推送催付消息 + 写 MsgTask
```

### 4. 支付回调流程（ZJPayNotify / ZJUPayNotify）

```
支付中心异步回调：
  1. 幂等校验（Redis 锁 + 订单状态）
  2. 押金支付成功（WAIT_PAY → 创建物联网订单 → WAIT_REMAND or OPEN_DEVICE_TIMEOUT）
  3. 使用费支付成功：
     ├── 无需归还（WAIT_PAY_USE_FEE/PAYING_USE_FEE）→ 创建物联网订单 → SUCCESS
     └── 已归还（UF_PAYING）→ SUCCESS，若有押金则退押金 → REFUNDING
```

---

## 定时任务

| 任务方法 | 触发接口 | 执行频率 | 功能 |
|---------|---------|---------|------|
| `leaseOrderTask` | `/HJLease/LeaseOrderTask` | 约 3 秒 | 查询 WAIT_LEND 订单的物联网状态，最多重试 7 次，成功则更新为 WAIT_REMAND/SUCCESS |
| `leaseOrderExpire` | `/HJLease/LeaseOrderExpire` | 定时 | 关闭 15 分钟未支付的 WAIT_PAY/WAIT_PAY_USE_FEE 订单；UF_PAYING 超时回退为 WAIT_UF_PAY |
| `leaseOrderMessageTask` | `/HJLease/LeaseOrderMessageTask` | 定时 | 催付消息推送（24h 首次，72h 再次，最多 2 次） |
| `queryPaymentCenterOrder` | `/HJLease/QueryPaymentCenterOrder` | 定时 | 主动轮询支付中心（创建 3~15 分钟内的支付单），补偿处理支付结果 |

---

## MP后台接口清单

路径前缀：`/HJLease`

| 接口 | 权限点 | 功能 |
|------|--------|------|
| `POST /GetLeaseItemList` | `HJLeaseList` | 物品配置列表 |
| `POST /GetLeaseItemDetail` | `HJLeaseList` | 物品配置详情 |
| `POST /ChangeLeaseItemStatus` | `HJLeaseItem` | 修改物品上下架状态 |
| `POST /UpdateLeaseItem` | `HJLeaseItem` | 保存/更新物品配置（含费用、押金、会员抵扣设置） |
| `POST /GetLeaseOrderList` | `HJLeaseItemOrder` | 租借订单列表 |
| `POST /LossByAdmin` | `HJLeaseItemOrderLoss` | 管理员标记物品遗失（→ LOSS） |
| `POST /RemandByAdmin` | `HJLeaseItemOrderRemand` | 管理员手动操作归还结单（WAIT_LEND/WAIT_REMAND → 计费结单） |
| `GET /ExportLeaseOrderList` | `HJLeaseItemOrderExport` | 导出订单列表（.xlsx） |
| `POST /GetLeaseOrderLogs` | `HJLeaseItemOrder` | 查看订单操作日志 |
| `POST /QueryLeaseOrderInfo` | `HJLeaseItemOrder` | 手动更新订单信息（测试/修复用） |

### 权限点常量（PermissionList.java）

| 常量 | 权限点 code |
|------|------------|
| `HJ_LEASE_LIST` | `HJLeaseList` |
| `HJ_LEASE_ITEM` | `HJLeaseItem` |
| `HJ_LEASE_ITEM_ORDER` | `HJLeaseItemOrder` |
| `HJ_LEASE_ITEM_ORDER_EXPORT` | `HJLeaseItemOrderExport` |
| `HJ_LEASE_ITEM_ORDER_LOSS` | `HJLeaseItemOrderLoss` |
| `HJ_LEASE_ITEM_ORDER_REMAND` | `HJLeaseItemOrderRemand` |

---

## 外部依赖

| 依赖服务 | 接口/方法 | 用途 |
|---------|---------|------|
| 物联网平台 `ThirdApi.AnyMallCard` | `GetDeviceStatus` | 查设备状态、柜型可用数量 |
| 物联网平台 `ThirdApi.AnyMallCard` | `CheckCabinetCreateOrder` | 下单前校验设备是否可租 |
| 物联网平台 `ThirdApi.AnyMallCard` | `CreateDeviceOrder` | 创建物联网订单（开锁） |
| 物联网平台 `ThirdApi.AnyMallCard` | `GetDeviceOrder` | 定时任务查询开锁结果 |
| 物联网平台 `ThirdApi.AnyMallCard` | `DeviceOpen` | 储物柜手动开锁/归还 |
| 物联网平台 `ThirdApi.AnyMallCard` | `ReturnUmbrella` | 雨伞归还开锁 |
| 物联网平台 `ThirdApi.AnyMallCard` | `CanUseNumber` | 查各类型可用数量 |
| 物联网平台 `ThirdApi.AnyMallCard` | `GetAreaDevices` | 按类型查区域设备 |
| 物联网平台 `ThirdApi.AnyMallCard` | `GetAreaList` | 查区域列表 |
| 支付中心 `ClientPay` | `createOrder` | 创建押金/使用费支付单（支付类型37，15分钟有效期） |
| 支付中心 `ClientPay` | `createRefund` | 退还押金 |
| 支付中心 `ClientPay` | `orderStateQuery` | 定时轮询支付状态 |
| 用户服务 `ClientUser` | `getMallCard` | 查询会员卡（下单必须有卡） |
| 用户服务 `ClientUser` | `ModifyVipBonus` | 扣/退积分 |
| 消息中心 `MessageCenterClient` | `sendMessage` | 推送催付消息 |
| Redis | `getLock / remove` | 分布式锁防并发 |
| 自增ID | `AutoIncrementedStringRepository` | 生成订单号（前缀 `ZJ{MallID}`） |

**分布式锁 Key 格式：**

| 场景 | Key 格式 |
|------|---------|
| 发起租借 | `HJ_Lease:{MallID}_{UserID}_{DeviceNo}` |
| 物联网回调 | `HJ_Lease_Order_Notify:{MallID}_{OrderNo}` |
| 定时任务 | `HJ_Lease_Order_Task:{MallID}_{OrderNo}` |
| 支付超时任务 | `HJ_Lease_Order:{MallID}_{OrderNo}` |
| 消息催付任务 | `HJ_Lease_Order_Msg_Task:{MallID}_{OrderNo}` |
| 支付中心轮询 | `HJ_Lease_Payment_Order:{MallID}_{OrderNo}` |

---

## 关键设计说明

**匿名用户支持**
用户未登录时以 `UUID`（客户端设备ID）创建订单。用户登录后调用订单列表接口时，若 UUID 和 UserID 同时存在，系统自动将该 UUID 下的历史订单绑定到 UserID（`bindUserIDWithUUID`），实现订单认领。

**物联网订单异步重试**
创建物联网订单时若 AnyMallCard 响应超时，订单状态标记为 `WAIT_LEND` 并写入 `HJLeaseOrderTask`。定时任务（约每 3 秒）轮询查询结果，最多重试 7 次；超过则标记为 `OPEN_DEVICE_TIMEOUT`，需人工处理。

**使用费配置快照冗余**
下单时将 `ServiceChargeList` 从物品配置中复制到订单实体，防止后台修改配置后影响历史订单的计费结算。

**支付双保险**
- **被动**：支付中心回调推送支付结果（`ZJPayNotify` / `ZJUPayNotify`）
- **主动**：定时任务 `queryPaymentCenterOrder` 对创建 3~15 分钟内的支付单主动查询，防止回调丢失

**积分抵扣失败回滚**
调用 `ClientUser.ModifyVipBonus` 扣积分失败或超时时，订单回退为 `WAIT_UF_PAY`，记录 `BonusStatus=-1`，用户可重新发起支付（此时积分会重新扣减）。

**使用费封顶与免费时长**
`ServiceChargeConfig.MaxMoney` 设置最大收费上限；`FreeTimeMinute` 设置免费使用时长。两者同时生效：先判断是否在免费时长内，在则 0 元；超出部分按单位计费，结果再与上限比较取小值。