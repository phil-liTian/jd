# Mc.Park.Service.Repository Rules

## 项目概述
服务层仓储实现项目，为停车系统业务服务提供数据访问层支持，实现各业务模块的仓储接口

## 依赖项目
- Mc.Park.BaseRepository
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 核心数据访问
   - 车辆绑定信息（BindCarInfoRepo）
   - 停车场信息（ParkRepo）
   - 停车订单（ParkFeeOrderRepo）
   - 用户认证信息（UserAuthInfoRepo）

2. 子模块数据访问
   - dingzhi/ - 定制化相关数据访问
   - EventUnit/ - 事件单元相关数据访问
   - IGC/ - IGC相关数据访问
   - Statistics/ - 统计相关数据访问
   - Task/ - 任务相关数据访问

3. 辅助功能
   - helper/ - 辅助工具类
   - xtd/ - 新天地相关数据访问

## 核心类
- [BindCarInfoRepo](file:///Mc.Park.Service.Repository/BindCarInfoRepo.cs) - 车辆绑定信息仓储
- [ParkRepo](file:///Mc.Park.Service.Repository/ParkRepo.cs) - 停车场信息仓储
- [ParkFeeOrderRepo](file:///Mc.Park.Service.Repository/ParkFeeOrderRepo.cs) - 停车费订单仓储
- [UserAuthInfoRepo](file:///Mc.Park.Service.Repository/UserAuthInfoRepo.cs) - 用户认证信息仓储
- [DiscountSettingRepo](file:///Mc.Park.Service.Repository/DiscountSettingRepo.cs) - 折扣设置仓储

## 项目结构
- 根目录下的核心仓储类
- 按业务域划分的子目录（dingzhi, EventUnit, IGC等）
- 辅助类目录（helper）

## 使用场景
- 为业务服务层提供数据访问支持
- 实现各业务模块的CRUD操作
- 处理复杂查询与数据聚合需求