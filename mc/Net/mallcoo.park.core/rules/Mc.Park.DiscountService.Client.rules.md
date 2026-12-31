# Mc.Park.DiscountService.Client Rules

## 项目概述
折扣服务客户端项目，提供与折扣服务交互的API调用功能

## 依赖项目
- Mc.Park.DiscountService.ContractModel
- Mc.Park.Service.ContractModel

## 主要功能模块
1. 折扣服务通信
   - [ServiceClient](file:///Mc.Park.DiscountService.Client/ServiceClient.cs) - 折扣服务API调用客户端
   - [ServiceUrl](file:///Mc.Park.DiscountService.Client/ServiceUrl.cs) - 服务端点URL配置

## 核心类
- [ServiceClient](file:///Mc.Park.DiscountService.Client/ServiceClient.cs) - 封装折扣服务的HTTP请求方法
- [ServiceUrl](file:///Mc.Park.DiscountService.Client/ServiceUrl.cs) - 定义折扣服务的URL常量

## 使用场景
- 提供其他业务模块与折扣服务的通信能力
- 处理折扣相关的API调用与数据交互