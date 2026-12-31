# Mc.MallcooPayOrder.Service.ContractModel Rules

## 项目概述
支付订单服务的契约模型项目，定义支付订单相关的请求和响应数据模型

## 主要功能模块
1. 数据契约定义
   - 支付订单请求模型（AddUUIDTaskRequest）
   - 通用响应模型（ResponseModel）

## 核心类
- [AddUUIDTaskRequest](file:///Mc.MallcooPayOrder.Service.ContractModel/AddUUIDTaskRequest.cs) - UUID绑定任务请求模型
- [ResponseModel](file:///Mc.MallcooPayOrder.Service.ContractModel/ResponseModel.cs) - API通用响应模型

## 使用场景
- 作为支付订单服务与客户端之间的数据交换契约
- 确保服务端与客户端之间的数据模型一致性