# Mc.Mall.ClientApp.WebSite 项目规则

## 项目概述
Mc.Mall.ClientApp.WebSite 是促销活动的Web站点项目，提供面向终端用户的Web界面和API接口。

## 项目职责
- 提供Web前端页面
- 处理Web端用户请求
- 提供面向Web端的API接口
- 集成前端路由和页面跳转

## 技术规范
- 框架：.NET 6.0 Web API
- 使用Mallcoo.AspNetCore.Mobile.Web框架
- 使用NewtonsoftJson进行JSON序列化
- 集成Raven RPC框架
- 提供Swagger API文档

## 依赖关系
- 主要依赖外部服务客户端
- 不直接依赖内部业务项目（通过RPC调用）

## 开发规则

### 1. Web页面设计
- 使用Mallcoo.AspNetCore.Mobile.Web框架
- 实现响应式布局
- 优化移动端用户体验
- 实现页面路由和跳转

### 2. API接口设计
- 遵循RESTful API设计规范
- 提供面向Web端的专用API
- 实现统一的响应格式
- 提供完整的API文档（Swagger）

### 3. 用户认证
- 使用Mc.ClientUser.Auth.CacheClient进行用户认证
- 实现基于Cookie或Token的认证
- 处理Web端登录和登出
- 管理用户会话

### 4. 外部服务调用
- 调用用户服务（Mc.ClientUser.Service.Client）
- 调用商城服务（Mc.Mall.Client）
- 调用运营服务（Mc.OPService.Client）
- 使用Raven.Rpc.HttpProtocol进行RPC调用

### 5. 页面跳转和重定向
- 使用Mallcoo.H5.PageRedirect.Filter处理页面跳转
- 实现移动端页面重定向逻辑
- 处理不同平台（微信、App、H5）的跳转

### 6. 错误处理
- 实现友好的错误页面
- 提供清晰的错误提示
- 记录用户操作日志
- 处理404、500等HTTP错误

### 7. 性能优化
- 使用静态资源缓存
- 优化页面加载速度
- 减少不必要的请求
- 实现懒加载

### 8. 安全规范
- 验证所有用户输入
- 防止XSS和CSRF攻击
- 实现请求验证
- 保护敏感信息

### 9. 配置管理
- 使用配置文件管理应用设置
- 支持多环境配置（开发、测试、生产）
- 管理第三方服务配置

### 10. 日志和监控
- 记录用户访问日志
- 记录API调用日志
- 实现错误日志追踪
- 使用Raven.AspNetCore.WebApiExtensions.Tracing进行链路追踪

## 重要提示
- WebSite项目是面向Web端的入口，负责页面展示和用户交互
- 复杂业务逻辑通过RPC调用后端服务实现
- 保持页面加载速度快，用户体验好
- 注意移动端适配
- 处理好不同浏览器的兼容性
- 前端资源要进行压缩和优化