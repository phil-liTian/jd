# Mc.Content.MP.ClientApp.WebSite 项目规则

## 项目概述
该项目是小程序的Web网站层，提供小程序网页端的内容展示和交互功能。

## 职责范围
- 提供Web页面和接口
- 处理HTTP请求和响应
- 实现小程序网页功能
- 支持多区域（Areas）管理

## 技术要求
- 目标框架：net6.0
- 启用可空引用类型和隐式using
- 使用ASP.NET Core MVC框架
- 集成链路追踪

## 项目结构
- **Controllers/** - 控制器目录
- **Views/** - 视图目录（ASP.NET MVC）
- **Areas/** - 区域目录（模块化视图组织）
- **App_Start/** - 应用启动配置目录
- **Extensions/** - 扩展方法目录
- **Filter/** - 过滤器目录
- **Models/** - 模型目录
- **Temp/** - 临时文件目录
- **Templet/** - 模板目录
- **Util/** - 工具类目录
- **Properties/** - 项目属性目录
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
- 不包含业务逻辑，应委托给Business层或通过Client调用API
- 不直接访问数据库
- 注意小程序网页性能和加载速度
- 考虑SEO优化