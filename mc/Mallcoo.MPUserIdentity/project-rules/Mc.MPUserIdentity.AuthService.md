# Mc.MPUserIdentity.AuthService 项目规则

## 项目概述
认证服务，提供用户认证、权限验证、令牌管理等核心认证功能。

## 核心职责
- 用户登录认证
- 访问令牌（Token）管理
- 权限验证
- CMS用户管理
- 商城和站点配置管理

## 主要文件结构
```
Mc.MPUserIdentity.AuthService/
├── CMSUserService.cs - CMS用户服务
├── AuthTokenService.cs - 认证令牌服务
├── AuthConfigService.cs - 认证配置服务
├── PermissionService.cs - 权限服务
├── RoleService.cs - 角色服务
└── SiteService.cs - 站点服务

Mc.MPUserIdentity.AuthService.Client/
├── AuthAPIClient.cs - 认证API客户端
├── WebSiteAuth.cs - 网站认证
├── Auth/ - 认证模块
│   ├── Authorizer.cs - 授权器
│   └── IdentityContext.cs - 身份上下文

Mc.MPUserIdentity.AuthService.Client.Mvc/
├── CheckTokenAttribute.cs - MVC令牌检查过滤器
├── InnerAuth.cs - 内部认证
└── Auth/Authorizer.cs - MVC授权器

Mc.MPUserIdentity.AuthService.Client.WebApi/
└── CheckTokenAttribute.cs - WebApi令牌检查过滤器

Mc.MPUserIdentity.AuthService.HostCore/
├── Controllers/ - API控制器
│   ├── AuthTokenController.cs
│   ├── UserController.cs
│   └── PermissionController.cs
├── Filters/ - 过滤器
└── Startup.cs - 启动配置

Mc.MPUserIdentity.AuthService.HostWeb/
├── Controllers/ - Web控制器
└── Filters/ - 过滤器

Mc.MPUserIdentity.AuthService.HostWinS/
└── Windows服务宿主程序

Mc.MPUserIdentity.AuthService.HostConsole/
└── 控制台宿主程序
```

## 开发规范
1. Service层处理业务逻辑和事务
2. Client层提供SDK供外部调用
3. 所有API接口统一返回Result对象
4. 使用过滤器进行统一认证和授权
5. Token验证必须在过滤器层完成

## 令牌管理规范
1. Access Token有效期2小时
2. Refresh Token有效期30天
3. 令牌存储在Redis中
4. 令牌验证通过缓存提高性能
5. 令牌失效必须立即从缓存移除

## 认证流程
1. 用户提交用户名密码
2. 验证用户信息
3. 生成Access Token和Refresh Token
4. 返回令牌给客户端
5. 客户端携带Token访问受保护资源

## 安全规范
1. 密码必须加密存储
2. 敏感操作需要二次验证
3. Token传输使用HTTPS
4. 登录失败次数限制
5. 异常登录行为监控

## 宿主程序
- HostCore：Owin Core宿主，推荐使用
- HostWeb：IIS Web宿主
- HostWinS：Windows服务宿主
- HostConsole：控制台宿主（开发测试用）

## 依赖关系
- 依赖 Mc.MPUserIdentity.Business 处理业务
- 依赖 Mc.MPUserIdentity.Shared 中的实体
- Client项目可被其他项目引用

## 注意事项
- Service方法要保持幂等性
- 高并发场景要考虑缓存策略
- 认证失败不要暴露详细信息
- 日志记录要完整但不包含敏感信息