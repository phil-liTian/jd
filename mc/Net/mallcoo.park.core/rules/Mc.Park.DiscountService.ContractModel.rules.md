# Mc.Park.DiscountService.ContractModel Rules

## 项目概述
折扣服务契约模型项目，定义折扣服务相关的请求和响应数据模型

## 主要功能模块
1. 数据契约定义
   - [DiscountListModel](file:///Mc.Park.DiscountService.ContractModel/DiscountListModel.cs) - 折扣列表模型
   - [ParkFeeModel](file:///Mc.Park.DiscountService.ContractModel/ParkFeeModel.cs) - 停车费用模型
   - [PayOrderOpenModel](file:///Mc.Park.DiscountService.ContractModel/PayOrderOpenModel.cs) - 支付订单开放模型
   - [StandardRightsModel](file:///Mc.Park.DiscountService.ContractModel/StandardRightsModel.cs) - 标准权益模型
   - [ResponseModel](file:///Mc.Park.DiscountService.ContractModel/ResponseModel.cs) - API通用响应模型

## 核心类
- [DiscountListModel](file:///Mc.Park.DiscountService.ContractModel/DiscountListModel.cs) - 折扣信息列表数据模型
- [ParkFeeModel](file:///Mc.Park.DiscountService.ContractModel/ParkFeeModel.cs) - 停车费用计算相关数据模型
- [ResponseModel](file:///Mc.Park.DiscountService.ContractModel/ResponseModel.cs) - API响应通用封装模型

## 使用场景
- 作为折扣服务与客户端之间的数据交换契约
- 定义折扣计算、权益查询等接口的数据结构
- 确保服务端与客户端之间的数据模型一致性