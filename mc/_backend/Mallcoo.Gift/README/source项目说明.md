# Mallcoo.Gift - source 项目说明

> **已废弃，现在统一使用 netcoresource 版本。**

## 项目概述

`source` 是基于 **.NET Framework 4.6.1**（传统 ASP.NET）构建的礼品兑换系统后端，是 `netcoresource` 的**前身/旧版本**。两者在业务功能上高度一致，主要区别在于：
- `source` 使用 .NET Framework + IIS 部署（WebAPI / MVC + Windows Service）
- `netcoresource` 是对应的 .NET Core 重构版本

数据库：MongoDB（集合名：SP_Mall / SP_Gift）
缓存：Redis
消息队列：RabbitMQ
日志：log4net + Kafka Tracing（Raven.Rpc.HttpProtocol.Tracing）

---

## 解决方案文件

| 解决方案文件 | 描述 |
|---|---|
| `Mc.Gift.ClientApp.sln` | 礼品兑换客户端应用（前端 API + 网站） |
| `Mc.Gift.MP.sln` | 礼品管理后台（MP 管理平台） |
| `Mc.Gift.Service.sln` | 礼品服务（Windows 服务定时任务） |

---

## 项目目录结构

```
source/
├── Mallcoo.Gift.GiftService/           # 礼品定时任务 Windows 服务
├── Mc.Gift.BaseRepository/             # 基础仓储（MongoDB 连接，供 Shared 层使用）
├── Mc.Gift.ClientApp/                  # 礼品兑换客户端应用
│   ├── Mc.Gift.ClientApp.API.HostConsole/  # 客户端 API 控制台宿主（调试用）
│   ├── Mc.Gift.ClientApp.API.HostCore/     # 客户端 API 宿主（.NET Framework WebAPI）
│   ├── Mc.Gift.ClientApp.API.HostWeb/      # 客户端 API 宿主（IIS 托管）
│   ├── Mc.Gift.ClientApp.API.HostWinS/     # 客户端 API Windows 服务宿主
│   └── Mc.Gift.ClientApp.WebSite/          # 礼品兑换前端 MVC 网站
├── Mc.Gift.Entity/                     # 礼品数据实体
├── Mc.Gift.Enum/                       # 礼品业务枚举
├── Mc.Gift.MP/                         # 礼品管理后台
│   ├── Mc.Gift.MP.Repository/          #   内容相关仓储（文章等）
│   └── Mc.Gift.MP.WebSite/             #   管理后台 MVC 网站
├── Mc.Gift.MP.Business/                # 礼品管理后台业务逻辑层
├── Mc.Gift.MP.Repository/              # 礼品管理后台数据仓储
├── Mc.Gift.Service/                    # 礼品服务（含客户端 HTTP Client）
│   ├── Mc.Gift.Client/                 #   礼品服务 HTTP 客户端
│   ├── Mc.Gift.ClientApp.Repository/   #   客户端内容仓储（文章/分类）
│   ├── Mc.Gift.ClientApp.Service/      #   客户端业务服务层
│   └── Mc.Gift.ClientApp.ServiceTests/ #   服务层单元测试
├── Mc.Gift.Shared/                     # 共享层（契约模型、基础仓储、实体、枚举、Code）
│   ├── Mc.Gift.BaseRepository/         #   共享基础仓储
│   ├── Mc.Gift.ClientApp.Service.ContractModel/ # 客户端 API 契约模型
│   ├── Mc.Gift.Code/                   #   业务 Code 枚举
│   ├── Mc.Gift.Entity/                 #   内容实体（文章）
│   ├── Mc.Gift.Enum/                   #   内容枚举
│   └── Mc.Redeem.ClientApp.Service.ContractModel/ # 兑换码客户端契约模型
├── Mc.Mall.MP.Business/                # 商场管理后台业务逻辑（商场/店铺/会员卡配置）
├── Mc.Redeem.BaseRepository/           # 兑换码基础仓储
├── Mc.Redeem.Entity/                   # 兑换码实体
├── Mc.Redeem.Enum/                     # 兑换码枚举
├── Mc.Redeem.MP.Business/              # 兑换码管理后台业务逻辑层
├── Mc.Redeem.MP.Repository/            # 兑换码管理后台数据仓储
├── Lib/                                # 第三方本地依赖库
└── packages/                           # NuGet 包缓存
```

---

## 各模块详细说明

### 1. Mallcoo.Gift.GiftService — 礼品定时任务 Windows 服务

**路径：** `Mallcoo.Gift.GiftService/`
**类型：** Windows Service（.NET Framework 4.6.1）
**定位：** 以 Windows 服务形式运行的后台定时任务宿主，对应 `netcoresource` 中的 `Mc.Gift.Api`。
**日志：** log4net（按日期滚动写入文件）

**定时任务（Job）：**
| Job 名称 | 功能描述 |
|---|---|
| `GiftOrderExpiredJob` | 处理礼品订单过期（超时未支付/超时未兑换），退还积分/库存 |
| `ExchangeTimeoutJob` | 处理兑换超时，退还积分扣减（可按商场 ID 配置启用） |
| `LimitStockCountJob` | 限购库存数量统计 |
| `ReissuedCouponJob` | 优惠券补发任务（可按商场 ID 配置启用） |
| `ReminderStockJob` | 库存到货提醒通知 |
| `ReturnStockJob` | 退款退库存任务 |
| `CouponTj` | 优惠券统计 |

**配置项说明：**
- `Need_Use_ExchangeTimeoutJob_Mallids`：开启兑换超时退积分的商场 ID（逗号分隔）
- `Need_Use_ReissuedCoupon_Mallids`：开启优惠券补发的商场 ID

---

### 2. Mc.Gift.ClientApp — 礼品兑换客户端应用

#### 2.1 Mc.Gift.ClientApp.API.HostCore — 客户端 API 宿主（轻量版）

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.API.HostCore/`
**类型：** ASP.NET WebAPI（.NET Framework）
**定位：** 面向 C 端用户的礼品兑换轻量 API（不依赖 IIS 外部部署）。

**Controller：**
- `GiftManagerController`：礼品分类、礼品列表、兑换下单等核心接口（15KB）
- `RedeemCodeController`：兑换码相关接口

**Filter（过滤器）：**
- `CheckUserTokenAttribute`：用户 Token 登录验证
- `CustomConfigAttribute`：全局自定义配置（注入 MallID 等上下文）
- `ExceptionProcessAttribute`：全局异常处理
- `TracingLogAttribute`：Tracing 日志记录

**特殊文件：** `badwords.txt`（违禁词过滤词库）

#### 2.2 Mc.Gift.ClientApp.API.HostWeb — 客户端 API 宿主（IIS 托管）

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.API.HostWeb/`
**类型：** ASP.NET WebAPI（IIS 部署）
**定位：** 与 HostCore 功能基本相同，为正式 IIS 托管版本，包含 Swagger 文档支持。

**Controller（相比 HostCore 更完整）：**
- `GiftManagerController`：礼品管理核心接口（26KB，含推荐位、价格计算等）
- `GiftController`：礼品查询
- `PreferentialController`：优惠相关接口
- `RedeemCodeController`：兑换码相关接口
- `ShopRelationController`：商铺关联接口

**附加功能：** `SwaggerConfig.cs`（接口文档生成）

#### 2.3 Mc.Gift.ClientApp.API.HostConsole — 控制台宿主（调试用）

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.API.HostConsole/`
**类型：** Console Application
**定位：** 本地调试用的控制台宿主，在本地直接运行 API，无需 IIS。

#### 2.4 Mc.Gift.ClientApp.API.HostWinS — Windows 服务宿主

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.API.HostWinS/`
**类型：** Windows Service
**定位：** 将客户端 API 以 Windows 服务形式托管，支持服务安装/卸载，提供稳定的后台运行能力。

#### 2.5 Mc.Gift.ClientApp.WebSite — 礼品兑换前端 MVC 网站

**路径：** `Mc.Gift.ClientApp/Mc.Gift.ClientApp.WebSite/`
**类型：** ASP.NET MVC（.NET Framework）
**定位：** C 端用户访问的礼品兑换 H5 页面（SSR 服务端渲染）。

**Gift 模块页面（Views）：**
| 页面 | 功能 |
|---|---|
| `List.cshtml` / `List_V2.cshtml` / `List_V3.cshtml` | 礼品列表（多版本迭代） |
| `Detail.cshtml` / `Detail_V2.cshtml` | 礼品详情 |
| `Exchange.cshtml` | 礼品兑换页 |
| `Confirm.cshtml` | 兑换确认页 |
| `Record.cshtml` / `Record_V2.cshtml` | 兑换记录 |
| `RecordDetail.cshtml` | 兑换记录详情 |
| `Result.cshtml` | 兑换结果页 |
| `KbDetail.cshtml` / `KbExchange.cshtml` | 口碑礼品详情/兑换 |

**RedeemCode 模块页面（Views）：**
- `Index.cshtml`：兑换码输入页
- `Success.cshtml`：兑换码兑换成功页

---

### 3. Mc.Gift.Service — 礼品服务（含客户端服务层）

#### 3.1 Mc.Gift.Client — 礼品服务 HTTP 客户端

**路径：** `Mc.Gift.Service/Mc.Gift.Client/`
**定位：** 供 MP 管理后台等模块通过 HTTP 调用礼品服务的客户端封装。
- `APIClient.cs`：同步客户端
- `APIClientAsync.cs`：异步客户端
- `APIUrl.cs`：接口地址常量定义

#### 3.2 Mc.Gift.ClientApp.Service — 客户端业务服务层

**路径：** `Mc.Gift.Service/Mc.Gift.ClientApp.Service/`
**定位：** 客户端应用的核心业务逻辑层，是整个 source 项目中业务最复杂的模块。

| 服务类 | 功能描述 |
|---|---|
| `GiftMangerService` | 礼品管理核心服务（最大，290KB），包含礼品展示、兑换下单、订单管理、退款等全流程逻辑 |
| `GiftService` | 礼品基础查询服务 |
| `PreferentialService` | 优惠/折扣服务（24.6KB） |
| `RedeemCodeService` | 兑换码服务（14.2KB） |
| `ShopRelationService` | 商铺关联服务 |
| `IncrementedService` | 自增序列服务（生成订单号等） |
| `RedisServiceClient` | Redis 缓存客户端封装 |

#### 3.3 Mc.Gift.ClientApp.ServiceTests — 服务层单元测试

**路径：** `Mc.Gift.Service/Mc.Gift.ClientApp.ServiceTests/`
- `GiftMangerServiceTests.cs`：针对 `GiftMangerService` 的单元测试

#### 3.4 Mc.Gift.ClientApp.Repository — 内容仓储（文章相关）

**路径：** `Mc.Gift.Service/Mc.Gift.ClientApp.Repository/`
- `ArticleRepo.cs`：文章仓储
- `CategoryRepo.cs`：分类仓储
- `CommentRepo.cs`：评论仓储

---

### 4. Mc.Gift.Entity / Mc.Gift.Enum — 礼品实体与枚举

**路径（根目录）：** `source/Mc.Gift.Entity/`、`source/Mc.Gift.Enum/`
**定位：** 礼品业务核心实体和枚举，直接被仓储层和业务层引用。

**主要实体（Mc.Gift.Entity）：**
`GiftInfo`（礼品）、`GiftOrder`（订单）、`GiftOrderItem`（订单子项）、`GiftRefundOrder`（退款订单）、`GiftExchangeRecord`（兑换记录）、`GiftCategory`（分类）、`MallGiftConfig`（商场配置）、`FocusPhoto`（推荐位）、`CouponPreferential`（优惠配置）、`AIGCLog`（AIGC 日志）等。

**主要枚举（Mc.Gift.Enum）：**
`ExchangeStatus`（兑换状态）、`OrderStatus`（订单状态）、`RefundOrderStatus`（退款状态）、`GiftPayType`（支付类型）、`ExpressType`（配送类型）、`RecordStatus`（记录状态）等（26 个枚举文件）。

---

### 5. Mc.Gift.MP — 礼品管理后台

#### 5.1 Mc.Gift.MP.WebSite — 管理后台 MVC 网站

**路径：** `Mc.Gift.MP/Mc.Gift.MP.WebSite/`
**类型：** ASP.NET MVC（.NET Framework，IIS 部署）
**定位：** 商场运营人员使用的礼品管理后台页面（SSR 服务端渲染），功能与 `netcoresource` 中的 `Mc.Gift.MP.WebSite` 对应。

**Gift 模块 Controller 与 Views：**
- `GiftController`（133KB）：礼品列表、礼品编辑（含口碑版）、礼品配置，是最大的 Controller
- `GiftCategoryController`：礼品分类管理
- `GiftOrderController`（37.6KB）：订单管理（含口碑版）
- `RefundOrderController`：退款订单管理
- `GiftExchangeController`：兑换管理
- `GiftExchangeRecordController`：兑换记录管理
- `PreferentialController`：优惠/抵扣配置
- `FocusPhotoController`：推荐位图片管理
- `GiftPopController`：礼品弹窗管理
- `AIGCController`：AI 文案生成（AIGC）

**Redeem 模块 Controller：**
- `RedeemCodeController`（15.4KB）：兑换码管理
- `RedeemRecordController`：兑换记录管理

**前端资源（Assets）：**
- CSS：基于 Metronic 主题框架（`style-metronic.css`、`style-mp.css` 等）
- FancyBox：图片灯箱插件
- 各功能模块 JS 脚本（`Edit.js`、`List.js` 等）

#### 5.2 Mc.Gift.MP.Repository — 内容相关仓储

**路径：** `Mc.Gift.MP/Mc.Gift.MP.Repository/`
- `ArticleRepo.cs`：文章仓储
- `ArticleCategoryRepo.cs`：文章分类仓储
- `ArticleCommentRepo.cs`：文章评论仓储

---

### 6. Mc.Gift.MP.Business — 礼品管理后台业务逻辑层

**路径：** `source/Mc.Gift.MP.Business/`（根目录独立项目）
**定位：** 管理后台的核心业务逻辑层，被 MP WebSite 直接引用。

| 业务类 | 功能描述 |
|---|---|
| `GiftInfoBusiness` | 礼品信息业务逻辑（5.6KB） |
| `GiftOrderBussiness` | 订单业务逻辑（19.6KB） |
| `RefundOrderBusiness` | 退款业务逻辑（最大，41.2KB） |
| `GiftCategoryBusiness` | 分类业务逻辑（3.6KB） |
| `GiftExchangeRecordBussiness` | 兑换记录业务逻辑（5.9KB） |
| `PreferentialBusiness` | 优惠业务逻辑（5.7KB） |
| `FocusPhotoBusiness` | 推荐位业务逻辑 |
| `MallGiftConfigBusiness` | 商场礼品配置业务 |
| `SyncGiftBusiness` | 礼品数据同步业务 |
| `AIGCLogBusiness` | AIGC 日志业务 |
| `GiftInfoOpLogBusiness` | 礼品操作日志业务 |
| `GiftStockNoticeBusiness` | 库存到货提醒业务 |
| `GiftOrderLogBusiness` | 订单日志业务 |
| `GiftExchangeRecordLogBusiness` | 兑换记录日志业务 |

---

### 7. Mc.Gift.MP.Repository — 礼品管理后台数据仓储

**路径：** `source/Mc.Gift.MP.Repository/`（根目录独立项目）
**定位：** 礼品管理后台专用的 MongoDB 数据仓储层，与 `netcoresource` 中的 `Mc.Gift.Repository` 对应。

主要仓储类（25 个）：
`GiftInfoRepo`、`GiftCategoryRepo`、`GiftOrderRepo`、`GiftOrderLogRepo`、`GiftOrderItemRepo`、`GiftRefundOrderRepo`、`GiftRefundOrderLogRepo`、`GiftExchangeRecordRepo`、`GiftExchangeRecordLogRepo`、`ExchangeStatisticsRepo`、`ExchangeTimeoutLogRepo`、`MallGiftConfigRepo`、`FocusPhotoRepo`、`CouponPreferentialRepo`、`GiftStockNoticeRepo`、`ShopGiftRelationRepo`、`AutoIncrementedRepo`、`AIGCLogRepo` 等。

---

### 8. Mc.Mall.MP.Business — 商场管理后台业务逻辑

**路径：** `source/Mc.Mall.MP.Business/`
**定位：** 商场（Mall）相关的管理后台业务逻辑，被 MP WebSite 引用。

| 类 | 功能描述 |
|---|---|
| `MallBusiness` | 商场基础信息业务 |
| `ShopBusiness` | 店铺基础信息业务 |
| `MemberCardConfigBusiness` | 会员卡配置业务 |
| `DataDict/DataDict.cs` | 业务数据字典（状态、枚举值 → 中文映射） |

---

### 9. Mc.Redeem.* — 兑换码相关模块

#### 9.1 Mc.Redeem.Entity / Mc.Redeem.Enum
实体：`RedeemCode`（兑换码）、`RedeemConfig`（兑换配置）、`RedeemRecord`（兑换记录）、`VoucherCode`（券码）

#### 9.2 Mc.Redeem.BaseRepository
兑换码 MongoDB 基础仓储，提供 MongoDB 连接基类。

#### 9.3 Mc.Redeem.MP.Repository
兑换码管理后台数据仓储，包含 `RedeemCodeRepo`、`RedeemCodeConfigRepo`、`RedeemRecordRepo`、`VoucherCodeRepo` 等。

#### 9.4 Mc.Redeem.MP.Business — 兑换码管理后台业务逻辑

| 业务类 | 功能描述 |
|---|---|
| `RedeemCodeBusiness` | 兑换码业务逻辑（4.5KB） |
| `RedeemRecordBusiness` | 兑换记录业务逻辑 |
| `VoucherCodeBusiness` | 券码业务逻辑（3.7KB） |

---

### 10. Mc.Gift.Shared — 共享层

**路径：** `source/Mc.Gift.Shared/`
**定位：** 供多个项目共享的基础设施层。

| 子项目 | 说明 |
|---|---|
| `Mc.Gift.BaseRepository/` | 内容 MongoDB 基础仓储（`ContentBaseRepository_Mongo`、`ExtContentBaseRepository_Mongo`） |
| `Mc.Gift.ClientApp.Service.ContractModel/` | 客户端 API 请求/响应契约模型（核心：`GiftInfoModel` 51KB） |
| `Mc.Gift.Code/` | 业务结果 Code 枚举（`CodeEnum`） |
| `Mc.Gift.Entity/` | 内容实体（文章、分类、评论） |
| `Mc.Gift.Enum/` | 内容枚举（文章状态等） |
| `Mc.Redeem.ClientApp.Service.ContractModel/` | 兑换码客户端契约模型（`RedeemModel`、`RedeemConfigModel`、`RedeemRecordModel`） |

---

## 与 netcoresource 的对比

| 维度 | source（旧版） | netcoresource（新版） |
|---|---|---|
| 运行时 | .NET Framework 4.6.1 | .NET Core / .NET 6+ |
| Web 框架 | ASP.NET WebAPI + MVC | ASP.NET Core |
| 部署方式 | IIS / Windows Service | 跨平台容器化 / 进程托管 |
| 日志 | log4net | NLog |
| 配置 | Web.config / App.config | appsettings.json |
| 定时任务宿主 | Windows Service | ASP.NET Core 进程内（直接调用） |
| 客户端 API 宿主 | HostCore / HostWeb / HostWinS（多种） | 单一 API.HostWeb |
| 前端页面 | 更多版本（List V1/V2/V3、Record V1/V2） | 版本已精简 |

---

## 外部依赖服务

| 服务名称 | 配置 Key | 用途 |
|---|---|---|
| 用户中心 | `UserCenterService` | 用户信息查询 |
| 券码服务 | `CardVoucherService` / `CardVoucherService2` | 优惠券发放/核销 |
| 支付中心 | `PayCenterUrl` | 支付/退款处理 |
| 消息中心 | `MessageCenterService` / `MessageCenterV2Service` | 模板消息推送 |
| 折扣服务 | `Park_Discount` / `ParkDiscountServiceUrl` | 资格/价格优惠核心服务 |
| 会员卡服务 | `VIPCardService` | 付费会员权益 |
| 第三方商场卡 | `3rdMallCard` | 第三方商场积分卡 |
| 口碑服务 | `MPKouBeiService` | 口碑平台礼品 |
| 礼品内部服务 | `GiftService` | MP 后台调用礼品服务 |
| 唯一码服务 | `UniqueCodeService` | 唯一码生成 |
| XML 配置中心 | `InnerConfig` | 动态配置读取 |
| 自定义接口 | `CustomService` | 商场定制接口 |
| API 站点 | `ApiSiteUrl` | 内部 API 域名 |

---

## 技术栈

- **框架：** .NET Framework 4.6.1（ASP.NET WebAPI + ASP.NET MVC）
- **数据库：** MongoDB（`SP_Mall` / `SP_Gift` 数据库）
- **缓存：** Redis（`Cache_ClientUser`、`Cache_Custom`）
- **消息队列：** RabbitMQ
- **序列化：** Newtonsoft.Json
- **日志：** log4net（文件滚动）+ Kafka Tracing
- **HTTP 客户端：** Raven.Rpc（内部 RPC 框架）
- **对象映射：** EmitMapper
- **前端框架（管理后台）：** Metronic（jQuery + Bootstrap）
- **接口文档：** Swagger（`SwaggerConfig.cs`）