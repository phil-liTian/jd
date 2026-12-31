# 活动模块索引

**模块名称：** 活动管理模块  
**最后更新：** 2026-07-22  
**负责人：** [待指定]

---

## 模块概述

活动模块是系统的核心模块之一，负责商场的各类营销活动的创建、管理、报名、统计等功能。

---

## 功能清单

| 功能 | 描述 | 状态 |
|------|------|------|
| 活动列表 | 按分类、时间筛选活动列表 | ✅ 已实现 |
| 活动详情 | 查看活动详细信息、场次信息、是否已收藏 | ✅ 已实现 |
| 活动报名 | 用户报名参加活动 | ✅ 已实现 |
| 场次选择 | 多场次活动的场次选择 | ✅ 已实现 |
| 报名记录 | 查看用户报名历史 | ✅ 已实现 |
| 活动提醒 | 活动开始前提醒用户 | ✅ 已实现 |
| 活动取消 | 取消报名和退款 | ✅ 已实现 |
| 活动分享 | 分享活动到社交平台 | ✅ 已实现 |
| 活动统计 | 报名数据统计分析 | ✅ 已实现 |
| 活动收藏 | 收藏/取消收藏活动 | ✅ 已实现 |
| 收藏列表 | 查询用户收藏的活动列表 | ✅ 已实现 |

---

## 文件索引

### 实体层 (ActivityEntity)

| 文件 | 路径 | 职责 |
|------|------|------|
| ActPromotion.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 活动实体，扩展自 Mc.Mall.Entity.Promotion |
| PromotionOrder.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 活动订单实体 |
| PromotionSign.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 活动报名记录实体 |
| ActivityCycleLimitStatistics.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 周期限制统计实体 |
| ActSignRecord.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 报名记录实体 |

---

### 数据访问层 (Repository)

| 文件 | 路径 | 关键方法 | 职责 |
|------|------|----------|------|
| PromotionRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetList`, `GetAsync` | 活动查询、列表获取 |
| PromotionOrderRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetOrderBySomeID`, `UserIdentityIsExists` | 订单查询、创建 |
| PromotionSignRepo.cs | `Mc.Mall.ClientApp.Repository/` | `SignUpInfoV2`, `GetCountByPIDV2`, `GetSignListSimple` | 报名记录管理 |
| PromotionSessionRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetSessionList` | 场次信息查询 |
| ActivitySignStatisticsRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetSignStatistics` | 报名统计查询 |
| ActivityRemindRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetByActID` | 提醒记录管理 |
| ActivityInfoRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetByActID` | 活动标签信息 |
| PromotionSessionRedisRepo.cs | `Mc.Mall.ClientApp.Repository/` | 场次缓存管理 | Redis场次缓存 |
| ActivityFavoriteRepo.cs | `Mc.Mall.ClientApp.Repository/` | `IsFavorited`, `Add`, `Delete`, `GetList`, `GetCount` | 活动收藏记录管理 |

---

### 服务层 (Service)

| 文件 | 路径 | 关键方法 | 职责 |
|------|------|----------|------|
| **ActivityService.cs** | `Mc.Mall.ClientApp.Service/` | 核心业务逻辑 ||
| | | `GetActivityDetail` | 获取活动详情 |
| | | `GetActivityDetailV2` | 获取活动详情V2（带缓存） |
| | | `GetSignUpInfo` | 获取报名需填写的信息 |
| | | `GetActivityInfoConfirm` | 信息确认页数据 |
| | | `ActivitySignUp` | 活动报名核心逻辑 |
| | | `GetSignList` | 报名记录列表 |
| | | `GetSignListV2` | 报名记录列表V2 |
| | | `GetChoiseSessionList` | 可选场次列表 |
| | | `GetActivitySignDetail` | 报名详情 |
| | | `CancelOrder` | 取消订单 |
| | | `GetActivityCalendarSignList` | 日历报名数据 |
| | | `RefundDiscount` | 退款优惠 |
| | | `ClearOpTask` | 清理任务 |
| **ActivitySecondService.cs** | `Mc.Mall.ClientApp.Service/` | 二期业务逻辑 | 活动二期功能 |
| | | `GetActivitySignDetail` | 报名详情（一期兼容） |
| | | `RefundOrder` | 申请退款 |
| **ActivityRemindService.cs** | `Mc.Mall.ClientApp.Service/` | 提醒服务 | 活动提醒功能 |
| | | `SignStartRemind` | 报名开始提醒 |
| | | `ActivityStartRemind` | 活动开始提醒 |
| **ActivityPreferentialService.cs** | `Mc.Mall.ClientApp.Service/` | 优惠服务 | 活动优惠功能 |
| **ActivityCycleService.cs** | `Mc.Mall.ClientApp.Service/` | 周期场次服务 | 周期场次管理 |
| **ActService.cs** | `Mc.Mall.ClientApp.Service/` | 通用活动服务 | 提醒相关 |
| | | `GetIsNeedSignRecordRemind` | 查询是否需要提醒 |
| | | `Read` | 标记提醒已读 |
| **ActCycleLimitService.cs** | `Mc.Mall.ClientApp.Service/` | 周期限制服务 | 报名周期限制 |
| **ActCycleDayLimitService.cs** | `Mc.Mall.ClientApp.Service/` | 单日限制服务 | 单日报名限制 |
| **ActivityFavoriteService.cs** | `Mc.Mall.ClientApp.Service/` | 收藏服务 | 活动收藏/取消/列表 |
| | | `AddFavorite` | 收藏活动 |
| | | `CancelFavorite` | 取消收藏 |
| | | `GetFavoriteList` | 获取收藏列表（含活动详情补全） |

---

### API 层 (API.HostCore)

| 文件 | 路径 | 接口数量 | 职责 |
|------|------|----------|------|
| **ActivityController.cs** | `Controllers/` | 20+ | 活动相关API接口 |

#### 核心接口列表

| 接口方法 | HTTP | 认证 | 功能 | 调用服务 |
|----------|------|------|------|----------|
| `GetActivityInfo` | POST | ❌ | 获取活动详情 | `ActivityService.GetActivityDetail` |
| `GetActivityInfoV2` | POST | ❌ | 获取活动详情V2 | `ActivityService.GetActivityDetailV2` |
| `GetSignUpInfo` | POST | ✅ | 获取报名信息 | `ActivityService.GetSignUpInfo` |
| `ActivityInfoConfirm` | POST | ✅ | 信息确认页 | `ActivityService.GetActivityInfoConfirm` |
| `SignUp` | POST | ✅ | 活动报名(无需填信息) | `ActivityService.ActivitySignUp` |
| `ActivitySignUpWithSignInfo` | POST | ✅ | 活动报名(需填信息) | `ActivityService.ActivitySignUp` |
| `GetSignList` | POST | ✅ | 报名记录列表 | `ActivityService.GetSignList` |
| `GetSignListV2` | POST | ✅ | 报名记录列表V2 | `ActivityService.GetSignListV2` |
| `GetActivitySignDetail` | POST | ✅ | 报名详情 | `ActivityService.GetActivitySignDetail` |
| `GetChoiseSessionList` | POST | ✅ | 可选场次列表 | `ActivityService.GetChoiseSessionList` |
| `GetSimpleChoiseSessionList` | POST | ✅ | 简化场次列表 | `ActivityService.GetSimpleChoiseSessionList` |
| `GetSimpleChoiseSessionListByDate` | POST | ✅ | 按日期获取场次 | `ActivityService.GetSimpleChoiseSessionListByDate` |
| `CheckSession` | POST | ✅ | 检查场次余量 | `ActivityService.CheckSession` |
| `GetOrderPayState` | POST | ✅ | 支付结果查询 | `ActivityService.GetOrderPayState` |
| `CancelOrder` | POST | ✅ | 取消订单 | `ActivityService.CancelOrder` |
| `RefundOrder` | POST | ✅ | 申请退款 | `ActivitySecondService.RefundOrder` |
| `GetActivityCalendarSignList` | POST | ✅ | 日历报名数据 | `ActivityService.GetActivityCalendarSignList` |
| `SignStartRemind` | POST | ✅ | 报名开始提醒 | `ActivityRemindService.SignStartRemind` |
| `ActivityStartRemind` | POST | ✅ | 活动开始提醒 | `ActivityRemindService.ActivityStartRemind` |
| `GetRemind` | POST | ✅ | 查询提醒状态 | `ActService.GetIsNeedSignRecordRemind` |
| `Read` | POST | ✅ | 标记提醒已读 | `ActService.Read` |
| `AddFavorite` | POST | ✅ | 收藏活动 | `ActivityFavoriteService.AddFavorite` |
| `CancelFavorite` | POST | ✅ | 取消收藏活动 | `ActivityFavoriteService.CancelFavorite` |
| `GetFavoriteList` | POST | ✅ | 获取活动收藏列表 | `ActivityFavoriteService.GetFavoriteList` |

---

### 契约模型层 (Service.ContractModel)

| 文件 | 路径 | 职责 |
|------|------|------|
| ActivityModel.cs | `Activity/` | 活动详情模型 |
| ActivitySessionModel.cs | `Activity/` | 场次模型 |
| ActivityInfoConfirmModel.cs | `Activity/` | 信息确认模型 |
| ActivityInfoConfirmRequest.cs | `Activity/` | 信息确认请求 |
| ActivityCalendarRequest.cs | `Activity/` | 日历请求模型 |
| ActivityCalendarModel.cs | `Activity/` | 日历响应模型 |
| CancelActivitySignRequest.cs | `Activity/` | 取消报名请求 |
| GetRemindRequest.cs | `Activity/` | 提醒请求模型 |
| ActivityFavoriteModel.cs | `Activity/` | 活动收藏请求/响应模型（含 `GetActivityFavoriteListRequest`/`Response`） |

---

### Web 层 (WebSite)

| 文件 | 路径 | 视图 | 职责 |
|------|------|------|------|
| ActivityController.cs | `Controllers/` | DetailV2 | 活动详情页 |
| | | DateChoice | 场次选择页 |
| | | SignUpResult | 报名结果页 |
| | | SignUpReCord | 报名记录页 |
| | | PayResult | 支付结果页 |
| | | SignUp | 活动报名页 |
| | | SignUpV2 | 活动报名页V2 |
| | | InfoConfirm | 信息确认页 |
| | | SignUpDetail | 报名详情页 |
| | | MyActivity | 我的活动页 |

---

## 核心业务流程

### 1. 活动报名流程

```
[前端] 用户点击报名
    ↓
[API] ActivityController.SignUp()
    ↓ 参数验证、Token验证
[Service] ActivityService.ActivitySignUp()
    ↓
[Service] 验证活动状态
    ├─ 检查活动是否存在
    ├─ 检查报名时间
    ├─ 检查是否已报名
    └─ 检查场次余量
    ↓
[Service] 验证用户资格
    ├─ 检查会员卡类型
    ├─ 检查积分余额
    └─ 检查周期限制
    ↓
[Repository] 创建报名记录
    └─ PromotionSignRepo.AddAsync()
    ↓
[Repository] 创建订单（需付费时）
    └─ PromotionOrderRepo.AddAsync()
    ↓
[Service] 发送消息队列（异步）
    └─ 发送报名成功通知
    ↓
[API] 返回报名结果
```

**涉及文件：**
- `ActivityController.cs:132-149` (SignUp方法)
- `ActivityService.cs` (ActivitySignUp方法)

---

### 2. 活动详情查询流程

```
[前端] 请求活动详情
    ↓
[API] ActivityController.GetActivityInfo()
    ↓ 参数验证、Token解析
[Service] ActivityService.GetActivityDetail()
    ↓
[Cache] HuiLocalCache<Promotion>
    ↓ 命中缓存则返回，未命中则查询
[Repository] PromotionRepo.GetAsync()
    ↓
[Repository] 关联查询
    ├─ PromotionSessionRepo.GetSessionList() - 场次
    ├─ PromotionSignRepo.SignUpInfoV2() - 报名状态
    └─ PromotionSignRepo.GetSignListSimple() - 最新报名
    ↓
[Service] 数据转换
    └─ GetData() 方法
    ↓
[API] 返回活动详情
```

**涉及文件：**
- `ActivityController.cs:50-71` (GetActivityInfo方法)
- `ActivityService.cs:210-735` (GetActivityDetail方法)

---

### 3. 场次选择流程

```
[前端] 请求可选场次
    ↓
[API] ActivityController.GetChoiseSessionList()
    ↓
[Service] ActivityService.GetChoiseSessionList()
    ↓
[Repository] PromotionRepo.GetAsync() - 获取活动
    ↓
[Repository] PromotionSessionRepo.GetSessionList() - 获取场次
    ↓
[Service] 过滤和排序场次
    ├─ 过滤已结束场次
    ├─ 过滤已报满场次
    └─ 按时间排序
    ↓
[Service] 检查用户已报名场次
    └─ PromotionSignRepo.GetUserSignList()
    ↓
[API] 返回场次列表
```

**涉及文件：**
- `ActivityController.cs:227-237`
- `ActivityService.cs` (GetChoiseSessionList方法)

---

## 配置项

### appsettings.json

```json
{
  "Pay_Url": "支付接口地址",
  "CompletePay_Url": "支付完成回调地址",
  "Pay_ExpireMintues": 30,
  "Hui_Url": "开票服务地址"
}
```

---

## 缓存策略

| 缓存项 | Key格式 | 过期时间 | 缓存位置 |
|--------|---------|----------|----------|
| 活动详情 | `{mallID}_{promotionID}_promotionRepoGetAsync` | 60秒 | 内存 |
| 报名数量 | `{mallID}_{promotionID}_getcountbypidv2` | 120秒 | 内存 |
| 最新报名 | `{mallID}_{promotionID}_isNewest_50_GetSignListSimple` | 60秒 | 内存 |
| 活动标签 | `{mallID}_{promotionID}_GetActLabel` | 60秒 | 内存 |
| 用户Token | `{mallID}_{userToken}_getuidbytokenasync` | 60秒 | 内存 |
| 场次信息 | Redis Key | - | Redis |

---

## 依赖关系

```
ActivityController
    ├─ ActivityService
    │   ├─ PromotionRepo
    │   ├─ PromotionSignRepo
    │   ├─ PromotionSessionRepo
    │   ├─ PromotionOrderRepo
    │   ├─ ActivityRemindService
    │   ├─ ActivityPreferentialService
    │   └─ ActivityCycleService
    ├─ ActivitySecondService
    ├─ ActivityRemindService
    ├─ ActivityDZService
    ├─ ActService
    └─ UserAuthClient (外部服务)
```

---

## 修改指南

### 新增活动字段

1. **实体层：** 修改 `ActPromotion.cs` 添加属性
2. **服务层：** 修改 `ActivityService.cs` 的 `GetData()` 方法
3. **模型层：** 修改 `ActivityModel.cs` 添加对应属性
4. **API层：** 如需新接口，在 `ActivityController.cs` 添加方法

### 新增活动类型

1. **枚举：** 在 `Mc.Mall.Enum` 中添加新类型
2. **实体层：** 如需扩展字段，修改 `ActPromotion.cs`
3. **服务层：** 在查询逻辑中添加类型过滤
4. **API层：** 添加新接口或修改现有接口

### 修改报名逻辑

1. **入口：** `ActivityService.ActivitySignUp()`
2. **验证：** 在方法开始处添加验证逻辑
3. **处理：** 在创建报名记录前后添加逻辑
4. **通知：** 修改消息队列发送逻辑

### 修改缓存策略

1. **位置：** `ActivityService.cs` 中的 `HuiLocalCache` 调用
2. **Key：** 修改缓存 Key 格式确保唯一性
3. **过期时间：** 调整 `seconds` 参数

---

## 常见问题

### Q1: 活动详情缓存不更新？

**原因：** 缓存 Key 相同且未过期  
**解决：** 清空内存缓存或修改缓存 Key

### Q2: 报名数量不准确？

**原因：** 缓存数据未及时更新  
**解决：** 检查 `GetCountByPIDV2` 方法和缓存逻辑

### Q3: 场次显示不正确？

**原因：** 时区或时间比较逻辑问题  
**解决：** 检查 `PromotionSessionRepo.GetSessionList()` 和时间过滤逻辑

---

## 相关文档

- [项目结构文档](../architecture/PROJECT_STRUCTURE.md)
- [变更记录模板](../change-records/CHANGELOG_TEMPLATE.md)
- [优惠模块索引](./PROMOTION_MODULE.md)
- [订单模块索引](./ORDER_MODULE.md)

---

## 维护日志

| 日期 | 修改人 | 修改内容 |
|------|--------|----------|
| 2026-06-18 | OpenCode | 初始化模块索引 |
| 2026-07-22 | xiongyongchen | 新增活动收藏列表接口 `GetFavoriteList`，补充 `ActivityFavoriteRepo`/`ActivityFavoriteService`/`ActivityFavoriteModel` 索引 |
| 2026-07-22 | xiongyongchen | 活动详情接口（`GetActivityDetail`/`GetActivityDetailV2`）响应新增 `IsFavorite` 字段，登录用户实时查询收藏表判定 |
