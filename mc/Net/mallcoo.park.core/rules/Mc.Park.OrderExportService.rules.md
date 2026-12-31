# Mc.Park.OrderExportService Rules

## 项目概述
订单导出服务项目，负责处理停车订单的导出任务，生成各类报表与数据文件

## 依赖项目
- Mc.Park.BaseRepository
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 订单导出任务
   - [OrderExportService](file:///Mc.Park.OrderExportService/OrderExportService.cs) - 订单导出服务主类
   - [Worker](file:///Mc.Park.OrderExportService/Worker.cs) - 后台任务处理

2. 辅助功能
   - Extensions/ - 服务扩展
   - Util/ - 工具类

## 核心类
- [OrderExportService](file:///Mc.Park.OrderExportService/OrderExportService.cs) - 订单导出业务逻辑
- [Worker](file:///Mc.Park.OrderExportService/Worker.cs) - 定时执行导出任务

## 配置文件
- appsettings.json - 基础配置
- appsettings.Development.json - 开发环境配置
- appsettings.test.json - 测试环境配置
- appsettings.product.json - 生产环境配置
- NLog.config - 日志配置