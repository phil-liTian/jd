# Mc.Mall.Enum 项目规则

## 项目概述
枚举定义项目，定义系统中所有枚举类型。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 枚举层

## 核心职责
- 定义系统枚举类型
- 提供枚举扩展方法
- 统一枚举管理

## 技术栈
- 无外部依赖

## 项目依赖
```
无外部项目依赖
```

## 核心枚举类

### 应用相关
- AppCategory: 应用分类
- AppSetting: 应用设置

### 基础枚举
- ActivityType: 活动类型
- CanalType: 渠道类型
- CommentType: 评论类型
- GenderType: 性别类型
- MobileOSType: 移动操作系统类型
- MobileType: 移动设备类型

### 优惠券相关
- CouponGetStatus: 优惠券获取状态
- GetCondition: 获取条件

### 审核相关
- ApplyState: 申请状态
- AuditStatus: 审核状态

### 数据相关
- DataSource: 数据来源
- DiscernDataSource: 识别数据来源
- DataProductsType: 数据产品类型
- ExportExcelStatus: 导出Excel状态
- OperationType: 操作类型
- ReportType: 报表类型

### 用户相关
- FavoriteType: 收藏类型
- HeadType: 头像类型
- LaudType: 点赞类型
- MobileVerStatus: 手机验证状态
- ReadType: 阅读类型
- ReplyType: 回复类型
- RewardType: 奖励类型

### 支付相关
- PayConfigType: 支付配置类型
- PayTarget: 支付目标
- PayType: 支付类型

### 商场相关
- OperatingStatus: 运营状态
- ShopType: 商店类型
- ShopMode: 商店模式
- ShopLeaseType: 商店租赁类型

### 导航相关
- ButtonType: 按钮类型
- NoticeType: 通知类型
- TargetPageType: 目标页面类型
- NavigationType: 导航类型

### 电影相关
- MovieCinemaPartnerType: 电影影院合作伙伴类型
- MovieCinemaType: 电影影院类型
- MovieInterfaceType: 电影接口类型

### 微信相关
- WeixinMenuPubStatus: 微信菜单发布状态
- WeixinMessageType: 微信消息类型
- SNSType: 社交网络类型
- SNSEventType: 社交网络事件类型

### 其他
- Constellation: 星座
- CRMType: CRM类型
- FaceBaseVendorType: 人脸识别供应商类型
- FuncType: 功能类型
- GroupBonusType: 集团红包类型
- NewsType: 新闻类型
- PhotoType: 照片类型
- QAType: 问答类型
- ShopPromotionType: 商店促销类型

### 工具类
- EnumExt: 枚举扩展类

## 目录结构
- App/: 应用相关枚举
- Basic/: 基础枚举
- Common/: 公共枚举
- Ics/: ICS相关枚举
- Index/: 首页相关枚举
- KouBeiCoupon/: 口碑优惠券相关枚举
- Maintenance/: 运维相关枚举
- MallCard/: 商场卡相关枚举
- Navigation/: 导航相关枚举
- OpenPlatform/: 开放平台相关枚举
- PageBuild/: 页面构建相关枚举
- Picks/: 精选相关枚举
- PQRCode/: PQR二维码相关枚举
- PQRTCode/: PQRT二维码相关枚举
- Promotion/: 促销相关枚举
- Restaurant/: 餐饮相关枚举
- Shop/: 商店相关枚举
- VCode/: 验证码相关枚举
- Wechat/: 微信相关枚举

## 开发规范
1. 枚举类命名使用名词形式
2. 枚举成员使用PascalCase命名
3. 为每个枚举成员提供注释说明
4. 使用EnumExt扩展类提供通用方法
5. 枚举值从0开始递增
6. 避免使用魔法数字，使用枚举代替
7. 枚举类按功能模块分类存放
8. 保持枚举值的唯一性和一致性