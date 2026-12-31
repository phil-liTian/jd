# Mc.Promotion.Task 模块文档

## 概述

**模块路径:** `source-net6/Mc.Promotion.Task`

**模块类型:** 后台任务处理服务 (Windows Service / 后台处理)

**核心功能:** 处理猫酷活动优惠系统的所有后台任务，包括定时任务、消息队列消费、异步退款处理、数据导出、通知推送、数据同步等。

---

## 模块结构

```
Mc.Promotion.Task/
├── Mc.Promotion.TaskWorkerService/    # 主入口 (Windows Service)
├── Mc.Promotion.Task.Service/         # 任务业务逻辑层
├── Mc.Promotion.Task.Repository/      # 数据访问层
├── Mc.PromotionTask.Core/             # Web API (占位项目)
└── Mc.Promotion.TaskJob.Core/         # Quartz 任务项目 (未使用)
```

---

## 调度机制

**主要机制:** .NET `BackgroundService` + `System.Threading.Timer`

**注意:** 主实现未使用 Quartz（Quartz 基础设施存在但已注释/未使用）

### 任务执行模式

```csharp
public class ActivityTaskServiceHost : BackgroundService
{
    private Timer _timer;
    
    public override Task StartAsync(CancellationToken cancellationToken)
    {
        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
        return Task.CompletedTask;
    }
    
    private async void DoWork(object state)
    {
        await activityTaskService.Execute();
    }
}
```

- 默认每 **2 秒** 执行一次
- 使用 `BackgroundService` 基类
- 实现 `StartAsync`、`StopAsync`、`ExecuteAsync` 方法

---

## 后台任务列表

| # | 处理器类 | 服务类 | 执行间隔 | 功能说明 |
|---|----------|--------|----------|----------|
| 1 | `ActivityAutoRefundHost` | `ActivityAutoRefundService` | 2秒 | 自动退款处理（已审批的退款订单） |
| 2 | `ActivityAutoExpiredRefundServiceHandle` | `ActivityAutoExpiredRefundService` | 5秒 | 过期活动自动退款 |
| 3 | `ActivityNotPassHandle` | `ActivityNotPassService` | 2秒 | 超时未审核自动拒绝 |
| 4 | `ActivityOrderExpireTaskHandle` | `ActivityOrderExpireTaskService` | 2秒 | 处理过期订单（超时退款） |
| 5 | `ActivityOrderExportHandle` | `ActivityOrderExportService` | 2秒 | 导出活动订单数据到 Excel |
| 6 | `ActivityListExportHandle` | `ActivityListExportService` | 2秒 | 导出活动列表数据 |
| 7 | `ActivityRefundHandle` | `ActivityRefundService` | 2秒 | 处理手动退款请求 |
| 8 | `ActivityRemindHandle` | `ActivityRemindService` | 2秒 | 推送通知提醒 |
| 9 | `ActivitySendCouponHandle` | `ActivitySendCouponService` | 2秒 | 报名成功后发放优惠券 |
| 10 | `ActivitySignHandel` | `ActivitySignService` | 2秒 | 导出报名记录 |
| 11 | `ActivityTaskServiceHost` | `ActivityTaskService` | 2秒 | 处理退款任务（金额/积分/库存） |
| 12 | `CustomizedRefundHandel` | `CustomizedRefundService` | 2秒 | 定制化退款任务 |
| 13 | `PAAutoCheckHandle` | `PAAutoCheckTaskService` | 2秒 | 自动审核拒绝报名 |
| 14 | `PromotionHandle` | `ActivityStartRemindService` | 2秒 | 活动开始提醒通知 |
| 15 | `PromotionReceiveHandel` | `PromotionReceiveService` | 2秒 | 导出优惠领取记录 |
| 16 | `PromotionSignHandle` | `PromotionSignTaskService` | 2秒 | 修复问题报名记录 |
| 17 | `ShopLabelingHandle` | `ShopLabelingService` | 8小时 | 商户标签更新（活动/优惠/团购） |
| 18 | `ActivityCouponTaskHandle` | `ActivityCouponTaskService` | 2秒 | 获取优惠券核销范围信息 |
| 19 | `ActNotifyTaskHandle` | `ActNotifyTaskService` | 2秒 | 异步查询支付结果 |

---

## 消息队列消费者 (RabbitMQ)

| # | 服务 | 队列 | 交换机 | 路由键 | 功能 |
|---|------|------|--------|--------|------|
| 1 | `ActivityConsumeMQService` | `Coupon.UseStatus.ActivitySign` | `Coupon.Notify` | `Coupon.UseStatus` | 监听优惠券核销事件 |
| 2 | `ActivityRevokeConsumeMQService` | `Coupon.UseStatusUseCancel.ActivitySign` | `Coupon.Notify` | `Coupon.UseStatusUseCancel` | 监听优惠券核销取消事件 |
| 3 | `ActivityCouponRuleMQService` | `CouponCenter.RuleChange.ActivityCouponRuleChange` | `CouponCenter` | `CouponCenter.RuleChange` | 监听优惠券规则变更通知 |

---

## 核心任务详解

### 1. ActivityTaskService - 退款处理

**功能:** 核心退款处理任务，处理:
- 退款金额（通过 PayCenter）
- 退还积分（通过 UserCenter）
- 恢复库存（MongoDB + Redis）
- 取消优惠券（通过 CouponCenter）
- 回滚折扣核（资格系统）

**操作类型:**
- `RefundAmount` - 退金额
- `RefundBonus` - 退积分
- `RefundStock` - 恢复场次库存
- `RefundCoupon` - 取消用户优惠券

**流程:**
```
1. 从 PromotionTask 集合查询待处理任务
2. 验证广场状态
3. 根据 ActionType 标志执行退款操作
4. 更新订单状态，创建日志
```

---

### 2. ActivitySendCouponService - 发券任务

**功能:** 报名成功/审核通过后向用户发放优惠券

**流程:**
```
1. 查询待"发券"任务
2. 调用 Coupon API 发放优惠券
3. 更新报名记录状态
4. 推送通知给用户（通过 MessageCenter）
5. 创建活动提醒记录
```

---

### 3. ActivityRemindService - 通知推送

**功能:** 推送各类通知消息

**提醒类型:**
1. 报名开始提醒
2. 活动开始提醒
3. 报名成功提醒
4. 报名失败提醒

**模式:**
- Timely（即时）通知
- Delayed（延时）通知

---

### 4. ActivityNotPassService - 自动拒绝

**功能:** 自动拒绝超过 `NoPassTime` 截止时间的报名

**条件:**
- 活动状态为 Normal
- 活动需要审核 (`IsAudit = true`)
- 需要报名 (`IsNeedSign = true`)
- 已过 `NoPassTime`
- 报名状态为 `Freezed` 且未审核

**操作:**
- 更新报名状态为拒绝
- 创建退款任务
- 推送失败通知
- 如适用，回滚折扣核

---

### 5. ActivityOrderExpireTaskService - 订单超时

**功能:** 处理超时未支付订单

**操作:**
- 创建退款任务
- 恢复库存
- 退还已支付部分金额

---

### 6. ShopLabelingService - 商户标签

**执行间隔:** 每 8 小时

**功能:** 更新商户标签:
- HasActivity（有活动）
- HasPromotion（有优惠）
- HasTuan（有团购）

**流程:**
```
1. 重置所有商户标签为 false
2. 获取所有广场
3. 按 20 个广场批量处理
4. 根据有效活动/优惠/团购更新商户标签
```

---

### 7. ActivityCouponRuleMQService - 优惠券规则变更

**功能:** 监听优惠券规则变更，更新活动/优惠范围

**流程:**
```
1. 接收规则变更 MQ 消息
2. 查找使用该优惠券规则的活动/优惠
3. 查询优惠券规则的新商户列表
4. 更新活动/优惠范围（ScopeType、ShopIDList、PromotionCoupons）
```

---

### 8. ActNotifyTaskService - 异步支付查询

**功能:** 当回调丢失时，主动查询支付中心获取支付/退款结果

**通知类型:**
- `NotifyType = 1`: 支付结果查询
- `NotifyType = 2`: 退款结果查询

---

## 配置项

| 配置键 | 说明 |
|--------|------|
| `Environment` | 环境类型 (0=测试, 1=预发, 2=生产) |
| `SystemID` | 系统标识 "PromotionTask" |
| `SystemName` | 系统名称 "活动优惠任务" |
| `Promotion_Redis_Host` | Redis 连接字符串 |
| `Promotion_Redis_DB` | Redis 数据库编号 |
| `MongoDB_MP_SP_Mall` | MongoDB 连接字符串 |
| `Service_MessageCenter` | 消息中心 URL |
| `Service_User` | 用户服务 URL |
| `Service_Coupon_v2` | 优惠券服务 URL |
| `Service_Pay` | 支付服务 URL |
| `ParkDiscount_Service` | 折扣服务 URL |
| `RabbitMq_Connection_String` | RabbitMQ 连接 |

---

## 外部服务依赖

| 服务 | 用途 |
|------|------|
| **MongoDB** | 主数据存储（订单、任务、活动） |
| **Redis** | 场次库存缓存、用户报名记录 |
| **RabbitMQ** | 消息队列（异步事件处理） |
| **PayCenter** | 支付和退款操作 |
| **CouponCenter** | 优惠券管理和核销 |
| **UserCenter** | 用户积分管理 |
| **MessageCenter** | 推送通知给用户 |
| **DiscountCore** | 资格/折扣核系统 |
| **TuanService** | 团购服务 |

---

## 依赖注入

服务自动注册模式:

```csharp
// 仓储 - Mc.Promotion.TaskCore.Repository 程序集中以 "Repo" 结尾的类
var repoDic = GetClassName("Mc.Promotion.TaskCore.Repository", "Repo");
foreach (var item in repoDic)
{
    services.AddSingleton(item.Value, item.Key);
}

// 服务 - Mc.Promotion.TaskCore.Service 程序集中以 "Service" 结尾的类
var serviceDic = GetClassName("Mc.Promotion.TaskCore.Service", "Service");
foreach (var item in serviceDic)
{
    services.AddSingleton(item.Value, item.Key);
}
```

**生命周期:** 所有服务注册为 **Singleton**

---

## 错误处理模式

所有任务遵循一致的错误处理模式:

1. **重试机制:** 任务有 `TryCount` 和 `RetryOverCount` 字段
2. **任务重置:** 失败任务可重置到队列重试
3. **任务完成:** 成功或达到最大重试次数后标记完成
4. **日志记录:** 所有操作创建日志记录 (`PromotionOrderLog`, `PromotionRefundOrderLog`)

---

## 主要仓储类

| 仓储 | 用途 |
|------|------|
| `PromotionTaskRepo` | 任务队列管理 |
| `PromotionOrderRepo` | 订单 CRUD 操作 |
| `PromotionSignRepo` | 报名记录管理 |
| `PromotionSessionRepo` | 场次库存管理 |
| `PromotionSession_RedisRepo` | Redis 场次缓存 |
| `ActivityRemindRepo` | 提醒记录管理 |
| `ActivityRefundTaskRepo` | 手动退款任务 |
| `ExportExcelRepo` | 导出任务管理 |

---

## 任务状态流转

```
┌─────────────┐
│   待处理    │
│  (Pending)  │
└──────┬──────┘
       │ 任务被拾取
       ▼
┌─────────────┐
│   处理中    │
│ (Processing)│
└──────┬──────┘
       │
   ┌───┴───┐
   │       │
   ▼       ▼
┌─────┐ ┌─────┐
│成功 │ │失败 │
└─────┘ └──┬──┘
           │
           ▼
    ┌─────────────┐
    │ 重试 (< Max) │
    └──────┬──────┘
           │
           ▼
    ┌─────────────┐
    │ 最终失败    │
    └─────────────┘
```

---

## 总结

Mc.Promotion.Task 模块是一个全面的后台任务处理系统，负责:

1. **退款处理:** 自动退款、手动退款、过期订单退款
2. **优惠券操作:** 发放优惠券、优惠券范围更新
3. **通知推送:** 活动提醒、报名通知
4. **数据导出:** 订单导出、报名记录、领取记录
5. **数据同步:** 商户标签、优惠券规则更新
6. **消息消费:** 优惠券核销事件、规则变更
7. **支付查询:** 异步支付结果轮询
