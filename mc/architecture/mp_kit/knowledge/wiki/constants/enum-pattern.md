---
name: 枚举定义模式
description: TypeScript enum 与 as const 对象两种枚举定义方式的对比和选择建议
type: pattern
status: confirmed
updated: 2026-06-11
source: readme.md#十三、常量与枚举管理规范 13.3 | src/constants/enums.ts
tags: [enum, as-const, typescript, pattern]
---

## 定义

项目中枚举有两种定义方式：TypeScript 原生 `enum` 和 `as const` 对象。两均被接受，推荐 `as const`。

## 核心要点

### 方式一：TypeScript enum

```typescript
export enum UserStatus {
  Disabled = 0,
  Active = 1,
}

// 使用：UserStatus.Active → 1
// 特性：支持反向映射（UserStatus[1] → 'Active'）
```

### 方式二：as const 对象（推荐）

```typescript
export const OrderStatus = {
  Pending: 0,
  Paid: 1,
  Shipped: 2,
  Completed: 3,
  Cancelled: 4,
} as const

// 配套类型
export type OrderStatusType = (typeof OrderStatus)[keyof typeof OrderStatus]
// OrderStatusType = 0 | 1 | 2 | 3 | 4

// 使用：OrderStatus.Paid → 1
```

### 选择建议

| 场景 | 推荐方式 |
|------|---------|
| 需要反向映射（枚举值 → 名称） | `enum` |
| 新业务枚举，追求类型精确 | `as const` |
| 与后端约定的状态码 | 两者均可，`as const` 更易扩展 |

### 项目现状

`src/constants/enums.ts` 中两种方式并存：
- `UserStatus`、`UserRole`：enum
- `OrderStatus`、`RoleType`：as const

## 相关词条

- [[constants-structure]]