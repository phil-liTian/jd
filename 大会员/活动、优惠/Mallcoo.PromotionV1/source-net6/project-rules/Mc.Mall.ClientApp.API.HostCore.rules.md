# Mc.Mall.ClientApp.API.HostCore 项目规则

## 项目概述
Mc.Mall.ClientApp.API.HostCore 是促销活动客户端应用的主机层项目，负责提供API接口、请求处理和系统集成。

## 项目职责
- 提供RESTful API接口服务
- 处理客户端请求和响应
- 集成外部服务（支付中心、用户中心、消息中心等）
- 处理RabbitMQ消息队列
- 提供Swagger API文档

## 技术规范
- 框架：.NET 6.0 Web API
- 使用NewtonsoftJson进行JSON序列化
- 集成Raven框架的RPC和消息队列
- 使用Swagger进行API文档生成

## 依赖关系
- Mc.Mall.ClientApp.Service（业务逻辑层）
- Mc.Mall.ClientApp.Service.ContractModel（契约模型）
- Mc.Mall.ClientApp.BaseRepository（基础仓储）

## 开发规则

### 1. API接口设计
- 遵循RESTful API设计规范
- 使用Raven.AspNetCore.Mobile.Api框架
- 实现统一的响应格式（ResponseModel）
- 提供完整的API文档（Swagger）

### 2. 认证与授权
- 使用Mc.ClientUser.Auth.CacheClient进行用户认证
- 实现基于Token的身份验证
- 处理移动端用户权限验证

### 3. 外部服务集成
- 支付中心集成（Mc.PayCenter.Client）
- 用户服务集成（Mc.ClientUser.Service.Client）
- 优惠券服务集成（Mc.Coupon.API.Client）
- 消息服务集成（msg.service.mallcoo.cn）
- 折扣服务集成（Mc.Discount.Service.Client）

### 4. 消息队列
- 使用Raven.Message.RabbitMQ进行消息处理
- 实现异步消息处理机制
- 处理促销活动相关的消息队列

### 5. 错误处理
- 实现全局异常处理
- 提供友好的错误信息返回
- 记录详细的错误日志

### 6. 性能优化
- 使用Redis缓存（StackExchange.Redis）
- 实现请求链路追踪（Raven.AspNetCore.WebApiExtensions.Tracing）
- 优化API响应时间

### 7. 安全规范
- 验证所有输入参数
- 防止SQL注入和XSS攻击
- 实现请求限流和防刷机制

## 重要提示
- 本项目是API层，不应包含复杂的业务逻辑
- 所有业务逻辑应委托给Service层处理
- 保持Controller轻量级，只负责请求路由和参数验证
- 外部服务调用要有重试和降级机制