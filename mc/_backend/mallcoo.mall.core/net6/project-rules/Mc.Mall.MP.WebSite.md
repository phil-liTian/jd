# Mc.Mall.MP.WebSite 项目规则

## 项目概述
商场管理平台微信公众号后端站点，提供商场管理的Web接口和页面展示。

## 项目类型
- **框架**: ASP.NET Core 6.0 Web应用程序
- **架构**: MVC架构

## 核心职责
- 商场管理后台系统
- 微信公众号接口
- 商家功能管理
- 活动和促销管理

## 技术栈
- Mallcoo.AspNetCore.MP: 公众号核心框架
- Mallcoo.AspNetCore.Mvc: MVC框架
- HtmlSanitizer: HTML清理
- SkiaSharp: 图形处理
- System.Drawing.Common: 图形处理

## 项目依赖
```
Mc.Mall.MP.Business
```

## 集成服务
- liteapp.service.mallcoo.cn: 小程序服务
- Mallcoo.Fun.Service.Client: 乐趣服务
- Mallcoo.PMS.Client: PMS系统
- Mc.AppStore.Client: 应用商店
- Mc.Brand.Service.Client: 品牌服务
- Mc.Lottery.Client: 抽奖服务
- Mc.Park.DiscountService.Client: 停车优惠服务
- Mc.TaobaoProxy.Client: 淘宝代理服务
- msg2.dispatcher.mallcoo.cn: 消息分发服务
- Mc.MultiMedia.OSS.Client: OSS客户端
- Mc.MultiMedia.Upload.Client: 上传服务

## 关键组件
- Controllers/: 控制器
- Views/: 视图页面
- Areas/: 区域模块（PQR等）
- html/: 静态页面V1
- htmlV2/: 静态页面V2
- App_Data/: 应用数据
- Temp/: 临时文件目录

## 配置文件
- appsettings.json: 基础配置
- appsettings.Development.json: 开发环境配置
- appsettings.test.json: 测试环境配置
- appsettings.product.json: 生产环境配置
- NLog.config: 日志配置
- WebConfig.cs: Web配置类

## 开发规范
1. 遵循MVC架构模式
2. 控制器按功能模块分类
3. 视图文件使用Razor语法
4. 静态资源放在wwwroot目录
5. 区域模块按业务划分（如PQR）
6. 使用HtmlSanitizer清理HTML内容
7. 图像处理使用SkiaSharp或System.Drawing.Common
8. 遵循RESTful API设计规范