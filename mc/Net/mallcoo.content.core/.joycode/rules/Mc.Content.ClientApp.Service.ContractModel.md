# Mc.Content.ClientApp.Service.ContractModel 项目规则

## 项目概述
该项目定义了客户端应用服务的契约模型，包括请求模型、响应模型和数据传输对象。

## 职责范围
- 定义API请求和响应的数据结构
- 提供数据传输对象（DTO）
- 实现响应构建器

## 主要模型类
- **ResponseModel.cs** - 通用响应模型基类
- **MPResponse.cs** - 小程序响应模型
- **ResponseBuilder.cs** - 响应构建器
- **EncryptRequest.cs** - 加密请求模型

## 子模块
- **Ads/** - 广告相关模型
- **Article/** - 文章相关模型
- **CM/** - 内容管理相关模型
- **Common/** - 通用模型
- **Other/** - 其他模型
- **Recommend/** - 推荐相关模型
- **Sales/** - 销售相关模型
- **ServiceModule/** - 服务模块相关模型
- **Survey/** - 问卷相关模型

## 技术要求
- 目标框架：netstandard2.1

## 修改规则
1. 所有请求模型应包含必要的验证特性
2. 响应模型应继承统一的响应基类
3. 模型属性应使用可空引用类型标注
4. 所有公开属性应添加XML文档注释
5. 模型命名应清晰表达其用途（Request/Response/Model后缀）

## 注意事项
- 该项目只包含数据模型，不包含业务逻辑
- 模型应保持简洁，避免复杂业务逻辑
- 模型设计应考虑API版本兼容性
- 敏感字段应考虑加密处理