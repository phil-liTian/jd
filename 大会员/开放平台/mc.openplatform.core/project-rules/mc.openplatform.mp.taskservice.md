# Mc.OpenPlatform.MP.TaskService 项目规则

## 项目概述
小程序（MP）后台任务服务，负责处理定时任务、第三方店铺代码同步等后台作业。

## 主要功能模块
- **Worker**: 后台工作进程，继承自BackgroundService
- **ThirdPartyShopCodeService**: 第三方店铺代码服务（单例）
- **Extensions**
  - ServiceCollectionExtensions: 服务集合扩展

- **ConfigHelper**: 配置帮助类
- **Export**: 导出功能模块

## 技术栈
- .NET Core Worker Service
- Mallcoo.Extensions.Hosting
- Raven.Rpc.HttpProtocol (RPC通信)
- 后台任务 (BackgroundService)

## 开发规范
1. 使用BackgroundService实现后台任务
2. 使用Raven RPC进行服务间通信
3. 配置统一从本地 appsettings 读取（已去除配置中心 Mc.Config.Service.Client 依赖）
4. 仓储容器初始化：RepositoryContainer.SetServiceProvider

## 配置说明
- 启用最小线程池
- 启用请求缓冲（EnableBuffering）
- 使用RPC HttpClient进行服务调用

## 关键依赖
- Mc.OpenPlatform.Entity
- Mc.OpenPlatform.MP.Service
- Mc.OpenPlatform.MP.Repository