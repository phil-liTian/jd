# LeaseApiServiceImpl 实现说明

## 已实现的方法

### 1. getLeaseConfig - 获取租借配置
- ✅ 查询租借配置
- ✅ 处理租借协议显示
- ✅ 获取商场服务电话

### 2. getLeaseItems - 获取租借物品列表
- ✅ 查询在架物品
- ✅ 分页处理
- ✅ 填充用户已借数量

### 3. getLeaseItemList - 后端获取租借物品信息
- ✅ 查询所有在架物品
- ✅ 返回总数量

### 4. bookLease - 预约租借（核心方法）
- ✅ 检查配置和物品状态
- ✅ 检查库存
- ✅ 检查单人租借限制
- ✅ 检查总租借限制
- ✅ 获取用户信息（积分、会员卡）
- ✅ 计算卡级押金
- ✅ 减库存
- ✅ 更新预约统计
- ✅ 创建订单
- ✅ 生成订单号
- ✅ 设置服务费和积分兑换配置
- ✅ 设置领取点和归还点
- ✅ 创建支付单（需要押金时）

### 5. getPayLeaseItemInfo - 获取支付租借物品信息
- ✅ 查询订单信息
- ✅ 验证订单状态
- ✅ 检查未完成的使用费支付单
- ✅ 查询物品和配置信息
- ✅ 查询用户积分
- ✅ 计算使用时长
- ✅ 计算使用费（按时长/按固定）
- ✅ 计算超时费
- ✅ 计算总费用
- ✅ 计算积分抵扣

### 6. getLeaseItemsConfig - 获取租借列表页的配置
- ✅ 查询用户总预约数
- ✅ 返回租借限制配置

### 7. getLeaseOrders - 获取用户订单列表
- ✅ 查询用户订单
- ✅ 支持状态筛选
- ✅ 格式化订单信息

### 8. getLeaseResult - 获取订单结果信息
- ✅ 查询订单信息
- ✅ 返回订单状态和地址信息
- ✅ 计算领取/支付时间

### 9. getLeaseItemInfo - 获取物品详情
- ✅ 查询物品信息
- ✅ 填充用户已借数量

### 10. getLeaseOrderStatus - 获取订单状态
- ✅ 查询订单状态
- ✅ 返回订单简要信息

## 待实现的方法

### 1. payUseFee - 支付使用费
- 创建使用费支付单
- 处理积分抵扣
- 更新订单状态

### 2. cancelOrder - 取消订单
- 检查订单状态
- 恢复库存
- 更新订单状态
- 处理退款

### 3. cancelUFOrder - 取消使用费支付单
- 取消未支付的使用费订单

### 4. updateBookStatisticsLID - 更新租借数据
- 更新 LID=0 的统计数据

### 5. getZJULeaseResult - 获取ZJU订单结果
- 实现 ZJU 订单查询逻辑

## 依赖注入

- LeaseConfigRepository - 租借配置仓储
- LeaseItemInfoRepository - 租借物品仓储
- LeaseOrderRepository - 租借订单仓储
- BookStatisticsRepository - 预约统计仓储
- AutoIncrementedRepository - 自增ID仓储
- ClientPay - 支付中心客户端
- ClientUser - 用户服务客户端
- MessageCenterClient - 消息中心客户端
- MallClient - 商场客户端

## 注意事项

1. **C# 到 Java 的转换**
   - DateTime → LocalDateTime
   - decimal → BigDecimal
   - async/await → 同步调用
   - Task<T> → T

2. **枚举处理**
   - 使用 `getValue()` 获取枚举的 int 值
   - 直接使用 int 值存储到数据库

3. **响应对象**
   - 所有响应都需要设置 `code` 和 `message`
   - 成功时 code=1，失败时 code=0

4. **日期格式**
   - 数据库使用 LocalDateTime
   - 响应时转换为 String

5. **库存管理**
   - 使用 DecInventory 原子操作扣减库存
   - 失败时需要回滚