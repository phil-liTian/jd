# Mc.OpenPlatform.ClientApp.WebSite 项目规则

## 项目概述
客户端应用Web站点，为移动端用户提供OAuth授权、用户管理等Web界面服务，支持多版本路由。

## 主要功能模块
- **Controllers**: 各业务控制器
- **Areas/V1 & Areas/V2**: 支持多版本API区域
- **Filters**
  - ExceptionLogAttribute: 异常日志过滤器
- **Extensions**
  - ServiceCollectionExtensions: 服务集合扩展

## 技术栈
- ASP.NET Core MVC
- Newtonsoft.Json
- Mallcoo.AspNetCore.Mobile.Web (移动端支持)

## 开发规范
1. 使用MVC模式，支持视图和控制器
2. 支持版本化路由（V1/V2）
3. 使用ExceptionLogAttribute记录异常日志
4. 生产环境使用 /Error/Index 作为错误处理页面
5. 静态文件服务已启用
6. 支持文件认证重定向

## 路由规范
- 用户V1路由: /User/V1/{controller}/{action}/{id?}
- 用户V2路由: /User/V2/{controller}/{action}/{id?}
- 默认路由: {controller=Home}/{action=OAuth}/{id?}

## 配置说明
- 启用最小线程池
- 初始化最小线程: Environment.ProcessorCount * 200
- 允许同步IO
- 启用CORS
- 启用异常过滤器
- 支持从body或form绑定模型
- JSON日期格式: yyyy-MM-dd HH:mm:ss
- 忽略null值