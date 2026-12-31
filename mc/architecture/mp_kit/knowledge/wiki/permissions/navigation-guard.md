---
name: 导航守卫实现
description: router.beforeEach 完整逻辑，含白名单、token 校验、用户信息懒加载、权限拦截
type: pattern
status: confirmed
updated: 2026-06-11
source: src/router/index.ts
tags: [router-guard, beforeEach, whitelist, token]
---

## 定义

全局前置守卫 `router.beforeEach` 是权限控制的核心拦截点，位于 `src/router/index.ts`。

## 核心要点

### 守卫执行流程

```
进入 beforeEach
  │
  ├─ 目标路由在白名单？
  │   ├─ 是，且已登录访问 /login → 重定向到 /
  │   └─ 是，其他情况 → 直接 next()
  │
  └─ 不在白名单
      ├─ 无 token → 重定向到 /login?redirect=xxx
      └─ 有 token
          ├─ 用户信息未加载 → 调用 getUserInfo() → next({ replace: true })
          └─ 用户信息已加载
              ├─ meta.permission 且无权限 → 跳转 /403
              └─ 有权限 → next()
```

### 白名单

```typescript
// src/router/index.ts
const whiteList = ['/login', '/register', '/403']
```

### 关键实现细节

- 用户信息懒加载：首次进入需要权限的页面时才调用 `getUserInfo()`，非登录时立即加载
- `next({ ...to, replace: true })`：用户信息加载后重新导航，确保守卫再次执行权限检查
- 获取用户信息失败（token 过期）：调用 `logout()` 清除状态，重定向登录页

### 与 src/router/index.ts 的关系

路由实例通过 `vue-router/auto-routes` 获取自动生成路由，守卫逻辑在同文件中注册：

```typescript
import { routes } from 'vue-router/auto-routes'
const router = createRouter({ history: createWebHistory(), routes })
router.beforeEach(async (to, from, next) => { ... })
```

## 相关词条

- [[rbac-design]]
- [[menu-filter]]