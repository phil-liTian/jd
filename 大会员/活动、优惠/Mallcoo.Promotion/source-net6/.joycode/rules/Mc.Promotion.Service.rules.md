# Mc.Promotion.Service - 服务端API项目规则

## 项目概述
Mc.Promotion.Service是营销活动的服务端API项目，提供后端服务接口供其他系统调用，处理促销活动的核心业务逻辑，包括活动管理、订单处理、优惠券发放等功能。

## 项目结构
```
Mc.Promotion.Service/
├── Mc.Promotion.Repository/            # 数据访问层
├── Mc.Promotion.Service/               # 服务层
└── Mc.Promotion.Service.Client/        # 客户端调用库
```

### 宿主项目 (Mc.Promotion.Service.HostCore/)
- Controllers/                          # API控制器
- Core/                                 # 核心配置
- Program.cs                            # 程序入口
- appsettings.json                      # 配置文件

## 核心功能模块

### 1. 促销服务 (Service/PromotionService.cs)
- 促销活动查询
- 促销活动创建和更新
- 促销活动分类管理
- 促销活动统计
- 促销活动配置

### 2. 活动订单服务 (Service/ActivityOrderService.cs)
- 活动订单创建
- 订单状态管理
- 订单查询
- 订单取消
- 订单支付处理

### 3. 活动管理
- 活动信息管理
- 活动场次管理
- 活动通知管理
- 活动提醒处理

### 4. 优惠券服务
- 优惠券发放
- 优惠券核销
- 优惠券规则管理
- 优惠券统计

### 5. 活动退款处理
- 退款申请处理
- 退款状态更新
- 退款订单管理
- 自动退款处理

## 开发规范

### Controller规范
- 使用ASP.NET Core MVC Controller
- 继承基础Controller或使用API Controller
- 使用[Route]特性定义路由
- 使用依赖注入获取Service实例
- 返回统一的API响应格式

### Service规范
- Service类位于Mc.Promotion.Service目录
- 使用依赖注入获取Repository实例
- 处理复杂的业务逻辑
- 调用外部服务（如优惠券服务、支付服务等）

### Repository规范
- Repository位于Mc.Promotion.Repository目录
- 继承自基础仓储接口
- 使用RepositoryContainer注入
- 提供数据访问方法

### ContractModel规范
- 使用Mc.Promotion.Service.ContractModel定义契约模型
- 包含请求和响应模型
- 使用DataAnnotations进行验证
- 按功能模块分类存放（Activity、Promotion等）

## 配置管理
- 使用appsettings.json进行配置
- 支持多环境配置（Development、Test、Product）
- Core/WebConfig.cs配置Web相关设置
- 使用IOptions模式注入配置

## 依赖注入
- 使用Microsoft.Extensions.DependencyInjection
- 在Service/Extensions或App_Start中注册服务
- Repository通过RepositoryContainer注册

## 外部服务调用
- 通过Mc.Promotion.Service.Client调用外部服务
- 调用优惠券服务（Mc.Discount.Service）
- 调用支付服务
- 调用消息队列服务

## API响应格式
```csharp
{
  "success": true,
  "code": 200,
  "message": "success",
  "data": { ... }
}
```

## 数据访问
- 使用Repository模式
- 支持多种数据库（SQL、MongoDB等）
- 使用Repository.PromotionSendCoupnTask等子目录分类

## 日志记录
- 使用NLog进行日志记录
- 配置文件：NLog.config
- 记录重要操作和异常

## 注意事项
1. 所有Service方法需要处理异常
2. 数据库操作需要考虑事务
3. 调用外部服务需要做好超时和重试
4. 敏感操作需要记录日志
5. 使用缓存优化性能
6. 注意并发控制（如活动名额）

## 技术栈
- ASP.NET Core 6.0 MVC/Web API
- Entity Framework Core（数据访问）
- NLog（日志）
- Redis（缓存）
- 消息队列（MQ）
- Quartz.NET（定时任务）