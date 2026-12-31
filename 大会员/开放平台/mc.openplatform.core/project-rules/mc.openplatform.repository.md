# Mc.OpenPlatform.Repository 项目规则

## 项目概述
数据访问层项目，提供数据库、ElasticSearch、MongoDB等数据存储的访问接口。

## 主要功能模块
- **DBConfigHelp**: 数据库配置帮助类，管理数据库连接和配置

- **ElasticSearch**: ElasticSearch模块（1个文件）
  - ElasticSearch数据访问

- **Mongo**: MongoDB模块（4个文件）
  - MongoDB数据访问

## 技术栈
- .NET 类库
- Entity Framework Core
- ElasticSearch
- MongoDB Driver

## 开发规范
1. 使用Repository模式封装数据访问
2. DBConfigHelp提供数据库配置管理
3. 支持多种数据源（SQL、ES、Mongo）
4. 数据访问类按数据源类型分文件夹组织

## 关键说明
- 数据库连接配置通过DBConfigHelp管理
- 支持多数据源切换
- 所有数据访问通过Repository模式实现
- 依赖Entity项目获取实体模型