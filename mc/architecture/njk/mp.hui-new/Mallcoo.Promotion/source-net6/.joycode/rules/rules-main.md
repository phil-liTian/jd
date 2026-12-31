# 营销活动系统 - 项目导航指南

## 系统概述

营销活动系统（Mc.Promotion）是一个基于.NET 6.0的分布式营销活动管理平台，提供活动管理、促销活动、订单处理、优惠券发放等功能。系统采用微服务架构，分为多个独立的项目模块。

## 项目架构

```
Mc.Promotion/
├── Mc.Promotion.Entity/         # 实体层 - 数据模型定义
├── Mc.Promotion.Shared/         # 共享库 - 通用代码和基础组件
├── Mc.Promotion.MP/             # 管理后台 - 商场运营人员使用
├── Mc.Promotion.MPAPI/          # 移动端API - APP/小程序调用
├── Mc.Promotion.Service/        # 服务端API - 核心业务服务
└── Mc.Promotion.Task/           # 后台任务 - 定时任务和异步处理
```

## 各项目快速导航

### 1. Mc.Promotion.Entity - 实体层
**文件**: [Mc.Promotion.Entity.rules.md](file:///.joycode/rules/Mc.Promotion.Entity.rules.md)

**职责**: 定义系统中所有数据实体类、枚举类型、数据映射等

**核心内容**:
- 活动实体（Activity、ActivitySession等）
- 促销实体（Promotion、PromotionCategory等）
- 订单实体（PromotionOrder、PromotionRefundOrder等）
- 商场和商户实体
- 基础实体（日志、字典等）

**使用场景**: 
- 数据库映射和ORM
- 数据传输和验证
- 服务间数据交换

**何时查看**: 
- 需要了解数据结构时
- 修改数据库表结构时
- 添加新的实体类时

---

### 2. Mc.Promotion.Shared - 共享库
**文件**: [Mc.Promotion.Shared.rules.md](file:///.joycode/rules/Mc.Promotion.Shared.rules.md)

**职责**: 提供各项目共享的基础设施、通用代码、服务契约等

**核心内容**:
- 基础仓储层（BaseRepository、RepositoryContainer）
- 通用代码和枚举（ActivityStatus、OrderStatus等）
- 服务契约模型（ActivityModel、PromotionModel等）

**使用场景**:
- 所有项目都需要访问数据时
- 需要统一的枚举定义时
- 定义服务间调用契约时

**何时查看**:
- 需要添加新的共享组件时
- 需要了解基础仓储使用方法时
- 需要定义新的服务契约时

---

### 3. Mc.Promotion.MP - 管理后台平台
**文件**: [Mc.Promotion.MP.rules.md](file:///.joycode/rules/Mc.Promotion.MP.rules.md)

**职责**: 提供给商场运营人员使用的Web管理后台，用于管理营销活动

**核心功能**:
- 活动管理（创建、编辑、删除活动）
- 促销活动管理（分类、配置、复制）
- 活动场次管理（周期场次配置）
- 活动订单和退款管理
- 活动报名和签到管理
- 优惠券发放和核销

**技术栈**: ASP.NET Core MVC、Redis、MongoDB、NPOI

**主要用户**: 商场运营人员

**何时查看**:
- 开发或修改管理后台功能时
- 需要了解后台权限管理时
- 需要实现Excel导入导出时

---

### 4. Mc.Promotion.MPAPI - 移动端API
**文件**: [Mc.Promotion.MPAPI.rules.md](file:///.joycode/rules/Mc.Promotion.MPAPI.rules.md)

**职责**: 提供移动端APP和小程序调用的RESTful API接口

**核心功能**:
- 活动查询和详情展示
- 活动报名和签到
- 订单创建和查询
- 优惠券领取和使用
- 活动收藏和分享

**技术栈**: ASP.NET Core Web API、Swagger、Raven.RPC

**主要用户**: 移动端APP、小程序、第三方调用方

**何时查看**:
- 开发或修改移动端接口时
- 需要了解API响应格式时
- 需要添加新的API接口时

---

### 5. Mc.Promotion.Service - 服务端API
**文件**: [Mc.Promotion.Service.rules.md](file:///.joycode/rules/Mc.Promotion.Service.rules.md)

**职责**: 提供核心业务服务接口，处理复杂的业务逻辑

**核心功能**:
- 促销活动服务（查询、创建、更新）
- 活动订单服务（创建、状态管理、支付）
- 优惠券服务（发放、核销、规则管理）
- 活动退款处理（申请、审核、退款）
- 活动通知和提醒

**技术栈**: ASP.NET Core MVC/Web API、EF Core、消息队列

**主要用户**: 内部系统调用、第三方系统集成

**何时查看**:
- 开发或修改核心业务逻辑时
- 需要了解服务间调用时
- 需要实现外部服务集成时

---

### 6. Mc.Promotion.Task - 后台任务服务
**文件**: [Mc.Promotion.Task.rules.md](file:///.joycode/rules/Mc.Promotion.Task.rules.md)

**职责**: 处理定时任务、消息队列消费、异步作业等后台处理

**核心功能**:
- 活动任务（状态更新、到期处理）
- 活动提醒（开始提醒、结束提醒）
- 订单超时自动退款
- 优惠券定时发放
- 消息队列消费处理
- 商户标签自动更新

**技术栈**: .NET BackgroundService、Quartz.NET、消息队列、Redis

**运行方式**: 后台Windows服务或Linux守护进程

**何时查看**:
- 开发或修改定时任务时
- 需要实现消息队列消费时
- 需要处理异步作业时

---

## 数据流和调用关系

### 活动创建流程
```
管理后台(MP) → 服务端API(Service) → 数据库
                 ↓
              后台任务(Task) → 活动提醒
```

### 活动报名流程
```
移动端(MPAPI) → 服务端API(Service) → 数据库
                 ↓
              后台任务(Task) → 状态更新、提醒
```

### 订单处理流程
```
移动端(MPAPI) → 服务端API(Service) → 订单创建
                 ↓
              后台任务(Task) → 订单超时处理、自动退款
```

### 优惠券发放流程
```
管理后台(MP) / 定时任务(Task) → 服务端API(Service) → 优惠券服务
                                           ↓
                                        数据库
```

## 常见开发场景导航

### 场景1: 添加新的活动类型
1. [Mc.Promotion.Entity](file:///.joycode/rules/Mc.Promotion.Entity.rules.md) - 添加活动实体和枚举
2. [Mc.Promotion.Shared](file:///.joycode/rules/Mc.Promotion.Shared.rules.md) - 定义契约模型
3. [Mc.Promotion.Service](file:///.joycode/rules/Mc.Promotion.Service.rules.md) - 实现业务逻辑
4. [Mc.Promotion.MP](file:///.joycode/rules/Mc.Promotion.MP.rules.md) - 开发管理界面
5. [Mc.Promotion.MPAPI](file:///.joycode/rules/Mc.Promotion.MPAPI.rules.md) - 开发移动端接口

### 场景2: 添加新的定时任务
1. [Mc.Promotion.Shared](file:///.joycode/rules/Mc.Promotion.Shared.rules.md) - 定义服务契约
2. [Mc.Promotion.Task](file:///.joycode/rules/Mc.Promotion.Task.rules.md) - 实现定时任务

### 场景3: 修改活动订单状态
1. [Mc.Promotion.Entity](file:///.joycode/rules/Mc.Promotion.Entity.rules.md) - 检查订单实体
2. [Mc.Promotion.Shared](file:///.joycode/rules/Mc.Promotion.Shared.rules.md) - 检查订单状态枚举
3. [Mc.Promotion.Service](file:///.joycode/rules/Mc.Promotion.Service.rules.md) - 修改订单服务
4. [Mc.Promotion.Task](file:///.joycode/rules/Mc.Promotion.Task.rules.md) - 检查相关后台任务

## 技术栈总览

### 前端技术
- ASP.NET Core MVC (管理后台)
- Razor视图引擎
- Bootstrap（UI框架）
- jQuery（JavaScript库）

### 后端技术
- .NET 6.0
- ASP.NET Core Web API
- Entity Framework Core
- 依赖注入

### 数据存储
- SQL Server
- MongoDB
- Redis（缓存）

### 任务调度
- Quartz.NET（定时任务）
- BackgroundService（后台服务）

### 消息队列
- RabbitMQ / Kafka

### 其他技术
- NLog（日志）
- Swagger（API文档）
- Raven.RPC（RPC框架）
- NPOI（Excel处理）

## 开发规范总览

### 命名规范
- 项目名: Mc.Promotion.*
- 类名: PascalCase
- 方法名: PascalCase
- 属性名: PascalCase
- 私有字段: _camelCase
- 常量: UPPER_CASE

### 代码组织
- 按功能模块组织代码
- Controller -> Service -> Repository分层
- 使用命名空间隔离不同模块
- 接口和实现分离

### 异常处理
- 使用try-catch捕获异常
- 记录详细的异常日志
- 返回友好的错误信息
- 使用全局异常过滤器

### 日志规范
- 使用NLog记录日志
- 记录关键操作和异常
- 使用不同日志级别
- 日志包含上下文信息

## 快速开始

### 新增功能开发步骤
1. 确定功能涉及的项目模块
2. 查阅对应项目的rules文件
3. 在Entity层定义数据模型
4. 在Shared层定义契约模型
5. 在Service层实现业务逻辑
6. 在MP或MPAPI层实现接口
7. 在Task层添加相关定时任务（如果需要）
8. 进行单元测试和集成测试

### Bug修复步骤
1. 定位Bug发生的项目模块
2. 查阅对应项目的rules文件
3. 使用日志分析问题原因
4. 修复代码并验证
5. 更新相关文档
6. 进行回归测试

## 注意事项

1. **共享库变更影响大**: Mc.Promotion.Shared的变更会影响所有项目，需要谨慎
2. **数据库变更需要迁移**: Entity层的变更需要考虑数据库迁移
3. **API变更需要版本控制**: MPAPI和Service的API变更需要保持向后兼容
4. **定时任务需要幂等性**: Task项目的任务需要考虑重复执行的问题
5. **敏感数据需要脱敏**: 用户手机号、身份证等敏感数据需要脱敏处理
6. **并发控制**: 活动名额等需要考虑并发控制
7. **事务一致性**: 跨项目调用需要考虑事务一致性
8. **性能优化**: 高频操作需要使用缓存优化

## 联系和支持

- 各项目的详细规则请查看对应的rules文件
- 遇到问题请先查阅相关项目的rules文档
- 代码提交前请确保遵循对应项目的开发规范