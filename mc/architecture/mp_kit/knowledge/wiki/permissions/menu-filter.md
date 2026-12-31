---
name: 菜单过滤
description: 侧边菜单如何从全量 routes 中过滤出有权限、可见的路由并生成菜单树
type: pattern
status: confirmed
updated: 2026-06-11
source: src/utils/menu.ts | src/layouts/components/Sidebar.vue
tags: [menu, sidebar, permission-filter, menu-tree]
---

## 定义

菜单由 `src/utils/menu.ts` 中的 `generateMenuTree()` 函数生成，从 `vue-router/auto-routes` 的全量路由中过滤出可见且有权限的路由。

## 核心要点

### 过滤条件（同时满足）

1. `route.meta?.hidden !== true`（不隐藏）
2. `route.meta?.title` 存在（有菜单名称）
3. `meta.permission` 不存在，或用户拥有该权限

### generateMenuTree 函数位置

```
src/utils/menu.ts → generateMenuTree(permissions: string[])
```

### 菜单项结构

```typescript
interface MenuItem {
  path: string
  name: string
  meta: { title: string; icon?: string; permission?: string }
  children?: MenuItem[]
}
```

### Sidebar.vue 使用方式

```typescript
import { useUserStore } from '@/store/modules/user'
import { generateMenuTree } from '@/utils/menu'

const userStore = useUserStore()
const menuList = computed(() => generateMenuTree(userStore.permissions))
```

### 隐藏路由约定

以下路由在 `definePage()` 中设置 `hidden: true`，不出现在菜单：
- `[...all].vue`（404）
- `403.vue`
- 详情页如 `users/[userId].vue`
- `users/create.vue`

## 相关词条

- [[rbac-design]]
- [[define-page]]
- [[navigation-guard]]