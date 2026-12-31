# Mc.Mall.ClientApp.Service.ContractModel 项目规则

## 项目概述
Mc.Mall.ClientApp.Service.ContractModel 是促销活动的契约模型项目，定义服务接口和数据传输对象（DTO）。

## 项目职责
- 定义服务接口（IContractModel）
- 定义请求和响应的数据模型（Request/Response）
- 提供跨服务调用的契约定义
- 支持RPC通信的数据契约

## 技术规范
- 框架：.NET Standard 2.1
- 使用Raven.Rpc.IContractModel进行RPC契约定义
- 支持跨平台使用

## 依赖关系
- 不依赖其他业务项目
- 依赖基础枚举和实体包

## 开发规则

### 1. 接口定义规范
- 所有服务接口继承自Raven.Rpc.IContractModel
- 接口命名使用"I"前缀，如"IMallPromotionService"
- 方法签名清晰明确，包含完整的请求和响应类型

### 2. 数据模型设计
- Request模型：定义请求数据结构
- Response模型：定义响应数据结构，继承统一的响应基类
- 使用PascalCase命名属性
- 属性类型明确，避免使用dynamic

### 3. 命名规范
- 请求类使用"XXXRequest"命名
- 响应类使用"XXXResponse"命名
- 模型类使用"XXXModel"命名
- 枚举使用"XXXType"或"XXXStatus"命名

### 4. 数据验证
- 在Request模型中添加数据验证特性
- 使用特性如[Required]、[Range]、[StringLength]等
- 提供友好的验证错误信息

### 5. 版本控制
- 当接口变更时，考虑版本兼容性
- 可以通过方法重载或新增接口实现版本升级
- 避免破坏性变更

### 6. 序列化考虑
- 确保所有模型可以正确序列化和反序列化
- 处理日期时间的格式
- 处理枚举类型的序列化
- 处理复杂对象的序列化

### 7. 文档注释
- 为所有接口和模型添加XML文档注释
- 说明参数含义和返回值
- 说明业务规则和约束

### 8. 跨服务兼容性
- 考虑不同调用方（WebSite、Mobile等）的需求
- 提供灵活的查询条件
- 支持分页和排序

### 9. 性能考虑
- 避免过大的数据传输
- 只返回必要的字段
- 考虑使用投影减少数据量

## 重要提示
- 本项目是契约层，不包含任何实现
- 所有模型应该是轻量级的DTO
- 避免在模型中包含业务逻辑
- 保持接口的稳定性和向后兼容性
- .NET Standard 2.1确保跨平台兼容性