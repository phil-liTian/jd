# Mc.Content.ClientApp.Service 项目规则

## 项目概述
该项目是客户端应用的业务逻辑层，负责客户端应用核心业务逻辑的实现。

## 职责范围
- 实现客户端应用的业务逻辑
- 协调各仓储层完成业务操作
- 处理业务规则和数据验证
- 调用外部服务（用户中心、优惠券、抽奖等）

## 主要服务类
- **ArticleService.cs** - 文章服务，提供文章列表、详情、点赞等功能
- **CategoryService.cs** - 分类服务
- **CommentService.cs** - 评论服务
- **CommonService.cs** - 通用服务
- **PageLocationService.cs** - 页面位置服务
- **RecommendService.cs** - 推荐服务
- **SalesService.cs** - 销售服务
- **SalesShopGroupService.cs** - 销售店铺分组服务
- **ServiceModuleService.cs** - 服务模块服务
- **SurveyService.cs** - 问卷服务

## 子模块
- **Ads/** - 广告相关服务
- **CM/** - 内容管理相关服务
- **Sales/** - 销售相关服务
- **Util/** - 工具类

## 技术要求
- 目标框架：netstandard2.1
- 启用可空引用类型
- 使用EmitMapper进行对象映射

## 依赖关系
- 引用Mc.Content.ClientApp.Repository
- 引用Mc.Content.ClientApp.MQService
- 引用Mc.Mall.SharedRepository
- 引用Mc.Survey.Client
- 引用多个外部服务客户端（用户中心、优惠券、抽奖等）

## 修改规则
1. 所有服务方法应使用异步模式
2. 使用EmitMapper进行实体与DTO之间的映射
3. 业务逻辑验证应放在服务层
4. 调用外部服务时应考虑超时和异常处理
5. 服务方法应返回统一的响应模型

## 注意事项
- 不直接访问数据库，应通过Repository层
- 不处理Web相关逻辑，应由Controller层处理
- 保持服务层的无状态性
- 避免在服务层中包含UI相关逻辑