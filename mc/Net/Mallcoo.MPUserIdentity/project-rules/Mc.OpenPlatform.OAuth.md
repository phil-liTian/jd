# Mc.OpenPlatform.OAuth 项目规则

## 项目概述
开放平台OAuth服务，为第三方应用提供开放平台授权接口。

## 核心职责
- 提供开放平台OAuth授权接口
- 提供授权页面
- 处理客户端用户身份认证
- 提供API文档
- 支持多种授权模式

## 主要文件结构
```
Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb/
├── Controllers/
│   └── AuthorizeController.cs - 授权控制器
├── Areas/Api/Controllers/AuthorizeController.cs - API授权控制器
├── Filters/ - 过滤器（异常处理、操作日志、请求验证）
├── Core/ - 核心配置（RabbitMQ、WebConfig）
└── App_Start/ - 应用启动配置

Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb/
├── Controllers/
│   └── AuthorizeController.cs - MP用户授权控制器
├── Areas/Api/Controllers/AuthorizeController.cs - API授权控制器
├── Areas/HelpPage/ - API帮助文档
├── Filters/ - 过滤器
├── Core/ - 核心配置
├── Views/Authorize/ - 授权页面视图
├── Test/ - 测试页面
└── App_Start/ - 应用启动配置

Mc.OpenPlatform.OAuth.ClientUserIdentity.HostConsole/
└── Program.cs - 控制台宿主程序

Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Test/
└── Program.cs - 测试程序
```

## 开发规范
1. 所有API接口遵循RESTful规范
2. 使用过滤器统一处理异常和日志
3. 授权流程必须进行安全验证
4. API响应统一使用Result类封装
5. 敏感操作需要记录操作日志

## OAuth流程规范
1. 授权码模式：Authorization Code Flow
2. 简化模式：Implicit Flow
3. 客户端凭证模式：Client Credentials Flow
4. 授权页面必须清晰展示授权范围
5. 令牌需要设置合理的过期时间

## 安全规范
1. client_id和client_secret必须严格验证
2. redirect_uri必须在注册的白名单中
3. state参数必须验证防止CSRF攻击
4. 授权码使用后立即失效
5. 访问令牌使用JWT格式签名
6. 敏感数据传输使用HTTPS

## API文档
- MPUserIdentity.HostWeb项目提供完整的API帮助文档
- 访问地址：/Help
- 支持在线测试API接口

## 宿主程序
- HostWeb：IIS Web宿主，生产环境使用
- HostConsole：控制台宿主，开发测试使用
- Test：单元测试项目

## 依赖关系
- 依赖 Mc.OpenPlatform.Business 处理业务逻辑
- 依赖 Mc.MPUserIdentity.Shared 中的实体和模型
- 使用RabbitMQ进行消息队列处理

## 注意事项
- 开放平台OAuth与内部认证OAuth要区分开
- API接口要兼容第三方应用
- 错误信息要标准化
- 高并发场景要考虑限流
- 授权页面要适配移动端
- 测试页面仅开发环境使用