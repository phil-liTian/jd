# Mc.OpenPlatform.Service 项目规则

## 项目概述
服务层核心项目，提供OAuth、第三方平台、身份认证等核心业务服务。

## 主要功能模块
- **Identity**: 身份认证模块
  - 身份认证服务实现

- **OAuth**: OAuth模块
  - OAuth授权服务

- **ThirdParty**: 第三方平台模块
  - 第三方平台集成服务

- **CustomService**: 自定义服务
  - 通用自定义服务实现

## 技术栈
- .NET 类库
- 服务模式

## 开发规范
1. 使用服务模式封装业务逻辑
2. 服务类按业务模块分文件夹组织
3. 服务通过依赖注入使用
4. 依赖Repository项目进行数据访问

## 关键说明
- 提供核心业务服务实现
- 与Service.WebApi配合提供API接口
- 所有服务通过ServiceCollectionExtensions注册