# Mc.Content.BaseRepository 项目规则

## 项目概述
该项目是内容管理系统的基础数据访问层，提供了MongoDB数据访问的基础实现和通用仓储模式。

## 职责范围
- 提供MongoDB数据访问的基础设施
- 实现通用仓储接口和基类
- 提供数据库连接和会话管理

## 技术要求
- 使用MallCoo.Framework.MongoDB框架
- 使用Mallcoo.AspNetCore框架
- 目标框架：netstandard2.1

## 依赖关系
- 引用MallCoo.Framework.MongoDB (版本 1.0.0.7)
- 引用Mallcoo.AspNetCore (版本 1.0.1)

## 修改规则
1. 新增仓储类应继承基础仓储基类
2. 确保所有数据库操作都有适当的异常处理
3. 使用异步方法进行数据访问
4. MongoDB集合命名应与实体类对应
5. 数据库连接配置应从配置中心获取

## 注意事项
- 该项目不应包含业务逻辑
- 只提供数据访问的基础功能
- 具体业务仓储实现在各子项目的Repository层