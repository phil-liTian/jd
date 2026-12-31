# Mc.Content.Service.Repository 项目规则

## 项目概述
该项目是后端服务的数据访问层，负责后端服务业务的数据仓储实现。

## 职责范围
- 实现后端服务的数据访问逻辑
- 提供广告、文章、销售、服务模块等业务的数据操作
- 实现页面位置、SP商场配置等数据访问

## 主要仓储类
- **AdsMaskRepo.cs** - 广告屏蔽仓储
- **ArticleCategoryRepo.cs** - 文章分类仓储
- **PageLocationRepo.cs** - 页面位置仓储
- **SalesDataRepo.cs** - 销售数据仓储
- **ServiceModuleRepo.cs** - 服务模块仓储
- **SPMallConfigRepo.cs** - SP商场配置仓储

## 技术要求
- 目标框架：netstandard2.1
- 启用可空引用类型
- 使用Mc.Mall.SPEntity框架

## 依赖关系
- 引用Mc.Content.BaseRepository
- 引用Mc.Content.Entity
- 引用Mc.Content.Service.ContractModel
- 引用Mc.Mall.SPEntity (版本 2.1.10)

## 修改规则
1. 所有仓储类应使用异步方法
2. 方法命名应清晰表达业务意图
3. 查询方法应考虑分页和性能优化
4. 使用MongoDB聚合操作优化复杂查询
5. 数据访问失败时应抛出明确的异常信息

## 注意事项
- 只负责数据访问，不包含业务逻辑
- 业务逻辑应在Service层实现
- 注意处理索引和查询性能