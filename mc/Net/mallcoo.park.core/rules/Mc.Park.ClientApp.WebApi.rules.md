# Mc.Park.ClientApp.WebApi Rules

## 项目概述
客户端应用Web API项目，提供停车系统客户端应用的后端API服务，处理HTTP请求与响应

## 依赖项目
- Mc.Park.Service
- Mc.Park.Entity
- Mc.Park.Enum
- Mc.Park.Client

## 主要功能模块
1. API控制器
   - Controllers/ - 各类API控制器实现
   - 处理客户端应用的HTTP请求

2. 请求处理
   - Filter/ - 请求过滤与拦截
   - Exceptions/ - 异常处理机制
   - Extensions/ - 服务扩展配置

## 核心类
- [Program.cs](file:///Mc.Park.ClientApp.WebApi/Program.cs) - 应用入口与服务配置
- Controllers目录下的各类API控制器
- [Util](file:///Mc.Park.ClientApp.WebApi/Util/) - 工具类集合

## 配置文件
- appsettings.json - 基础配置
- appsettings.Development.json - 开发环境配置
- appsettings.test.json - 测试环境配置
- appsettings.product.json - 生产环境配置
- NLog.config - 日志配置