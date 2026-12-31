# DayuechengShopJob 项目规则

## 项目概述
大悦城商店数据导出作业项目，用于处理商店数据的导出和Excel生成。

## 项目类型
- **框架**: .NET 6.0 控制台应用程序
- **输出类型**: 可执行文件

## 核心职责
- 商店数据导出处理
- Excel文件生成
- 后台任务调度

## 技术栈
- EPPlus: Excel操作
- Mallcoo.Extensions.Hosting: 扩展宿主
- Mc.Util: 工具类库
- Mc.Web.Util: Web工具类

## 项目依赖
```
Mc.Mall.MP.Repository
Mc.Mall.SPEntity
```

## 关键组件
- Program.cs: 程序入口
- ShopService.cs: 商店服务处理
- excel/: Excel导出目录
- Extensions/: 扩展方法

## 配置文件
- appsettings.json: 基础配置
- appsettings.Development.json: 开发环境配置
- appsettings.test.json: 测试环境配置
- appsettings.product.json: 生产环境配置
- NLog.config: 日志配置

## 开发规范
1. 导出的Excel文件统一放在excel目录下
2. 使用EPPlus进行Excel操作，版本4.5.3.3
3. 所有日志使用NLog记录
4. 配置文件根据不同环境使用不同配置