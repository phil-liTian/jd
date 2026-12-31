# Business Domains

This document provides detailed analysis of the main business domains in the mc-customJava project.

## Core Business Domains

Based on Controller analysis and documentation, the system mainly covers the following business domains:

### 1. 会员运营 (Membership Operations)

**Description**: 商场会员系统管理，包括会员等级、积分、权益等

**Key Features**:
- 会员注册与登录
- 会员等级管理
- 会员权益体系
- 会员积分获取与消耗
- 会员活动参与

**Related Modules**:
- C端: mc-custom-host-api (会员查询接口), mc-custom-core (会员核心业务)
- B端: mc-custom-host-mp (会员管理后台接口), mc-custom-mpcore (会员管理业务)
- 契约: mc-custom-contract (C端会员DTO), mc-custom-mpcontract (B端会员DTO)

**Data Objects**:
- Member: 会员基本信息
- MemberLevel: 会员等级
- MemberPoints: 会员积分
- MemberBenefit: 会员权益

---

### 2. 活动管理 (Activity Management)

**Description**: 商场营销活动管理，包括促销活动、优惠券、抽奖等

**Key Features**:
- 活动创建与配置
- 活动发布与推广
- 优惠券管理
- 抽奖活动
- 活动效果统计

**Related Modules**:
- C端: mc-custom-host-api (活动查询接口), mc-custom-core (活动核心业务)
- B端: mc-custom-host-mp (活动管理后台接口), mc-custom-mpcore (活动管理业务)
- 契约: mc-custom-contract (C端活动DTO), mc-custom-mpcontract (B端活动DTO)

**Data Objects**:
- Activity: 活动基本信息
- Coupon: 优惠券
- Lottery: 抽奖活动
- Prize: 奖品信息

---

### 3. 积分系统 (Points System)

**Description**: 会员积分管理系统，包括小票积分、积分兑换等

**Key Features**:
- 小票扫描积分
- 积分规则配置
- 积分兑换商品
- 积分有效期管理
- 积分明细查询

**Related Modules**:
- C端: mc-custom-host-api (积分查询接口), mc-custom-core (积分核心业务)
- B端: mc-custom-host-mp (积分管理后台接口), mc-custom-mpcore (积分管理业务)
- 契约: mc-custom-contract (C端积分DTO), mc-custom-mpcontract (B端积分DTO)

**Data Objects**:
- PointsRule: 积分规则
- PointsRecord: 积分记录
- PointsProduct: 兑换商品
- Receipt: 小票信息

---

### 4. 停车服务 (Parking Services)

**Description**: 商场停车服务管理，包括停车缴费、车位管理等

**Key Features**:
- 车位查询
- 停车缴费
- 停车券发放
- 车牌识别
- 停车记录查询

**Related Modules**:
- C端: mc-custom-host-api (停车查询接口), mc-custom-core (停车核心业务)
- B端: mc-custom-host-mp (停车管理后台接口), mc-custom-mpcore (停车管理业务)
- 契约: mc-custom-contract (C端停车DTO), mc-custom-mpcontract (B端停车DTO)

**Data Objects**:
- ParkingRecord: 停车记录
- ParkingCoupon: 停车券
- ParkingSpace: 车位信息
- Vehicle: 车辆信息

---

### 5. 定制模板 (Custom Templates)

**Description**: 商场定制化页面模板配置，灵活控制页面展示

**Key Features**:
- 页面模板创建
- 模块配置管理
- 模板版本控制
- 商场定制化配置
- 模板发布与回滚

**Related Modules**:
- C端: mc-custom-host-api (模板渲染接口), mc-custom-core (模板核心业务)
- B端: mc-custom-host-mp (模板管理后台接口), mc-custom-mpcore (模板管理业务)
- 契约: mc-custom-contract (C端模板DTO), mc-custom-mpcontract (B端模板DTO)

**Data Objects**:
- Template: 页面模板
- TemplateModule: 模板模块
- TemplateConfig: 模板配置
- MallTemplate: 商场定制模板

**Template Organization**:
- 按商场名称分目录管理
- 支持多版本控制
- 支持模块化配置

---

### 6. 消息服务 (Message Services)

**Description**: 消息推送与通知系统，包括站内消息、推送通知等

**Key Features**:
- 站内消息发送
- 推送通知管理
- 消息模板配置
- 消息阅读状态
- 消息统计

**Related Modules**:
- C端: mc-custom-host-api (消息查询接口), mc-custom-core (消息核心业务)
- B端: mc-custom-host-mp (消息管理后台接口), mc-custom-mpcore (消息推送业务)
- 契约: mc-custom-contract (C端消息DTO), mc-custom-mpcontract (B端消息DTO)

**Data Objects**:
- Message: 消息基本信息
- MessageTemplate: 消息模板
- PushRecord: 推送记录
- UserMessage: 用户消息

---

### 7. 广告管理 (Advertising Management)

**Description**: 商场广告位配置与投放管理

**Key Features**:
- 广告位配置
- 广告投放管理
- 广告素材上传
- 广告效果统计
- 广告排期管理

**Related Modules**:
- C端: mc-custom-host-api (广告展示接口), mc-custom-core (广告核心业务)
- B端: mc-custom-host-mp (广告管理后台接口), mc-custom-mpcore (广告管理业务)
- 契约: mc-custom-contract (C端广告DTO), mc-custom-mpcontract (B端广告DTO)

**Data Objects**:
- Advertisement: 广告基本信息
- AdPosition: 广告位
- AdMaterial: 广告素材
- AdSchedule: 广告排期

**Directory**: `mc-custom-contract/dto/advertise/`

---

### 8. 社区服务 (Community Services)

**Description**: 商场物业与邻里服务管理

**Key Features**:
- 物业报修
- 邻里活动
- 社区公告
- 社区团购
- 社区服务预约

**Related Modules**:
- C端: mc-custom-host-api (社区查询接口), mc-custom-core (社区核心业务)
- B端: mc-custom-host-mp (社区管理后台接口), mc-custom-mpcore (社区管理业务)
- 契约: mc-custom-contract (C端社区DTO), mc-custom-mpcontract (B端社区DTO)

**Data Objects**:
- CommunityNotice: 社区公告
- RepairRequest: 报修请求
- NeighborhoodActivity: 邻里活动
- GroupBuying: 社区团购

**Directory**: `mc-custom-contract/dto/community/`

---

## Mall-Specific Customizations

The project supports multi-mall customization, with each mall having specific implementations:

### Common Mall Codes
- **bjgm**: 北京国贸
- **cddyc**: 成都大悦城
- **xinghe**: 星河
- **bandao**: 半岛
- **taikoo**: 太古
- **henglong**: 恒隆
- **xtd**: 新天地

### Customization Pattern
Each mall has:
- Independent Controller (e.g., XingHeController, TaikooMpController)
- Specific DTOs in contract/dto/{mall-code}/
- Specific Request/Response objects
- Custom business logic in Service layer

---

## Business Domain Summary

| Domain | Key Features | C端模块 | B端模块 | Mall Customization |
|--------|-------------|---------|---------|-------------------|
| 会员运营 | 会员管理、积分、权益 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Support |
| 活动管理 | 促销、优惠券、抽奖 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Support |
| 积分系统 | 小票积分、积分兑换 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Support |
| 停车服务 | 停车缴费、车位管理 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Support |
| 定制模板 | 页面模板、模块配置 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Core Feature |
| 消息服务 | 站内消息、推送通知 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Support |
| 广告管理 | 广告位配置、投放 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Support |
| 社区服务 | 物业、邻里活动 | mc-custom-host-api, mc-custom-core, mc-custom-contract | mc-custom-host-mp, mc-custom-mpcore, mc-custom-mpcontract | ✅ Support |

---

## Integration Points

### Internal Integration
- **Member System**: Integrated with Points, Activities, Advertising
- **Template System**: Provides foundation for all mall customizations
- **Message Service**: Used by all domains for notifications

### External Integration
- **Third-party Services**: mc-custom-third-core handles integrations
- **Payment**: Mall payment systems
- **Parking**: Mall parking management systems