# 荟聚月租车业务文档

## 业务背景

荟聚月租车是为荟聚商场（IKEA 荟聚）用户提供的长期停车服务。用户可在小程序内购买月租车套餐，系统收款后自动同步至第三方停车系统（AnyMallCard），实现车辆长期通行权限的开通、续费和管理。

**核心诉求：**
- 用户在小程序购买月租车套餐，完成支付后自动获得停车场通行权限
- 支持套餐续费（原车牌持续享有服务，避免中断）
- 后台运营人员可查看订单、导出数据、调整配置
- 用户购买前须完成协议授权（知情同意）

---

## 涉及模块

| 模块 | 路径 | 说明 |
|------|------|------|
| C端 Controller | `mc-custom-host-api` → `HJCarController` | 小程序用户接口，路径前缀 `/HJCar` |
| MP端 Controller | `mc-custom-host-mp` → `HuiJuCarController` | 后台管理接口，路径前缀 `/HJCar` |
| 内部服务 Controller | `mc-custom-host-service` → `HuiJuCarController` | 定时任务 + 支付/退款/开票回调 |
| C端 Service | `mc-custom-core` → `HJCarService` | C端核心业务逻辑 |
| MP端 Service | `mc-custom-mpcore` → `HuiJuCarService` | 后台管理业务逻辑 |
| 实体 | `mc-custom-pojo` → `hj/monthCard/` | MongoDB 集合实体 |
| C端 DTO | `mc-custom-contract` → `hjcar/` | 小程序请求/响应 |
| MP端 DTO | `mc-custom-mpcontract` → `huiju/car/` | 后台请求/响应 |

---

## 数据实体

### HJMonthCardOrder（月租车订单）

MongoDB 集合，存储每笔购买记录。

| 字段 | 含义 | 备注 |
|------|------|------|
| `OrderNo` | 订单号 | 格式：`HJ_C{mallID}` + 10位自增数字 |
| `PlateNo` | 车牌号 | 用户购买时填写 |
| `Title` | 套餐名称 | 冗余自配置 |
| `RuleID` | 套餐规则ID | 第三方停车系统的规则标识 |
| `Day` | 套餐时长（天） | 冗余自配置 |
| `StartDate` | 生效开始时间 | 00:00:00 |
| `EndDate` | 生效结束时间 | 23:59:59 |
| `OrderAmount` | 套餐原价（字符串，元） | 展示用 |
| `PayAmount` | 实际支付金额 | BigDecimal |
| `PayTime` | 支付时间 | |
| `PayStatus` | 支付状态 | PayStatusEnum |
| `OrderStatus` | 订单状态 | CarOrderStatusEnum，见下方状态机 |
| `OrderType` | 订单类型 | 0=V1新建，1=V2新建，2=续费 |
| `PayOrderID` | 支付中心支付单ID | |
| `RefundOrderID` | 支付中心退款单ID | |
| `InvoiceNo` | 发票申请单号 | |
| `InvoiceStatus` | 开票状态 | 见下方说明 |
| `UserID` | 用户UID | |
| `Mobile` | 手机号 | MP端展示时脱敏 |
| `CardNo` | 会员卡号 | |
| `MallID` | 商场ID | |

### HJMonthCardConfig（月租车配置）

MongoDB 集合，每个商场一条配置记录，由后台管理员维护。

| 字段 | 含义 |
|------|------|
| `Day` | 单次购买时长（天），全局统一 |
| `Image` | 活动头图URL |
| `Url` | 页面跳转链接 |
| `SysID` | 停车系统标识（传给第三方） |
| `Description` | 协议内容（富文本） |
| `StockLimit` | 库存上限；null 或 0 表示不限制 |
| `MenuList` | 套餐列表（嵌入文档） |

**MenuInfo（嵌套套餐）：**

| 字段 | 含义 |
|------|------|
| `Title` | 套餐名称 |
| `Amount` | 套餐金额（字符串，元） |
| `RuleID` | 第三方停车规则ID |
| `Des` | 套餐须知文字 |

### HJMonthCarAgreementAuth（协议授权记录）

MongoDB 集合，记录用户的购买协议授权。每个用户在同一商场只有一条记录（幂等写入）。

| 字段 | 含义 |
|------|------|
| `UserID` | 用户UID |
| `Mobile` | 手机号 |
| `CardNo` | 会员卡号 |
| `NickName` | 用户昵称（授权时填写） |
| `AuthTime` | 授权时间 |
| `MallID` | 商场ID |

---

## 实体关联关系

```
HJMonthCardConfig（商场配置，1:1 商场）
  └─ MenuList: List<MenuInfo>（嵌入，1:N）

HJMonthCardOrder（订单，N:1 用户，N:1 商场）
  ├─ MallID → HJMonthCardConfig.MallID     按商场查配置
  ├─ RuleID → MenuInfo.RuleID              对应购买的套餐
  └─ UserID/Mobile/CardNo                  冗余自用户体系（ClientUser）

HJMonthCarAgreementAuth（协议授权，1:1 用户+商场）
  └─ UserID + MallID                       幂等键

OrderConciseOperateLog（操作日志，共享集合）
  ├─ SourceTable = HJMonthCardOrder 全类名
  └─ SourceNo = OrderNo              通过订单号关联
```

---

## 订单状态机

```
          下单成功
None ──────────────► WAIT_PAY（待支付）
                         │
              用户取消/支付超时
                         ├──────────────► CLOSE（已取消）
                         │
              支付成功 + 第三方同步成功
                         ▼
                    WAIT_USE（待生效）── 定时任务 StartDate<=now ──► USING（生效中）
                         │                                                │
                  申请退款（仅限待生效）                        定时任务 EndDate<now
                         ▼                                                ▼
                   REFUNDING（退款中）                          SUCCESS（已完成）
                    /         \
       退款回调成功           退款回调失败
            ▼                     ▼
        REFUNDED（已退款）  REFUND_FAILED（退款失败）
```

**特殊状态：**
- `CREATE_REFUND_FAILED`：调用支付中心创建退款单接口失败，需人工介入
- `WAIT_PAY` 订单 15 分钟内未支付 → 定时任务关闭（`CarOrderExpire`）

---

## C端接口清单

路径前缀：`/HJCar`，所有接口需要 `ALWAYS` 登录，除 `GetCarConfig`/`GetMenuInfoConfig` 为 `ON_DEMAND`。

| 接口 | 功能 |
|------|------|
| `POST /GetCarConfig` | 获取配置（头图/套餐列表/协议/库存） |
| `POST /GetMenuInfoConfig` | 获取指定套餐详情 |
| `POST /CreateOrder` | 下单 V1 |
| `POST /CreateOrderV2` | 下单 V2（更细粒度并发控制） |
| `POST /OrderRenewalFee` | 续费（基于生效中订单自动计算起止时间） |
| `POST /ReCreateOrder` | 重新下单（先退款旧待生效订单，再新建） |
| `POST /GetOrderList` | 我的订单列表（分页，支持按状态过滤） |
| `POST /GetOrderDetail` | 订单详情（含 hasRenewal 标记） |
| `POST /CancelOrder` | 取消订单（仅限 WAIT_PAY） |
| `POST /RefundOrder` | 退款（仅限 WAIT_USE 或 CREATE_REFUND_FAILED） |
| `POST /invoicing` | 批量开票 |
| `POST /SaveMonthCarAuth` | 保存协议授权（幂等） |
| `POST /CheckMonthCarAuth` | 查询是否已授权 |

### 下单防重逻辑（V2）

V2 下单对同车牌状态做精细判断，返回不同 bizCode 引导前端跳转：

| 场景 | bizCode | 说明 |
|------|---------|------|
| 已有待支付订单 | 10005 | 去支付页 |
| 已有待生效 + 生效中订单（别人的） | 10006 | 已被购买，无法购买 |
| 只有待生效订单（别人的） | 10008 | 已被购买 |
| 只有生效中订单（别人的） | 10007 | 续费仅限原购买者 |
| 只有生效中订单（自己的） | 10002 | 返回该订单ID，前端跳续费页 |

### 续费约束

一辆车在同一商场同一时期最多有：**一个生效中（USING）+ 一个待生效（WAIT_USE）**，即只能续费一次。

---

## MP后台接口清单

路径前缀：`/HJCar`，均需对应权限点（见下方权限点清单）。

| 接口 | 权限点 | 功能 |
|------|--------|------|
| `POST /GetCarConfig` | `HJ_Month_Car_Config` | 查询配置 |
| `POST /UpdateCarConfig` | `HJ_Month_Car_Config_Edit` | 更新配置（upsert） |
| `POST /GetOrderList` | `HJ_Month_Car_Order_List` | 订单列表（支持手机号/车牌/卡号/订单号/状态筛选） |
| `GET /ExportOrderList` | `HJ_Month_Car_Order_List_Export` | 导出订单列表（.xlsx） |
| `POST /GetOrderLogs` | `HJ_Month_Car_Order_List` | 查看订单操作日志 |
| `POST /GetMonthCarAuthList` | `HJ_Month_Car_Agreement_Auth_List` | 协议授权列表 |
| `GET /ExportMonthCarAuthList` | `HJ_Month_Car_Agreement_Auth_Export` | 导出协议授权列表 |

> MP端列表接口对手机号字段启用了 `@Desensitized(type=PermissionType.Mobile)` 动态脱敏。

---

## 内部服务接口

路径前缀：`/HJCar`，由定时任务或第三方回调触发，不对外暴露。

| 接口 | 触发方式 | 功能 |
|------|---------|------|
| `POST /CarOrderExpire` | 定时任务 | 取消 15 分钟内未支付的 WAIT_PAY 订单（通过支付中心确认状态） |
| `POST /ChangeOrderStatus` | 定时任务（每晚） | WAIT_USE→USING（StartDate<=now），USING→SUCCESS（EndDate<now） |
| `POST /PayNotify` | 支付中心回调 | 支付成功：更新订单 → 同步第三方停车系统 |
| `POST /RefundNotify` | 支付中心回调 | 退款成功/失败：更新订单状态 |
| `POST /InvoiceCenterNotify` | 发票中心回调 | 更新开票状态 |

### 支付回调核心流程（PayNotify）

```
1. 幂等校验（Redis锁 + 订单状态校验，防重复回调）
2. 金额校验
3. 若订单已超时关闭（CLOSE）→ 立即退款
4. 正常流程：订单状态 WAIT_PAY → WAIT_USE
5. 同步第三方停车系统：
   ├─ orderType=2（续费）→ 调 RenewalLongUser
   └─ orderType=1/0（新建）→ 查历史完成订单
       ├─ 有历史 → AddUserInfo(op=2, 删除) + AddUserInfo(op=0, 新增)
       └─ 无历史 → AddUserInfo(op=0, 新增)
6. 第三方同步失败（bizCode=2）→ 立即退款，订单变 REFUNDING 或 CREATE_REFUND_FAILED
```

---

## 外部依赖

| 依赖服务 | 接口 | 用途 |
|---------|------|------|
| 支付中心 `ClientPay` | `createOrder` | 创建支付单（支付类型38，有效期15分钟） |
| 支付中心 `ClientPay` | `createRefund` | 发起退款 |
| 支付中心 `ClientPay` | `orderStateQuery` | 定时任务轮询支付状态 |
| 停车系统 `ThirdApi.AnyMallCard` | `GetCarInfo` | 查询车辆是否在场（在场则拒绝购买） |
| 停车系统 `ThirdApi.AnyMallCard` | `AddUserInfo(op=0)` | 新增长期车记录 |
| 停车系统 `ThirdApi.AnyMallCard` | `AddUserInfo(op=2)` | 删除长期车记录 |
| 停车系统 `ThirdApi.AnyMallCard` | `RenewalLongUser` | 续费长期车 |
| 发票中心 `InvoiceClient` | `createInvoiceOrder` | 创建开票申请 |
| 发票中心 `InvoiceClient` | `queryInvoiceOrder` | 查询开票状态 |
| Redis | `getLock / remove` | 分布式锁（防并发下单、防重复回调） |
| 自增ID | `AutoIncrementedStringRepository` | 生成订单号 |

---

## 权限点清单

文件：`mc-custom-host-mp/.../PermissionList.java`

| 常量名 | 权限点 code | 描述 | 测试 ID | 生产 ID |
|--------|------------|------|--------|--------|
| `HJ_Month_Car_Config` | `HJ_Month_Car_Config` | 月租车配置-查看 | 5099 | 4846 |
| `HJ_Month_Car_Config_Edit` | `HJ_Month_Car_Config_Edit` | 月租车配置-编辑 | 5100 | 4847 |
| `HJ_Month_Car_Order_List` | `HJ_Month_Car_Order_List` | 月租车订单-列表查看/操作日志 | 5101 | 4848 |
| `HJ_Month_Car_Order_List_Export` | `HJ_Month_Car_Order_List_Export` | 月租车订单-导出 | 5102 | 4849 |
| `HJ_Month_Car_Agreement_Auth_List` | `HJ_Month_Car_Agreement_Auth_List` | 月租车协议授权-列表查看 | 5826 | 5342 |
| `HJ_Month_Car_Agreement_Auth_Export` | `HJ_Month_Car_Agreement_Auth_Export` | 月租车协议授权-导出 | 5827 | 5343 |

权限平台分组：测试 `荟聚相关定制` groupId=3843，生产 `荟聚定制` groupId=3629（siteId=76）

> 注意：`GetMonthCarAuthList` 和 `ExportMonthCarAuthList` 接口的 `@CheckPermission` 目前被注释掉，权限控制暂未生效，待确认后补充。

---

## 开票状态说明

开票状态无独立枚举，硬编码在 Response 转换逻辑中：

| 值 | 含义 |
|----|------|
| 1 | 预下单成功 |
| -1 | 预下单超时 |
| -4 | 申请失败 |
| 2 | 开票中 |
| 3 | 开票成功 |
| -3 | 开票失败 |

---

## 关键设计说明

**"先收钱再同步"原则**
第三方停车系统的同步调用点在支付回调（`PayNotify`），而非用户下单时。保证支付成功才开通权限，同步失败则自动退款。

**同车牌历史记录清理**
续费（`orderType=2`）通过 `RenewalLongUser` 更新有效期。新建订单（`orderType=1/0`）若该车牌有历史完成订单，先调 `AddUserInfo(op=2)` 删除旧记录，再调 `AddUserInfo(op=0)` 写入新记录，避免停车系统中存在重复记录。

**双版本下单共存**
V1（`CreateOrder`）保留向后兼容，V2（`CreateOrderV2`）在车牌维度增加了独立的分布式锁，并返回更精细的 bizCode，指导前端跳转到正确页面（续费/等待/购买）。
