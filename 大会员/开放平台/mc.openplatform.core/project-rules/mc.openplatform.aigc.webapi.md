# Mc.OpenPlatform.Aigc.WebApi 项目规则

## 项目概述
AI聊天相关API服务，提供AI对话接口和流式响应功能。

## 主要功能模块
- **Controllers**
  - AIController: AI对话控制器，提供聊天接口
  - BaseController: 基础控制器
  - TestController: 测试控制器

- **Core**
  - AigcChatService: AI聊天服务
  - ChatModel: 聊天模型
  - PromptModel: 提示词模型
  - ChoiceModel: 选择模型
  - ChatResponseUtil: 聊天响应工具
  - PushStreamResult: 流式推送结果
  - GetChatRequest: 获取聊天请求
  - JavaResponse: Java响应模型
  - WebConfig: Web配置
  - ServiceConfig: 服务配置

- **Filters**
  - ApiLogAttribute: API日志过滤器
  - ExceptionAttribute: 异常过滤器
  - CustomConfigAttribute: 自定义配置过滤器
  - ExceptionLogAttribute: 异常日志过滤器

- **Extensions**
  - ServiceCollectionExtensions: 服务集合扩展

- **Util**
  - KafkaLog: Kafka日志工具

## 技术栈
- ASP.NET Core Web API
- Newtonsoft.Json
- Kafka (用于日志)
- 流式响应 (Server-Sent Events)

## 开发规范
1. 所有控制器继承自BaseController
2. 使用ApiLogAttribute记录API调用日志
3. 使用ExceptionAttribute处理全局异常
4. 流式响应使用PushStreamResult
5. AI对话接口支持异步调用

## 配置说明
- 启用最小线程池
- 允许同步IO
- 启用CORS
- 支持从body或form绑定模型
- JSON日期格式: yyyy/MM/dd HH:mm:ss