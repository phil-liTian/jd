# Mc.Mall.MP.Business 项目规则

## 项目概述
商场管理平台业务逻辑层，处理所有业务逻辑和规则。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 业务逻辑层

## 核心职责
- 业务逻辑处理
- 数据验证
- 业务流程编排
- 调用Repository层进行数据访问

## 技术栈
- MallCoo.Framework.MongoDB: MongoDB框架
- Mc.Web.Util: Web工具类

## 项目依赖
```
Mc.BI.Library
Mc.Mall.GeneralEntity
Mc.Mall.MP.Repository
Mc.Mall.SharedRepository
Mc.Mall.ViewModel
```

## 集成服务
- Mc.ClientUser.Service.Client: 用户中心服务
- Mc.Coupon.API.Client: 优惠券API
- Mc.CouponCenter.Enum: 优惠券中心枚举
- Mc.Gift.Client: 礼品服务
- Mc.Mall.Client: 商城客户端
- Mc.Mall.Service.ContractModel: 商城服务契约模型
- Mc.OPService.Client: 运营服务
- Mc.Park.DiscountCore.Client: 停车优惠核心服务
- Mc.Shopping.Service.Client: 购物服务
- Mc.Shopping.Service.Model: 购物服务模型
- Mc.Tuan.Service.Client: 团购服务
- Mc.MultiMedia.OSS.Client: OSS客户端

## 关键组件目录
- ActivityCycle/: 活动周期业务
- Basic/: 基础业务
- Client/: 客户端业务
- Core/: 核心业务
- Coupon/: 优惠券业务
- DataDict/: 数据字典业务
- Export/: 导出业务
- Ics/: ICS业务
- Maintenance/: 运维业务
- Mall/: 商场业务
- MPIndex/: 微信公众号首页业务
- Operation/: 运营业务
- PageBuild/: 页面构建业务
- PageBuildV2/: 页面构建V2业务
- PQR/: PQR业务
- QT_Customized/: 千通定制业务
- Shop/: 商店业务
- Utils/: 工具类

## 核心业务类
- MallBusiness: 商场业务逻辑
- MallCategoryBusiness: 商场分类业务逻辑
- PageBuildBusiness: 页面构建业务逻辑
- PQRBusiness: PQR业务逻辑
- ProjectConfigBusiness: 项目配置业务逻辑
- RegionBusiness: 区域业务逻辑
- SysfuncBusiness: 系统功能业务逻辑
- WeixinShareAppBusiness: 微信分享应用业务逻辑
- MemberCardConfigBusiness: 会员卡配置业务逻辑
- MPDiscountInfoBusiness: 微信公众号折扣信息业务逻辑

## 开发规范
1. 业务类以Business结尾
2. 每个业务类负责特定领域的业务逻辑
3. 遵循单一职责原则
4. 所有数据访问通过Repository层
5. 业务逻辑与数据访问分离
6. 使用依赖注入管理业务类
7. 异常处理统一规范
8. 业务方法必须有清晰的注释说明
9. 避免在业务层直接调用外部服务，通过Service.Client调用