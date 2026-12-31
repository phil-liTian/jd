# Mc.OpenPlatform.Service2.Client 项目规则

## 项目概述
服务端客户端项目（版本2），提供服务端API调用的客户端封装。

## 主要功能模块
- **APIClient**: API客户端
  - 提供同步API调用方法

- **APIClientAsync**: 异步API客户端
  - 提供异步API调用方法

- **APIUrl**: API URL配置
  - 定义各API接口的URL地址

- **Code**: 代码模块
- **ContractModel**: 契约模型模块

## 技术栈
- .NET 类库
- HTTP Client

## 开发规范
1. 封装API调用逻辑
2. 提供同步和异步两种调用方式
3. API URL集中管理
4. 使用统一异常处理

## 关键说明
- 提供服务端API的客户端封装（版本2）
- APIClient和APIClientAsync提供两种调用方式
- APIUrl定义所有API接口地址