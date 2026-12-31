# Mc.Promotion.MPAPI 模块文档

## 概述

**模块路径:** `source-net6/Mc.Promotion.MPAPI`

**模块类型:** ASP.NET Core Web API (小程序 API)

**核心功能:** 为商户端小程序提供后台 API，使商户用户能够创建、管理和监控商场内的营销活动。

---

## 模块结构

```
Mc.Promotion.MPAPI/
├── Mc.Promotion.MPAPI.ContractModel/    # DTO、请求/响应模型
│   ├── MPResponse.cs                     # 基础响应包装
│   ├── Request_Model/                    # 请求 DTO
│   ├── Response_Model/                   # 响应 DTO
│   └── Swagger/                          # Swagger 配置
├── Mc.Promotion.MPAPI.HostCore/          # API 宿主
│   ├── Controllers/                      # API 控制器
│   ├── Core/                             # 配置与工具
│   ├── Filter/                           # Action 过滤器（认证、权限）
│   └── Program.cs                        # 应用入口
├── Mc.Promotion.MPAPI.Repository/        # 数据访问层
│   ├── PromotionRepo.cs                  # 活动 CRUD
│   ├── ActivityCategoryRepo.cs           # 分类操作
│   ├── ActivitySessionRepo.cs            # 场次管理
│   ├── ActivitySignRepo.cs               # 报名记录
│   └── ActivityOrderRepo.cs              # 订单记录
└── Mc.Promotion.MPAPI.Service/           # 业务逻辑层
    ├── ActivityService.cs                # 活动管理
    ├── ActivityCategoryService.cs        # 分类管理
    ├── ActivitySessionService.cs         # 场次管理
    ├── ActivitySignService.cs            # 报名记录
    └── ActivityOrderService.cs           # 订单管理
```

---

## 启动配置

### Program.cs 入口

- **框架:** .NET 6.0
- **JSON 序列化:** Newtonsoft.Json，日期格式 `"yyyy/MM/dd HH:mm:ss"`
- **CORS:** 开放策略，允许任意来源、方法和头
- **Swagger:** 标题为 "MP_Hui"
- **Mallcoo MP 托管:** 启用追踪和最小线程数

### 外部服务配置

| 服务 | 配置键 | 用途 |
|------|--------|------|
| `ServiceDomain_MPAuth` | http://mpauth.service-t.mallcoo.cn/ | 认证服务 |
| `Coupon_Service2` | http://coupon2.service-t.mallcoo.cn/ | 优惠券管理 |
| `User_Service` | http://user.service-t.mallcoo.cn/ | 用户/会员服务 |

### 数据库配置

- **MongoDB:** `MongoDB_MP_SP_Mall` - 主数据存储
- **Redis:** `Promotion_Redis_Host` (DB 12) - 缓存层

---

## 认证与授权

### 认证流程

**基础控制器:**

```csharp
[Route("[controller]")]
[ApiController]
[CheckLogin]    // 验证用户 Token
[Basic]         // 身份上下文基础过滤器
public class BaseController : ControllerBase, IAuthorize
{
    public IdentityContext Identity { get; set; }
}
```

### 过滤器属性

#### 1. CheckLoginAttribute
- 继承自 `Mc.MPUserIdentity.AuthService.Client.Mvc.CheckTokenAttribute`
- 验证用户已认证
- Order: 10

#### 2. CheckPermissionAttribute
- 根据 `PermissionList` 枚举验证用户权限
- 权限不足返回错误码 320，消息 "没有此权限"
- Order: 15

#### 3. BasicAttribute
- 提供身份上下文的基础过滤器
- Order: 11

### 权限类型

| 权限 | 说明 |
|------|------|
| `ActivityMerchantCreation` | 商户活动创建 - 创建商户活动 |
| `MerchantReview` | 商户活动审核 - 审核商户活动 |

### 登录工具方法

- `IsLogin()` - 检查用户是否登录
- `GetLoginUser()` - 获取已登录 CMS 用户
- `IsHasPermission()` - 检查用户权限
- `CheckCurrentUserHasMallPermission()` - 验证广场访问权限
- `IsSupperAdmin()` - 检查是否超级管理员

---

## API 端点

### ActivityController - 活动管理

**路由前缀:** `Activity/[action]`

| 方法 | HTTP | 路由 | 所需权限 | 说明 |
|------|------|------|----------|------|
| `GetCategoryList` | POST | `/Activity/GetCategoryList` | 无 | 查询活动分类列表 |
| `GetCardMemberList` | POST | `/Activity/GetCardMemberList` | 无 | 获取广场会员卡等级 |
| `GetBonusScaler` | POST | `/Activity/GetBonusScaler` | 无 | 获取积分换算比例 |
| `GetActivityList` | POST | `/Activity/GetActivityList` | `ActivityMerchantCreation` | 查询活动列表 |
| `DelActivity` | POST | `/Activity/DelActivity` | `ActivityMerchantCreation` | 删除活动 |
| `GetActInfo` | POST | `/Activity/GetActInfo` | `ActivityMerchantCreation` | 获取活动详情 |
| `GetSessions` | POST | `/Activity/GetSessions` | 无 | 获取活动场次列表 |
| `ActivityRegister` | POST | `/Activity/ActivityRegister` | `ActivityMerchantCreation` | 创建/更新活动 |
| `OnLineActivity` | POST | `/Activity/OnLineActivity` | 无 | 上线活动 |
| `OffLineActivity` | POST | `/Activity/OffLineActivity` | 无 | 下线活动 |
| `GetSignList` | POST | `/Activity/GetSignList` | 无 | 获取报名记录列表 |
| `GetOrderList` | POST | `/Activity/GetOrderList` | 无 | 获取活动订单列表 |

### CustomizedController - 定制化接口

**路由前缀:** `Customized/[action]`

| 方法 | HTTP | 路由 | 说明 |
|------|------|------|------|
| `GetActList` | POST | `/Customized/GetActList` | 获取活动列表（定制查询） |

### TestController - 健康检查

| 方法 | HTTP | 路由 | 说明 |
|------|------|------|------|
| `Invoke` | GET/POST | `/Test/Invoke` | 健康检查端点（返回 "ok"） |

---

## 请求/响应模型

### 基础模型

#### PageBaseRequestModel

```csharp
public class PageBaseRequestModel : RequestModel
{
    public long MallID { get; set; }
    public long ShopID { get; set; }
    public long PageID { get; set; } = 0;      // 游标分页
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
```

#### MPResponse<T>

```csharp
[DataContract]
public class MPResponse<T> : ResponseModel<T, int>
{
    [DataMember(Name = "m")]
    public override int Code { get; set; }     // 默认: 1 (成功)
    
    [DataMember(Name = "d")]
    public override T Data { get; set; }
    
    [DataMember(Name = "e")]
    public override string Message { get; set; }
}
```

### 活动注册请求 (RegisterActivityRequest)

**基本信息:**
- `ActID`, `MallID`, `ShopID`, `Name`, `CategoryID`
- `StartTime`, `EndTime`, `Photo`, `Article`, `Pact`

**显示设置:**
- `ShowStartTime`, `ShowEndTime`, `Rank`
- `IsSupportShare`, `AppletRelay`

**报名设置:**
- `IsNeedSign`, `SignStartTime`, `SignEndTime`
- `SessionType`, `SessionList`

**访问控制:**
- `IsNeedCardType`, `MallCardTypeIDList`
- `IsSignLimit`, `SignLimitCount`

**支付设置:**
- `IsNeedFee`, `PayType`, `TotalAmount`
- `PayAmount`, `DeductionBonus`

**退款设置:**
- `IsSupportRefund`, `RefundDateType`
- `IsAutoExpiredRefund`

**优惠券信息:**
- `CVRID`, `CVRNo`, `CVRName`, `CVTypeID`

**草稿模式:**
- `IsStaging` (保存为草稿)

### SessionModel 场次模型

```csharp
public class SessionModel
{
    public long SessionID { get; set; }
    public string SessionStartDate { get; set; }
    public string SessionEndDate { get; set; }
    public string SessionStartTime { get; set; }
    public string SessionEndTime { get; set; }
    public string EnterStartTime { get; set; }
    public string EnterEndTime { get; set; }
    public int TotalCount { get; set; }
    public int OperateCount { get; set; }    // 库存调整
    public bool IsDelete { get; set; }
}
```

---

## 业务服务层

### ActivityService

**注入仓储:**
- `PromotionRepo` - 主活动 CRUD
- `ActivityCategoryRepo` - 分类查询
- `ActivitySessionRepo` - 场次管理
- `AutoIncrementedRepo` - ID 生成

**主要方法:**

| 方法 | 用途 |
|------|------|
| `GetActivityList()` | 分页活动列表（带过滤） |
| `DelActivity()` | 软删除（含优惠券回滚） |
| `GetActInfo()` | 完整活动详情（含场次和优惠券） |
| `OnLineActivity()` | 发布活动（含审核检查） |
| `OffLineActivity()` | 下线活动 |
| `ActivityRegister()` | 创建/更新活动（复杂逻辑） |

**业务逻辑要点:**

1. **活动注册流程:**
   - 验证分类配置存在
   - 处理草稿 vs 发布
   - 管理场次创建/修改/删除
   - 集成优惠券服务分配优惠券
   - 实现失败操作的回滚机制

2. **场次类型:**
   - `Single` - 单场次
   - `Multi` - 多场次
   - `Cycle` - 循环场次

3. **商户审核状态:**
   - `None` - 初始状态
   - `Staging` - 草稿
   - `OffLine` - 已下线
   - `UnAudited` - 待审核
   - `OnLine` - 已上线

### ActivityCategoryService

| 方法 | 用途 |
|------|------|
| `GetCategoryList()` | 获取广场所有有效分类 |
| `GetCardMemberList()` | 通过用户服务获取会员卡等级 |
| `GetBonusScaler()` | 获取积分换货币比例 |

### ActivitySessionService

| 方法 | 用途 |
|------|------|
| `GetSessions()` | 获取活动所有场次 |

### ActivitySignService

| 方法 | 用途 |
|------|------|
| `GetSignList()` | 分页报名记录（带状态过滤） |

**报名状态显示:**
- `1` - 待审核
- `2` - 未核销
- `3` - 已核销

### ActivityOrderService

| 方法 | 用途 |
|------|------|
| `GetOrderList()` | 分页订单记录（最大1年范围） |

**订单状态映射:**

| 内部状态 | 显示状态 |
|----------|----------|
| `Unpay` | 1 (待支付) |
| `Payed` | 2 (已支付) |
| `RefundAudit` | 3 (退款待审) |
| `Refunding/Refunded` | 4 (退款中/已退款) |
| `AuditSuccess` | 5 (审核通过) |
| `Expired` | 6 (已过期) |

---

## 数据访问层

### PromotionRepo

| 方法 | 用途 |
|------|------|
| `GetActivityList()` | 商户活动过滤分页查询 |
| `ModifyActivityInfo()` | 更新活动字段 |
| `OnLineActivity()` | 上线活动 |
| `OffLineActivity()` | 下线活动 |
| `ModifyRewardPlan()` | 更新奖励/优惠券计划 |
| `DelAct()` | 软删除活动 |
| `GetActList()` | 外部组件自定义查询 |

### ActivitySessionRepo

| 方法 | 用途 |
|------|------|
| `GetActivitySessionList()` | 获取活动所有场次 |
| `DelSession()` | 软删除场次 |
| `ResetDelSession()` | 回滚场次删除 |
| `ModifySessionQuantity()` | 调整场次库存 |
| `DelAllSession()` | 删除活动所有场次 |
| `UpdateSession()` | 更新场次时间信息 |

---

## 外部服务集成

### 优惠券服务集成

**客户端:** `Mc.Coupon.API.Client.V1.CouponAPIClient`

用途:
- `PutInCouponBatch()` - 创建/更新/删除优惠券分配
- `GetRuleDetailByIDAsync()` - 获取优惠券规则详情
- `GetCouponRuleListAsync()` - 查询优惠券信息

### 用户服务集成

**客户端:** `Mc.ClientUser.Service.Client.APIClient`

用途:
- `GetMemberCardConfigAsync()` - 获取广场会员卡配置

### 认证服务集成

**客户端:** `Mc.MPUserIdentity.AuthService.Client.AuthAPIClient`

用途:
- `GetCmsUserByID()` - 根据 ID 获取 CMS 用户
- `HavePermission()` - 检查用户权限
- `IsSuperModelAdmin()` - 检查超级管理员状态
- `GetUserPermission()` - 获取用户权限列表

---

## 小程序特色功能

### 1. 微信小程序分享
- `IsSupportShare` 标志
- `AppletRelay` (WeixinRelay) 包含:
  - `Photo` - 分享图片
  - `Title` - 分享标题
  - `Content` - 分享描述

### 2. 场次化活动报名
- 单场次/多场次/循环场次类型
- 入场时间窗口与场次时间分开
- 每场次库存管理

### 3. 会员卡集成
- 按会员等级限制报名
- 集成广场会员系统

### 4. 混合支付支持
- 免费活动
- 全积分支付
- 全现金支付
- 混合（现金+积分）支付

### 5. 退款管理
- 基于活动开始的退款截止时间
- 自动过期退款选项

---

## 与主 Service.HostCore 的区别

| 方面 | MPAPI | 主 Service |
|------|-------|------------|
| **目标用户** | 商户/门店运营者 | 广场管理员、内部用户 |
| **认证系统** | `Mc.MPUserIdentity` (CMS 用户) | 不同认证系统 |
| **权限** | `ActivityMerchantCreation`, `MerchantReview` | 更广的管理权限 |
| **数据范围** | 门店/广场特定 | 跨广场访问 |
| **活动归属** | 商户创建 (`IsMerchantCreation = true`) | 管理员创建 |
| **审核流程** | 可选商户审核工作流 | 直接审批 |
| **端点** | 简化的商户操作 | 完整管理操作 |

---

## API 响应码

| Code | 说明 |
|------|------|
| 1 | 成功 |
| 320 | 无权限 |
| 8008 | 业务验证错误 |
| 8088 | 参数错误 |

---

## 关键 NuGet 依赖

| 包 | 版本 | 用途 |
|---|------|------|
| `Mallcoo.AspNetCore.MP` | 1.1.1 | 小程序托管 |
| `Mallcoo.AspNetCore.Tracing` | 1.0.6 | 分布式追踪 |
| `Mc.Coupon.API.Client` | 1.2.68 | 优惠券服务客户端 |
| `Mc.ClientUser.Service.Client` | 3.1.11 | 用户服务客户端 |
| `Mc.MPAuth.Client.Standard` | 1.2.4 | MP 认证 |
| `Newtonsoft.Json` | 13.0.1 | JSON 序列化 |
| `StackExchange.Redis` | 2.10.1 | Redis 客户端 |
| `Swashbuckle.AspNetCore` | 6.5.0 | Swagger/OpenAPI |

---

## 架构图

```
┌─────────────────────────────────────────────────────────┐
│               小程序前端 (微信/支付宝)                   │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                   MPAPI.HostCore                        │
│           Controllers / Filters / Config                │
│      [CheckLogin] [CheckPermission] [Basic]             │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                   MPAPI.Service                         │
│    ActivityService / SessionService / SignService       │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                  MPAPI.Repository                       │
│       PromotionRepo / SessionRepo / SignRepo            │
└─────────────────────────────────────────────────────────┘
                           │
              ┌────────────┴────────────┐
              ▼                         ▼
┌─────────────────────┐     ┌─────────────────────────────┐
│       MongoDB       │     │       Redis Cache           │
└─────────────────────┘     └─────────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────────────────────┐
│                  外部服务                                │
│  Coupon API / User Service / MP Auth Service            │
└─────────────────────────────────────────────────────────┘
```
