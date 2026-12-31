# Mc.OpenPlatform.Client.Auth 项目规则

## 项目概述
客户端认证项目，提供开放API认证和授权相关的过滤器和工具。

## 主要功能模块
- **Filters**: 认证过滤器
  - OpenAuthCheck: 开放API认证检查过滤器

- **Client**: 客户端模块

- **Controllers**: 控制器

- **Models**: 模型

- **Service**: 服务

- **Util**: 工具类

## 技术栈
- .NET 类库
- ASP.NET Core Filters

## 开发规范
1. 使用过滤器模式进行认证和授权
2. OpenAuthCheck过滤器用于API认证
3. 支持多种认证方式

## 关键说明
- 提供统一的API认证机制
- 在WebApi项目中通过依赖注入使用
- 过滤器应用到需要认证的控制器或Action上