# Mc.Park.Enum Rules

## 项目概述
枚举类型项目，定义停车系统中使用的所有枚举类型，统一系统中的状态标识与分类常量

## 主要功能模块
1. 业务枚举
   - [ParkOrderStatus](file:///Mc.Park.Enum/ParkOrderStatus.cs) - 停车订单状态
   - [PayType](file:///Mc.Park.Enum/PayType.cs) - 支付方式类型
   - [DiscountType](file:///Mc.Park.Enum/DiscountType.cs) - 折扣类型
   - [CarType](file:///Mc.Park.Enum/CarType.cs) - 车辆类型

2. 系统枚举
   - [Status](file:///Mc.Park.Enum/Status.cs) - 通用状态
   - [OperateType](file:///Mc.Park.Enum/OperateType.cs) - 操作类型
   - [InterfaceType](file:///Mc.Park.Enum/InterfaceType.cs) - 接口类型

3. 子模块枚举
   - EventUnit/ - 事件单元相关枚举
   - QualificationDiscount/ - 资格折扣相关枚举
   - Task/ - 任务相关枚举

## 核心枚举
- [ParkOrderStatus](file:///Mc.Park.Enum/ParkOrderStatus.cs) - 定义停车订单的各种状态
- [DiscountType](file:///Mc.Park.Enum/DiscountType.cs) - 定义折扣的类型分类
- [PayType](file:///Mc.Park.Enum/PayType.cs) - 定义支付方式类型
- [Status](file:///Mc.Park.Enum/Status.cs) - 通用状态枚举（启用/禁用等）

## 使用场景
- 提供类型安全的状态和分类标识
- 统一系统中的常量定义，避免硬编码
- 确保各模块间状态标识的一致性