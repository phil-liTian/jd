# Mc.OpenPlatform.Business 项目规则

## 项目概述
开放平台业务逻辑层，处理开放平台相关的业务逻辑。

## 核心职责
- 开发者信息管理业务逻辑
- OAuth令牌管理业务逻辑
- 开放用户管理业务逻辑
- 临时票据管理业务逻辑
- Web应用管理业务逻辑
- Lapp用户业务逻辑

## 主要文件结构
```
Mc.OpenPlatform.Business/
├── DeveloperInfoBiz.cs - 开发者信息业务逻辑
├── OAuthTokenBiz.cs - OAuth令牌业务逻辑
├── OpenUserBiz.cs - 开放用户业务逻辑
├── TemporaryTicketBiz.cs - 临时票据业务逻辑
├── WebApplicationBiz.cs - Web应用业务逻辑
└── LappUser/ - Lapp用户相关业务逻辑
    ├── UserBiz.cs
    └── UserTokenBiz.cs
```

## 开发规范
1. 所有Biz类命名统一以Biz结尾
2. 业务逻辑方法必须包含参数验证
3. 调用DataAccess层进行数据操作
4. 异常处理要向上传递或记录日志
5. 关键业务操作需要添加日志记录

## OAuth业务逻辑规范
1. 开发者申请注册流程验证
2. 应用授权范围验证
3. 令牌生成和刷新逻辑
4. 临时票据过期处理
5. 用户授权状态管理

## 依赖关系
- 依赖 Mc.OpenPlatform.DataAccess 进行数据访问
- 依赖 Mc.MPUserIdentity.Shared 中的共享实体
- 被上层服务调用

## 注意事项
- 不要在此层直接进行HTTP请求或外部服务调用
- 业务逻辑要事务性操作时，应在上层服务控制事务
- 开放平台业务要与内部认证业务区分开