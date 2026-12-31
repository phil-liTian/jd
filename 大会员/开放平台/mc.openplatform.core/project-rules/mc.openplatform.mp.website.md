# Mc.OpenPlatform.MP.WebSite 项目规则

## 项目概述
小程序（MP）管理Web站点，提供小程序开发者后台、第三方应用管理等功能。

## 主要功能模块
- **Controllers**
  - DeveloperController: 开发者控制器（默认首页）
  - BaseController: 基础控制器
  - AppController: 应用控制器
  - ThirdPartyController: 第三方控制器
  - ErrorController: 错误控制器
  - ImportController: 导入控制器

- **Areas/API**: API区域，提供API接口

- **Filters**
  - CustomExceptionFilter: 自定义异常过滤器
  - BasicAttribute: 基础属性过滤器
  - CheckLoginAttribute: 登录检查过滤器
  - CheckPermissionAttribute: 权限检查过滤器
  - CheckPermissionThirdPartyAttribute: 第三方权限检查过滤器

- **Core**
  - Pager: 分页工具
  - CheckLoginUtil: 登录检查工具
  - PermissionList: 权限列表

- **App_Start**
  - ServiceCollectionExtensions: 服务集合扩展
  - ServiceConfig: 服务配置

- **Pages**: Razor Pages
  - Index, Privacy, Error等页面

## 技术栈
- ASP.NET Core MVC
- Razor Pages
- Mallcoo.AspNetCore.MP (小程序支持)
- Newtonsoft.Json

## 开发规范
1. 使用MVC模式和Razor Pages
2. 使用CheckLoginAttribute检查登录状态
3. 使用CheckPermissionAttribute检查权限
4. 使用CustomExceptionFilter处理全局异常
5. 生产环境使用 /Error/Index 作为错误处理页面
6. 静态文件服务已启用
7. 支持表单值限制扩展（ValueCountLimit: 16384）

## 路由规范
- API区域路由: /API/{controller}/{action}/{id?}
- 默认路由: {controller=Developer}/{action=Index}/{id?}

## 配置说明
- 启用最小线程池
- 允许同步IO
- 配置MP认证服务客户端地址
- 支持从body或form绑定模型
- JSON日期格式: yyyy-MM-dd HH:mm:ss
- 抑制异步后缀（SuppressAsyncSuffixInActionNames = false）