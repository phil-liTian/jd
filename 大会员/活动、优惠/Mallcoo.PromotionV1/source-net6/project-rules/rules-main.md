# MallPromotion.ClientApp 项目规则导航

## 项目概述
MallPromotion.ClientApp 是一个基于 .NET 6.0 的商场促销活动客户端应用系统，提供活动报名、订单管理、优惠券核销、结算等完整的促销活动管理功能。

## 整体架构

本项目采用分层架构设计，包含以下主要项目：

### 1. 实体层
**[Mc.Mall.ClientApp.ActivityEntity](./Mc.Mall.ClientApp.ActivityEntity.rules.md)**
- 定义促销活动相关的数据实体
- 继承基础实体框架
- 不包含业务逻辑，纯数据结构

### 2. 契约层
**[Mc.Mall.ClientApp.Service.ContractModel](./Mc.Mall.ClientApp.Service.ContractModel.rules.md)**
- 定义服务接口和数据传输对象（DTO）
- 提供 RPC 通信契约
- .NET Standard 2.1，支持跨平台

### 3. 基础设施层
**[Mc.Mall.ClientApp.BaseRepository](./Mc.Mall.ClientApp.BaseRepository.rules.md)**
- 提供通用的数据访问基础设施
- MongoDB、Redis、RabbitMQ 基础组件
- 供其他 Repository 项目引用

### 4. 数据访问层
**[Mc.Mall.ClientApp.Repository](./Mc.Mall.ClientApp.Repository.rules.md)**
- 实现具体的数据访问 Repository
- 封装 MongoDB 数据库操作
- 管理 Redis 缓存
- 75+ Repository 类，覆盖所有业务领域

### 5. 业务逻辑层
**[Mc.Mall.ClientApp.Business](./Mc.Mall.ClientApp.Business.rules.md)**
- 实现核心业务规则和流程控制
- 协调多个 Repository
- 处理数据转换和事务管理

### 6. 服务层
**[Mc.Mall.ClientApp.Service](./Mc.Mall.ClientApp.Service.rules.md)**
- 实现业务逻辑和业务流程
- 协调 Repository 和外部服务
- 处理 RabbitMQ 消息
- 29+ Service 类，涵盖活动、订单、结算等核心功能

### 7. API 主机层
**[Mc.Mall.ClientApp.API.HostCore](./Mc.Mall.ClientApp.API.HostCore.rules.md)**
- 提供移动端 RESTful API
- 集成外部服务（支付中心、用户中心等）
- 处理 RabbitMQ 消息队列
- 提供 Swagger API 文档

### 8. Web 站点层
**[Mc.Mall.ClientApp.WebSite](./Mc.Mall.ClientApp.WebSite.rules.md)**
- 提供面向终端用户的 Web 界面
- 处理 Web 端用户请求
- 实现页面跳转和重定向
- 通过 RPC 调用后端服务

## 项目依赖关系

```
WebSite (Web端)
    ↓ RPC
API.HostCore (移动端API)
    ↓
Service (业务服务层)
    ↓
Business (业务逻辑层)
    ↓
Repository (数据访问层)
    ↓
BaseRepository (基础设施)
    ↓
ActivityEntity (实体层)

ContractModel (契约层) ← Service、API、WebSite 引用
```

## 核心业务领域

### 1. 活动管理
- 活动创建、编辑、发布
- 活动场次管理
- 活动报名和签到
- 周期活动管理
- 电子券活动

### 2. 促销管理
- 促销活动管理
- 促销领取
- 促销分类
- 促销日历

### 3. 订单管理
- 订单创建和支付
- 订单状态流转
- 订单拆分和合并
- 订单日志记录

### 4. 退款管理
- 订单退款申请
- 退款审核流程
- 退款消息处理
- 退款任务管理

### 5. 结算管理
- 活动结算
- 结算任务处理
- 结算订单查询

### 6. 限制和库存
- 周期限制（日/周/月）
- 人员限制
- 场次限制
- 库存管理

### 7. 优惠券和权益
- 优惠券发放和核销
- 优惠权益管理
- 优惠券退款

### 8. 消息和提醒
- 活动提醒
- 消息推送
- 消息队列处理

## 技术栈

### 核心框架
- .NET 6.0
- .NET Standard 2.1 (ContractModel)

### 数据存储
- MongoDB (主数据库)
- Redis (缓存)

### 消息队列
- RabbitMQ

### RPC 框架
- Raven.Rpc.HttpProtocol

### Web 框架
- ASP.NET Core Web API
- Mallcoo.AspNetCore.Mobile.Api
- Mallcoo.AspNetCore.Mobile.Web

### 序列化
- Newtonsoft.Json

### API 文档
- Swashbuckle.AspNetCore (Swagger)

### 外部服务集成
- 支付中心 (Mc.PayCenter.Client)
- 用户中心 (Mc.ClientUser.Service.Client)
- 优惠券服务 (Mc.Coupon.API.Client)
- 折扣服务 (Mc.Discount.Service.Client)
- 消息服务 (msg.service.mallcoo.cn)
- 发票中心 (Mc.InvoiceCenter.Client)
- 停车折扣 (Mc.Park.DiscountCore.Client)

## 开发指南

### 1. 新功能开发流程
1. 在 ActivityEntity 定义或修改实体
2. 在 ContractModel 定义接口和 DTO
3. 在 Repository 实现数据访问
4. 在 Business 实现业务规则（如需要）
5. 在 Service 实现业务流程
6. 在 API.HostCore 或 WebSite 暴露接口

### 2. 修改功能流程
1. 确定需要修改的层
2. 查看对应层的 rules 文件
3. 按照规范进行修改
4. 考虑对其他层的影响

### 3. 查询代码位置
- 实体定义 → ActivityEntity
- 数据访问 → Repository
- 业务逻辑 → Service
- API 接口 → API.HostCore 或 WebSite
- 契约定义 → ContractModel

### 4. 常见任务
- **添加新 API**: 在 API.HostCore 或 WebSite 的 Controller 中添加
- **添加新业务逻辑**: 在 Service 层添加
- **添加数据查询**: 在 Repository 层添加
- **修改数据结构**: 在 ActivityEntity 中修改
- **添加新的外部服务集成**: 在 Service 层添加调用

## 重要注意事项

### 1. 架构原则
- 严格遵循分层架构，避免跨层调用
- API 层不包含业务逻辑
- Repository 层不包含业务规则
- 保持各层职责清晰

### 2. 依赖管理
- 避免循环依赖
- 下层可以依赖上层，上层不能依赖下层
- ContractModel 作为契约层，被多层引用

### 3. 性能考虑
- 使用 Redis 缓存热点数据
- 减少 N+1 查询
- 合理使用批量操作
- 注意 MongoDB 索引优化

### 4. 并发处理
- 使用 Redis 实现分布式锁
- 注意库存扣减的原子性
- 处理并发冲突

### 5. 异常处理
- 统一的异常处理机制
- 友好的错误信息
- 完善的日志记录

### 6. 安全规范
- 验证所有输入参数
- 防止 SQL 注入和 XSS 攻击
- 敏感信息脱敏（身份证、手机号等）
- 实现请求限流

## 快速链接

- [ActivityEntity 规则](./Mc.Mall.ClientApp.ActivityEntity.rules.md)
- [ContractModel 规则](./Mc.Mall.ClientApp.Service.ContractModel.rules.md)
- [BaseRepository 规则](./Mc.Mall.ClientApp.BaseRepository.rules.md)
- [Repository 规则](./Mc.Mall.ClientApp.Repository.rules.md)
- [Business 规则](./Mc.Mall.ClientApp.Business.rules.md)
- [Service 规则](./Mc.Mall.ClientApp.Service.rules.md)
- [API.HostCore 规则](./Mc.Mall.ClientApp.API.HostCore.rules.md)
- [WebSite 规则](./Mc.Mall.ClientApp.WebSite.rules.md)

## 版本信息
- .NET 版本: 6.0
- 项目路径: d:\work\Mallcoo.PromotionV1\source-net6
- 最后更新: 2026年2月