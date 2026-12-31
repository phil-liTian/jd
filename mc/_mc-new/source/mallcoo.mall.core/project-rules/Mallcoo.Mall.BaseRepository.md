# Mallcoo.Mall.BaseRepository 项目规则

## 项目概述
基础Repository层项目，提供MongoDB数据访问的基础实现。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 数据访问层（基础）

## 核心职责
- 提供MongoDB基础数据访问
- 提供Repository基类
- 数据库连接管理
- 通用CRUD操作

## 技术栈
- Mallcoo.AspNetCore: 核心框架
- MallCoo.Framework.MongoDB: MongoDB框架

## 项目依赖
```
Mc.Mall.SPEntity
```

## 核心组件
- MallSPBaseRepository_Mongo: MongoDB存储过程基础Repository
- DBConfigHelp: 数据库配置帮助类
- RepositoryContainer: Repository容器

## 开发规范
1. 提供统一的MongoDB数据访问基类
2. 所有MongoDB相关Repository应继承基础Repository
3. 封装通用的CRUD操作
4. 统一异常处理机制
5. 提供数据库连接池管理
6. 支持MongoDB事务
7. 使用依赖注入管理Repository实例
8. 保持基础Repository的通用性