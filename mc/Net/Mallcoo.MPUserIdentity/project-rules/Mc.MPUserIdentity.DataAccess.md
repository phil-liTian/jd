# Mc.MPUserIdentity.DataAccess 项目规则

## 项目概述
数据访问层，负责所有与MongoDB数据库的交互操作。

## 核心职责
- 提供数据访问基础类
- 实现各种Repository类进行数据CRUD操作
- MongoDB数据库连接管理
- 数据缓存处理

## 主要文件结构
```
├── BaseRepository_Mongo.cs - MongoDB基础仓储类
├── BaseRepo_Mallcoo_Mongo.cs - Mallcoo业务基础仓储
├── BaseRepo_SP_Mall_Mongo.cs - SP Mall业务基础仓储
├── RepositoryContainer.cs - 仓储容器
├── MPUserRepo.cs - 用户数据访问
├── RoleRepo.cs - 角色数据访问
├── PermissionRepo.cs - 权限数据访问
├── MenuRepo.cs - 菜单数据访问
├── ShopRepo.cs - 商店数据访问
├── SiteRepo.cs - 站点数据访问
├── LoginLogRepo.cs - 登录日志数据访问
└── OAuth/ - OAuth相关数据访问
    ├── DeveloperInfoRepo.cs
    ├── OAuthTokenRepo.cs
    ├── OpenUserRepo.cs
    ├── TemporaryTicketRepo.cs
    └── WebApplicationRepo.cs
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

## 依赖关系
- 依赖 MongoDB C# Driver
- 依赖 Mc.MPUserIdentity.Shared 中的实体类
- 被Business层调用

## 注意事项
- Repository方法应该是原子操作
- 不要在Repository层处理业务异常
- 数据库连接字符串应在配置文件中管理