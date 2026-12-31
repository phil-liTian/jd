# Mc.Content 内容管理系统 - 项目架构导航

## 项目概述

Mc.Content 是一个基于 .NET 6/Standard 的内容管理系统，采用分层架构设计，支持多端访问（移动端、小程序、网页端）。系统使用 MongoDB 作为数据存储，提供文章、广告、销售、问卷等多种内容管理功能。

## 技术栈

- **框架**: .NET 6.0 (Web层) / .NET Standard 2.1 (业务层和数据层)
- **数据库**: MongoDB
- **序列化**: Newtonsoft.Json
- **对象映射**: EmitMapper
- **日志**: NLog
- **链路追踪**: Raven.Rpc.HttpProtocol.Tracing

## 架构分层

解决方案按照经典的分层架构组织，分为以下层级：

```
0.Shared (共享层)
    ↓
1.Entity (实体层)
    ↓
2.DataAccess (数据访问层)
    ↓
3.Business (业务逻辑层)
    ↓
4.Service (服务层)
    ↓
5.Client (客户端层)
    ↓
6.WebApi (API层) / 7.WebSite (网站层)
```

## 各层级说明

### 0.Shared - 共享层

包含跨项目共享的基础设施和通用组件。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.Code | 系统状态码和错误码定义 | [Mc.Content.Code.md](Mc.Content.Code.md) |
| Mc.Content.Enum | 业务枚举类型定义 | [Mc.Content.Enum.md](Mc.Content.Enum.md) |

### 1.Entity - 实体层

定义所有业务领域的实体模型和数据结构。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.Entity | 核心实体定义（Content、Photo、Recommend等） | [Mc.Content.Entity.md](Mc.Content.Entity.md) |

### 2.DataAccess - 数据访问层

负责数据访问和仓储实现，使用 MongoDB。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.BaseRepository | 基础数据访问层，提供通用仓储基类 | [Mc.Content.BaseRepository.md](Mc.Content.BaseRepository.md) |
| Mc.Content.ClientApp.Repository | 客户端应用数据仓储 | [Mc.Content.ClientApp.Repository.md](Mc.Content.ClientApp.Repository.md) |
| Mc.Content.Service.Repository | 后端服务数据仓储 | [Mc.Content.Service.Repository.md](Mc.Content.Service.Repository.md) |
| Mc.Content.MP.Repository | 小程序数据仓储 | [Mc.Content.MP.Repository.md](Mc.Content.MP.Repository.md) |
| Mc.Mall.SharedRepository | 共享数据仓储（商场、店铺等） | [Mc.Mall.SharedRepository.md](Mc.Mall.SharedRepository.md) |

### 3.Business - 业务逻辑层

实现核心业务逻辑和规则。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.ClientApp.Service | 客户端应用业务服务 | [Mc.Content.ClientApp.Service.md](Mc.Content.ClientApp.Service.md) |
| Mc.Content.Service | 后端服务业务逻辑 | [Mc.Content.Service.md](Mc.Content.Service.md) |
| Mc.Content.MP.Business | 小程序业务逻辑 | [Mc.Content.MP.Business.md](Mc.Content.MP.Business.md) |
| Mc.Mall.MP.Business | 小程序商场业务逻辑 | [Mc.Mall.MP.Business.md](Mc.Mall.MP.Business.md) |

### 4.Service - 服务契约层

定义服务的接口和数据传输对象（DTO）。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.ClientApp.Service.ContractModel | 客户端应用服务契约模型 | [Mc.Content.ClientApp.Service.ContractModel.md](Mc.Content.ClientApp.Service.ContractModel.md) |
| Mc.Content.Service.ContractModel | 后端服务契约模型 | [Mc.Content.Service.ContractModel.md](Mc.Content.Service.ContractModel.md) |
| Mc.Content.Service.Code | 后端服务状态码 | [Mc.Content.Service.Code.md](Mc.Content.Service.Code.md) |
| Mc.Content.ViewModel | 视图模型定义 | [Mc.Content.ViewModel.md](Mc.Content.ViewModel.md) |

### 5.Client - 客户端层

提供对外部服务的调用封装。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.Client | 内容服务客户端SDK | [Mc.Content.Client.md](Mc.Content.Client.md) |
| Mc.Survey.Client | 问卷服务客户端SDK | [Mc.Survey.Client.md](Mc.Survey.Client.md) |

### 6.WebApi - API层

提供 RESTful API 接口。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.ClientApp.WebApi | 客户端应用API | [Mc.Content.ClientApp.WebApi.md](Mc.Content.ClientApp.WebApi.md) |
| Mc.Content.Service.WebApi | 后端服务API | [Mc.Content.Service.WebApi.md](Mc.Content.Service.WebApi.md) |

### 7.WebSite - 网站层

提供 Web 页面和 MVC 接口。

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.ClientApp.WebSite | 客户端应用网站 | [Mc.Content.ClientApp.WebSite.md](Mc.Content.ClientApp.WebSite.md) |
| Mc.Content.MP.ClientApp.WebSite | 小程序网站 | [Mc.Content.MP.ClientApp.WebSite.md](Mc.Content.MP.ClientApp.WebSite.md) |
| Mc.Content.MG.ClientApp.WebSite | MG平台网站 | [Mc.Content.MG.ClientApp.WebSite.md](Mc.Content.MG.ClientApp.WebSite.md) |

### 其他支持项目

| 项目 | 说明 | Rules文件 |
|------|------|-----------|
| Mc.Content.ClientApp.MQService | 消息队列服务 | [Mc.Content.ClientApp.MQService.md](Mc.Content.ClientApp.MQService.md) |

## 业务模块

系统包含以下主要业务模块：

### 文章管理 (Article)
- 文章发布、编辑、删除
- 文章分类管理
- 文章阅读数统计
- 文章点赞功能
- 文章评论管理

### 广告管理 (Ads)
- 广告位管理
- 广告内容管理
- 广告屏蔽配置
- 广告投放策略

### 销售管理 (Sales)
- 销售数据统计
- 店铺分组管理
- 优惠券管理
- 营销活动管理

### 问卷管理 (Survey)
- 问卷创建和发布
- 问卷数据收集
- 问卷结果分析

### 推荐管理 (Recommend)
- 内容推荐配置
- 推荐算法支持
- 个性化推荐

### 商场配置 (MallConfig)
- 商场信息管理
- 页面位置配置
- 服务模块配置
- 地图设施管理

## 开发指南

### 1. 项目依赖原则

遵循自上而下的依赖原则：
- 上层可以依赖下层
- 下层不能依赖上层
- 同层之间应尽量减少依赖

### 2. 代码修改流程

当需要修改功能时，按照以下流程：

```
需求分析 → 确定修改层级 → 修改对应项目 → 更新相关契约 → 测试验证
```

**示例：添加新的文章字段**

1. 修改 [Mc.Content.Entity](Mc.Content.Entity.md) 添加实体字段
2. 修改对应的 [Repository](Mc.Content.ClientApp.Repository.md) 更新数据访问
3. 修改对应的 [Service](Mc.Content.ClientApp.Service.md) 更新业务逻辑
4. 更新 [ContractModel](Mc.Content.ClientApp.Service.ContractModel.md) 添加响应字段
5. 更新 [WebApi](Mc.Content.ClientApp.WebApi.md) 或 [WebSite](Mc.Content.ClientApp.WebSite.md) 返回新字段

### 3. 新增功能模块

新增功能模块时，需要创建以下项目组件：

1. **Entity层**: 定义实体类
2. **Repository层**: 实现数据访问
3. **Service层**: 实现业务逻辑
4. **ContractModel层**: 定义请求/响应模型
5. **WebApi/WebSite层**: 暴露接口
6. **Enum层**: 添加相关枚举

### 4. 代码规范

- 所有公开API必须使用 `async/await` 异步模式
- 使用可空引用类型（`<Nullable>enable</Nullable>`）
- 所有公开类型和成员必须添加 XML 文档注释
- 命名规范：
  - 类名：PascalCase
  - 方法名：PascalCase
  - 属性名：PascalCase
  - 私有字段：_camelCase
  - 参数：camelCase

### 5. 异常处理

- Repository层：抛出明确的异常，包含详细的错误信息
- Service层：捕获异常，转换为业务友好的错误响应
- WebApi/WebSite层：统一异常处理，返回标准错误格式

### 6. 数据库操作

- 使用 MongoDB 聚合操作优化复杂查询
- 注意索引的使用和查询性能
- 分页查询必须使用 Skip 和 Limit
- 大数据量操作使用批量处理

## 环境配置

系统支持多环境配置：

- **Development**: 开发环境（本地调试）
- **Test**: 测试环境（集成测试）
- **Production**: 生产环境（线上运行）

配置文件命名：`appsettings.{Environment}.json`

## 外部服务依赖

系统依赖以下外部服务：

- **用户中心** (Mc.ClientUser.*)
- **优惠券中心** (Mc.Coupon.*)
- **折扣服务** (MC.ZGDiscount.*)
- **抽奖服务** (Mc.Lottery.*)
- **问卷服务** (Mc.Survey.*)
- **停车服务** (Mc.Park.*)

## 快速定位指南

### 我需要修改数据模型
→ 查看 [Mc.Content.Entity](Mc.Content.Entity.md)

### 我需要添加新的API接口
→ 查看 [Mc.Content.ClientApp.WebApi](Mc.Content.ClientApp.WebApi.md) 或 [Mc.Content.Service.WebApi](Mc.Content.Service.WebApi.md)

### 我需要实现新的业务逻辑
→ 查看 [Mc.Content.ClientApp.Service](Mc.Content.ClientApp.Service.md) 或 [Mc.Content.MP.Business](Mc.Content.MP.Business.md)

### 我需要优化数据库查询
→ 查看 [Mc.Content.ClientApp.Repository](Mc.Content.ClientApp.Repository.md) 或 [Mc.Content.MP.Repository](Mc.Content.MP.Repository.md)

### 我需要修改前端页面
→ 查看 [Mc.Content.ClientApp.WebSite](Mc.Content.ClientApp.WebSite.md) 或 [Mc.Content.MP.ClientApp.WebSite](Mc.Content.MP.ClientApp.WebSite.md)

### 我需要添加新的枚举
→ 查看 [Mc.Content.Enum](Mc.Content.Enum.md)

### 我需要修改状态码
→ 查看 [Mc.Content.Code](Mc.Content.Code.md) 或 [Mc.Content.Service.Code](Mc.Content.Service.Code.md)

## 注意事项

1. **向后兼容性**: 修改API接口时必须考虑向后兼容，必要时使用版本控制
2. **性能优化**: 数据库查询、API调用、消息处理都要考虑性能
3. **安全性**: 敏感数据需要加密，接口需要认证授权
4. **日志记录**: 关键操作必须记录日志，便于问题排查
5. **异常处理**: 所有异常都要被适当捕获和处理，返回友好错误信息
6. **测试覆盖**: 修改代码后必须进行充分测试
7. **文档更新**: 修改功能后需要更新相关文档

## 联系方式

如需了解更详细的项目信息，请参考各项目的具体 Rules 文件。