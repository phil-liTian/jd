# Mc.Park.Service.Open.ContractModel Rules

## 项目概述
开放平台服务契约模型项目，定义开放平台服务相关的请求和响应数据模型

## 主要功能模块
1. 数据契约定义
   - [CarLocationOpenModel](file:///Mc.Park.Service.Open.ContractModel/CarLocationOpenModel.cs) - 车辆位置开放模型
   - [EnterInfoOpenModel](file:///Mc.Park.Service.Open.ContractModel/EnterInfoOpenModel.cs) - 入场信息开放模型
   - [ParkFeeOpenModel](file:///Mc.Park.Service.Open.ContractModel/ParkFeeOpenModel.cs) - 停车费用开放模型
   - [PayOrderOpenModel](file:///Mc.Park.Service.Open.ContractModel/PayOrderOpenModel.cs) - 支付订单开放模型
   - [ResponseModel](file:///Mc.Park.Service.Open.ContractModel/ResponseModel.cs) - API通用响应模型

## 核心类
- [ParkFeeOpenModel](file:///Mc.Park.Service.Open.ContractModel/ParkFeeOpenModel.cs) - 停车费用开放数据模型
- [PayOrderOpenModel](file:///Mc.Park.Service.Open.ContractModel/PayOrderOpenModel.cs) - 支付订单开放数据模型
- [ResponseModel](file:///Mc.Park.Service.Open.ContractModel/ResponseModel.cs) - API响应通用封装模型

## 使用场景
- 作为开放平台服务与第三方应用之间的数据交换契约
- 定义开放API接口的数据结构
- 确保开放平台服务与第三方应用之间的数据模型一致性