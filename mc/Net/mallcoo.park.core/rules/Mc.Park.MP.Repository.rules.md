# Mc.Park.MP.Repository Rules

## 项目概述
MongoDB仓储实现项目，提供停车系统核心业务数据的MongoDB数据访问层实现

## 依赖项目
- Mc.Park.BaseRepository
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 核心数据访问
   - 停车订单管理（ParkFeeOrderRepo, ParkFeeOrderNewRepo）
   - 车辆绑定信息（BindCarInfoRepo）
   - 停车场信息（ParkRepo）
   - 折扣设置（ParkDiscountSettingRepo）

2. 子模块数据访问
   - dingzhi/ - 定制化相关数据访问
   - IGC/ - IGC相关数据访问
   - jiaotou/ - 教头相关数据访问
   - QualificationDiscount/ - 资格折扣相关数据访问

## 核心类
- [ParkFeeOrderRepo](file:///Mc.Park.MP.Repository/ParkFeeOrderRepo.cs) - 停车费订单仓储
- [BindCarInfoRepo](file:///Mc.Park.MP.Repository/BindCarInfoRepo.cs) - 车辆绑定信息仓储
- [ParkRepo](file:///Mc.Park.MP.Repository/ParkRepo.cs) - 停车场信息仓储
- [DiscountSettingRepo](file:///Mc.Park.MP.Repository/DiscountSettingRepo.cs) - 折扣设置仓储
- [ParkFeeRefundOrderRepo](file:///Mc.Park.MP.Repository/ParkFeeRefundOrderRepo.cs) - 退款订单仓储

## 项目结构
- 根目录下的核心仓储类
- 按业务域划分的子目录（dingzhi, IGC, jiaotou等）
- 辅助类与工具（helper目录）

## 使用场景
- 提供MongoDB数据库的数据访问能力
- 实现停车系统核心业务数据的CRUD操作
- 为业务逻辑层提供数据支持