# Mc.Content.Service 项目规则

## 项目概述
该项目是内容服务的业务逻辑层，负责后端服务核心业务逻辑的实现。

## 职责范围
- 实现后端服务的业务逻辑
- 协调各仓储层完成业务操作
- 处理业务规则和数据验证
- 调用外部服务（用户中心、折扣等）

## 主要服务类
- **CommonService.cs** - 通用服务

## 子模块
- **Advers/** - 广告相关服务
- **Article/** - 文章相关服务
- **Sales/** - 销售相关服务

## 技术要求
- 目标框架：netstandard2.1
- 启用可空引用类型

## 依赖关系
- 引用Mc.Content.Service.Code
- 引用Mc.Content.Service.Repository
- 引用Mc.ClientUser相关包
- 引用Mc.Util
- 引用Mc.Mall.Client
- 引用MC.ZGDiscount.Service.Client

## 修改规则
1. 所有服务方法应使用异步模式
2. 业务逻辑验证应放在服务层
3. 调用外部服务时应考虑超时和异常处理
4. 服务方法应返回统一的响应模型

## 注意事项
- 不直接访问数据库，应通过Repository层
- 不处理Web相关逻辑，应由Controller层处理
- 保持服务层的无状态性
- 避免在服务层中包含UI相关逻辑