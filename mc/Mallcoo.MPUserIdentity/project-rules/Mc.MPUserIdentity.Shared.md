# Mc.MPUserIdentity.Shared 项目规则

## 项目概述
共享组件库，包含所有项目共用的实体、枚举、模型、帮助类等基础组件。

## 核心职责
- 定义数据实体（Entity）
- 定义枚举类型（Enum）
- 定义契约模型（ContractModel）
- 定义代码常量和枚举（Code）
- 定义授权实体（AuthEntity、OAuthEntity）
- 提供通用帮助类（Helper）
- 提供Redis访问（Redis）
- 提供双因素认证（GoogleAuthenticator）

## 主要文件结构
```
Mc.MPUserIdentity.Entity/
├── CMSUser.cs - CMS用户实体
├── Role.cs - 角色实体
├── Permission.cs - 权限实体
├── Menu.cs - 菜单实体
├── Shop.cs - 商店实体
├── Site.cs - 站点实体
├── LoginLog.cs - 登录日志实体
├── Mall.cs - 商城实体
└── OpenUser.cs - 开放用户实体

Mc.MPUserIdentity.Enum/
├── CMSUserType.cs - CMS用户类型
├── RoleType.cs - 角色类型
├── AuthType.cs - 认证类型
├── Status.cs - 状态枚举
└── PermissionList.cs - 权限列表（枚举）

Mc.MPUserIdentity.ContractModel/
├── CMSUserDetailModel.cs - CMS用户详情模型
├── RoleModel.cs - 角色模型
├── PermissionSModel.cs - 权限模型
├── UserParam.cs - 用户参数
├── AppAuth/ - 应用认证相关模型
├── AuthToken/ - 认证令牌相关模型
├── Base/ - 基础模型
├── OAuth/ - OAuth相关模型
└── Params/ - 参数模型

Mc.MPUserIdentity.AuthEntity/
├── AuthToken.cs - 认证令牌实体
└── TempAuthTicket.cs - 临时授权票据实体

Mc.MPUserIdentity.OAuthEntity/
├── DeveloperInfo.cs - 开发者信息实体
├── OAuthToken.cs - OAuth令牌实体
├── OpenUser.cs - 开放用户实体
├── TemporaryTicket.cs - 临时票据实体
└── WebApplication.cs - Web应用实体

Mc.MPUserIdentity.Code/
├── CodeEnum.cs - 代码枚举
├── OAuthCodeEnum.cs - OAuth代码枚举
├── UserSession.cs - 用户会话
└── EnumExt.cs - 枚举扩展

Mc.MPUserIdentity.Helper/
├── Common.cs - 通用帮助类
├── FileUtil.cs - 文件工具类
├── QRCode.cs - 二维码工具类
└── EnumExt.cs - 枚举扩展

Mc.MPUserIdentity.DataDict/
└── OAuthDataDict.cs - OAuth数据字典

Mallcoo.GoogleAuthenticator/
├── TwoFactorAuthenticator.cs - 双因素认证器
└── SetupCode.cs - 设置代码

Mc.MPUserIdentity.Redis/
├── MpUserLoginRedis.cs - 用户登录Redis
└── BaseMpUser_Redis.cs - 基础用户Redis
```

## 开发规范
1. 实体类（Entity）直接映射MongoDB集合
2. 枚举类命名清晰，要有注释说明
3. 模型类（Model）用于数据传输和展示
4. 帮助类方法要通用、可复用
5. 所有公共类和方法要有XML注释

## 实体类规范
1. 使用MongoDB特性标记（BsonId等）
2. 属性命名使用PascalCase
3. DateTime类型统一使用UTC时间
4. 必填属性使用IsRequired特性
5. 集合类型初始化避免null

## 枚举规范
1. 枚举值使用描述性名称
2. 添加Description特性说明
3. 每个枚举值要有XML注释
4. 枚举值不要使用数字，使用命名值
5. 避免使用Flag属性除非需要位运算

## 模型类规范
1. Model类用于层间数据传递
2. 参数类以Param结尾
3. 响应类以Response或Model结尾
4. 验证特性使用DataAnnotations
5. 复杂模型考虑使用嵌套类

## 依赖关系
- 本项目不依赖其他业务项目
- 可被所有其他项目引用
- 使用MongoDB C# Driver
- 使用Redis客户端

## 注意事项
- 此项目不能包含业务逻辑
- 实体修改要考虑数据库迁移
- 枚举值修改要考虑向后兼容
- 帮助类要保持通用性
- 避免循环引用