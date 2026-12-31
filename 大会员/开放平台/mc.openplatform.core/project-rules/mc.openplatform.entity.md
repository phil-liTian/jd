# Mc.OpenPlatform.Entity 项目规则

## 项目概述
实体层项目，定义所有业务实体模型和数据访问容器。

## 主要功能模块
- **RepositoryContainer**: 仓储容器，管理服务提供者（ServiceProvider）

- **Basic**: 基础实体模块（13个文件）
  - 基础业务实体定义

- **Coupon**: 优惠券实体模块（2个文件）
  - 优惠券相关实体

- **Log**: 日志实体模块（2个文件）
  - 日志相关实体

- **MpOAuth**: 小程序OAuth实体模块（3个文件）
  - 小程序授权相关实体

- **OAuth**: OAuth实体模块（3个文件）
  - OAuth授权相关实体

- **SMS**: 短信实体模块（1个文件）
  - 短信相关实体

- **ThirdParty**: 第三方实体模块（2个文件）
  - 第三方平台相关实体

- **User**: 用户实体模块（1个文件）
  - 用户相关实体

## 技术栈
- .NET 类库
- POCO实体模型

## 开发规范
1. 所有实体类使用POCO模式
2. RepositoryContainer用于初始化和获取数据库上下文
3. 实体类按业务模块分文件夹组织
4. 实体类命名清晰，与数据库表对应

## 关键说明
- RepositoryContainer.SetServiceProvider() 必须在应用启动时调用
- 所有数据库访问通过RepositoryContainer获取上下文
- 实体类应保持简单，不包含业务逻辑