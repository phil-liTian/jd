# Mc.Promotion.MP.WebSite 模块文档

## 概述

**模块路径:** `source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite`

**模块类型:** ASP.NET Core 6.0 MVC Web 应用程序（管理后台 / CMS 后端）

**核心功能:** 购物广场活动优惠管理后台门户，为广场运营人员提供活动创建、编辑、场次管理、报名管理、订单管理、退款管理等功能。

---

## 目录结构

```
Mc.Promotion.MP.WebSite/
├── App_Start/
│   └── ServiceConfig.cs           # 服务初始化和客户端配置
├── Controllers/                    # MVC 控制器
│   ├── ActivityController.cs       # 活动管理（主控制器，5491行）
│   ├── ActivityCycleController.cs  # 循环场次管理
│   ├── BaseController.cs           # 基础控制器（含 XSS 防护）
│   ├── HomeController.cs           # 首页控制器
│   ├── PpreferentialConfigController.cs # 优惠配置管理
│   └── PromotionController.cs      # 优惠管理
├── Extensions/
│   └── ServiceCollectionExtensions.cs # 依赖注入配置
├── Filter/                         # Action 过滤器
│   ├── BasicAttribute.cs           # ViewBag 填充过滤器
│   ├── CheckLoginAttribute.cs      # 认证过滤器
│   ├── CheckPermissionAttribute.cs # 权限过滤器
│   └── CustomExceptionFilter.cs    # 异常处理过滤器
├── Models/                         # 视图模型和请求/响应模型
│   ├── ActivityCycleSessionModel.cs
│   ├── CycleSessionModel.cs
│   ├── DesensitizationModel.cs     # 数据脱敏配置
│   ├── DoActivityEditRequest.cs
│   ├── GetOrderListRequest.cs
│   ├── GetSignListRequest.cs
│   ├── PromotionListViewRequest.cs
│   └── ...
├── Util/                          # 工具类
│   ├── CheckLoginUtil.cs           # 认证工具
│   ├── CommonBLL.cs                # 通用业务逻辑
│   ├── NpoiHelper.cs               # Excel 导出助手
│   ├── Pager.cs                    # 分页助手
│   ├── PermissionList.cs           # 权限枚举（789行）
│   └── WebConfig.cs                # 配置管理
├── Views/                          # Razor 视图
│   ├── Activity/                   # 活动相关视图
│   ├── ActivityCycle/              # 循环场次视图
│   ├── Promotion/                  # 优惠相关视图
│   ├── PpreferentialConfig/        # 配置视图
│   ├── Home/                       # 首页视图
│   └── Shared/                     # 共享布局和分部视图
├── Templet/                        # Excel 模板
│   ├── 活动场次导入模板.xls
│   └── 活动场次导入模板_new.xls
├── wwwroot/                        # 静态文件（JS、CSS、图片）
└── appsettings.json               # 配置文件
```

---

## 控制器详解

### 1. BaseController - 基础控制器

**文件:** `Controllers/BaseController.cs`

**核心功能:**
- **XSS 防护:** 使用 `HtmlSanitizer` (Ganss.Xss) 过滤所有传入的字符串参数
- **认证:** 装饰 `[CheckLogin]` 和 `[Basic]` 属性
- **授权:** 实现 `IAuthorize` 接口
- **数据脱敏:** `IsHasOperatePermission()` 返回敏感字段脱敏配置

**辅助方法:**

```csharp
JsonSuccess(string msg, object obj)  // 返回成功 JSON
JsonError(string msg, int code, object obj)  // 返回错误 JSON
IsCanOperate(long mallID)  // 检查用户是否有广场操作权限
IsHasOperatePermission(bool isExport)  // 返回脱敏模型
```

**XSS 防护排除字段（富文本字段）:**
- `strArticle` - 活动/优惠详情
- `pact` - 活动/优惠规则
- `wxContent` - 微信分享内容
- `Desc` - 广场/商户描述
- `pContent` - 新闻内容
- `useragreementcontent` - 用户协议

---

### 2. ActivityController - 活动管理控制器

**文件:** `Controllers/ActivityController.cs` (5491 行 - 最大控制器)

**路由前缀:** `/Activity`

#### 主要 Action 方法

| Action | HTTP | 路由 | 权限 | 说明 |
|--------|------|------|------|------|
| `ActivityEdit` | GET | `/Activity/ActivityEdit` | `PromotionEdit` | 活动创建/编辑表单 |
| `DoActivityEdit` | POST | `/Activity/DoActivityEdit` | `PromotionEdit` | 保存活动（旧版） |
| `DoActivityEditV2` | POST | `/Activity/DoActivityEditV2` | `PromotionEdit` | 保存活动（新版） |
| `DoActivityBasicEditV2` | POST | `/Activity/DoActivityBasicEditV2` | `PromotionEdit` | 保存活动基础信息 |
| `SignList` | GET | `/Activity/SignList` | `PromotionSignList` | 报名记录列表页 |
| `SignListView` | GET/POST | `/Activity/SignListView` | `PromotionSignList` | 报名记录分页查询 |
| `GetSignListByAI` | POST | `/Activity/GetSignListByAI` | `PromotionSignList` | AI 报名列表查询 |
| `ExportSign1` | GET | `/Activity/ExportSign1` | `PromotionSignList` | 导出报名数据到 Excel |
| `OrderList` | GET | `/Activity/OrderList` | `ActivityOrderList` | 订单列表页 |
| `OrderListView` | POST | `/Activity/OrderListView` | `ActivityOrderList` | 订单分页查询 |
| `GetOrderListView` | POST | `/Activity/GetOrderListView` | `ActivityOrderList` | AI 订单查询 |
| `OrderLogListView` | POST | `/Activity/OrderLogListView` | `ActivityOrderList` | 订单日志记录 |
| `ExportOrderList` | GET | `/Activity/ExportOrderList` | `ActivityOrderListExport` | 导出订单数据 |
| `ReplenishOrRetreatCoupon` | POST | `/Activity/ReplenishOrRetreatCoupon` | - | 补发优惠券或取消订单 |
| `ExportActivityList` | GET | `/Activity/ExportActivityList` | - | 导出活动列表 |

#### 业务逻辑要点

**活动创建流程:**
```
1. 验证广场权限
2. 从 JSON 反序列化活动数据
3. 富文本内容 XSS 过滤
4. 处理场次类型：单场次、多场次、循环场次
5. 通过 CouponBusiness 创建优惠券库存
6. 设置场次配额 Redis 缓存
7. 配置优惠核心集成
8. 更新活动范围（适用商户）
```

**场次类型:**
- `Single` - 单场次活动
- `Multi` - 多场次活动（`MultiSessionType`: 0=标准, 1=循环）
- `Cycle` - 周期性活动

**支付类型:**
- `Free` - 免费活动
- `AllBonus` - 全积分支付
- `AllMoney` - 全现金支付
- `Mixed` - 混合支付（现金+积分）

---

### 3. PromotionController - 优惠管理控制器

**文件:** `Controllers/PromotionController.cs`

**路由前缀:** `/Promotion`

#### 主要 Action 方法

| Action | HTTP | 路由 | 权限 | 说明 |
|--------|------|------|------|------|
| `ActivityCategoryList` | GET | `/Promotion/ActivityCategoryList` | `PromotionCategoryList` | 活动分类列表 |
| `PromotionCategoryList` | GET | `/Promotion/PromotionCategoryList` | `DiscountCategoryList, PromotionCategoryList` | 优惠分类列表 |
| `GetPromotionCategoryList` | POST | `/Promotion/GetPromotionCategoryList` | - | 获取分类（编辑用） |
| `GetPromotionCategoryList_JSTree` | POST | `/Promotion/GetPromotionCategoryList_JSTree` | - | 获取分类树结构 |
| `DoPromotionCategoryEdit` | POST | `/Promotion/DoPromotionCategoryEdit` | `PromotionCategoryEdit, DiscountCategoryEdit` | 保存分类 |
| `PromotionCategoryDelete` | POST | `/Promotion/PromotionCategoryDelete` | `PromotionCategoryEdit, DiscountCategoryEdit` | 删除分类 |
| `PromotionCategoryUpdateParent` | POST | `/Promotion/PromotionCategoryUpdateParent` | `PromotionCategoryEdit, DiscountCategoryEdit` | 移动分类 |
| `MallPromList` | GET | `/Promotion/MallPromList` | `DiscountList, PromotionList` | 优惠列表页 |
| `MallPromListView` | GET/POST | `/Promotion/MallPromListView` | `DiscountList, PromotionList` | 优惠列表分页 |
| `PromotionListView` | POST | `/Promotion/PromotionListView` | `DiscountList, PromotionList` | AI 优惠列表查询 |
| `PromotionEdit` | GET | `/Promotion/PromotionEdit` | `DiscountEdit` | 优惠编辑表单 |
| `DoMallPromEdit` | POST | `/Promotion/DoMallPromEdit` | `DiscountEdit` | 保存优惠 |

---

### 4. ActivityCycleController - 循环场次控制器

**文件:** `Controllers/ActivityCycleController.cs`

**路由前缀:** `/ActivityCycle`

| Action | HTTP | 路由 | 说明 |
|--------|------|------|------|
| `AddCycleSession` | POST | `/ActivityCycle/AddCycleSession` | 添加循环场次 |
| `DelCycleSession` | POST | `/ActivityCycle/DelCycleSession` | 删除循环场次 |
| `EditSingleCycleSession` | POST | `/ActivityCycle/EditSingleCycleSession` | 编辑场次名额 |
| `EditCycleSessionName` | POST | `/ActivityCycle/EditCycleSessionName` | 重命名场次 |

---

### 5. PpreferentialConfigController - 优惠配置控制器

**文件:** `Controllers/PpreferentialConfigController.cs`

**路由前缀:** `/PpreferentialConfig`

| Action | HTTP | 路由 | 说明 |
|--------|------|------|------|
| `Index` | GET | `/PpreferentialConfig/Index` | 配置首页 |
| `IndexView` | GET/POST | `/PpreferentialConfig/IndexView` | 获取配置数据 |
| `CouponDeduction` | GET | `/PpreferentialConfig/CouponDeduction` | 优惠券抵扣配置 |
| `GetCouponConfig` | POST | `/PpreferentialConfig/GetCouponConfig` | 获取优惠券配置 |
| `EditCouponRightsSet` | POST | `/PpreferentialConfig/EditCouponRightsSet` | 保存优惠券权益配置 |
| `SetDiscountSet` | POST | `/PpreferentialConfig/SetDiscountSet` | 设置折扣配置 |

---

### 6. HomeController - 首页控制器

**文件:** `Controllers/HomeController.cs`

| Action | HTTP | 路由 | 说明 |
|--------|------|------|------|
| `Index` | GET | `/Home/Index` | 首页 |
| `Privacy` | GET | `/Home/Privacy` | 隐私页 |
| `Error` | GET | `/Home/Error` | 错误页 |

---

## 过滤器

### 1. CheckLoginAttribute - 认证过滤器

**文件:** `Filter/CheckLoginAttribute.cs`

**功能:** 确保用户已登录

**行为:**
- 未认证时重定向到登录页 (`WebConfig.SiteDomain_Login`)
- Order: 10（早期执行）
- 支持跨域认证

### 2. CheckPermissionAttribute - 权限过滤器

**文件:** `Filter/CheckPermissionAttribute.cs`

**用法:**

```csharp
[CheckPermission(PermissionList.PromotionEdit)]
[CheckPermission(PermissionList.DiscountList, PermissionList.PromotionList)]
```

**行为:**
- AJAX 请求返回 JSON 错误
- 普通请求重定向到错误页
- Order: 15

### 3. BasicAttribute - 基础过滤器

**文件:** `Filter/BasicAttribute.cs`

**功能:** 填充 ViewBag 公共数据

**ViewBag 属性:**
- `shopID`, `mallID`, `mgroupID` - 身份上下文
- `url` - 当前 URL 路径
- `theme` - UI 主题
- `groupID` - 查询参数 groupID

**Order:** 11

### 4. CustomExceptionFilter - 异常过滤器

**文件:** `Filter/CustomExceptionFilter.cs`

**功能:** 全局异常处理

**行为:**
- 捕获 `ValidationException` 并返回 JSON 错误（脚本注入）
- 生产环境重定向到错误页

---

## 权限系统

### PermissionList 枚举

**文件:** `Util/PermissionList.cs` (789 行)

**主要权限:**

| 权限 | 说明 |
|------|------|
| `PromotionList` | 查看活动/优惠列表 |
| `PromotionEdit` | 编辑活动/优惠 |
| `PromotionCategoryList` | 查看分类列表 |
| `PromotionCategoryEdit` | 编辑分类 |
| `PromotionSignList` | 查看报名记录 |
| `PromotionSignListExport` | 导出报名数据 |
| `ActivityOrderList` | 查看订单 |
| `ActivityOrderListExport` | 导出订单 |
| `ActivityRefundOrderList` | 查看退款订单 |
| `ActivityConfigManage` | 管理活动配置 |
| `ActivityMerchantCreation` | 创建商户活动 |
| `MerchantReview` | 审核商户活动 |

### 权限检查工具

**文件:** `Util/CheckLoginUtil.cs`

**方法:**

```csharp
IsLogin()                              // 检查是否登录
GetLoginUser()                         // 获取当前用户
GetToken()                             // 获取认证 Token
IsHasPermission(PermissionList[])      // 检查多个权限
IsHasPermission(PermissionList)        // 检查单个权限
IsSupperAdmin(long userId)             // 检查是否超级管理员
CheckCurrentUserHasMallPermission(mallID, user) // 检查广场访问权限
```

---

## 认证与授权

### 认证流程

1. **认证服务:** 使用 `Mc.MPUserIdentity.AuthService.Client` 集中认证
2. **服务 URL:** `WebConfig.SiteDomain_CMSAuthService`
3. **Cookie 域:** `WebConfig.AuthDomain`（如 `.mp-t.mallcoo.cn`）
4. **登录页:** `WebConfig.SiteDomain_Passport`

### 用户类型

来自 `Mc.MPUserIdentity.Enum.CMSUserType`:
- `InnerUser` - 内部管理员（完全访问）
- 外部用户有 `MallIDList` 限制访问范围

### 身份上下文

```csharp
public IdentityContext Identity { get; set; }  // 在 BaseController 中
// 包含: CMSUser, MallID, ShopID, GroupID, MallName, IsMallPlatform
```

---

## 数据脱敏

### DesensitizationModel

**文件:** `Models/DesensitizationModel.cs`

**字段:**
- `IsSName` - 姓名脱敏
- `IsSIdCardNumber` - 身份证脱敏
- `IsSMobile` - 手机号脱敏
- `IsSHomeAddress` - 地址脱敏
- `IsSEmail` - 邮箱脱敏
- `IsSCarNumber` - 车牌号脱敏
- `IsNickName` - 昵称脱敏

### 脱敏逻辑

**方法:** `IsHasOperatePermission(bool isExport)` 在 `BaseController.cs`

**条件:**
1. 用户必须启用 `DataPermission.IsSensitiveFieldControl`
2. 导出时: `DataPermission.IsSensitiveFieldExport` 必须为 true
3. 查询时: `DataPermission.IsSensitiveFieldQuery` 必须为 true
4. 字段名在 `SensitiveFieldNameList` 中

### 脱敏辅助方法

```csharp
// 示例: "13812345678" -> "1381****5678"
ReplaceWithSpecialChars(string value, int startLen, int endLen, char specialChar)
```

---

## XSS 防护

### 实现方式

**库:** `HtmlSanitizer` (Ganss.Xss) v8.0.865

**位置:** `BaseController.OnActionExecuting()`

**处理流程:**
```
1. 遍历所有 Action 参数
2. 对字符串值应用过滤:
   sanitizer.Sanitize(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(value)))
3. 用过滤后的值替换原始参数
```

### 排除字段

富文本字段排除在 XSS 过滤之外:
- 活动/优惠详情 (`strArticle`)
- 活动规则 (`pact`)
- 微信分享内容 (`wxContent`)
- 广场/商户描述
- 新闻内容
- 用户协议

### 富文本 XSS 辅助

```csharp
CommonBLL.AnitXssForRichText(string value)
// 将 <script> 和 </script> 替换为 HTML 编码版本
```

---

## Excel 导出功能

### NpoiHelper

**文件:** `Util/NpoiHelper.cs`

**方法:**

```csharp
RenderToExcel(DataTable table)           // 从 DataTable 创建 Excel
RenderToBrowser(DataTable, HttpContext, string fileName)  // 发送到浏览器
```

### 导出模式

**报名导出 (`ExportSign1`):**
```
1. 查询所有报名记录
2. 构建动态列 DataTable（基于自定义字段）
3. 使用 NpoiHelper.RenderToBrowser() 下载
```

**订单导出 (`ExportOrderList`):**
```
1. 使用异步导出队列（ExportExcel 实体）
2. 将查询条件存入 FilterExp 为 JSON
3. 后台任务处理导出
4. 用户从"下载中心"下载
```

**限流:**
- 相同导出间隔 5 分钟
- 每次最多 100,000 条记录

---

## 视图

### 布局

**文件:** `Views/Shared/_Layout.cshtml`

**特性:**
- 响应式侧边栏导航
- 共享 CSS/JS 库从 CDN 加载 (`i0.mallcoo.net`)
- 主题支持（default/dark）
- 移动端预览支持
- XSS 库集成 (`xss.min.js`)

### 主要视图

| 视图文件 | 用途 |
|----------|------|
| `Activity/ActivityEdit.cshtml` | 活动创建/编辑表单 |
| `Activity/SignList.cshtml` | 报名记录管理 |
| `Activity/OrderList.cshtml` | 订单管理 |
| `Activity/SessionListView.cshtml` | 场次列表 |
| `Activity/RefundOrderList.cshtml` | 退款订单管理 |
| `Promotion/PromotionCategoryList.cshtml` | 分类树管理 |
| `Promotion/MallPromList.cshtml` | 优惠列表 |
| `Promotion/ReceiveList.cshtml` | 领取记录 |
| `PpreferentialConfig/Index.cshtml` | 折扣配置 |

---

## 配置

### WebConfig

**文件:** `Util/WebConfig.cs`

**关键设置:**
- `SystemID`: `"mc-hui-mp"`
- `SystemName`: `"活动优惠MP"`
- `AppID`: `4` (项目级广场)
- `CurrentSiteID`: `2`
- 环境类型: `0`=开发, `1`=预发, `2`=生产

### 外部服务

| 服务 | 用途 |
|------|------|
| `SiteDomain_CMSAuthService` | 认证服务 |
| `SiteDomain_CardVoucherService_v2` | 优惠券服务 |
| `SiteDomain_ClientUserService` | 用户服务 |
| `Service_MessageCenter2` | 消息通知 |
| `Service_VIP` | VIP 会员服务 |
| `ParkDiscount_Service` | 折扣核服务 |
| `PMS_Service` | 商品销售控制 |

### 数据库配置

- **MongoDB:** `MongoDB_MP_SP_Mall`
- **Redis:** `Promotion_Redis_Host`, `Promotion_Redis_DB` (DB 12)

---

## 业务流程

### 活动管理流程

```
┌─────────────────────────────────────────────────────────┐
│                    创建活动                              │
│  ├── 设置基本信息（名称、时间、分类、图片）              │
│  ├── 配置报名设置                                       │
│  │   ├── 设置报名时间窗口                               │
│  │   ├── 选择场次类型（单场次/多场次/循环）             │
│  │   └── 配置场次名额                                   │
│  ├── 设置奖励（优惠券）                                 │
│  │   ├── 选择优惠券模板                                 │
│  │   ├── 设置每日限制                                   │
│  │   └── 分配库存                                       │
│  ├── 配置分享设置                                       │
│  └── 保存 → 状态: Freezed                              │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                    激活活动                              │
│  ├── 审核所有设置                                       │
│  └── 更改状态: Normal                                  │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                    活动进行中                            │
│  ├── 用户报名                                           │
│  ├── 系统分配优惠券                                     │
│  └── Redis 追踪配额                                     │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                    活动结束                              │
│  ├── 查看报名记录                                       │
│  ├── 导出数据                                           │
│  └── 管理退款（如需要）                                 │
└─────────────────────────────────────────────────────────┘
```

### 优惠管理流程

```
┌─────────────────────────────────────────────────────────┐
│                    创建优惠                              │
│  ├── 设置基本信息                                       │
│  ├── 配置优惠券奖励                                     │
│  ├── 设置会员限制（可选）                               │
│  └── 关联折扣核                                         │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                    管理分类                              │
│  ├── 创建分类树（最多 2 级）                            │
│  ├── 设置显示样式                                       │
│  └── 配置通知时机                                       │
└─────────────────────────────────────────────────────────┘
```

### 订单管理流程

```
┌─────────────────────────────────────────────────────────┐
│                    订单创建                              │
│  ├── 用户报名活动                                       │
│  ├── 支付处理（如付费）                                 │
│  ├── 优惠券发放                                         │
│  └── Redis 配额递减                                     │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                    订单问题处理                          │
│  ├── 优惠券发送失败 → 手动补发                          │
│  └── 用户请求 → 手动取消并退款                          │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                    退款流程                              │
│  ├── 创建退款订单                                       │
│  ├── 退还支付（如适用）                                 │
│  ├── 退还积分（如适用）                                 │
│  ├── 退还优惠券到库存                                   │
│  └── 更新 Redis 配额                                    │
└─────────────────────────────────────────────────────────┘
```

---

## AJAX/API 端点

### JSON 响应格式

**成功:**

```json
{
  "success": true,
  "data": {...},
  "msg": "操作成功"
}
```

**失败:**

```json
{
  "success": false,
  "err": "错误信息",
  "code": 400
}
```

### 主要 AJAX 端点

| 端点 | 方法 | 用途 |
|------|------|------|
| `/Activity/DoActivityEdit` | POST | 保存活动 |
| `/Activity/DoActivityEditV2` | POST | 保存活动（新版） |
| `/Activity/GetSignListByAI` | POST | AI 报名查询 |
| `/Activity/GetOrderListView` | POST | AI 订单查询 |
| `/Activity/ReplenishOrRetreatCoupon` | POST | 补发/取消 |
| `/Promotion/DoPromotionCategoryEdit` | POST | 保存分类 |
| `/Promotion/PromotionListView` | POST | AI 优惠查询 |
| `/PpreferentialConfig/GetCouponConfig` | POST | 获取配置 |
| `/PpreferentialConfig/EditCouponRightsSet` | POST | 保存配置 |

---

## 依赖

### 项目引用

- `Mc.Promotion.ActivityEntity` - 活动实体
- `Mc.Promotion.Cache` - Redis 缓存
- `Mc.Promotion.MP.Business` - 业务逻辑
- `Mc.Promotion.MP.Repository` - 数据访问
- `Mc.PromotionMPl.ViewModel` - 视图模型

### 主要 NuGet 包

| 包 | 用途 |
|---|------|
| `HtmlSanitizer` | XSS 防护 |
| `Mallcoo.AspNetCore.MP` | MP 认证 |
| `Mc.Coupon.API.Client` | 优惠券服务客户端 |
| `Mc.Park.DiscountService.Client` | 折扣核客户端 |
| `StackExchange.Redis` | Redis 客户端 |
| `NPOI` | Excel 生成 |
| `NLog` | 日志 |

---

## 安全措施

### 已实现的安全措施

1. **XSS 防护:** 所有字符串输入使用 `HtmlSanitizer`
2. **认证:** 集中认证服务，Token 验证
3. **授权:** 基于权限的访问控制
4. **广场隔离:** 用户限制在分配的广场
5. **数据脱敏:** 非特权用户敏感字段脱敏
6. **限流:** 导出频率限制

### 安全建议

1. 添加 CSRF 保护（Anti-forgery tokens）
2. 实现敏感操作审计日志
3. 请求模型添加输入验证属性
4. 考虑 AJAX 端点 API 版本控制
5. 添加 API 端点限流

---

## 架构图

```
┌─────────────────────────────────────────────────────────┐
│                      浏览器                              │
│                  (管理后台用户)                          │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                   MVC Controllers                        │
│    Activity / Promotion / ActivityCycle / Config        │
│         [CheckLogin] [CheckPermission] [Basic]          │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                   Business Layer                         │
│  ActivityCycleBusiness / CouponBusiness / etc.          │
└─────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────┐
│                   Repository Layer                       │
│       PromotionRepo / PromotionSessionRepo / etc.       │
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
│                  外部服务                                │
│  Coupon API / User Service / Auth Service / Discount    │
└─────────────────────────────────────────────────────────┘
```

---

## 总结

Mc.Promotion.MP.WebSite 是一个全面的活动优惠管理后台，提供:

- **活动管理:** 含报名、场次、订单、优惠券发放
- **优惠管理:** 含优惠券奖励的折扣活动
- **分类管理:** 活动和优惠的层级组织
- **配置管理:** 折扣核集成和优惠券设置

**关键技术特性:**
- ASP.NET Core 6.0 MVC
- MongoDB 数据存储
- Redis 实时配额管理
- XSS 防护 (HtmlSanitizer)
- 基于权限的授权
- 数据脱敏（隐私合规）
- Excel 导出功能 (NPOI)
