# Mc.Park.BaseRepository Rules

## 项目概述
基础仓储项目，为停车系统提供通用数据访问层实现，包括MongoDB和ElasticSearch等数据存储的基础操作

## 依赖项目
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 数据访问基础
   - [BaseRepository](file:///Mc.Park.BaseRepository/BaseRepository.cs) - 仓储基类实现
   - MongoDB数据访问封装（Mongo/目录下）
   - ElasticSearch数据访问封装（ElasticSearch/目录下）

2. 系统数据管理
   - 接口配置仓储（InterfaceConfigRepo）
   - 接口熔断日志仓储（InterfaceFuseLogRepo）
   - 操作日志仓储（OperationLogRepo）

## 核心类
- [BaseRepository](file:///Mc.Park.BaseRepository/BaseRepository.cs) - 所有仓储的基类
- [InterfaceConfigRepo](file:///Mc.Park.BaseRepository/InterfaceConfigRepo.cs) - 接口配置数据访问
- [ParkExternCallRepo](file:///Mc.Park.BaseRepository/ParkExternCallRepo.cs) - 外部调用记录仓储
- [OrderExportTaskRepo](file:///Mc.Park.BaseRepository/OrderExportTaskRepo.cs) - 订单导出任务仓储

## 项目结构
- Mongo/ - MongoDB相关仓储实现
- ElasticSearch/ - ElasticSearch相关仓储实现
- Model/ - 数据模型定义
- 各类基础仓储实现类