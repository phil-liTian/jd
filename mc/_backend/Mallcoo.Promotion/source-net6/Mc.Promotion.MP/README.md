# Mc.Promotion.MP 模块文档

## 概述

**模块路径:** `source-net6/Mc.Promotion.MP`

**模块类型:** ASP.NET Core MVC Web 应用程序

**核心功能:** 购物广场活动与优惠的管理后台门户（Management Portal），提供活动创建、编辑、场次管理、报名管理、订单管理等功能。

---

## 模块结构

```
Mc.Promotion.MP/
├── Mc.Promotion.Cache/           # 缓存层 (Redis)
├── Mc.Promotion.MP.Business/     # 业务逻辑层
├── Mc.Promotion.MP.Repository/   # 数据访问层 (MongoDB)
├── Mc.Promotion.MP.WebSite/      # Web 表示层 (Controllers/Views)
└── Mc.PromotionMPl.ViewModel/    # 视图模型/DTO
```

---

## 各层详解

### 1. Mc.Promotion.Cache - 缓存层

| 文件 | 说明 |
|------|------|
| `PromotionCacheBase.cs` | Redis 缓存基类，继承 `Raven.CacheClient.RedisCacheClient` |
| `PromotionCache.cs` | 单例缓存实现，管理场次库存的原子操作（增减库存） |

**缓存键格式:**
- 活动: `HD_{PromotionID}_{SessionID}`
- 优惠: `YH_{MallID}_{PromotionID}`

**用途:** 高并发场景下的场次库存管理，支持原子递增/递减操作。

---

### 2. Mc.Promotion.MP.Business - 业务逻辑层

| 文件/目录 | 说明 |
|-----------|------|
| `ActivityCycleBusiness.cs` | 循环场次生成逻辑，根据周配置自动生成每日场次 |
| `ActCycleLimitBusiness.cs` | 报名周期限制管理（每日/每周/每月限制） |
| `MPDiscountInfoBusiness.cs` | 折扣配置管理，对接 `Mc.Park.DiscountCore` 服务 |
| `AutoIncrementedBusiness.cs` | 自增 ID 生成器 |
| `Coupon/CouponBusiness.cs` | 优惠券操作门面（单例） |
| `Coupon/ICouponService.cs` | 优惠券服务接口定义 |
| `Coupon/MallcooCouponService.cs` | 猫酷优惠券实现，调用 `Mc.Coupon.API.Client.V1` |
| `Coupon/CouponActivityService.cs` | 活动相关优惠券操作 |
| `DataDict/StatusDict.cs` | 状态字典/枚举辅助类 |

---

### 3. Mc.Promotion.MP.Repository - 数据访问层

#### 主要仓储类

| 文件 | 说明 |
|------|------|
| `PromotionRepo.cs` | 活动/优惠主仓储，支持 CRUD、列表筛选、商户审核状态管理 |
| `PromotionCategoryRepo.cs` | 分类管理（三级结构：根 -> 一级 -> 二级） |
| `PromotionSessionRepo.cs` | 场次管理（单场次/多场次/循环场次），含预删除、预编辑逻辑 |
| `PromotionOrderRepo.cs` | 订单管理，含支付、退款、优惠券状态追踪 |
| `PromotionSignRepo.cs` | 报名管理 |
| `ActivityInfoRepo.cs` | 活动标签管理 |
| `ActivityCycleSessionRepo.cs` | 循环场次配置 |
| `ActivityRemindRepo.cs` | 活动提醒通知 |
| `ActivityCouponTaskRepo.cs` | 优惠券任务调度 |
| `CouponRightsSetRepo.cs` | 优惠券权益配置 |
| `MallRepo.cs` | 广场级别操作 |
| `MallConfigRepo.cs` | 广场配置（积分倍率等） |
| `ExportExcelRepo.cs` | Excel 导出任务管理 |
| `OperationLogRepo.cs` | 操作审计日志 |

#### MPHui/ 子目录

包含更细粒度的 MongoDB 仓储:
- `PromotionSessionRepo.cs` - 场次管理
- `PromotionOrderRepo.cs`, `PromotionOrderLogRepo.cs` - 订单及日志
- `PromotionRefundOrderRepo.cs`, `PromotionRefundOrderLogRepo.cs` - 退款操作
- `PromotionSignRepo.cs`, `PromotionSignFieldRepo.cs` - 报名管理
- `PromotionTaskRepo.cs` - 后台任务
- `ActivityCycleSessionRepo.cs` - 循环场次模板
- `ActivityRemindRepo.cs`, `ActivityNoticeRepo.cs` - 提醒与通知
- `ActivityBillingTaskRepo.cs`, `ActivityRefundTaskRepo.cs` - 账单与退款任务
- `MallActivityLimitRepo.cs` - 广场活动限制
- 各类统计仓储 (`ActCycleSessionLimitStatisticsRepo.cs` 等)

---

### 4. Mc.Promotion.MP.WebSite - Web 表示层

#### Controllers

| 控制器 | 说明 |
|--------|------|
| `BaseController.cs` | 基础控制器，含 XSS 防护、权限检查、登录验证、脱敏逻辑 |
| `ActivityController.cs` | 活动管理：创建/编辑活动、场次、优惠券、报名字段、循环场次 |
| `PromotionController.cs` | 优惠管理及分类管理 |
| `ActivityCycleController.cs` | 循环场次 UI 操作（添加/删除/编辑循环场次） |
| `PpreferentialConfigController.cs` | 优惠券折扣配置 |
| `HomeController.cs` | 首页及错误处理 |

#### Models

| 文件 | 说明 |
|------|------|
| `ActivityCycleSessionModel.cs` | 循环场次配置模型（周几、场次时间、名额） |
| `DoActivityEditRequest.cs` | 活动编辑请求模型 |
| `GetOrderListRequest.cs` | 订单列表查询参数 |
| `GetSignListRequest.cs` | 报名列表查询参数 |
| `PromotionListViewRequest.cs` | 优惠列表查询参数 |
| `PromotionReceiveModel.cs` | 优惠领取模型 |
| `DesensitizationModel.cs` | 敏感字段脱敏配置 |

#### Filters

| 文件 | 说明 |
|------|------|
| `CheckLoginAttribute.cs` | 登录验证 |
| `CheckPermissionAttribute.cs` | 权限验证（基于 `PermissionList` 枚举） |
| `CustomExceptionFilter.cs` | 全局异常处理 |
| `BasicAttribute.cs` | 基础 Action 过滤器 |

#### Utilities

| 文件 | 说明 |
|------|------|
| `PermissionList.cs` | 权限枚举定义（786 行，覆盖所有模块功能） |
| `WebConfig.cs` | 配置设置（服务 URL、连接字符串） |
| `CommonBLL.cs` | 通用工具（富文本 XSS 过滤、错误重定向） |
| `CheckLoginUtil.cs` | 登录状态与权限检查工具 |
| `Pager.cs` | 分页助手 |
| `NpoiHelper.cs` | Excel 导出助手（基于 NPOI） |

---

### 5. Mc.PromotionMPl.ViewModel - 视图模型

| 文件 | 说明 |
|------|------|
| `VoucherBonusViewModel.cs` | 优惠券展示模型（库存、限制、状态） |
| `PromotionReceiveExportModel.cs` | 优惠领取导出模型 |
| `ActivityExportModel.cs` | 活动导出模型 |
| `PrmotionSignExportModel.cs` | 报名导出模型 |
| `ResponseModel.cs` | 标准 API 响应模型 |
| `ActivityDTO/BaseParam.cs` | 基础参数类 |
| `ActivityDTO/CouponRightsSetParam.cs` | 优惠券权益配置参数 |
| `ActivityDTO/GetRightsSetRequest.cs` | 折扣设置请求 |

---

## 业务领域

### 核心实体

#### 1. 活动 (Activity)
- 需要用户报名参与的活动事件
- 支持单场次、多场次、循环场次三种类型
- 支持付费/免费报名
- 包含审批工作流
- 可关联优惠券奖励

#### 2. 优惠 (Promotion)
- 用户可直接领取的折扣优惠
- V4+ 版本对接 Discount Core 服务
- 支持优惠券库存管理
- 支持每日/用户领取限制

### 业务流程

#### 活动创建/编辑流程
```
ActivityController.ActivityEdit() 
  -> ActivityController.DoActivityEdit()
     ├── 权限验证 (CheckPermission)
     ├── 富文本 XSS 过滤
     ├── 场次类型处理:
     │   ├── 单场次: 一个活动一场
     │   ├── 多场次: 按日期配置多场
     │   └── 循环场次: 按周循环自动生成
     ├── 优惠券集成 (ICouponService)
     ├── Redis 缓存更新场次库存
     └── 保存至 MongoDB
```

#### 循环场次生成逻辑
```
ActivityCycleBusiness.OperateSessionV2()
  ├── 活动状态从 Frozen 变为 Normal 时触发
  ├── 为配置的未来日期生成场次
  ├── 按周几配置匹配场次
  ├── 处理库存分配/回收
  └── 记录操作到 ActivityCycleAutoRecord
```

#### 优惠券操作流程
```
CouponBusiness (门面)
  ├── PutInRewardPlanList: 部署优惠券到 Coupon API
  │   ├── 创建优惠券规则
  │   ├── 更新库存（增加/撤回）
  │   └── 返回 RefID 用于追踪
  └── SendCoupon: 报名审核通过后发放优惠券
```

---

## API 端点

### ActivityController - 活动管理

| 端点 | 方法 | 权限 | 说明 |
|------|------|------|------|
| `ActivityEdit` | GET | `PromotionEdit` | 显示活动编辑表单 |
| `DoActivityEdit` | POST | `PromotionEdit` | 保存活动（创建/更新） |
| `DoActivityEditV2` | POST | `PromotionEdit` | 保存活动（JSON 请求体） |
| `DoActivityBasicEditV2` | POST | `PromotionEdit` | 保存活动基础信息 |

### PromotionController - 优惠管理

| 端点 | 方法 | 权限 | 说明 |
|------|------|------|------|
| `ActivityCategoryList` | GET | `PromotionCategoryList` | 活动分类列表 |
| `PromotionCategoryList` | GET | `DiscountCategoryList, PromotionCategoryList` | 优惠分类列表 |
| `GetPromotionCategoryList` | POST | - | 获取分类（编辑用） |
| `DoPromotionCategoryEdit` | POST | `PromotionCategoryEdit, DiscountCategoryEdit` | 保存分类 |
| `PromotionCategoryDelete` | POST | `PromotionCategoryEdit, DiscountCategoryEdit` | 删除分类 |
| `MallPromList` | GET | `DiscountList, PromotionList` | 优惠列表视图 |
| `PromotionEdit` | GET | `DiscountEdit` | 显示优惠编辑表单 |
| `DoMallPromEdit` | POST | `DiscountEdit` | 保存优惠 |

### ActivityCycleController - 循环场次

| 端点 | 方法 | 说明 |
|------|------|------|
| `AddCycleSession` | POST | 添加循环场次 |
| `DelCycleSession` | POST | 删除场次 |
| `EditSingleCycleSession` | POST | 编辑场次名额 |
| `EditCycleSessionName` | POST | 编辑场次名称 |

### PpreferentialConfigController - 折扣配置

| 端点 | 方法 | 说明 |
|------|------|------|
| `Index` | GET | 折扣配置首页 |
| `IndexView` | GET | 加载折扣设置 |
| `GetCouponConfig` | POST | 获取优惠券配置 |
| `EditCouponRightsSet` | POST | 保存优惠券权益设置 |
| `SetDiscountSet` | POST | 切换折扣规则状态 |

---

## 数据访问

### MongoDB 集合

| 集合 | 实体 | 主要操作 |
|------|------|----------|
| `Promotion` | 活动/优惠 | CRUD、复杂筛选列表 |
| `PromotionSession` | 场次 | CRUD、库存管理 |
| `PromotionCategory` | 分类 | CRUD、层级管理 |
| `PromotionOrder` | 订单 | 状态更新、列表查询 |
| `PromotionSign` | 报名 | 状态管理、统计查询 |
| `ActivityCycleSession` | 循环场次模板 | CRUD、库存分配 |
| `ActivityInfo` | 活动标签 | 按 ActID 更新 |
| `CouponRightsSet` | 优惠券权益配置 | 按 MallID 查询 |
| `AutoIncremented` | ID 生成器 | FindOneAndUpdate |

---

## 外部服务依赖

| 服务 | 用途 |
|------|------|
| `Mc.Coupon.API.Client.V1` | 优惠券系统（创建规则、发券、库存管理） |
| `Mc.ClientUser.Service.Client` | 用户服务 |
| `Mc.MessageCenter2.Client.Std` | 消息中心（通知推送） |
| `Mc.MemberPro.Service.Client` | 付费会员服务 |
| `Mc.Park.DiscountService.Client` | 折扣服务（资格判断） |
| `Mc.Park.DiscountCore.Client` | 折扣配置管理 |
| `Mallcoo.PMS.Client` | 商品管理服务 |
| `PromotionMQ.Client` | RabbitMQ 消息队列（异步处理） |
| `MPUserIdentity.AuthService.Client` | 认证服务 |

---

## 配置项

从 `ServiceConfig.cs` 和 `WebConfig.cs`:

| 配置键 | 说明 |
|--------|------|
| `Promotion_Host` | Redis 连接字符串 |
| `Redis_Promotion_DB` | Redis 数据库编号 |
| `SiteDomain_CMSAuthService` | 认证服务 URL |
| `SiteDomain_CardVoucherService_v2` | 优惠券 API URL |
| `SiteDomain_ClientUserService` | 用户服务 URL |
| `Service_MessageCenter2` | 消息中心 URL |
| `Service_VIP` | VIP 服务 URL |
| `RabbitMq_Connection_String` | RabbitMQ 连接 |
| `ParkDiscount_Service` | 折扣服务 URL |
| `PMS_Service` | PMS 服务 URL |
| `Park_Discount` | Discount Core URL |
| `Site_Commpage` | 通用页面 URL |
| `SiteDomain_MP` | MP 前端 URL |

---

## 架构总结

```
┌─────────────────────────────────────────────────────────┐
│                    WebSite (Controllers)                │
│         ActivityController / PromotionController        │
│                    Filters / Utilities                  │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                     Business Layer                      │
│    ActivityCycleBusiness / CouponBusiness / etc.        │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                    Repository Layer                     │
│        PromotionRepo / PromotionSessionRepo / etc.      │
└─────────────────────────────────────────────────────────┘
                           │
              ┌────────────┴────────────┐
              ▼                         ▼
┌─────────────────────┐     ┌─────────────────────────────┐
│       MongoDB       │     │       Redis Cache           │
│   (持久化存储)       │     │   (场次库存缓存)             │
└─────────────────────┘     └─────────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────────────────────┐
│                  External Services                      │
│  Coupon API / User Service / Message Center / Discount  │
└─────────────────────────────────────────────────────────┘
```

---

## 主要功能模块

| 模块 | 功能描述 |
|------|----------|
| 活动管理 | 活动全生命周期管理（创建、编辑、场次、报名、订单、退款） |
| 场次管理 | 支持单场次、多日期场次、循环场次三种类型 |
| 优惠券集成 | 对接外部优惠券系统，支持发放与库存管理 |
| 折扣配置 | 资格型优惠的折扣规则配置 |
| 分类管理 | 活动与优惠的分类，支持三级层级结构 |
| 库存缓存 | 基于 Redis 的高并发场次库存管理 |
| 权限控制 | 细粒度权限枚举，覆盖所有功能点 |
| 数据导出 | 订单、报名、活动的 Excel 导出 |
