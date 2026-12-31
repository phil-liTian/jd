# Mc.OpenPlatform.Service.WebApi 项目规则

## 项目概述
服务端API，为内部系统和第三方应用提供OAuth、身份认证、应用管理等服务接口。

## 主要功能模块
- **Controllers**
  - BaseController: 基础控制器
  - CustomController: 自定义控制器

- **Area/Custom (自定义应用)**
  - V1/AppController: 应用控制器
  - V1/DevelopersController: 开发者控制器

- **Area/User (用户模块)**
  - V1/OAuthController: OAuth控制器
  - V1/ThirdPartyController: 第三方控制器

- **Area/Identity (身份认证模块)**
  - V1/IdentityController: 身份认证控制器

- **Extensions**
  - ServiceCollectionExtensions: 服务集合扩展

- **Core**
  - WebConfig: Web配置

- **Util**
  - KafkaLog: Kafka日志工具

## 技术栈
- ASP.NET Core Web API
- Newtonsoft.Json
- Kafka (用于日志)
- Area区域划分

## 开发规范
1. 使用Area划分业务模块（Custom、User、Identity）
2. 所有控制器继承自BaseController
3. 支持版本化路由（V1）
4. 禁用Model状态验证过滤器（SuppressModelStateInvalidFilter = true）
5. 静态文件服务已启用

## 路由规范
- 默认路由: {controller}/{action}/{id?}

## 配置说明
- 启用最小线程池
- 允许同步IO
- 启用CORS
- 支持从body或form绑定模型
- JSON日期格式: yyyy/MM/dd HH:mm:ss
- 忽略null值
- 保持默认属性解析器