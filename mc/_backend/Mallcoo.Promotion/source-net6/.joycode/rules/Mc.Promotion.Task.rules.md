# Mc.Promotion.Task - 后台任务服务项目规则

## 项目概述
Mc.Promotion.Task是营销活动的后台任务服务项目，负责处理定时任务、消息队列消费、异步作业等后台处理逻辑，包括活动提醒、订单超时处理、优惠券发放、退款处理等。

## 项目结构
```
Mc.Promotion.Task/
├── Mc.Promotion.Task.Repository/       # 数据访问层
├── Mc.Promotion.Task.Service/          # 任务服务层
├── Mc.Promotion.TaskJob.Core/          # 任务核心
├── Mc.Promotion.TaskWorkerService/     # 后台工作服务
└── Mc.PromotionTask.Core/              # 任务核心库
```

### 宿主项目 (Mc.Promotion.TaskWorkerService/)
- PromotionTask/                        # 任务处理器
- Quartz/                               # Quartz.NET配置
- QuartzJobs/                           # Quartz任务
- Worker.cs                             # 后台服务入口
- Program.cs                            # 程序入口

## 核心功能模块

### 1. 活动任务服务 (Service/ActivityTaskService.cs)
- 活动状态更新
- 活动到期处理
- 活动统计汇总

### 2. 活动退款服务 (Service/ActivityRefundService.cs)
- 退款处理
- 退款状态更新
- 退款通知

### 3. 订单退款服务 (Service/OrderRefundService.cs)
- 订单退款处理
- 退款金额计算
- 退款状态跟踪

### 4. 活动优惠券服务 (Service/ActivitySendCouponService.cs)
- 优惠券发放
- 优惠券规则处理
- 优惠券核销

### 5. 活动提醒服务
- 活动开始提醒 (Service/ActivityStartRemindService.cs)
- 活动结束提醒
- 活动报名提醒

### 6. 自动退款服务
- 订单超时自动退款 (Service/ActivityAutoRefundService.cs)
- 自动退款规则处理
- 退款通知发送

### 7. 商户标记服务 (Service/ShopLabelingService.cs)
- 商户标签管理
- 标签自动更新

### 8. 活动不通过服务 (Service/ActivityNotPassService.cs)
- 活动审核不通过处理
- 活动下线处理

### 9. 自定义退款服务 (Service/CustomizedRefundService.cs)
- 自定义退款规则
- 特殊退款处理

### 10. 消息队列服务 (Service/ActivityCouponRuleMQService.cs)
- 消息队列消费
- 优惠券规则变更处理

## 任务处理器 (PromotionTask/)

### 主要Handle处理器
- ActivityTaskServiceHost.cs - 活动任务主机
- ActivityOrderExpireTaskHandle.cs - 订单过期处理
- ActivityRefundHandle.cs - 退款处理
- ActivityRemindHandle.cs - 活动提醒
- ActivityNotPassHandle.cs - 活动审核不通过
- ActivityConsumeMQHost.cs - 消息队列消费
- ActivityAutoRefundHost.cs - 自动退款
- CustomizedRefundHandel.cs - 自定义退款
- PromotionReceiveHandel.cs - 促销领取
- PromotionSignHandle.cs - 促销签到
- ShopLabelingHandle.cs - 商户标记

## Quartz定时任务

### 任务配置
- QuartzService.cs - Quartz服务配置
- TriggerFactory.cs - 触发器工厂
- QuartzJobs/ - 任务定义

### 主要任务
- ActivitySendCouponServiceJob.cs - 优惠券发放任务
- ActivityTaskServiceJob.cs - 活动任务

## 开发规范

### 服务规范
- Service类位于Mc.Promotion.Task.Service目录
- 使用依赖注入获取Repository实例
- 实现独立的业务逻辑
- 使用ServiceCollectionExtensions注册服务

### 任务Handle规范
- Handle类位于PromotionTask目录
- 实现消息处理逻辑
- 处理消息队列消息
- 处理定时任务触发

### Repository规范
- Repository位于Mc.Promotion.Task.Repository目录
- 继承自基础仓储接口
- 使用RepositoryContainer注入

### Quartz任务规范
- QuartzJobs目录存放Quartz任务
- 使用Quartz.NET框架
- 通过TriggerFactory配置触发器
- 通过QuartzService管理任务生命周期

### 后台服务规范
- Worker继承自BackgroundService
- 使用ExecuteAsync方法执行后台逻辑
- 使用CancellationToken处理取消
- 使用QuartzService启动定时任务

## 消息队列处理
- 消息队列消费者位于PromotionTask目录
- 使用消息队列框架
- 处理优惠券规则变更、订单状态变更等消息
- 需要保证消息处理的幂等性

## 配置管理
- 使用appsettings.json进行配置
- 支持多环境配置（Development、Test、Product）
- Quartz配置通过QuartzService设置

## 依赖注入
- 使用Microsoft.Extensions.DependencyInjection
- 在Service/ServiceCollectionExtensions.cs中注册服务
- Repository通过RepositoryContainer注册

## 日志记录
- 使用NLog进行日志记录
- 配置文件：NLog.config
- 记录任务执行情况、异常等

## 错误处理
- 所有Service方法需要处理异常
- 任务执行失败需要记录日志
- 关键任务需要重试机制
- 消息队列处理失败需要重试或死信队列

## 注意事项
1. 定时任务需要考虑分布式环境下的重复执行问题
2. 消息队列处理需要保证幂等性
3. 长时间运行的任务需要考虑超时处理
4. 任务执行需要记录详细的日志
5. 关键任务需要有监控和报警
6. 使用分布式锁避免并发问题
7. 任务失败需要有重试机制
8. 注意任务的执行顺序和依赖关系

## 技术栈
- .NET 6.0 BackgroundService
- Quartz.NET（定时任务）
- 消息队列（RabbitMQ/Kafka等）
- NLog（日志）
- Redis（分布式锁）
- 依赖注入