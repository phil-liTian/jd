# Mc.Promotion.Service.HostCore 模块文档

## 概述

**模块路径:** `source-net6/Mc.Promotion.Service.HostCore`

**模块类型:** ASP.NET Core 6.0 Web API 服务

**核心功能:** 猫酷购物广场活动优惠管理系统的主 API 服务，提供活动、优惠、订单、支付回调等 RESTful 接口。

---

## 模块结构

```
Mc.Promotion.Service.HostCore/
├── Program.cs                    # 应用入口与配置
├── Controllers/                  # API 控制器
│   ├── BaseController.cs         # 基础控制器
│   ├── ActivityController.cs     # 活动管理
│   ├── OrderController.cs        # 订单/支付回调
│   ├── PromotionController.cs    # 优惠管理
│   ├── PromotionCategoryController.cs  # 分类管理
│   ├── MarketController.cs       # 市场活动列表
│   ├── CustomizedController.cs   # 定制化接口
│   └── TestController.cs         # 健康检查
└── Core/
    ├── WebConfig.cs              # 静态配置管理
    └── ServiceConfig.cs          # 外部服务初始化
```

---

## 启动配置 (Program.cs)

### 中间件管道

1. Mallcoo MVC 托管配置
2. Controllers with Newtonsoft.Json 序列化
3. CORS 策略 (AllowAnyOrigin, AllowAnyMethod, AllowAnyHeader)
4. Swagger/OpenAPI 文档
5. 依赖注入设置
6. 静态文件、HTTPS 重定向、授权

### JSON 序列化配置

- **DateFormatString:** `"yyyy/MM/dd HH:mm:ss"`
- **ContractResolver:** `DefaultContractResolver` (保留属性大小写)
- **支持类型:** `text/plain`, `text/html`, `application/json`

### 路由模式

- **默认路由:** `{controller}/{action}/{id?}`
- **特性路由:** `[Route("[controller]/[action]")]`

---

## 外部服务依赖

| 服务客户端 | 配置键 | 超时 | 用途 |
|-----------|--------|------|------|
| `ClientUser.Service.Client.APIClient` | `Service_User` | 5000ms | 用户中心服务 |
| `Coupon.API.Client.V1.CouponAPIClient` | `Service_Coupon_v2` | 3000ms | 优惠券系统 2.0 |
| `Mc.Discount.Service.Client.ServiceClient` | `ParkDiscount_Service` | 4000ms | 折扣服务 |
| `Mc.Park.DiscountCore.Client.ServiceClient` | `Park_Discount` | 4000ms | 折扣资格服务 |
| `Mc.InvoiceCenter.Client.APIClient` | `InvoiceCenter_API` | 5000ms | 发票中心 |
| `Mc.MemberPro.Service.Client.APIClient` | `Service_VIP` | 5000ms | 付费会员中心 |
| `Mc.PayCenter.Client.PayService` | `Service_Pay` | 5000ms | 支付中心 |
| `Mc.PromotionMQ.Client.RabbitMQClient` | `RabbitMq_Connection_String` | - | 消息队列 |

---

## API 端点

### ActivityController - 活动管理

**路由:** `/Activity/{action}`

| 方法 | HTTP | 路由 | 说明 | 请求模型 | 响应模型 |
|------|------|------|------|----------|----------|
| `GetActivityBatchByIDList` | POST | `/Activity/GetActivityBatchByIDList` | 批量获取活动 | `GetActivityBatchByIDRequest` | `ActivityBatchResponse` |
| `GetOrderByOrderNo` | POST | `/Activity/GetOrderByOrderNo` | 根据订单号获取订单 | `GetOrderByOrderNoRequest` | `GetOrderByOrderNoResponse` |
| `ActivityNotice` | POST | `/Activity/ActivityNotice` | 活动提醒触发 | - | `ResponseModel` |
| `ActivityBilling` | POST | `/Activity/ActivityBilling` | 活动计费状态 | - | `ResponseModel` |
| `GetInformationList` | POST | `/Activity/GetInformationList` | 查询活动/优惠数据 | `InformationRequest` | `InformationResponse` |
| `GetOrderDetail` | POST | `/Activity/GetOrderDetail` | 获取订单详情 | `GetOrderDetailRequest` | `GetOrderDetailResponse` |
| `RefundOrder` | POST | `/Activity/RefundOrder` | 申请退款 | `RefundOrderRequest` | `RefundOrderResponose` |
| `ResetCycleSession` | POST | `/Activity/ResetCycleSession` | 重置循环场次（23:50执行） | - | `ResponseModel` |
| `ExecuteRedis` | POST | `/Activity/ExecuteRedis` | 预热场次 Redis 缓存 | - | `ExecuteRedisResponse` |

### OrderController - 订单/支付回调

**路由:** `/Order/{action}`

| 方法 | HTTP | 路由 | 说明 | 请求模型 | 响应模型 |
|------|------|------|------|----------|----------|
| `PayCallback` | POST | `/Order/PayCallback` | 支付完成回调 | `AppPayNotify` | `ResponseModel<CodeEnum>` |
| `RefundCallback` | POST | `/Order/RefundCallback` | 退款完成回调 | `AppRefundNotify` | `ResponseModel` |

### PromotionController - 优惠管理

**路由:** `/Promotion/{action}`

| 方法 | HTTP | 路由 | 说明 | 请求模型 | 响应模型 |
|------|------|------|------|----------|----------|
| `GetList` | POST | `/Promotion/GetList` | 获取优惠列表 | `PromotionListRequest` | `PromotionListResponse` |
| `GetListWithTotal` | POST | `/Promotion/GetListWithTotal` | 获取优惠列表（含总数） | `PromotionListWithTotalRequest` | `PromotionListWithTotalResponse` |
| `Get` | POST | `/Promotion/Get` | 获取优惠详情 | `PromotionRequest` | `PromotionResponse` |
| `GetActList` | POST | `/Promotion/GetActList` | 获取团购/优惠/活动列表 | `GetActListRequest` | `ActListResponse` |
| `GetPromotionBatchByIDList` | POST | `/Promotion/GetPromotionBatchByIDList` | 批量获取优惠 | `GetPromotionBatchByIDRequest` | `PromotionBatchResponse` |
| `PromotionSendCoupon` | POST | `/Promotion/PromotionSendCoupon` | 异步发券（HangFire） | - | `ResponseModel` |
| `ResetSendCouponTask` | POST | `/Promotion/ResetSendCouponTask` | 重置发券任务 | - | `ResponseModel` |
| `HangFireCallSendCoupon` | POST | `/Promotion/HangFireCallSendCoupon` | HangFire 发券回调 | `JobRequestInt64` | `JobResponse` |
| `DiscountReset` | POST | `/Promotion/DiscountReset` | 回滚折扣核数据 | - | `JobResponse` |
| `GetBatchByIDList` | POST | `/Promotion/GetBatchByIDList` | 批量获取活动/优惠 | `GetBatchByIDListRequest` | `PromotionBatchDZResponse` |

### PromotionCategoryController - 分类管理

**路由:** `/PromotionCategory/{action}`

| 方法 | HTTP | 路由 | 说明 | 请求模型 | 响应模型 |
|------|------|------|------|----------|----------|
| `GetList` | POST | `/PromotionCategory/GetList` | 获取优惠分类列表 | `PromotionCategoryListRequest` | `PromotionCategoryListResponse` |

### MarketController - 市场活动

**路由:** `/Market/{action}`

| 方法 | HTTP | 路由 | 说明 | 请求模型 | 响应模型 |
|------|------|------|------|----------|----------|
| `GetMarketList` | POST | `/Market/GetMarketList` | 获取有效活动/优惠列表 | `GetMarketRequest` | `MarketResponse` |
| `GetIsHasMarket` | POST | `/Market/GetIsHasMarket` | 检查是否存在有效活动/优惠 | `GetIsHasMarketRequest` | `HasMarketResponse` |
| `GetConsumeCardList` | POST | `/Market/GetConsumeCardList` | 获取消费卡列表 | `GetMarketRequest` | `GetConsumeCardListResponse` |
| `GetRecommendList` | POST | `/Market/GetRecommendList` | 获取推荐列表 | `GetRecommendRequest` | `GetRecommendPageListResponse` |
| `GetMarketListByIdList` | POST | `/Market/GetMarketListByIdList` | 按类型和ID列表获取 | `GetMarketListByIdListRequest` | `GetMarketListByIdListResponse` |
| `GetSignList` | POST | `/Market/GetSignList` | 获取用户报名记录列表 | `GetSignListRequest` | `GetSignListResponse` |

### CustomizedController - 定制化接口

**路由:** `/Customized/{action}`

| 方法 | HTTP | 路由 | 说明 | 请求模型 | 响应模型 |
|------|------|------|------|----------|----------|
| `GetChoiceActivityList` | POST | `/Customized/GetChoiceActivityList` | 获取下拉选择活动列表 | `GetDropDownActivityListRequest` | `GetDropDownActivityListResponse` |
| `GetActByID` | POST | `/Customized/GetActByID` | 获取活动详情（定制） | `GetHYActivityByIDRequest` | `GetHYActivityByIDResponse` |

---

## 业务服务层

### ActivityService

**职责:**
- 活动批量查询（按 ID 列表或分组 ID）
- 订单详情获取
- 订单退款处理（含优惠券冻结、退款任务创建）
- 活动/优惠信息查询
- 场次 Redis 缓存预热

**注入仓储:**
- `ActivityRepo` - 活动数据访问
- `MallRepo` - 广场数据访问
- `PromotionOrderRepo` - 订单数据访问
- `PromotionSessionRepo` - 场次数据访问
- `PromotionSignRepo` - 报名记录访问
- `ActivityRefundTaskRepo` - 退款任务访问
- `PromotionSessionRedisRepo` - 场次 Redis 缓存

### PromotionService

**职责:**
- 优惠列表和详情查询
- 优惠分类管理
- 批量优惠查询
- 通过 HangFire 异步发券
- 发券任务重置
- 折扣核数据回滚

### ActivityOrderService

**职责:**
- 支付回调处理
- 退款回调处理
- 支付成功后发券
- 积分/金额退款处理
- 折扣核回滚

### MarketService

**职责:**
- 市场/优惠列表查询（带范围过滤）
- 检查是否存在有效活动/优惠
- 消费卡列表获取
- 推荐列表查询
- 用户报名记录列表

---

## 错误码定义

| Code | 名称 | 说明 |
|------|------|------|
| -1 | Error | 未知异常 |
| 0 | Fail | 失败 |
| 1 | Success | 成功 |
| 2 | ParamsError | 参数错误 |
| 3 | RepeatSubmit | 重复提交 |
| 4 | MessageIsNotFull | 信息不完整 |
| 5 | ConfigIsError | 配置错误 |
| 6 | DataIsNull | 无数据 |
| 7 | TimeOut | 接口超时 |
| 501 | PromtionAndActivityNotExist | 优惠/活动不存在 |
| 502 | ActivityConsumed | 活动票已核销 |
| 503 | ActivityConsumeFail | 核销失败 |
| 504 | ActivityNotsign | 用户未报名 |
| 505 | ActivityIsSign | 已报名 |
| 506 | ActivityNotSignTime | 不在报名时间 |
| 507 | ActivityCardLevel | 卡级不符 |
| 508 | ActivitySignOut | 报名名额已满 |

---

## 数据存储

### MongoDB

- **数据库:** SP_Mall
- **集合:** Promotions, Orders, Sessions, Signs, Categories 等

### Redis

- **用途:** 场次库存缓存、用户配额缓存
- **键模式:**
  - `HD_{PromotionID}_{SessionID}` - 场次库存
  - `HD_User_{PromotionID}_{SessionID}_{UserID}` - 用户场次配额
  - `YH_Entrance_Day_{MallID}_{PromotionID}` - 每日入场限制
  - `YH_DayLimit_{MallID}_{PromotionID}_{CardVoucherID}` - 每日限制
  - `YH_UserDay_{MallID}_{PromotionID}_{CardVoucherID}_{UserID}` - 用户每日限制

---

## 消息队列 (RabbitMQ)

### 发布者

1. **ActivitySignMQ** - 活动报名事件
   - 报名成功后发布
   - 包含: MallID, PromotionID, OrderID, SignTime 等

2. **ActivitySignRefundMQ** - 活动退款事件
   - 退款成功后发布

---

## 核心业务流程

### 活动报名流程

```
用户报名 → 创建订单 → 支付 → 支付回调 → 发放优惠券 → 活动提醒调度
```

### 退款流程

```
用户申请退款 → 优惠券冻结 → 创建退款任务 → 退款处理 → 积分/金额返还 → 库存恢复
```

### 优惠发券流程

```
用户领取 → 创建订单 → 任务入队 → HangFire 回调 → 发放优惠券 → 更新限制
```

---

## 依赖注入

服务自动注册模式:

```csharp
// 仓储 - 以 "Repo" 结尾的类自动注册为单例
// 服务 - 以 "Service" 结尾的类自动注册为单例
services.AddSingleton(item.Value, item.Key);
```

**生命周期:** 所有服务注册为 **Singleton**
