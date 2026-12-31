# Mc.Mall.ClientApp.Service 项目规则

## 项目概述
Mc.Mall.ClientApp.Service 是促销活动的服务层项目，负责实现业务逻辑、协调多个Repository和调用外部服务。

## 项目职责
- 实现核心业务逻辑和业务流程
- 协调多个Repository进行数据操作
- 调用外部服务（支付、优惠券、用户等）
- 处理RabbitMQ消息
- 实现活动、订单、结算等核心功能

## 技术规范
- 框架：.NET 6.0
- 使用Raven框架的RPC和消息队列
- 启用可空引用类型（Nullable）

## 依赖关系
- Mc.Mall.ClientApp.ActivityEntity（实体层）
- Mc.Mall.ClientApp.Business（业务逻辑层）
- Mc.Mall.ClientApp.Service.ContractModel（契约模型）

## 主要Service类

### 活动服务
- ActivityService - 活动核心业务逻辑（报名、详情、签到等）
- ActivitySecondService - 活动二级业务（退款、详情查看）
- ActivityThirdService - 活动三级业务（验证码等）
- ActivityCycleService - 周期活动服务
- ActivityDZService - 电子券活动服务
- ActivityPreferentialService - 优惠权益服务
- ActivityRemindService - 活动提醒服务
- ActivityBillingService - 活动结算服务
- ActivityOrderService - 活动订单处理
- ActivityCategoryService - 活动分类服务
- ActivityInfoService - 活动信息服务

### 促销服务
- PromotionService - 促销核心业务
- PromotionSecondService - 促销二级业务
- PromotionSignService - 促销签到服务
- PromotionReceiveOrderService - 促销领取订单服务
- PromotionCategoryService - 促销分类服务

### 其他服务
- MallService - 商场服务
- ShopService - 店铺服务
- AppInfoService - 应用信息服务
- APPAdvertisementService - APP广告服务
- CustomizedService - 定制化服务
- ActOrderService - 活动订单服务
- JRCActService - JRC活动服务
- IFSActivityService - IFS活动服务
- ActCycleLimitService - 周期限制服务

## 开发规则

### 1. 服务层设计原则
- 每个Service专注于特定的业务领域
- 使用依赖注入管理Repository和其他Service
- 保持方法的单一职责
- 使用async/await进行异步处理

### 2. 业务流程处理
- 实现完整的业务流程控制
- 处理业务异常和边界情况
- 记录详细的业务日志
- 实现事务一致性

### 3. 外部服务调用
- 调用支付中心（Mc.PayCenter.Client）
- 调用用户服务（Mc.ClientUser.Service.Client）
- 调用优惠券服务（Mc.Coupon.API.Client）
- 调用折扣服务（Mc.Discount.Service.Client）
- 调用消息服务（msg.service.mallcoo.cn）
- 实现重试和降级机制

### 4. 消息队列处理
- 使用Raven.Message.RabbitMQ发送和接收消息
- 实现异步消息处理
- 处理消息确认和重试

### 5. 优惠券和权益处理
- 集成优惠券系统
- 处理优惠券的核销、退款
- 管理优惠权益的发放和使用

### 6. 订单处理
- 处理订单创建、支付、取消、退款
- 实现订单状态流转
- 处理订单拆分和合并
- 订单日志记录

### 7. 限制和库存管理
- 实现活动报名限制（周期限制、人员限制、场次限制）
- 管理库存扣减和回滚
- 使用Redis进行库存并发控制

### 8. 数据验证
- 验证输入参数的有效性
- 检查业务规则约束
- 返回友好的错误信息

### 9. 命名规范
- Service类使用"XXXService"命名
- 方法名清晰表达业务意图
- 使用"Get"、"Process"、"Handle"等动词前缀

### 10. 性能优化
- 减少不必要的数据库查询
- 合理使用缓存
- 批量处理数据
- 避免N+1查询

### 11. 错误处理
- 抛出业务异常
- 提供清晰的错误码和错误信息
- 记录异常堆栈和上下文
- 实现重试机制

## 重要提示
- Service层是业务逻辑的核心，保持清晰和可维护
- 避免在Service层直接处理HTTP请求响应
- 外部服务调用要有超时和异常处理
- 对于复杂业务，使用多个Service协作
- 注意处理并发和事务问题
- Redis操作要考虑原子性和一致性
- 消息队列处理要保证消息不丢失
- 敏感信息（身份证、手机号）要进行脱敏处理