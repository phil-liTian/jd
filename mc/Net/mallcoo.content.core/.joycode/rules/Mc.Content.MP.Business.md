# Mc.Content.MP.Business 项目规则

## 项目概述
该项目是小程序（Mini Program）的业务逻辑层，负责小程序核心业务逻辑的实现。

## 职责范围
- 实现小程序的业务逻辑
- 协调各仓储层完成业务操作
- 处理业务规则和数据验证
- 实现服务模块相关的业务逻辑

## 主要业务类
- **ServiceModuleBusiness.cs** - 服务模块业务类

## 子模块
- **Ads/** - 广告相关业务
- **Article/** - 文章相关业务
- **CM/** - 内容管理相关业务
- **DataDict/** - 数据字典相关业务
- **Sales/** - 销售相关业务
- **ServiceModuleModel/** - 服务模块模型

## 技术要求
- 目标框架：netstandard2.1
- 使用EmitMapper进行对象映射

## 依赖关系
- 引用Mc.Content.MP.Repository
- 引用Mc.Content.Entity
- 引用Mc.Content.ViewModel

## 修改规则
1. 所有业务方法应使用异步模式
2. 使用EmitMapper进行实体与DTO之间的映射
3. 业务逻辑验证应放在业务层
4. 调用外部服务时应考虑超时和异常处理
5. 业务方法应返回统一的响应模型

## 注意事项
- 不直接访问数据库，应通过Repository层
- 不处理Web相关逻辑，应由Controller层处理
- 保持业务层的无状态性
- 避免在业务层中包含UI相关逻辑