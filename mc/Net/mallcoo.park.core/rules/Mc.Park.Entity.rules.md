# Mc.Park.Entity Rules

## 项目概述
实体模型项目，定义停车系统中所有业务实体与数据模型，作为系统各层之间的数据传输载体

## 依赖项目
- Mc.Park.Enum

## 主要功能模块
1. 核心业务实体
   - 停车相关（Park, ParkingLotInfo, EnterInfo等）
   - 订单相关（ParkFeeOrder, ParkFeeRefundOrder等）
   - 折扣相关（DiscountSetting, DiscountMallRights等）
   - 用户相关（UserAuthInfo, BindCarInfo等）

2. 系统管理实体
   - 接口配置（InterfaceConfig）
   - 操作日志（OperationLog）
   - 任务管理（OrderExportTask）

3. 子模块实体
   - dingzhi/ - 定制化相关实体
   - Discount/ - 折扣相关实体
   - EventUnit/ - 事件单元实体
   - MQEntity/ - 消息队列实体
   - QualificationDiscount/ - 资格折扣实体

## 核心类
- [Park](file:///Mc.Park.Entity/Park.cs) - 停车场信息实体
- [EnterInfo](file:///Mc.Park.Entity/EnterInfo.cs) - 车辆进入信息实体
- [ParkFeeOrder](file:///Mc.Park.Entity/ParkFeeOrder.cs) - 停车费订单实体
- [DiscountSetting](file:///Mc.Park.Entity/DiscountSetting.cs) - 折扣设置实体
- [BindCarInfo](file:///Mc.Park.Entity/BindCarInfo.cs) - 车辆绑定信息实体

## 项目结构
- 根目录下的核心实体类
- 按业务域划分的子目录（dingzhi, Discount, EventUnit等）
- 辅助类与工具（RepositoryContainer, Util等）

## 使用场景
- 作为数据访问层与业务逻辑层之间的数据传输模型
- 定义数据库存储结构与映射关系
- 统一各模块间的数据模型定义