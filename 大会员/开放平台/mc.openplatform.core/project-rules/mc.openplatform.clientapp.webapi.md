# Mc.OpenPlatform.ClientApp.WebApi 项目规则

## 项目概述
客户端应用API服务，为客户端应用提供各类业务接口，包括BI报表、用户管理、事件管理等。

## 主要功能模块
- **Controllers**
  - MainController: 主控制器
  - BaseController: 基础控制器

- **Area/BI (BI报表模块)**
  - V1/BIController: BI控制器
  - V1/BIShopController: BI店铺控制器
  - V1/BIUserController: BI用户控制器
  - V1/BIEventController: BI事件控制器
  - V2/WebhookController: Webhook控制器

- **Area/BaseController**: 区域基础控制器

- **Filters**
  - ApiLogAttribute: API日志过滤器
  - ExceptionAttribute: 异常过滤器
  - CustomConfigAttribute: 自定义配置过滤器
  - ExceptionLogAttribute: 异常日志过滤器

- **Middleware**
  - CheckParamMiddleware: 参数检查中间件

- **Extensions**
  - ServiceCollectionExtensions: 服务集合扩展

- **Util**
  - JsonUtil: JSON工具类
  - KafkaLog: Kafka日志工具
  - WebClientOpen: Web客户端工具
  - CustomConverter: 自定义转换器
  - CustomJsonModelBinder: 自定义JSON模型绑定器

- **Core**
  - WebConfig: Web配置
  - ServiceConfig: 服务配置

## 技术栈
- ASP.NET Core Web API
- Newtonsoft.Json
- Kafka (用于日志)
- Area区域划分
- 自定义模型绑定

## 开发规范
1. 使用Area划分业务模块（如BI）
2. 所有控制器继承自BaseController
3. 使用ApiLogAttribute记录API调用日志
4. 使用CheckParamMiddleware进行参数校验
5. 支持版本化路由（V1/V2）
6. 使用OpenAuthCheck进行开放API鉴权

## 路由规范
- 默认路由: {controller}/{action}/{id?}
- BI模块路由: /BI/{version}/{controller}/{action}/{id?}

## 配置说明
- 启用最小线程池
- 允许同步IO
- 启用CORS
- 支持从body或form绑定模型
- JSON日期格式: yyyy/MM/dd HH:mm:ss