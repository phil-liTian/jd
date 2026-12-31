---
name: RBAC 设计方案
description: 本项目权限控制整体架构，为何不用 addRoute，改用导航守卫+菜单过滤
type: decision
status: confirmed
updated: 2026-06-11
source: readme.md#六、动态权限路由
tags: [rbac, permission, router-guard, menu-filter]
---

## 定义

本项目采用"**静态路由 + 运行时过滤**"的 RBAC 方案，所有路由构建时即生成，权限控制仅在运行时发生。

## 核心要点

### 与传统动态路由方案的对比

| 功能 | 传统方案 | 本项目方案 |
|------|---------|-----------|
| 路由生成 | 登录后调用 `router.addRoute()` 动态添加 | 构建时全量生成，`vue-router/auto-routes` 导入 |
| 权限过滤 | 后端下发可访问路由列表 | 前端运行时根据 `meta.permission` + 用户权限列表过滤 |
| 菜单生成 | 依赖动态路由 | 从全量 `routes` 中过滤 `hidden:false` + 有权限的路由 |
| 页面直接访问 | addRoute 未执行则 404 | 守卫拦截，无权限跳 `/403` |

### 权限标识约定

- 格式：`资源:操作`，如 `user:list`、`user:add`、`role:delete`
- 在 `definePage()` 的 `meta.permission` 中声明
- 后端返回用户权限列表：`['user:list', 'user:add', 'role:list']`

### 超级管理员

```typescript
// store/modules/user.ts
hasPermission(permission: string): boolean {
  if (this.userInfo?.roles?.includes('admin')) return true  // 跳过权限检查
  return this.permissions.includes(permission)
}
```

### 数据流

```
登录 → 获取用户信息 + permissions[] → 存入 Pinia userStore
  ↓
路由跳转 → beforeEach 守卫 → 检查 token → 检查 meta.permission
  ↓
菜单渲染 → 从 routes 过滤 hidden:false + hasPermission → 生成菜单树
```

## 相关词条

- [[navigation-guard]]
- [[menu-filter]]
- [[define-page]]