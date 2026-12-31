# Mc.Park.Client Rules

## 项目概述
停车系统客户端项目，提供与停车服务交互的API客户端功能

## 依赖项目
- Mc.Park.Service.ContractModel

## 主要功能模块
1. API客户端
   - [APIClient](file:///Mc.Park.Client/APIClient.cs) - 停车服务API调用客户端
   - [APIUrl](file:///Mc.Park.Client/APIUrl.cs) - API端点URL配置

## 核心类
- [APIClient](file:///Mc.Park.Client/APIClient.cs) - 封装停车服务的HTTP请求方法
- [APIUrl](file:///Mc.Park.Client/APIUrl.cs) - 定义API端点URL常量

## 使用场景
- 提供前端或其他服务与停车核心服务的通信能力
- 封装API调用细节，简化服务调用流程