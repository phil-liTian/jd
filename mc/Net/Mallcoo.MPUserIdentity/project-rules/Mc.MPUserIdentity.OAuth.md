# Mc.MPUserIdentity.OAuth 项目规则

## 项目概述
OAuth授权服务，提供第三方授权登录接口和授权页面。

## 核心职责
- 提供OAuth授权接口API
- 提供用户授权确认页面
- 处理授权码获取和令牌交换
- 支持多种授权模式

## 主要文件结构
```
Mc.MPUserIdentity.OAuthService.HostWeb/
├── Controllers/
│   └── AuthorizeController.cs - 授权控制器
├── Views/
│   └── Authorize/ - 授权页面视图
├── Filters/ - 过滤器（异常处理、操作日志、请求验证）
├── Areas/Api/ - API区域
│   └── Controllers/AuthorizeController.cs - API授权控制器
└── App_Start/ - 应用启动配置

Mc.MPUserIdentity.OAuthService.OApi/
├── Controllers/
│   └── AuthorizeController.cs - OAuth API控制器
├── Filters/ - 过滤器
├── Areas/HelpPage/ - API帮助文档
└── App_Start/ - 应用启动配置
```

## 开发规范
1. 所有API接口遵循RESTful规范
2. 使用过滤器统一处理异常和日志
3. 授权流程必须进行安全验证
4. API响应统一使用Result类封装
5. 敏感操作需要记录操作日志

## OAuth流程规范
1. 授权码模式：Authorization Code Flow
2. 支持客户端凭证模式
3. 授权页面必须清晰展示授权范围
4. 令牌需要设置合理的过期时间
5. 刷新令牌机制要完善

## 安全规范
1. client_id和client_secret必须严格验证
2. redirect_uri必须在注册的白名单中
3. state参数必须验证防止CSRF攻击
4. 授权码使用后立即失效
5. 访问令牌使用JWT格式签名

## 依赖关系
- 依赖 Mc.MPUserIdentity.Business 处理业务逻辑
- 依赖 Mc.MPUserIdentity.Shared 中的实体和模型
- 使用RabbitMQ进行消息队列处理

## API文档
- HostWeb项目提供授权页面
- OApi项目提供OAuth API接口
- API文档地址：/Help

## 注意事项
- 授权页面要适配移动端
- API接口要兼容第三方应用
- 错误信息要标准化
- 高并发场景要考虑限流