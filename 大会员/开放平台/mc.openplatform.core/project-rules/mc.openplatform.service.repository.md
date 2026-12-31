# Mc.OpenPlatform.Service.Repository 项目规则

## 项目概述
服务端数据访问层，提供服务端业务模块的数据库访问接口。

## 主要功能模块
- **Basic**: 基础模块仓储
  - 基础业务数据访问

- **Custom**: 自定义模块仓储
  - 自定义业务数据访问

- **OAuth**: OAuth模块仓储
  - OAuth授权数据访问

- **ThirdParty**: 第三方模块仓储
  - 第三方平台数据访问

## 技术栈
- .NET 类库
- Entity Framework Core
- Repository模式

## 开发规范
1. 使用Repository模式封装数据访问
2. 按业务模块划分仓储类
3. 继承基础仓储类或实现仓储接口
4. 依赖Entity项目获取实体模型

## 关键说明
- 专注于服务端的数据访问
- 与其他Repository项目的关系：本项目是服务端特定的仓储实现
- 所有数据库操作通过仓储接口进行