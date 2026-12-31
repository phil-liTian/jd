# Mc.OpenPlatform.DataAccess 项目规则

## 项目概述
开放平台数据访问层，负责开放平台相关的MongoDB数据访问操作。

## 核心职责
- 提供数据访问基础类
- 实现开放平台相关的Repository类
- 开发者信息数据访问
- OAuth令牌数据访问
- 开放用户数据访问
- 临时票据数据访问
- Web应用数据访问
- Lapp用户数据访问
- 数据缓存处理

## 主要文件结构
```
Mc.OpenPlatform.Repository/
├── BaseRepository_Mongo.cs - MongoDB基础仓储类
├── RepositoryContainer.cs - 仓储容器
├── DeveloperInfoRepo.cs - 开发者信息数据访问
├── OAuthTokenRepo.cs - OAuth令牌数据访问
├── OpenUserRepo.cs - 开放用户数据访问
├── TemporaryTicketRepo.cs - 临时票据数据访问
├── WebApplicationRepo.cs - Web应用数据访问
└── LappUser/ - Lapp用户相关数据访问
    ├── BaseRepository_SP_Mall_Mongo.cs - SP Mall基础仓储
    ├── UserRepo.cs - 用户数据访问
    └── UserTokenRepo.cs - 用户令牌数据访问

Mc.OpenPlatform.Cache/
├── CacheBase.cs - 缓存基础类
└── UserTokenCache.cs - 用户令牌缓存
```

## 开发规范
1. 所有Repo类命名统一以Repo结尾
2. 继承BaseRepository_Mongo基础类
3. 使用MongoDB C# Driver进行数据库操作
4. 所有查询方法应考虑索引优化
5. 不要在此层包含业务逻辑，仅负责数据访问

## MongoDB操作规范
1. 使用适当的索引提高查询性能
2. 大数据量查询需要分页处理
3. 敏感数据在存储前应加密
4. 批量操作使用BulkWrite提高性能
5. 连接复用，避免频繁创建连接
6. 使用SP Mall专用仓储处理商城数据

## 缓存规范
1. 令牌信息必须缓存提高访问速度
2. 缓存设置合理的过期时间
3. 缓存更新要与数据库同步
4. 缓存失效策略要明确
5. 考虑缓存穿透和雪崩问题

## Lapp用户数据访问
1. 使用BaseRepository_SP_Mall_Mongo基础类
2. 用户令牌需要特殊处理
3. 考虑多租户数据隔离
4. 查询要加上商城ID过滤
5. 敏感操作需要记录日志

## 依赖关系
- 依赖 MongoDB C# Driver
- 依赖 Mc.MPUserIdentity.Shared 中的实体类
- 被Mc.OpenPlatform.Business层调用

## 注意事项
- Repository方法应该是原子操作
- 不要在Repository层处理业务异常
- 数据库连接字符串应在配置文件中管理
- 开放平台数据与内部认证数据要分开存储
- Lapp用户数据要考虑多租户场景