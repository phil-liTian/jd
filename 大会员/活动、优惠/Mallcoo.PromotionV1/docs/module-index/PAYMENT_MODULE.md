# 支付模块索引

**模块名称：** 支付管理模块  
**最后更新：** 2026-06-18  
**负责人：** [待指定]

---

## 模块概述

支付模块负责与支付中心对接，处理订单支付、退款、积分扣除等支付相关功能。本模块主要通过外部服务客户端实现。

---

## 功能清单

| 功能 | 描述 | 状态 |
|------|------|------|
| 创建支付 | 创建支付订单 | ✅ 已实现 |
| 支付查询 | 查询支付状态 | ✅ 已实现 |
| 积分扣除 | 扣除用户积分 | ✅ 已实现 |
| 积分返还 | 退还用户积分 | ✅ 已实现 |
| 申请退款 | 发起退款请求 | ✅ 已实现 |
| 退款查询 | 查询退款状态 | ✅ 已实现 |

---

## 外部服务依赖

### Mc.PayCenter.Client

**职责：** 支付中心客户端，处理支付和退款

**主要方法：**
- `CreatePayOrder` - 创建支付订单
- `QueryPayOrder` - 查询支付订单
- `Refund` - 发起退款
- `QueryRefund` - 查询退款状态

**配置：**
```json
{
  "Pay_Url": "支付中心接口地址"
}
```

---

### Mc.ClientUser.Service.Client

**职责：** 用户中心客户端，处理积分操作

**主要方法：**
- `GetMallCardAsync` - 获取用户会员卡（含积分）
- `DeductBonusAsync` - 扣除积分
- `ReturnBonusAsync` - 返还积分

**相关文件：**
- `ActivityService.cs` (积分扣除逻辑)
- `ActivitySecondService.cs` (积分返还逻辑)

---

## 支付类型说明

### 枚举：PromotionPayType

| 值 | 名称 | 说明 |
|----|------|------|
| Free | 免费 | 无需支付 |
| AllBonus | 全积分 | 使用积分支付 |
| AllMoney | 全现金 | 使用现金支付 |
| Mixed | 混合支付 | 积分+现金 |

---

### 支付流程对应

```
免费活动
    └─ 直接报名成功，无支付流程

全积分活动
    ├─ 验证积分余额
    ├─ 调用积分扣除接口
    └─ 扣除成功后报名成功

全现金活动
    ├─ 创建支付订单
    ├─ 用户完成支付
    └─ 支付成功后报名成功

混合支付活动
    ├─ 验证积分余额
    ├─ 扣除积分
    ├─ 创建现金支付订单
    ├─ 用户完成现金支付
    └─ 支付成功后报名成功
```

---

## 核心业务流程

### 1. 积分支付流程

```
[Service] ActivityService.ActivitySignUp()
    ↓ 判断支付类型
[Service] 检查积分余额
    └─ ClientUser.Service.Client.GetMallCardAsync()
    ↓ 积分充足
[Service] 扣除积分
    └─ ClientUser.Service.Client.DeductBonusAsync()
    ↓ 扣除成功
[Repository] 更新订单状态
    └─ PromotionOrderRepo.UpdateAsync()
        (BonusStatus = DeductingSuccess)
    ↓
[Service] 创建报名记录
```

**涉及文件：**
- `ActivityService.cs` (ActivitySignUp方法)

---

### 2. 现金支付流程

```
[Service] ActivityService.ActivitySignUp()
    ↓ 判断支付类型
[Service] 创建支付订单
    └─ PayCenter.Client.CreatePayOrder()
    ↓ 返回支付参数
[前端] 用户完成支付
    ↓ 支付完成回调
[Service] 支付回调处理
    ↓ 更新订单状态
    └─ PromotionOrderRepo.UpdateAsync()
        (PayStatus = PaySuccess)
    ↓
[Service] 创建报名记录
```

**涉及文件：**
- `ActivityService.cs` (ActivitySignUp方法)
- `appsettings.json` (Pay_Url配置)

---

### 3. 退款流程

```
[Service] ActivitySecondService.RefundOrder()
    ↓ 验证退款条件
[Service] 判断支付类型
    ├─ 全积分 → 退还积分
    ├─ 全现金 → 发起退款
    └─ 混合 → 退还积分 + 发起退款
    ↓
[Service] 退还积分
    └─ ClientUser.Service.Client.ReturnBonusAsync()
    ↓
[Service] 发起现金退款
    └─ PayCenter.Client.Refund()
    ↓ 退款成功
[Repository] 更新订单状态
    └─ PromotionOrderRepo.UpdateAsync()
    ↓
[Service] 取消报名记录
```

**涉及文件：**
- `ActivitySecondService.cs` (RefundOrder方法)
- `ActivityService.cs` (RefundDiscount方法)

---

## 支付状态说明

### 积分状态：PromotionBonusStatus

| 值 | 名称 | 说明 |
|----|------|------|
| UnDeduct | 未扣除 | 初始状态 |
| Deducting | 扣除中 | 处理中 |
| DeductingSuccess | 扣除成功 | 积分已扣除 |
| DeductingFail | 扣除失败 | 扣除失败 |

---

### 支付状态：PromotionPayState

| 值 | 名称 | 说明 |
|----|------|------|
| UnPay | 未支付 | 初始状态 |
| Paying | 支付中 | 处理中 |
| PaySuccess | 支付成功 | 支付完成 |
| PayFail | 支付失败 | 支付失败 |

---

## 配置项

### appsettings.json

```json
{
  "Pay_Url": "https://pay.mallcoo.cn/api",
  "CompletePay_Url": "https://clientapp.mallcoo.cn/pay/complete",
  "Pay_ExpireMintues": 30
}
```

### Util/WebConfig.cs

```csharp
public static string Pay_Url { get; set; }
public static string CompletePay_Url { get; set; }
public static int Pay_ExpireMintues { get; set; }
```

---

## 与其他模块的关系

```
支付模块
    ├─ 订单模块 (订单支付/退款)
    ├─ 活动模块 (报名支付)
    ├─ 优惠模块 (领券支付)
    ├─ 支付中心 (外部服务)
    └─ 用户中心 (积分操作)
```

---

## 修改指南

### 新增支付方式

1. 在 `PromotionPayType` 枚举添加新类型
2. 在 `ActivityService.ActivitySignUp()` 添加支付处理逻辑
3. 在订单创建逻辑中处理新支付类型
4. 在 `ActivitySecondService.RefundOrder()` 添加退款逻辑

### 修改支付超时时间

1. 修改 `appsettings.json` 中的 `Pay_ExpireMintues`
2. 或在 `WebConfig.cs` 中修改默认值

### 新增支付回调处理

1. 在 API 层添加回调接口
2. 验证签名和订单状态
3. 更新订单状态
4. 发送异步通知

---

## 常见问题

### Q1: 积分扣除后报名失败？

**原因：** 积分已扣除但后续流程失败  
**解决：** 检查是否有补偿机制，确保积分返还

### Q2: 支付成功但订单状态未更新？

**原因：** 支付回调未正确处理  
**解决：** 检查支付回调接口和日志

### Q3: 退款后积分未返还？

**原因：** 退款流程中积分返还逻辑未执行  
**解决：** 检查 `ActivitySecondService.RefundOrder()` 中的积分返还逻辑

---

## 安全注意事项

1. **支付回调验证：** 必须验证回调签名
2. **幂等性：** 支付和退款操作必须支持幂等
3. **金额校验：** 退款金额不能超过支付金额
4. **日志记录：** 所有支付操作需记录详细日志
5. **异步处理：** 支付回调建议异步处理后续业务

---

## 相关文档

- [项目结构文档](../architecture/PROJECT_STRUCTURE.md)
- [订单模块索引](./ORDER_MODULE.md)
- [活动模块索引](./ACTIVITY_MODULE.md)
