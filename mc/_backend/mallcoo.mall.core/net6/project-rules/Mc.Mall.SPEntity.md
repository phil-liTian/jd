# Mc.Mall.SPEntity 项目规则

## 项目概述
存储过程实体层项目，定义系统中特定的数据模型和实体。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 实体层（存储过程/特殊实体）

## 核心职责
- 定义存储过程相关的实体
- 定义特殊数据模型
- 提供特定的实体映射

## 技术栈
- MongoDB.Bson: MongoDB Bson支持
- MongoDB.FrameworkSerializer: MongoDB序列化器
- Mallcoo.Security: 安全模块
- Repository.IEntity: Repository实体接口

## 项目依赖
```
Mc.Mall.Enum
```

## 核心实体类
- Shop: 商店实体
- ShopConfig: 商店配置实体
- ShopActivity: 商店活动实体
- ShopGroupon: 商店团购实体
- ShopPromotion: 商店促销实体
- ShopCorrelationInfo: 商店关联信息实体
- MallCategory: 商场分类实体
- MallConfig: 商场配置实体
- MallExt: 商场扩展实体
- MallLable: 商场标签实体
- MallTag: 商场标签实体
- MallQA: 商场问答实体
- MallQAFastReply: 商场问答快速回复实体
- MallApply: 商场申请实体
- User: 用户实体
- UserCoupon: 用户优惠券实体
- UserGiftPackage: 用户礼品包实体
- UserNotice: 用户通知实体
- UserSNSEvent: 用户社交事件实体
- ExportExcel: 导出Excel实体
- AutoIncremented: 自增实体
- AuditHistory: 审计历史实体
- Notification: 通知实体
- Fee: 费用实体
- GiftPackage: 礼品包实体
- ProductModule: 产品模块实体
- ProductPackage: 产品包实体
- ThirdPartyShopCode: 第三方商店代码实体
- MovieCinema: 电影影院实体
- CinemaConfig: 影院配置实体
- ProvinceCityArea: 省市区实体
- InternationalMobileCode: 国际手机区号实体
- OcrBasic: OCR基础实体
- ReadLog: 阅读日志实体

## 目录结构
- Activity/: 活动相关实体
- App/: 应用相关实体
- Basic/: 基础实体
- BzOperateLog/: 业务操作日志实体
- Common/: 公共实体
- Content/: 内容实体
- CouponActivity/: 优惠券活动实体
- Group/: 集团实体
- icsAccount/: ICS账户实体
- Index/: 首页实体
- Maintenance/: 运维实体
- OpenPlatform/: 开放平台实体
- Other/: 其他实体
- PageBuild/: 页面构建实体
- Picks/: 精选实体
- PQRCode/: PQR二维码实体
- PQRTCode/: PQRT二维码实体
- PQRTTask/: PQRT任务实体
- Promotion/: 促销实体
- Restaurant/: 餐饮实体
- ShopCorrelationInfo/: 商店关联信息实体
- Weixin/: 微信相关实体

## 开发规范
1. 实体类命名使用名词单数形式
2. 实体属性使用PascalCase命名
3. 所有实体应继承基础实体接口
4. 实体属性必须有注释说明
5. 实体类使用Bson特性进行MongoDB映射
6. 避免在实体中包含业务逻辑
7. 只定义属性和构造函数
8. 实体应保持简单和不可变性
9. 使用枚举类型代替魔法数字
10. 使用MongoDB.FrameworkSerializer进行自定义序列化
11. 敏感数据使用Mallcoo.Security进行加密