# Mc.Content.ClientApp.WebSite 项目规则

## 项目概述
该项目是客户端应用的Web网站层，提供网页端的内容展示和交互功能。

## 职责范围
- 提供Web页面和接口
- 处理HTTP请求和响应
- 实现静态文件中间件
- 处理移动端网页适配

## 技术要求
- 目标框架：net6.0
- 启用可空引用类型和隐式using
- 使用Mallcoo.AspNetCore.Mobile.Web框架
- 支持Newtonsoft.Json序列化
- 集成Raven.Rpc.HttpProtocol.Tracing链路追踪

## 依赖关系
- 引用Mc.Content.Client
- 引用Mc.ClientUser.Service.Client
- 引用Mc.ClientUser.Service.ContractModel
- 引用Mc.Config.Service.Client
- 引用Mallcoo.Extensions

## 项目结构
- **Controllers/** - 控制器目录
- **Views/** - 视图目录（ASP.NET MVC）
- **App_Start/** - 应用启动配置目录
- **Util/** - 工具类目录
- **Properties/** - 项目属性目录
- **Filters/** - 过滤器目录（待添加）
- **wwwroot/** - 静态文件目录

## 核心文件
- **Program.cs** - 程序入口和配置
- **CustomStaticFileMiddleware.cs** - 自定义静态文件中间件

## 配置文件
- **appsettings.json** - 基础配置
- **appsettings.Development.json** - 开发环境配置
- **appsettings.test.json** - 测试环境配置
- **appsettings.product.json** - 生产环境配置
- **NLog.config** - 日志配置

## 修改规则
1. 控制器应遵循MVC模式
2. 视图应使用Razor语法
3. 路由配置应遵循RESTful规范
4. 静态文件处理应使用自定义中间件
5. 敏感页面应添加认证和授权
6. 移动端适配应考虑响应式设计

## 注意事项
- 不包含业务逻辑，应委托给Service层或通过Client调用API
- 不直接访问数据库
- 注意移动端性能和加载速度
- 考虑SEO优化