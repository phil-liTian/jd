# Mc.Park.Service.Client Rules

## 项目概述
停车服务客户端项目，提供与停车核心服务交互的API调用功能

## 依赖项目
- Mc.Park.Service.ContractModel

## 主要功能模块
1. 服务通信
   - [ServiceClient](file:///Mc.Park.Service.Client/ServiceClient.cs) - 停车服务API调用客户端
   - [ServiceUrl](file:///Mc.Park.Service.Client/ServiceUrl.cs) - 服务端点URL配置

## 核心类
- [ServiceClient](file:///Mc.Park.Service.Client/ServiceClient.cs) - 封装停车服务的HTTP请求方法
- [ServiceUrl](file:///Mc.Park.Service.Client/ServiceUrl.cs) - 定义服务端点URL常量

## 使用场景
- 提供其他模块与停车核心服务的通信能力
- 处理停车相关的API调用与数据交互