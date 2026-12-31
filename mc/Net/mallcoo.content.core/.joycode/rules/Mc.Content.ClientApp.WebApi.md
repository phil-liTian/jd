# Mc.Content.ClientApp.WebApi 项目规则

## 项目概述
该项目是客户端应用的Web API接口层，提供RESTful API服务供移动端和第三方调用。

## 职责范围
- 提供HTTP API接口
- 处理HTTP请求和响应
- 参数验证和异常处理
- API版本管理

## 技术要求
- 目标框架：net6.0
- 启用可空引用类型和隐式using
- 使用Mallcoo.AspNetCore.Mobile.Api框架
- 支持Newtonsoft.Json序列化
- 集成Raven.Rpc.HttpProtocol.Tracing链路追踪

## 依赖关系
- 引用Mc.Content.ClientApp.Service
- 引用Mc.ClientUser.Service.Client
- 引用Mc.Web.Util
- 引用Raven.Rpc.HttpProtocol.Tracing (版本 2.0.3)
- 引用Microsoft.AspNetCore.Mvc.NewtonsoftJson (版本 6.0.20)

## 项目结构
- **Controllers/** - API控制器目录
- **Core/** - 核心功能目录
- **Extensions/** - 扩展方法目录
- **Properties/** - 项目属性目录
- **Filters/** - 过滤器目录（待添加）

## 修改规则
1. 控制器应继承适当的基类
2. API路由应遵循RESTful规范
3. 所有API方法应返回统一的响应格式
4. 使用特性进行参数验证
5. 敏感接口应添加认证和授权
6. 异常应统一处理并返回友好错误信息
7. API应有适当的日志记录

## 配置文件
- **appsettings.json** - 基础配置
- **appsettings.Development.json** - 开发环境配置
- **appsettings.test.json** - 测试环境配置
- **appsettings.product.json** - 生产环境配置
- **badwords.txt** - 敏感词过滤词库

## 注意事项
- 不包含业务逻辑，应委托给Service层
- 不直接访问数据库
- 注意API性能和响应时间
- 考虑API安全性（防刷、限流等）