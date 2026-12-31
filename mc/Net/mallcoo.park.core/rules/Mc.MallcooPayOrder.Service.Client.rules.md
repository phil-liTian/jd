# Mc.MallcooPayOrder.Service.Client Rules

## 项目概述
支付订单服务的客户端项目，提供与支付订单服务交互的API调用功能

## 依赖项目
- Mc.MallcooPayOrder.Service.ContractModel
- Mc.Park.Service.ContractModel

## 主要功能模块
1. 支付订单服务通信
   - [ServiceClient](file:///Mc.MallcooPayOrder.Service.Client/ServiceClient.cs) - 支付订单服务API调用客户端
   - [ServiceUrl](file:///Mc.MallcooPayOrder.Service.Client/ServiceUrl.cs) - 服务端点URL配置

## 核心类
- [ServiceClient](file:///Mc.MallcooPayOrder.Service.Client/ServiceClient.cs) - 封装支付订单服务的HTTP请求方法
- [ServiceUrl](file:///Mc.MallcooPayOrder.Service.Client/ServiceUrl.cs) - 定义支付订单服务的URL常量

## 使用场景
- 提供其他业务模块与支付订单服务的通信能力
- 处理支付订单相关的API调用与数据交互