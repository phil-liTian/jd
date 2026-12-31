# 退款状态异常修复设计

日期：2026-06-18

## 背景

退款系统在分批退款 + 多次申请场景下出现两个独立 bug：

1. 同一退款单的 `OrderItem` 状态写入重复，`RefundOrder` 被写库 N 次（N = OrderItem 数量）
2. 已审核通过/已退款的 `OrderItem.RefundStatus` 被异步任务覆盖为 `AuditFail(30)`，表现为"已退款变回待退款"

两个 bug 分两个 PR 修复。

---

## Bug 1 — `doRefundAudit` 循环内重复写 `RefundOrder`

### 根本原因

`OrderBusiness.doRefundAudit`（mc-tuan-mp-core）对多个 `OrderItem` 做循环时，每次迭代都调用 `orderService.refundSuccess(orderItem, orderItemLog, refundOrder, refundOrderLog)`。该方法内部每次都执行 `VersionUtil.updateVersion(refundOrder)` + `refundOrderRep.updateOrder(refundOrder)`，导致同一退款单被写库 N 次，version 累加 N 次。在并发或分批退款场景下，多次写入互相覆盖，引发状态和日志重复。

### 改动范围

- `mc-tuan-mp-core/.../service/OrderBusiness.java`：`doRefundAudit` 方法
- `mc-tuan-mp-core/.../service/OrderService.java`：新增 `refundSuccessBatch` 方法

### 设计

**改动前：**

```java
for (OrderItem orderItem : orderItems) {
    // 修改 orderItem、refundOrder 状态
    orderService.refundSuccess(orderItem, orderItemLog, refundOrder, refundOrderLog);
    // ↑ refundOrder 每次迭代都写库
}
```

**改动后：**

```java
List<OrderItem> updatedOrderItems = new ArrayList<>();
List<OrderItemLog> orderItemLogs = new ArrayList<>();

// 循环外初始化 refundOrderLog
RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());

for (OrderItem orderItem : orderItems) {
    // 只收集 orderItem + orderItemLog，不写 refundOrder
    OrderItemLog orderItemLog = new OrderItemLog(orderItem);
    // ... 状态赋值 ...
    updatedOrderItems.add(orderItem);
    orderItemLogs.add(orderItemLog);
}

// 循环外统一设置 refundOrder 最终状态
refundOrder.setRefundStatus(currentStatus);
refundOrder.setAuditUser(auditUser);
refundOrder.setAuditTime(nowTime);
refundOrderLog.setNewOrderRefundStatus(currentStatus);
// ...

// 一次性写库
orderService.refundSuccessBatch(updatedOrderItems, orderItemLogs, refundOrder, refundOrderLog);
```

**新增 `refundSuccessBatch`：**

```java
@Transactional(rollbackFor = Exception.class)
public boolean refundSuccessBatch(List<OrderItem> orderItems, List<OrderItemLog> orderItemLogs,
                                   RefundOrder refundOrder, RefundOrderLog refundOrderLog) {
    orderItemLogRep.insertBatch(orderItemLogs);
    VersionUtil.updateVersion(orderItems);
    orderItemRep.updateBatch(orderItems);
    VersionUtil.updateVersion(refundOrder);
    refundOrderRep.updateOrder(refundOrder);
    return refundOrderLogRep.insertRefundOrderLog(refundOrderLog);
}
```

原 `refundSuccess` 方法不删除，`batchRefund` 继续使用。

### 边界情况

- **积分退还**：`isReturnScore` 的 `!isReturnScore` 保护逻辑不变，只移到循环外执行
- **FullScore 流程**：`currentStatus` 的判断逻辑不变，在循环后统一赋值
- **`coupon2Service.deleteCouponV2`**：仍在循环内逐个调用，不改动

---

## Bug 2 — 异步冻结券任务过期时覆盖终态退款状态

### 根本原因

复现路径（有金额 + 驳回再申请）：

1. 用户申请 → 退款单 R2 创建，`OrderItem.RefundStatus = RefundApplying(90)`，异步冻结券任务 T2 入队
2. 管理员审核通过 → `OrderItem.RefundStatus = AuditSuccess(40)`，`RefundOrder.status = AuditSuccess(40)`
3. 异步任务 T2 **超时**（`isExpire=true`）延迟执行
4. `doRefundOrderFreezeCoupon` 的 `isExpire=true` 分支只跳过 `Auditing(10)` 一种状态，其余状态（包括 `AuditSuccess(40)`、`Refunded(60)`）**没有守卫**，直接强制写入 `AuditFail(30)`，覆盖已通过的状态

### 改动范围

- `mc-tuan-task-core/.../service/OrderRefundService.java`：`doRefundOrderFreezeCoupon` 方法，`isExpire=true` 分支入口处

### 设计

**改动前：**

```java
if (isExpire) {
    if (refundOrder.getRefundStatus() == OrderRefundStatus.Auditing.getCode()) {
        return true;  // 只保护 Auditing(10)
    }
    // 直接覆盖为 AuditFail...
}
```

**改动后：**

```java
if (isExpire) {
    // 已进入终态，幂等跳过，不覆盖
    Set<Integer> terminalStatuses = Set.of(
        OrderRefundStatus.Auditing.getCode(),
        OrderRefundStatus.AuditSuccess.getCode(),
        OrderRefundStatus.Refunded.getCode(),
        OrderRefundStatus.ManualRefund.getCode(),
        OrderRefundStatus.AuditFail.getCode(),
        OrderRefundStatus.RefundFailed.getCode()
    );
    if (terminalStatuses.contains(refundOrder.getRefundStatus())) {
        return true;
    }
    // 原有 for 循环逻辑不变...
}
```

### 终态定义

| 状态 | code | 跳过原因 |
|------|------|---------|
| `Auditing` | 10 | 原有逻辑，保持 |
| `AuditSuccess` | 40 | 管理员已审核通过，不能倒退 |
| `Refunded` | 60 | 已退款完成，不能倒退 |
| `ManualRefund` | 80 | 已手动退款，不能倒退 |
| `AuditFail` | 30 | 已是目标状态，幂等跳过 |
| `RefundFailed` | 70 | 退款失败终态，不能被覆盖 |

`RefundApplying(90)`、`WaitRefund(50)`、`UserCancel(20)`、`None(0)` 不在列表中，这些中间态任务超时时仍允许写入 `AuditFail`，属于合理行为。

### 不变的内容

- `isExpire=false` 的正常路径完全不变
- 原有 `Auditing` 的判断被合并进终态集合，效果一致
- 其他调用方不受影响
