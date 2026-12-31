# 优惠模块索引

**模块名称：** 优惠管理模块  
**最后更新：** 2026-06-18  
**负责人：** [待指定]

---

## 模块概述

优惠模块负责商场的各类优惠活动管理，包括优惠券发放、使用、核销等功能。

---

## 功能清单

| 功能 | 描述 | 状态 |
|------|------|------|
| 优惠列表 | 按分类筛选优惠列表 | ✅ 已实现 |
| 优惠详情 | 查看优惠详细信息 | ✅ 已实现 |
| 优惠券领取 | 用户领取优惠券 | ✅ 已实现 |
| 优惠券核销 | 线下核销优惠券 | ✅ 已实现 |
| 我的优惠券 | 查看用户优惠券列表 | ✅ 已实现 |
| 优惠分类 | 优惠分类管理 | ✅ 已实现 |

---

## 文件索引

### 实体层 (ActivityEntity)

| 文件 | 路径 | 职责 |
|------|------|------|
| (复用) ActPromotion.cs | `Mc.Mall.ClientApp.ActivityEntity/` | 活动和优惠共用实体 |

---

### 数据访问层 (Repository)

| 文件 | 路径 | 关键方法 | 职责 |
|------|------|----------|------|
| PromotionRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetList` (type=PromotionUsedForType.Promotion) | 优惠查询 |
| PromotionCategoryRepo.cs | `Mc.Mall.ClientApp.Repository/` | `GetParentCategory`, `GetList` | 优惠分类查询 |
| PromotionReceiveOrderRepo.cs | `Mc.Mall.ClientApp.Repository/` | 领取订单管理 |
| PromotionUserReceiveRecordRepo.cs | `Mc.Mall.ClientApp.Repository/` | 用户领取记录 |
| CouponRepo.cs | `Mc.Mall.ClientApp.Repository/` | 优惠券管理 |
| CouponUseInfoRepo.cs | `Mc.Mall.ClientApp.Repository/` | 优惠券使用信息 |
| CouponRightsSetRepo.cs | `Mc.Mall.ClientApp.Repository/` | 券权益集 |

---

### 服务层 (Service)

| 文件 | 路径 | 关键方法 | 职责 |
|------|------|----------|------|
| **PromotionService.cs** | `Mc.Mall.ClientApp.Service/` | 核心优惠业务 ||
| | | `GetPromotionDetail` | 获取优惠详情 |
| | | `GetPromotionList` | 获取优惠列表 |
| | | `ReceiveCoupon` | 领取优惠券 |
| **PromotionSignService.cs** | `Mc.Mall.ClientApp.Service/` | 优惠报名服务 | 报名相关 |
| **PromotionSecondService.cs** | `Mc.Mall.ClientApp.Service/` | 二期优惠服务 | 扩展功能 |
| **PromotionCategoryService.cs** | `Mc.Mall.ClientApp.Service/` | 分类服务 | 优惠分类管理 |
| **PromotionReceiveOrderService.cs** | `Mc.Mall.ClientApp.Service/` | 领取订单服务 | 订单管理 |

---

### API 层 (API.HostCore)

| 文件 | 路径 | 接口数量 | 职责 |
|------|------|----------|------|
| **PromotionController.cs** | `Controllers/` | 10+ | 优惠相关API接口 |

#### 核心接口列表

| 接口方法 | HTTP | 认证 | 功能 | 调用服务 |
|----------|------|------|------|----------|
| `GetPromotionInfo` | POST | ❌ | 获取优惠详情 | `PromotionService.GetPromotionDetail` |
| `GetPromotionList` | POST | ❌ | 获取优惠列表 | `PromotionService.GetPromotionList` |
| `ReceiveCoupon` | POST | ✅ | 领取优惠券 | `PromotionService.ReceiveCoupon` |
| `GetMyCouponList` | POST | ✅ | 我的优惠券 | `PromotionService.GetMyCouponList` |
| `GetCategoryList` | POST | ❌ | 获取分类列表 | `PromotionCategoryService.GetList` |

---

### Web 层 (WebSite)

| 文件 | 路径 | 视图 | 职责 |
|------|------|------|------|
| PromotionController.cs | `Controllers/` | List | 优惠列表页 |
| | | Detail | 优惠详情页 |

---

### 契约模型层 (Service.ContractModel)

| 文件 | 路径 | 职责 |
|------|------|------|
| PromotionModel.cs | 根目录 | 优惠详情模型 |
| PromotionCategoryModel.cs | 根目录 | 分类模型 |
| MyPromotionModel.cs | 根目录 | 我的优惠券模型 |

---

## 核心业务流程

### 1. 优惠券领取流程

```
[前端] 用户点击领取
    ↓
[API] PromotionController.ReceiveCoupon()
    ↓
[Service] PromotionService.ReceiveCoupon()
    ↓
[Service] 验证领取条件
    ├─ 检查优惠是否存在
    ├─ 检查领取时间
    ├─ 检查领取限制
    └─ 检查库存
    ↓
[Repository] 创建领取记录
    └─ PromotionReceiveOrderRepo.AddAsync()
    ↓
[外部服务] 调用券系统发券
    └─ Coupon.API.Client
    ↓
[API] 返回领取结果
```

---

### 2. 优惠列表查询流程

```
[前端] 请求优惠列表
    ↓
[API] PromotionController.GetPromotionList()
    ↓
[Service] PromotionService.GetPromotionList()
    ↓
[Repository] PromotionRepo.GetList(type=Promotion)
    ↓
[Service] 数据转换和排序
    ↓
[API] 返回列表数据
```

---

## 与活动模块的关系

优惠模块与活动模块共用 `Promotion` 实体，通过 `UsedForType` 字段区分：
- `UsedForType.Activity` - 活动
- `UsedForType.Promotion` - 优惠

**共用的组件：**
- `PromotionRepo` - 数据仓储
- `PromotionCategoryRepo` - 分类仓储
- 部分 Service 方法

---

## 修改指南

### 新增优惠类型
1. 修改 `PromotionUsedForType` 枚举
2. 在 `PromotionService` 添加处理逻辑

### 修改领取规则
1. 定位 `PromotionService.ReceiveCoupon()` 方法
2. 修改验证逻辑

---

## 相关文档

- [项目结构文档](../architecture/PROJECT_STRUCTURE.md)
- [活动模块索引](./ACTIVITY_MODULE.md)
- [订单模块索引](./ORDER_MODULE.md)
