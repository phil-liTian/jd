# Mallcoo.Gift - netcoresource 项目说明

## 项目概述

`netcoresource` 是基于 .NET Core 构建的礼品兑换系统后端，属于 Mallcoo（猫酷）平台的礼品服务模块。整体采用分层架构，涵盖数据访问层、业务逻辑层、服务层、客户端层和 API 入口层，并集成了 MongoDB、Redis、RabbitMQ、支付中心、消息中心等基础设施。

数据库：MongoDB（集合名：SP_Gift）
缓存：Redis
消息队列：RabbitMQ
日志：NLog + Tracing（Kafka）

---

## 解决方案文件

| 解决方案文件 | 描述 |
|---|---|
| `Mc.Gift.ClientApp.sln` | 礼品兑换客户端应用（前端 API + 网站） |
| `Mc.Gift.ClientApp.Api.sln` | 礼品兑换客户端应用 API 解决方案 |
| `Mc.Gift.MP.sln` | 礼品管理后台（MP 管理平台） |
| `Mc.Gift.MP.Api.sln` | 礼品管理后台 API 解决方案 |
| `Mc.Gift.Service.sln` | 礼品服务（内部定时任务/Job 服务） |

---

## 项目目录结构

```
netcoresource/
├── Mc.Gift.Api/                        # 礼品服务 API（内部服务 + 定时任务）
├── Mc.Gift.Client/                     # 礼品服务 HTTP 客户端（供其他服务调用）
├── Mc.Gift.ClientApp/                  # 礼品兑换客户端应用
│   ├── Mc.Gift.ClientApp.API.HostWeb/  #   客户端 API 宿主
│   ├── Mc.Gift.ClientApp.Service/      #   客户端业务服务层
│   └── Mc.Gift.ClientApp.WebSite/      #   礼品兑换前端 MVC 网站
├── Mc.Gift.DataAccess/                 # 数据访问层
│   ├── Mc.Gift.BaseRepository/         #   基础仓储（MongoDB 连接配置）
│   ├── Mc.Gift.Repository/             #   礼品数据仓储
│   └── Mc.Redeem.Repository/           #   兑换码数据仓储
├── Mc.Gift.Entity/                     # 数据实体层
│   ├── Mc.Gift.Entity/                 #   礼品相关实体
│   ├── Mc.Gift.Enum/                   #   礼品相关枚举
│   ├── Mc.Redeem.Entity/               #   兑换码相关实体
│   └── Mc.Redeem.Enum/                 #   兑换码相关枚举
├── Mc.Gift.MP/                         # 礼品管理后台（MP 管理平台）
│   ├── Mc.Gift.MP.API.HostWeb/         #   MP 管理后台 API 宿主
│   ├── Mc.Gift.MP.Business/            #   MP 管理后台业务逻辑层
│   ├── Mc.Gift.MP.Service/             #   MP 管理后台服务层
│   └── Mc.Gift.MP.WebSite/             #   MP 管理后台 MVC 网站
└── Mc.Gift.Shared/                     # 共享契约模型层
    ├── Mc.Gift.ClientApp.ContractModel/ #   客户端 API 契约模型
    ├── Mc.Gift.MP.Api.ContractModel/    #   MP API 契约模型
    └── Mc.Redeem.ClientApp.ContractModel/ # 兑换码客户端契约模型
```

---

## 各模块详细说明

### 1. Mc.Gift.Api — 礼品服务 API（内部服务）

**路径：** `Mc.Gift.Api/Mc.Gift.Service.API/`
**系统标识：** `Gift_ClientApp_Gift`（礼品兑换Gift）
**定位：** 内部服务 API，同时承载多个定时任务（Quartz Job）。

**Controller：**
- `GiftManagerController`：礼品分类、礼品列表、兑换相关接口
- `OrderController`：订单相关接口
- `TimerController`：定时任务触发接口

**定时任务（Job）：**
| Job 名称 | 功能描述 |
|---|---|
| `GiftOrderExpiredJob` | 处理礼品订单过期（超时未支付/超时未兑换）|
| `ExchangeTimeoutJob` | 处理兑换超时逻辑 |
| `LimitStockCountJob` | 限购库存数量统计 |
| `ReissuedCouponJob` | 优惠券补发任务 |
| `ReminderStockJob` | 库存到货提醒通知 |
| `ReturnStockJob` | 退款退库存任务 |

---

### 2. Mc.Gift.Client — 礼品服务 HTTP 客户端

**路径：** `Mc.Gift.Client/`
**定位：** 供其他服务（或内部模块）通过 HTTP 调用礼品服务的客户端封装。
- `APIClient.cs`：同步客户端
- `APIClientAsync.cs`：异步客户端
- `APIUrl.cs`：接口地址常量定义

---

### 3. Mc.Gift.ClientApp — 礼品兑换客户端应用

#### 3.1 Mc.Gift.ClientApp.API.HostWeb — 客户端 API 宿主

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.API.HostWeb/`
**系统标识：** `Gift_ClientApp_API`（礼品兑换客户端应用API）
**定位：** 面向 C 端用户的礼品兑换 API，处理用户登录态、礼品查看、下单兑换等请求。

**Controller：**
- `GiftManagerController`：礼品分类、礼品列表（支持价格计算定制）、推荐位展示、兑换下单等核心接口
- `GiftController`：礼品查询
- `PreferentialController`：优惠相关接口
- `RedeemCodeController`：兑换码相关接口
- `ShopRelationController`：商铺关联接口

#### 3.2 Mc.Gift.ClientApp.Service — 客户端业务服务层

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.Service/`
**定位：** 客户端应用的核心业务逻辑层，聚合数据仓储，封装兑换、订单、优惠等业务流程。

| 服务类 | 功能描述 |
|---|---|
| `GiftMangerService` | 礼品管理核心服务（最大，308KB），包含礼品展示、兑换下单、订单管理、退款等全流程逻辑 |
| `GiftService` | 礼品基础查询服务 |
| `OrderService` | 订单服务 |
| `PreferentialService` | 优惠/折扣服务 |
| `RedeemCodeService` | 兑换码服务 |
| `ShopRelationService` | 商铺关联服务 |
| `IncrementedService` | 自增序列服务（生成订单号等） |
| `RedisServiceClient` | Redis 缓存客户端封装 |

#### 3.3 Mc.Gift.ClientApp.WebSite — 礼品兑换前端 MVC 网站

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.WebSite/`
**定位：** C 端用户访问的礼品兑换 H5 页面（ASP.NET MVC）。

**页面（Views）：**
- `Detail.cshtml` / `Detail_V2.cshtml`：礼品详情页
- `Exchange.cshtml`：礼品兑换页
- `Confirm.cshtml`：兑换确认页
- `KbDetail.cshtml` / `KbExchange.cshtml`：口碑礼品详情/兑换页

---

### 4. Mc.Gift.DataAccess — 数据访问层

#### 4.1 Mc.Gift.BaseRepository — 基础仓储

**路径：** `Mc.Gift.DataAccess/Mc.Gift.BaseRepository/`
- `DBConfigHelp.cs`：MongoDB 连接字符串配置
- `GiftDataAccess.cs`：数据访问基类
- `GiftBaseRepository_Mongo.cs`：礼品 MongoDB 基础仓储
- `RedeemBaseRepository_Mongo.cs`：兑换码 MongoDB 基础仓储

#### 4.2 Mc.Gift.Repository — 礼品数据仓储

**路径：** `Mc.Gift.DataAccess/Mc.Gift.Repository/`

主要仓储类：

| 仓储类 | 对应集合/功能 |
|---|---|
| `GiftInfoRepo` | 礼品信息 |
| `GiftCategoryRepo` | 礼品分类 |
| `GiftOrderRepo` | 礼品订单 |
| `GiftOrderLogRepo` | 订单日志 |
| `GiftOrderItemRepo` | 订单子项 |
| `GiftRefundOrderRepo` | 退款订单 |
| `GiftRefundOrderLogRepo` | 退款日志 |
| `GiftExchangeRecordRepo` | 兑换记录 |
| `GiftExchangeRecordLogRepo` | 兑换记录日志 |
| `ExchangeStatisticsRepo` | 兑换统计 |
| `ExchangeStatisticsByDayRepo` | 按天兑换统计 |
| `ExchangeTimeoutLogRepo` | 兑换超时日志 |
| `MallGiftConfigRepo` | 商场礼品配置 |
| `FocusPhotoRepo` | 推荐位图片 |
| `CouponPreferentialRepo` | 优惠券优惠配置 |
| `GiftStockNoticeRepo` | 库存到货提醒 |
| `ShopGiftRelationRepo` | 商铺礼品关联 |
| `AutoIncrementedRepo` | 自增序列 |

#### 4.3 Mc.Redeem.Repository — 兑换码数据仓储

| 仓储类 | 功能 |
|---|---|
| `RedeemCodeRepo` | 兑换码 |
| `RedeemCodeConfigRepo` | 兑换码配置 |
| `RedeemRecordRepo` | 兑换记录 |
| `VoucherCodeRepo` | 券码 |

---

### 5. Mc.Gift.Entity — 实体与枚举层

#### 5.1 Mc.Gift.Entity — 数据实体

主要实体：`GiftInfo`（礼品）、`GiftOrder`（订单）、`GiftOrderItem`（订单子项）、`GiftRefundOrder`（退款订单）、`GiftExchangeRecord`（兑换记录）、`GiftCategory`（分类）、`MallGiftConfig`（商场配置）、`FocusPhoto`（推荐位）、`CouponPreferential`（优惠配置）等。

#### 5.2 Mc.Gift.Enum — 业务枚举

主要枚举：`ExchangeStatus`（兑换状态）、`OrderStatus`（订单状态）、`RefundOrderStatus`（退款状态）、`GiftPayType`（支付类型）、`ExpressType`（配送类型）、`RecordStatus`（记录状态）等。

#### 5.3 Mc.Redeem.Entity / Mc.Redeem.Enum — 兑换码实体与枚举

`RedeemCode`（兑换码）、`RedeemConfig`（兑换配置）、`RedeemRecord`（兑换记录）、`VoucherCode`（券码）。

---

### 6. Mc.Gift.MP — 礼品管理后台（管理平台）

#### 6.1 Mc.Gift.MP.API.HostWeb — 管理后台 API 宿主

**路径：** `Mc.Gift.MP/Mc.Gift.MP.API.HostWeb/`
**系统标识：** `gift-mp-api-mallcoo-cn`（Gift Mp）
**定位：** 商场运营人员使用的礼品管理后台 API，提供礼品的增删改查、订单管理、退款审核、兑换记录查询等完整管理功能。

**Controller 列表（Gift 模块）：**
- `GiftController`：礼品列表、库存、权重管理
- `GiftConfigController`：礼品配置
- `GiftCategoryController`：礼品分类管理
- `GiftOrderController`：订单管理
- `RefundOrderController`：退款订单管理
- `GiftExchangeController`：兑换管理
- `PreferentialController`：优惠管理
- `ExpressCompanyController`：快递公司管理
- `AIGCController`：AI 生成内容（AIGC 文案生成）

**Controller 列表（Redeem 模块）：**
- `RedeemCodeController`：兑换码管理
- `RedeemRecordController`：兑换记录管理

**权限控制：**
- `CheckLoginAttribute`：登录验证
- `CheckMallIDAttribute`：商场 ID 验证
- `CheckPermissionAttribute`：权限校验

#### 6.2 Mc.Gift.MP.Business — 业务逻辑层

| 业务类 | 功能描述 |
|---|---|
| `GiftInfoBusiness` | 礼品信息业务逻辑 |
| `GiftOrderBussiness` | 订单业务逻辑 |
| `RefundOrderBusiness` | 退款业务逻辑（最大，39KB） |
| `GiftCategoryBusiness` | 分类业务逻辑 |
| `PreferentialBusiness` | 优惠业务逻辑 |
| `FocusPhotoBusiness` | 推荐位业务逻辑 |
| `MallGiftConfigBusiness` | 商场礼品配置业务 |
| `SyncGiftBusiness` | 礼品数据同步业务 |
| `AIGCLogBusiness` | AIGC 日志业务 |

#### 6.3 Mc.Gift.MP.Service — 服务层

**路径：** `Mc.Gift.MP/Mc.Gift.MP.Service/`

| 服务类 | 功能描述 |
|---|---|
| `GiftService` | 礼品核心服务（最大，105KB） |
| `GiftOrderService` | 订单服务（27KB） |
| `RefundOrderService` | 退款服务（47KB） |
| `GiftExchangeService` | 兑换服务 |
| `GiftConfigService` | 配置服务 |
| `GiftCategoryService` | 分类服务 |
| `PreferentialService` | 优惠服务 |
| `PayService` | 支付服务 |
| `RedeemCodeService` | 兑换码服务（20KB） |
| `RedeemRecordService` | 兑换记录服务 |
| `AIGCService` | AIGC 文案生成服务 |
| `CommonService` | 公共服务 |

#### 6.4 Mc.Gift.MP.WebSite — 管理后台 MVC 网站

**路径：** `Mc.Gift.MP/Mc.Gift.MP.WebSite/`
**定位：** 商场运营人员使用的礼品管理后台页面（ASP.NET MVC）。

主要页面模块：
- **Gift**：礼品列表、礼品编辑（含口碑版）、礼品配置
- **GiftCategory**：礼品分类管理
- **GiftOrder**：订单管理（含口碑版）
- **GiftExchange**：兑换管理
- **GiftExchangeRecord**：兑换记录
- **RefundOrder**：退款订单管理
- **FocusPhoto**：推荐位图片管理
- **Preferential**：优惠/抵扣配置
- **RedeemCode**：兑换码管理
- **RedeemRecord**：兑换记录查询

---

### 7. Mc.Gift.Shared — 共享契约模型层

#### 7.1 Mc.Gift.ClientApp.ContractModel — 客户端 API 契约模型

供客户端 API（`Mc.Gift.ClientApp.API.HostWeb`）使用的请求/响应模型。
核心模型：`GiftInfoModel`（52KB）、`OrderItemResponse`、`RefundOrderModel`、`GiftPayOrderModel` 等。

#### 7.2 Mc.Gift.MP.Api.ContractModel — MP 管理后台 API 契约模型

**命名空间：** `Mc.Gift.MP.ContractModel`
分模块组织：`Gift/Model/`、`Gift/Request/`、`Redeem/Model/`、`Redeem/Request/`、`AIGC/`、`Base/`、`PayCenter/`。

#### 7.3 Mc.Redeem.ClientApp.ContractModel — 兑换码客户端契约模型

`RedeemConfigModel`、`RedeemModel`、`RedeemRecordModel` 等。

---

## 外部依赖服务

| 服务名称 | 配置 Key | 用途 |
|---|---|---|
| 用户中心 | `UserCenterService` | 用户信息查询 |
| 券码服务 | `CardVoucherService` / `CardVoucherService2` | 优惠券发放/核销 |
| 支付中心 | `PayCenterUrl` | 支付/退款处理 |
| 消息中心 | `MessageCenterService` / `MessageCenterV2Service` | 模板消息推送 |
| 折扣服务 | `Discount_Service` / `Park_Discount_Service` | 折扣/权益处理 |
| 会员卡服务 | `VIPCardService` | 会员积分/权益 |
| 第三方商场卡 | `3rdMallCard` | 第三方商场积分卡 |
| 口碑服务 | `MPKouBeiService` | 口碑平台礼品 |
| Mall 服务 | `Mall_service` / `Mall2_service` | 商场基础信息 |
| 公共服务 | `common_service` | 公共基础接口 |
| AIGC 服务 | `AIGC_ServiceUrl` | AI 文案生成 |
| 上传服务 | `UploadBasePath` | 图片上传 |
| 内部配置 | `InnerConfig` | 动态配置中心 |

---

## 技术栈

- **框架：** .NET Core（ASP.NET Core）
- **数据库：** MongoDB（`SP_Gift` 数据库）
- **缓存：** Redis
- **消息队列：** RabbitMQ
- **序列化：** Newtonsoft.Json
- **日志：** NLog + Kafka Tracing
- **HTTP 客户端：** Raven.Rpc（内部 RPC 框架）
- **对象映射：** EmitMapper
- **基础框架：** Mallcoo.AspNetCore（猫酷内部基础框架）