# Mc.Content.MG.ClientApp.WebSite 项目规则

## 项目概述
该项目是MG（可能指某个特定平台或业务）的Web网站层，提供相关的内容展示和交互功能。

## 职责范围
- 提供Web页面和接口
- 处理HTTP请求和响应
- 实现MG平台相关的网页功能
- 支持多区域（Areas）管理

## 技术要求
- 目标框架：net6.0
- 使用ASP.NET Core MVC框架

## 项目结构
- **Controllers/** - 控制器目录
- **Views/** - 视图目录（ASP.NET MVC）
- **Areas/** - 区域目录（模块化视图组织）
- **Config/** - 配置文件目录
- **Filters/** - 过滤器目录
- **Properties/** - 项目属性目录
- **Util/** - 工具类目录
- **wwwroot/** - 静态文件目录

## 核心文件
- **Program.cs** - 程序入口和配置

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
4. 使用区域（Areas）组织不同模块
5. 敏感页面应添加认证和授权
6. 移动端适配应考虑响应式设计

## 注意事项
- 不包含业务逻辑，应委托给业务层或通过Client调用API
- 不直接访问数据库
- 注意网页性能和加载速度
- 考虑SEO优化