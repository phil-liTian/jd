# Mc.Park.Service Rules

## 项目概述
停车系统核心业务服务项目，实现停车相关的核心业务逻辑，包括车辆管理、费用计算、用户认证、折扣处理等

## 依赖项目
- Mc.Park.Entity
- Mc.Park.Enum
- Mc.Park.BaseRepository
- Mc.Park.Cache
- Mc.Park.Discount.Service

## 主要功能模块
1. 核心服务
   - [ParkService](file:///Mc.Park.Service/ParkService.cs) - 停车场基础服务
   - [ParkFeeService](file:///Mc.Park.Service/ParkFeeService.cs) - 停车费用服务
   - [BindCarService](file:///Mc.Park.Service/BindCarService.cs) - 车辆绑定服务
   - [ParkUserService](file:///Mc.Park.Service/ParkUserService.cs) - 用户管理服务

2. 专项服务
   - AuthEnterTask/ - 认证入场任务
   - OpenService/ - 开放服务
   - Task/ - 定时任务
   - Ver1Service/ - V1版本服务

3. 工具与辅助
   - CacheUtil/ - 缓存工具
   - CommonUtil/ - 通用工具
   - HttpHandlerUtil/ - HTTP处理工具

## 核心类
- [ParkService](file:///Mc.Park.Service/ParkService.cs) - 停车场基础操作
- [ParkFeeService](file:///Mc.Park.Service/ParkFeeService.cs) - 停车费计算与管理
- [CalculateDiscountService](file:///Mc.Park.Service/CalculateDiscountService.cs) - 折扣计算服务
- [ParkOrderService](file:///Mc.Park.Service/ParkOrderService.cs) - 订单管理服务
- [UUIDInfoService](file:///Mc.Park.Service/UUIDInfoService.cs) - UUID信息服务

## 项目结构
- 根目录下的核心服务类
- 按功能模块划分的子目录（AuthEnterTask, OpenService, Task等）
- 工具类目录（CacheUtil, CommonUtil等）

## 使用场景
- 处理车辆进出管理与车位查询
- 计算停车费用与处理支付流程
- 管理用户车辆绑定信息
- 处理折扣与优惠规则应用
- 执行定时任务与后台作业