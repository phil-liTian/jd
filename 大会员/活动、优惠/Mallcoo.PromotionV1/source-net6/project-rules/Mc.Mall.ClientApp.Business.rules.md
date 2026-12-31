# Mc.Mall.ClientApp.Business 项目规则

## 项目概述
Mc.Mall.ClientApp.Business 是促销活动的业务逻辑层项目，负责处理业务规则、流程控制和数据转换。

## 项目职责
- 实现核心业务逻辑和业务规则
- 协调多个Repository进行数据操作
- 处理复杂的数据转换和业务流程
- 实现事务管理

## 技术规范
- 框架：.NET 6.0
- 使用Raven.Rpc.HttpProtocol进行RPC通信
- 启用可空引用类型（Nullable）

## 依赖关系
- Mc.Mall.ClientApp.Repository（数据访问层）
- 不直接依赖Entity层，通过Repository访问数据

## 开发规则

### 1. 业务逻辑设计
- 将复杂的业务规则封装在Business层
- 实现可复用的业务逻辑组件
- 保持方法的单一职责原则
- 使用async/await进行异步处理

### 2. 事务管理
- 对于需要原子性操作的业务流程，实现事务管理
- 确保数据一致性
- 处理并发冲突

### 3. 错误处理
- 抛出业务异常供上层捕获
- 提供清晰的错误信息
- 记录业务操作日志

### 4. 数据转换
- 负责Entity和DTO之间的转换
- 实现数据验证逻辑
- 处理数据的格式化和标准化

### 5. 性能考虑
- 减少不必要的数据库访问
- 合理使用缓存
- 批量处理数据操作

### 6. 命名规范
- 业务类使用"XXXBusiness"或"XXXManager"命名
- 方法使用动宾结构，如"ProcessOrder"、"CalculateDiscount"
- 清晰表达业务意图

## 重要提示
- Business层不直接处理HTTP请求或响应
- 不包含数据库访问细节（由Repository负责）
- 保持业务逻辑的独立性和可测试性
- 避免在Business层引入外部依赖
- Business层应该是无状态的