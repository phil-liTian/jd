# Mallcoo.Park.ParkingSevice Rules

## 项目概述
停车服务核心项目，负责处理停车相关定时任务与业务逻辑

## 依赖项目
- Mc.Park.BaseRepository
- Mc.Park.Cache
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 定时任务处理
   - 车辆进入信息清理（EnterInfoDelJob）
   - 熔断器管理（FuseManageJob）
   - MQ UUID绑定订阅（MqUUIDBindSubJob）
   - 剩余车位更新（RemainSpacesJob）
   - 退款订单处理（RefundOrderJob）

2. 服务配置与初始化
   - [ConfigInfo](file:///Mallcoo.Park.ParkingSevice/ConfigInfo.cs)
   - [ServiceConfig](file:///Mallcoo.Park.ParkingSevice/ServiceConfig.cs)

## 核心类
- [ParkingService](file:///Mallcoo.Park.ParkingSevice/ParkingService.cs) - 停车服务主类
- [Worker](file:///Mallcoo.Park.ParkingSevice/Worker.cs) - 后台服务入口
- [PayInfoFix](file:///Mallcoo.Park.ParkingSevice/PayInfoFix.cs) - 支付信息修复处理

## 配置文件
- appsettings.json - 基础配置
- appsettings.Development.json - 开发环境配置
- appsettings.test.json - 测试环境配置
- appsettings.product.json - 生产环境配置
- NLog.config - 日志配置