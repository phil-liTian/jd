# Mc.DiscountCore.Client Rules

## 项目概述
折扣核心模块的客户端项目，提供与折扣服务交互的API客户端功能

## 依赖项目
- Mc.Park.Service.ContractModel
- Mc.Park.DiscountService.ContractModel

## 主要功能模块
1. 服务客户端
   - [ServiceClient](file:///Mc.DiscountCore.Client/ServiceClient.cs) - 折扣服务API调用客户端
   - [ServiceUrl](file:///Mc.DiscountCore.Client/ServiceUrl.cs) - 服务URL配置

## 核心类
- [ServiceClient](file:///Mc.DiscountCore.Client/ServiceClient.cs) - 封装折扣服务的HTTP请求方法
- [ServiceUrl](file:///Mc.DiscountCore.Client/ServiceUrl.cs) - 定义服务端点URL常量

## 使用场景
- 提供其他模块与折扣服务的通信能力
- 封装API调用细节，简化服务调用流程