# 项目架构导航指南

## 项目概述
Mallcoo MPUserIdentity 是一个基于 .NET 的用户身份认证与授权系统，提供完整的用户管理、权限控制、OAuth 2.0 授权等功能。

## 解决方案结构

### 1. Mc.MPUserIdentity.sln - 主身份认证系统
包含内部用户认证和授权的完整功能。

### 2. Mc.OpenPlatform.sln - 开放平台系统
提供第三方应用接入的开放平台OAuth服务。

### 3. Mc.MPUserIdentity.Standard.sln - 标准化组件库
跨平台的认证客户端组件，支持 .NET Standard。

---

## 项目层级架构

```
表现层 (Presentation)
├── Portal (前端门户)
├── AuthService.Host* (认证服务宿主)
└── OAuth.*.Host* (OAuth服务宿主)

服务层 (Service)
├── AuthService (认证服务)
└── OAuthService (OAuth服务)

业务逻辑层 (Business Logic)
├── Business (内部业务逻辑)
└── OpenPlatform.Business (开放平台业务逻辑)

数据访问层 (Data Access)
├── Repository (内部数据访问)
└── OpenPlatform.Repository (开放平台数据访问)

共享组件层 (Shared)
└── Shared (实体、枚举、模型、帮助类)

客户端层 (Client)
└── AuthService.Client (认证SDK)
```

---

## 各项目详细说明

### 📁 Mc.MPUserIdentity.Shared - 共享组件库
**优先级：最高**
- 作用：定义整个系统共用的实体、枚举、模型、帮助类
- 依赖：无（基础层）
- 被依赖：所有其他项目
- **关键文件：**
  - Entity/ - 数据实体
  - Enum/ - 枚举定义
  - ContractModel/ - 契约模型
  - Helper/ - 工具类
  - AuthEntity/ - 认证实体
  - OAuthEntity/ - OAuth实体

### 📁 Mc.MPUserIdentity.DataAccess - 数据访问层
**优先级：高**
- 作用：负责内部系统的MongoDB数据访问
- 依赖：Shared, MongoDB Driver
- 被依赖：Business
- **关键文件：**
  - BaseRepository_Mongo.cs - 基础仓储
  - MPUserRepo.cs - 用户数据访问
  - PermissionRepo.cs - 权限数据访问
  - RoleRepo.cs - 角色数据访问

### 📁 Mc.MPUserIdentity.Business - 业务逻辑层
**优先级：高**
- 作用：处理内部系统的业务逻辑
- 依赖：DataAccess, Shared
- 被依赖：AuthService
- **关键文件：**
  - UserBiz.cs - 用户业务逻辑
  - PermissionBiz.cs - 权限业务逻辑
  - MenuBiz.cs - 菜单业务逻辑

### 📁 Mc.MPUserIdentity.AuthService - 认证服务
**优先级：核心**
- 作用：提供用户认证、令牌管理、权限验证
- 依赖：Business, Shared
- 被依赖：Portal, 外部应用
- **子项目：**
  - AuthService/ - 核心服务实现
  - AuthService.Client/ - 客户端SDK
  - AuthService.Client.Mvc/ - MVC过滤器
  - AuthService.HostCore/ - Owin Core宿主
  - AuthService.HostWeb/ - IIS宿主

### 📁 Mc.MPUserIdentity.OAuth - OAuth服务
**优先级：核心**
- 作用：提供内部系统的OAuth 2.0 授权
- 依赖：Business, Shared
- **子项目：**
  - OAuthService.HostWeb - 授权页面
  - OAuthService.OApi - OAuth API接口

### 📁 Mc.MPUserIdentity.Portal - 用户门户
**优先级：中等**
- 作用：提供用户登录、认证确认等前端页面
- 依赖：AuthService.Client.Mvc
- **技术栈：** MVC, Bootstrap, RequireJS, jQuery

### 📁 Mc.MPUserIdentity.Standard - 标准化组件
**优先级：高**
- 作用：提供跨平台的认证客户端（.NET Standard）
- 依赖：无
- 被依赖：.NET Core应用
- **特点：** 兼容.NET Framework和.NET Core

### 📁 Mc.OpenPlatform.DataAccess - 开放平台数据访问
**优先级：高**
- 作用：负责开放平台的MongoDB数据访问
- 依赖：Shared, MongoDB Driver
- 被依赖：OpenPlatform.Business
- **特点：** 包含Lapp用户数据访问和缓存

### 📁 Mc.OpenPlatform.Business - 开放平台业务逻辑
**优先级：高**
- 作用：处理开放平台的业务逻辑
- 依赖：OpenPlatform.DataAccess, Shared
- 被依赖：OpenPlatform.OAuth
- **特点：** 包含开发者管理、应用管理、令牌管理

### 📁 Mc.OpenPlatform.OAuth - 开放平台OAuth
**优先级：核心**
- 作用：为第三方应用提供OAuth 2.0 授权
- 依赖：OpenPlatform.Business, Shared
- **子项目：**
  - ClientUserIdentity.HostWeb - 客户端用户授权
  - MPUserIdentity.HostWeb - MP用户授权
  - 包含完整的API帮助文档

---

## 技术栈

### 后端技术
- .NET Framework 4.5+
- ASP.NET MVC
- ASP.NET Web API
- Owin
- MongoDB (数据存储)
- Redis (缓存)
- RabbitMQ (消息队列)

### 前端技术
- Bootstrap (UI框架)
- jQuery (DOM操作)
- RequireJS (模块加载)
- Razor (视图引擎)

### 认证技术
- OAuth 2.0
- JWT (JSON Web Token)
- 双因素认证 (Google Authenticator)

---

## 数据库设计

### MongoDB集合
- CMSUser - CMS用户
- Role - 角色
- Permission - 权限
- Menu - 菜单
- Shop - 商店
- Site - 站点
- AuthToken - 认证令牌
- LoginLog - 登录日志
- DeveloperInfo - 开发者信息
- OAuthToken - OAuth令牌
- WebApplication - Web应用

---

## 开发工作流程

### 1. 修改实体/模型
- 文件位置：`source/Mc.MPUserIdentity.Shared/`
- 影响范围：所有项目
- 注意事项：考虑向后兼容性

### 2. 添加/修改业务逻辑
- 文件位置：`source/Mc.MPUserIdentity.Business/` 或 `source/Mc.OpenPlatform.Business/`
- 影响范围：上层服务
- 注意事项：包含完整的参数验证和异常处理

### 3. 修改数据访问
- 文件位置：`source/Mc.MPUserIdentity.Repository/` 或 `source/Mc.OpenPlatform.Repository/`
- 影响范围：Business层
- 注意事项：考虑索引优化和性能

### 4. 添加/修改API接口
- 文件位置：各Host项目的Controllers/
- 影响范围：外部调用者
- 注意事项：遵循RESTful规范，添加XML文档注释

### 5. 修改前端页面
- 文件位置：`source/Mc.MPUserIdentity.Portal.HostWeb/`
- 影响范围：用户界面
- 注意事项：保持响应式设计

---

## 常见任务快速定位

| 任务 | 相关项目 | 关键文件 |
|------|---------|---------|
| 添加新用户属性 | Shared | Entity/CMSUser.cs |
| 修改登录逻辑 | Business | UserBiz.cs |
| 添加权限控制 | Business | PermissionBiz.cs |
| 创建新API接口 | AuthService.HostCore | Controllers/*Controller.cs |
| 修改OAuth授权流程 | OAuth | Controllers/AuthorizeController.cs |
| 添加数据缓存 | DataAccess | Repository/*Repo.cs |
| 集成认证功能 | 引用AuthService.Client | CheckTokenAttribute.cs |
| 修改前端页面 | Portal | Areas/App/Controllers/*Controller.cs |

---

## 安全注意事项

1. **密码安全**：所有密码必须加密存储
2. **令牌安全**：使用HTTPS传输，设置合理过期时间
3. **授权验证**：严格验证client_id、client_secret、redirect_uri
4. **防CSRF**：state参数必须验证
5. **防XSS**：所有用户输入需要过滤
6. **日志安全**：不记录敏感信息（密码、令牌等）

---

## 部署架构

### 生产环境
- AuthService.HostCore (推荐)：Owin Core宿主
- OAuth.HostWeb：IIS托管
- MongoDB：主从复制或分片集群
- Redis：哨兵模式或集群模式
- RabbitMQ：集群模式

### 开发环境
- AuthService.HostWeb：IIS Express
- OAuth.HostWeb：IIS Express
- MongoDB：单实例
- Redis：单实例
- RabbitMQ：单实例

---

## 相关文档
- [Mc.MPUserIdentity.Business](Mc.MPUserIdentity.Business.md) - 业务逻辑层规则
- [Mc.MPUserIdentity.DataAccess](Mc.MPUserIdentity.DataAccess.md) - 数据访问层规则
- [Mc.MPUserIdentity.OAuth](Mc.MPUserIdentity.OAuth.md) - OAuth服务规则
- [Mc.MPUserIdentity.AuthService](Mc.MPUserIdentity.AuthService.md) - 认证服务规则
- [Mc.MPUserIdentity.Shared](Mc.MPUserIdentity.Shared.md) - 共享组件规则
- [Mc.MPUserIdentity.Portal](Mc.MPUserIdentity.Portal.md) - 用户门户规则
- [Mc.MPUserIdentity.Standard](Mc.MPUserIdentity.Standard.md) - 标准化组件规则
- [Mc.OpenPlatform.Business](Mc.OpenPlatform.Business.md) - 开放平台业务逻辑规则
- [Mc.OpenPlatform.DataAccess](Mc.OpenPlatform.DataAccess.md) - 开放平台数据访问规则
- [Mc.OpenPlatform.OAuth](Mc.OpenPlatform.OAuth.md) - 开放平台OAuth规则

---

## 联系与支持
- 开发团队：Mallcoo 技术团队
- 版本：1.0.0
- 最后更新：2026年2月