# Mc.MPUserIdentity.Business 项目规则

## 项目概述
业务逻辑层，处理用户身份认证相关的所有业务逻辑。

## 核心职责
- 用户管理业务逻辑（UserBiz）
- 权限管理业务逻辑（PermissionBiz）
- 菜单管理业务逻辑（MenuBiz）
- 登录日志业务逻辑（LoginLogBiz）
- OAuth相关业务逻辑
- 商城和站点管理业务逻辑
- 短信验证码发送业务逻辑

## 主要文件结构
```
├── UserBiz.cs - 用户业务逻辑核心类
├── PermissionBiz.cs - 权限业务逻辑
├── MenuBiz.cs - 菜单业务逻辑
├── LoginLogBiz.cs - 登录日志业务逻辑
├── ShopBiz.cs - 商店业务逻辑
├── SiteBiz.cs - 站点业务逻辑
├── OAuth/ - OAuth相关业务逻辑
│   ├── DeveloperInfoBiz.cs
│   ├── OAuthTokenBiz.cs
│   ├── OpenUserBiz.cs
│   ├── TemporaryTicketBiz.cs
│   └── WebApplicationBiz.cs
└── ServiceContainer.cs - 服务容器
```

## 开发规范
1. 所有Biz类命名统一以Biz结尾
2. 业务逻辑方法必须包含参数验证
3. 调用DataAccess层进行数据操作
4. 异常处理要向上传递或记录日志
5. 关键业务操作需要添加日志记录

## 依赖关系
- 依赖 Mc.MPUserIdentity.DataAccess 进行数据访问
- 依赖 Mc.MPUserIdentity.Shared 中的实体和枚举
- 被上层服务（如AuthService）调用

## 注意事项
- 不要在此层直接进行HTTP请求或外部服务调用
- 业务逻辑要事务性操作时，应在上层服务控制事务