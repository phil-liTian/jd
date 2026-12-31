# Mc.Park.Service.ContractModel Rules

## 项目概述
停车服务契约模型项目，定义停车服务相关的请求和响应数据模型，作为服务间通信的数据契约

## 主要功能模块
1. 数据契约定义
   - 停车相关模型（ParkModel, ParkFeeModel等）
   - 用户相关模型（UserInfoModel, BindCarModel等）
   - 订单相关模型（ParkOrderModel, PayParkFeeModel等）
   - 通用响应模型（ResponseModel）

## 核心类
- [ParkModel](file:///Mc.Park.Service.ContractModel/ParkModel.cs) - 停车场信息模型
- [ParkFeeModel](file:///Mc.Park.Service.ContractModel/ParkFeeModel.cs) - 停车费用模型
- [ParkOrderModel](file:///Mc.Park.Service.ContractModel/ParkOrderModel.cs) - 停车订单模型
- [ResponseModel](file:///Mc.Park.Service.ContractModel/ResponseModel.cs) - API通用响应模型
- [BindCarModel](file:///Mc.Park.Service.ContractModel/BindCarModel.cs) - 车辆绑定模型

## 使用场景
- 作为停车服务与客户端之间的数据交换契约
- 定义服务接口的请求和响应数据结构
- 确保服务间数据模型的一致性