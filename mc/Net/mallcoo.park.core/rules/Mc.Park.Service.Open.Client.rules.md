# Mc.Park.Service.Open.Client Rules

## 项目概述
开放平台服务客户端项目，提供与停车开放平台服务交互的API调用功能

## 依赖项目
- Mc.Park.Service.Open.ContractModel

## 主要功能模块
1. 开放服务通信
   - [ServiceClient](file:///Mc.Park.Service.Open.Client/ServiceClient.cs) - 开放服务API调用客户端
   - [ServiceUrl](file:///Mc.Park.Service.Open.Client/ServiceUrl.cs) - 开放服务端点URL配置

## 核心类
- [ServiceClient](file:///Mc.Park.Service.Open.Client/ServiceClient.cs) - 封装开放服务的HTTP请求方法
- [ServiceUrl](file:///Mc.Park.Service.Open.Client/ServiceUrl.cs) - 定义开放服务端点URL常量

## 使用场景
- 提供第三方应用与停车开放平台的通信能力
- 处理开放平台相关的API调用与数据交互