# Mc.DiscountCore.BaseRepository Rules

## 项目概述
基础仓储项目，为折扣核心模块提供数据访问层的基础功能和MongoDB仓储实现

## 依赖项目
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 数据访问基础
   - 提供仓储模式的基类实现
   - MongoDB数据库操作封装

2. 操作日志管理
   - [OperationLogRepo](file:///Mc.DiscountCore.BaseRepository/OperationLogRepo.cs) - 操作日志数据访问类

## 核心类
- [OperationLogRepo](file:///Mc.DiscountCore.BaseRepository/OperationLogRepo.cs) - 操作日志仓储
- Mongo目录下的MongoDB相关仓储实现

## 项目结构
- Mongo/ - MongoDB相关仓储实现
- OperationLogRepo.cs - 操作日志数据访问类