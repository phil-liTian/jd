# 订单模块索引

**模块名称：** 订单管理模块  
**最后更新：** 2026-06-18  
**负责人：** [待指定]

---

## 模块概述

订单模块负责活动报名订单、优惠券领取订单的创建、查询、支付、退款等全生命周期管理。

---

## 功能清单

| 功能 | 描述 | 状态 |
|------|------|------|
| 订单创建 | 创建报名/领取订单 | ✅ 已实现 |
| 订单查询 | 查询订单详情和列表 | ✅ 已实现 |
| 订单支付 | 支付中心对接支付 | ✅ 已实现 |
| 订单退款 | 申请退款和退款处理 | ✅ 已实现 |
| 订单取消 | 取消未支付订单 | ✅ 已实现 |
| 订单统计 | 订单数据统计 | ✅ 已实现 |

---

## 文件索引

### 实体层 (ActivityEntity)

| 文件 | 路径 | 职责 |
|------|------|------|
| PromotionOrder.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 活动报名订单实体 |
| (相关) PromotionSign.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 报名记录（关联订单） |

---

### 数据访问层 (Repository)

| 文件 | 路径 | 关键方法 | 职责 |
|------|------|----------|------|
| **PromotionOrderRepo.cs** | `Mc.Mall.ClientApp.Repository/` | 核心订单仓储 ||
| | | `GetOrderBySomeID` | 按条件查询订单 |
| | | `UserIdentityIsExists` | 检查身份证是否使用 |
| | | `GetListByUserID` | 查询用户订单列表 |
| PromotionOrderLogRepo.cs | `Mc.Mall.ClientApp.Repository/` | 订单日志管理 |
| PromotionRefundOrderRepo.cs | `Mc.Mall.ClientApp.Repository/` | 退款订单管理 |
| PromotionRefundOrderLogRepo.cs | `Mc.Mall.ClientApp.Repository/` | 退款日志管理 |
| PromotionReceiveOrderRepo.cs | `Mc.Mall.ClientApp.Repository/` | 领取订单管理 |

---

### 服务层 (Service)

| 文件 | 路径 | 关键方法 | 职责 |
|------|------|----------|------|
| **ActivityOrderService.cs** | `Mc.Mall.ClientApp.Service/` | 订单核心业务 ||
| | | `CreateOrder` | 创建订单 |
| | | `GetOrderDetail` | 获取订单详情 |
| | | `GetOrderList` | 获取订单列表 |
| | | `CancelOrder` | 取消订单 |
| | | `RefundOrder` | 退款处理 |
| **ActOrderService.cs** | `Mc.Mall.ClientApp.Service/` | 活动订单服务 | 活动订单处理 |
| **ActivitySecondService.cs** | `Mc.Mall.ClientApp.Service/` | 二期订单服务 ||
| | | `RefundOrder` | 申请退款 |
| | | `GetActivitySignDetail` | 报名详情 |

---

### API 层 (API.HostCore)

| 文件 | 路径 | 接口数量 | 职责 |
|------|------|----------|------|
| **OrderController.cs** | `Controllers/` | 5+ | 订单相关API |
| **ActivityController.cs** | `Controllers/` | 部分订单接口 | 活动订单接口 |

#### 核心接口列表

| 接口方法 | HTTP | 认证 | 功能 | 调用服务 |
|----------|------|------|------|----------|
| `GetOrderDetail` | POST | ✅ | 获取订单详情 | `ActivityOrderService.GetOrderDetail` |
| `GetOrderList` | POST | ✅ | 获取订单列表 | `ActivityOrderService.GetOrderList` |
| `CancelOrder` | POST | ✅ | 取消订单 | `ActivityService.CancelOrder` |
| `RefundOrder` | POST | ✅ | 申请退款 | `ActivitySecondService.RefundOrder` |
| `GetOrderPayState` | POST | ✅ | 支付状态查询 | `ActivityService.GetOrderPayState` |

---

### 契约模型层 (Service.ContractModel)

| 文件 | 路径 | 职责 |
|------|------|------|
| Activity/ActivityPayResultRequest.cs | `Activity/` | 支付结果请求 |
| Activity/ActivityPayResultModelResponse.cs | `Activity/` | 支付结果响应 |
| Activity/CancelActivitySignRequest.cs | `Activity/` | 取消报名请求 |
| QT/GetOrderRealNameRequest.cs | `QT/` | 订单实名请求 |

---

## 订单类型

| 类型 | 枚举值 | 说明 |
|------|--------|------|
| 活动报名订单 | - | 用户报名付费活动产生的订单 |
| 优惠券领取订单 | - | 领取付费优惠券产生的订单 |
| 定制订单 | - | 特殊活动定制订单 |

---

## 订单状态流转

### 活动报名订单

```
待支付 (PayStatus=UnPay)
    ↓ 用户支付
支付成功 (PayStatus=PaySuccess)
    ↓ 报名成功
已完成 (订单完成)
    ↓ 用户申请
退款中 (RefundStatus=Refunding)
    ↓ 退款成功
已退款 (RefundStatus=Refunded)
```

### 支付类型

| 支付类型 | 枚举 | 说明 |
|----------|------|------|
| 免费 | Free | 无需支付 |
| 全积分 | AllBonus | 使用积分支付 |
| 全现金 | AllMoney | 使用现金支付 |
| 混合支付 | Mixed | 积分+现金 |

---

## 核心业务流程

### 1. 订单创建流程

```
[Service] ActivityService.ActivitySignUp()
    ↓ 判断是否需付费
[Service] ActivityOrderService.CreateOrder()
    ↓
[Repository] PromotionOrderRepo.AddAsync()
    ↓ 生成订单号
[Repository] PromotionOrderLogRepo.AddAsync() (记录日志)
    ↓
[外部服务] 调用支付中心（如需支付）
    ↓
返回订单信息
```

**涉及文件：**
- `ActivityService.cs` (ActivitySignUp方法)
- `ActivityOrderService.cs` (CreateOrder方法)

---

### 2. 订单支付流程

```
[前端] 用户发起支付
    ↓
[外部服务] 调用支付中心
    └─ Mc.PayCenter.Client
    ↓ 支付完成回调
[Service] 支付回调处理
    ↓ 更新订单状态
[Repository] PromotionOrderRepo.UpdateAsync()
    ↓
[Repository] PromotionOrderLogRepo.AddAsync()
    ↓ 发送消息队列
[MQ] 发送报名成功消息
```

---

### 3. 退款流程

```
[前端] 用户申请退款
    ↓
[API] ActivityController.RefundOrder()
    ↓
[Service] ActivitySecondService.RefundOrder()
    ↓ 验证退款条件
[Repository] 创建退款订单
    └─ PromotionRefundOrderRepo.AddAsync()
    ↓ 调用支付中心退款
[外部服务] Mc.PayCenter.Client.Refund()
    ↓ 退款成功
[Repository] 更新原订单状态
    └─ PromotionOrderRepo.UpdateAsync()
    ↓
[Repository] 记录退款日志
    └─ PromotionRefundOrderLogRepo.AddAsync()
    ↓ 退还积分（如适用）
[Service] RefundDiscount()
```

**涉及文件：**
- `ActivityController.cs:485-488`
- `ActivitySecondService.cs` (RefundOrder方法)

---

## 配置项

```json
{
  "Pay_Url": "支付中心接口地址",
  "CompletePay_Url": "支付完成回调地址",
  "Pay_ExpireMintues": 30
}
```

---

## 与其他模块的关系

```
订单模块
    ├─ 活动模块 (创建报名订单)
    ├─ 优惠模块 (创建领取订单)
    ├─ 支付中心 (外部服务 - 支付/退款)
    ├─ 用户中心 (外部服务 - 积分扣除/返还)
    └─ 消息队列 (异步通知)
```

---

## 修改指南

### 新增订单类型
1. 修改 `PromotionOrder.cs` 实体添加字段
2. 在 `ActivityOrderService` 添加处理逻辑

### 修改退款逻辑
1. 定位 `ActivitySecondService.RefundOrder()`
2. 修改退款条件验证
3. 修改退款后处理逻辑

### 新增支付方式
1. 在 `PromotionPayType` 枚举添加类型
2. 修改支付逻辑处理新类型
3. 修改订单创建逻辑

---

## 常见问题

### Q1: 订单支付后状态未更新？

**原因：** 支付回调未处理  
**解决：** 检查支付回调接口和订单状态更新逻辑

### Q2: 退款失败？

**原因：** 支付中心退款接口异常或订单状态不允许退款  
**解决：** 检查 `RefundOrder` 方法的验证逻辑和支付中心返回

---

## 相关文档

- [项目结构文档](../architecture/PROJECT_STRUCTURE.md)
- [活动模块索引](./ACTIVITY_MODULE.md)
- [支付模块索引](./PAYMENT_MODULE.md)
