# Mc.OpenPlatform.Service.ContractModel 项目规则

## 项目概述
服务端契约模型项目，定义服务端的DTO、响应模型等数据契约。

## 主要功能模块
- **DTO**: 数据传输对象
  - 定义各业务模块的DTO

- **ResponseModel**: 响应模型基类
- **ResponseBuilder**: 响应构建器

## 技术栈
- .NET 类库

## 开发规范
1. 定义服务端的API数据契约
2. 使用DTO模式进行数据传输
3. 统一的API响应格式
4. 模型类按业务模块分文件夹组织

## 关键说明
- 提供统一的数据契约定义
- ResponseModel定义标准的响应格式
- ResponseBuilder用于构建响应对象