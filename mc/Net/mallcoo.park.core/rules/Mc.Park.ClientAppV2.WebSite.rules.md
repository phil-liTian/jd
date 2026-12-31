# Mc.Park.ClientAppV2.WebSite Rules

## 项目概述
客户端应用V2版本网站项目，提供升级后的停车系统Web前端界面，支持更多功能与优化体验

## 依赖项目
- Mc.Park.Client
- Mc.Park.Service.ContractModel

## 主要功能模块
1. Web页面
   - Views/ - Razor视图页面
   - wwwroot/ - 静态资源文件（CSS, JS, 图片等）
   - Areas/ - 区域功能模块

2. 请求处理
   - Controllers/ - MVC控制器
   - Filters/ - 请求过滤与授权
   - Middleware/ - 中间件配置

3. 应用配置
   - App_Start/ - 应用启动配置
   - Properties/ - 项目属性

## 核心类
- [Program.cs](file:///Mc.Park.ClientAppV2.WebSite/Program.cs) - 应用入口
- Controllers目录下的各类MVC控制器
- Views目录下的Razor视图文件

## 配置文件
- appsettings.json - 基础配置
- appsettings.Development.json - 开发环境配置
- appsettings.test.json - 测试环境配置
- appsettings.product.json - 生产环境配置
- NLog.config - 日志配置