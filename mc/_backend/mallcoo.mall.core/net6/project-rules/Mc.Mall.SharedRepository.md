# Mc.Mall.SharedRepository 项目规则

## 项目概述
共享数据访问层，提供跨项目共享的Repository实现。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 数据访问层（共享）

## 核心职责
- 提供共享的数据访问方法
- 集团相关数据操作
- 节假日数据操作
- 区域数据操作
- 微信配置数据操作

## 技术栈
- Mallcoo.AspNetCore: 核心框架
- MallCoo.Framework.MongoDB: MongoDB框架
- Repository.IEntity: Repository实体接口

## 项目依赖
```
Mc.Mall.GeneralEntity
Mc.Mall.SPEntity
```

## 核心Repository类
- GroupMallRepo: 集团商场Repository
- HolidayRepo: 节假日Repository
- MallRepo: 商场Repository
- MallConfigRepo: 商场配置Repository
- ProjectConfigRepo: 项目配置Repository
- RegionRepo: 区域Repository
- RegionWxPayRepo: 区域微信支付Repository
- ShopRepo: 商店Repository
- UserSNSInfoRepo: 用户社交信息Repository
- VCodeRepo: 验证码Repository
- WeakPasswordRepo: 弱密码Repository
- WeixinMpConfigRepo: 微信公众号配置Repository
- WeixinOpenConfigRepo: 微信开放平台配置Repository
- MemberCardConfigRepo: 会员卡配置Repository
- MallFloorPlanRepo: 商场平面图Repository
- MallFloorPlanBakRepo: 商场平面图备份Repository
- InternationalMobileCodeRepo: 国际手机区号Repository
- MaintenanceRepo: 运维Repository

## 开发规范
1. Repository类以Repo结尾
2. 提供跨项目共享的数据访问能力
3. 避免项目特定逻辑，保持通用性
4. 使用MongoDB进行数据存储
5. 所有Repository需要继承基础Repository
6. 方法命名遵循Repository命名规范
7. 保持与Mc.Mall.MP.Repository的一致性
8. 提供基础CRUD操作和常用查询方法