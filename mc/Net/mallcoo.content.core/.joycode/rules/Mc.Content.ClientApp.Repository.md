# Mc.Content.ClientApp.Repository 项目规则

## 项目概述
该项目是客户端应用的数据访问层，负责客户端应用业务的数据仓储实现。

## 职责范围
- 实现客户端应用的数据访问逻辑
- 提供文章、评论、分类、推荐等业务的数据操作
- 实现广告、营销、问卷等模块的数据访问

## 主要仓储类
- **ArticleRepo.cs** - 文章数据仓储
- **CategoryRepo.cs** - 分类数据仓储
- **CommentRepo.cs** - 评论数据仓储
- **RecommendRepo.cs** - 推荐数据仓储
- **MallConfigRepo.cs** - 商场配置仓储
- **PageLocationRepo.cs** - 页面位置仓储
- **ServiceModuleRepo.cs** - 服务模块仓储

## 子模块
- **Ads/** - 广告相关仓储
- **CM/** - 内容管理相关仓储
- **Sales/** - 销售相关仓储
- **Survey/** - 问卷相关仓储

## 技术要求
- 目标框架：netstandard2.1
- 启用可空引用类型
- 使用Mc.Mall.SPEntity框架

## 依赖关系
- 引用Mc.Content.BaseRepository
- 引用Mc.Content.Entity
- 引用Mc.Content.ClientApp.Service.ContractModel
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