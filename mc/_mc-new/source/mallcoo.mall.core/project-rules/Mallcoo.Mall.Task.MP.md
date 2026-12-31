# Mallcoo.Mall.Task.MP 项目规则

## 项目概述
商场管理平台任务处理项目，处理后台定时任务和作业。

## 项目类型
- **框架**: .NET 6.0 Worker Service
- **架构**: 后台服务

## 核心职责
- 后台任务调度
- 定时作业执行
- 任务队列处理

## 技术栈
- Microsoft.Extensions.Hosting: 扩展宿主

## 项目依赖
```
无外部项目依赖
```

## 关键组件
- Program.cs: 程序入口
- Worker.cs: 工作者服务

## 配置文件
- appsettings.json: 基础配置
- appsettings.Development.json: 开发环境配置

## 开发规范
1. 遵循Worker Service模式
2. 任务继承BackgroundService
3. 使用依赖注入管理服务
4. 任务执行要有完善的日志记录
5. 任务异常要有适当的处理和重试机制
6. 配置文件根据环境使用不同配置