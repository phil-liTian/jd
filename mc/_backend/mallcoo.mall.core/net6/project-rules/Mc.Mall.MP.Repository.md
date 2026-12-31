# Mc.Mall.MP.Repository 项目规则

## 项目概述
商场管理平台数据访问层，负责所有数据库操作和外部服务调用。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 数据访问层

## 核心职责
- 数据库CRUD操作
- MongoDB数据访问
- 缓存操作
- 外部服务调用

## 技术栈
- Mallcoo.AspNetCore: 核心框架
- MallCoo.Framework.MongoDB: MongoDB框架
- Mallcoo.BzLog: 业务日志

## 项目依赖
```
Mc.Mall.Cache
Mc.Mall.SPEntity
```

## 集成服务
- Mc.ClientUser.Cache: 用户中心缓存
- Mc.ClientUser.Entity: 用户中心实体
- Mc.ClientUser.Service.ContractModel: 用户中心服务契约模型
- Mc.Common.Cache: 通用缓存
- Mc.PayCenter.Client: 支付中心客户端

## 关键组件目录
- Activity/: 活动相关Repository
- Agreement/: 协议相关Repository
- Base/: 基础Repository
- Basic/: 基础数据Repository
- BzOperateLog/: 业务操作日志Repository
- Common/: 公共Repository
- Content/: 内容Repository
- Group/: 集团Repository
- Ics/: ICS相关Repository
- Index/: 首页Repository
- LogBase/: 日志基础Repository
- Maintenance/: 运维Repository
- Opservice/: 运营服务Repository
- PageBuild/: 页面构建Repository
- Picks/: 精选Repository
- PQRScene/: PQR场景Repository
- PQRTScene/: PQRT场景Repository
- Promotion/: 促销Repository
- Weixin/: 微信相关Repository

## 核心Repository类
- MallRepo: 商场Repository
- ShopRepo: 商店Repository
- MallConfigRepo: 商场配置Repository
- MallCategoryRepo: 商场分类Repository
- ShopConfigRepo: 商店配置Repository
- AppInfoRepo: 应用信息Repository
- AppVersionRepo: 应用版本Repository
- NewsRepo: 新闻Repository
- ExportExcelRepo: 导出Excel Repository
- TicketRepo: 票据Repository
- WeixinMenuRepo: 微信菜单Repository
- WeixinPayMPRepo: 微信支付Repository

## 开发规范
1. Repository类以Repo结尾
2. 每个Repository负责特定实体的数据访问
3. 遵循单一职责原则
4. 使用MongoDB进行数据存储
5. 使用Redis进行缓存
6. 所有数据库操作必须有异常处理
7. 查询方法命名规范：Get{Entity}ById, Get{Entity}List, Query{Entity}等
8. 写操作方法命名规范：Add{Entity}, Update{Entity}, Delete{Entity}等
9. 使用事务处理多表操作
10. 复杂查询使用聚合管道
11. 避免N+1查询问题
12. 使用索引优化查询性能