# Mc.BI.Library 项目规则

## 项目概述
业务智能库项目，提供BI相关的服务和模型支持。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 业务智能层

## 核心职责
- BI数据聚合
- 数据统计
- 报表生成
- 数据分析

## 技术栈
- Mallcoo.AspNetCore: 核心框架
- MallCoo.Framework.MongoDB: MongoDB框架

## 项目依赖
```
Mc.Mall.Cache
Mc.Mall.MP.Repository
```

## 集成服务
- Mc.ClientUser.Service.Client: 用户中心服务
- Mc.Tuan.Service.Client: 团购服务
- msg.service.mallcoo.cn: 消息服务

## 关键组件目录
- Entity/: 实体目录
- Model/: 模型目录
- Repository/: Repository目录
- Service/: 服务目录

## 开发规范
1. BI相关类放在Service目录
2. 数据实体放在Entity目录
3. 数据模型放在Model目录
4. Repository负责数据访问
5. Service负责业务逻辑处理
6. 避免在实体层包含业务逻辑
7. 聚合查询使用MongoDB聚合管道
8. 大数据查询要注意性能优化
9. 使用缓存提高查询速度