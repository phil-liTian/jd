# Mc.OpenPlatform.MP.ContractModel 项目规则

## 项目概述
小程序契约模型项目，定义小程序的DTO、参数模型、响应模型等数据契约。

## 主要功能模块
- **DTO**: 数据传输对象
  - 定义各业务模块的DTO

- **MPResponse**: 小程序响应基类
- **BasePageListParam**: 分页列表参数基类
- **BaseParam**: 参数基类
- **Test**: 测试相关模型

## 技术栈
- .NET 类库

## 开发规范
1. 定义小程序的API数据契约
2. 使用DTO模式进行数据传输
3. 统一的API响应格式
4. 参数类继承BaseParam或BasePageListParam
5. 模型类按业务模块分文件夹组织

## 关键说明
- 提供统一的数据契约定义
- MPResponse定义标准的响应格式
- BasePageListParam用于分页请求