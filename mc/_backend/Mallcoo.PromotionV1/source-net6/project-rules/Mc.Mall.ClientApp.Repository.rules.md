# Mc.Mall.ClientApp.Repository 项目规则

## 项目概述
Mc.Mall.ClientApp.Repository 是促销活动的数据访问层项目，负责数据库操作、数据持久化和缓存管理。

## 项目职责
- 实现数据访问接口（Repository）
- 封装MongoDB数据库操作
- 管理Redis缓存
- 提供数据查询和持久化方法

## 技术规范
- 框架：.NET 6.0
- 数据库：MongoDB（通过MallCoo.Framework.MongoDB）
- 缓存：Redis（StackExchange.Redis）
- 启用可空引用类型（Nullable）

## 依赖关系
- Mc.Mall.ClientApp.ActivityEntity（实体层）
- Mc.Mall.ClientApp.BaseRepository（基础仓储）

## 主要Repository类

### 活动相关
- PromotionRepo - 促销活动数据访问
- PromotionSessionRepo - 活动场次数据访问
- ActivityInfoRepo - 活动信息数据访问
- PromotionSignStatisticsRepo - 签到统计数据访问

### 订单相关
- PromotionOrderRepo - 促销订单数据访问
- PromotionRefundOrderRepo - 退款订单数据访问
- ActivityBillingTaskRepo - 结算任务数据访问

### 限制相关
- ActCycleLimitUseRecordRepo - 周期限制使用记录
- ActCyclePersionLimitStatisticsRepo - 周期人员限制统计
- ActCycleSessionLimitStatisticsRepo - 周期场次限制统计

### 其他
- MallConfigRepo - 商场配置
- MallCategoryRepo - 商场分类
- CouponRepo - 优惠券数据
- AppInfoRepo - 应用信息

## 开发规则

### 1. Repository命名规范
- 使用"XXXRepo"命名约定
- 继承适当的基础Repository类（MallSPBaseRepository_Mongo等）
- 明确指定实体类型和主键类型

### 2. 数据查询规则
- 使用FilterDefinition构建查询条件
- 实现高效的索引查询
- 合理使用投影减少数据传输
- 提供分页查询方法

### 3. 缓存策略
- 热点数据使用Redis缓存
- 实现缓存过期策略
- 处理缓存穿透、击穿、雪崩
- 保持缓存与数据库的一致性

### 4. 异步处理
- 所有数据库操作使用async/await
- 避免同步阻塞调用
- 正确处理CancellationToken

### 5. 事务处理
- 对于需要原子性的操作，使用MongoDB事务
- 合理设计事务边界
- 处理事务失败回滚

### 6. 性能优化
- 批量操作使用Bulk操作
- 减少N+1查询问题
- 合理使用聚合管道
- 优化查询性能

### 7. 错误处理
- 捕获并记录数据库异常
- 提供友好的错误信息
- 实现重试机制（针对临时故障）

### 8. Redis使用规则
- 使用PromotionSessionRedisRepo处理Redis操作
- 实现分布式锁
- 合理设置键的过期时间
- 避免Redis键冲突

## 重要提示
- Repository层只负责数据访问，不包含业务逻辑
- 避免在Repository层进行复杂的业务判断
- 所有数据库操作应有适当的日志记录
- 注意MongoDB连接池管理
- Redis操作要注意序列化和反序列化
- 大数据量操作要考虑内存占用