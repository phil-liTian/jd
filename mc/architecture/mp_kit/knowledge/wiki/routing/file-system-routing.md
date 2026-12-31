---
name: 文件系统路由原理
description: unplugin-vue-router 如何将 src/pages/ 文件结构转换为路由配置，以及 typed-router.d.ts 的生成机制
type: concept
status: confirmed
updated: 2026-06-11
source: readme.md#四、文件系统路由命名规范
tags: [unplugin-vue-router, file-system-routing, typed-router]
---

## 定义

`unplugin-vue-router` 在构建时扫描 `src/pages/` 目录，将文件路径自动转换为路由置，并生成 `src/typed-router.d.ts` 提供类型安全的路由导航。

## 核心要点

- `src/pages/` 目录下的每个 `.vue` 文件对应一条路由
- 不需要也不应该手动维护 `routes` 数组
- 路由从虚拟模块 `vue-router/auto-routes` 导入：`import { routes } from 'vue-router/auto-routes'`
- 首次 `npm run dev` 后自动生成 `src/typed-router.d.ts`（不可手动修改）

## 文件 → 路由映射规则

| 文件路径 | 路由路径 | 说明 |
|---------|---------|------|
| `pages/index.vue` | `/` | 根路由 |
| `pages/about.vue` | `/about` | 普通路由 |
| `pages/users/index.vue` | `/users` | 目录索引 |
| `pages/users/[userId].vue` | `/users/:userId` | 动态参数（用有意义的名词） |
| `pages/[[lang]]/about.vue` | `/:lang?/about` | 可选参数（双括号） |
| `pages/(auth)/login.vue` | `/login` | 路由组（括号，不出现在 URL） |
| `pages/[...all].vue` | `/:all(.*)*` | 404 兜底路由 |

## 类型安全导航示例

```typescript
// ✅ 路由名称、参数名均有 TypeScript 类型提示
router.push({ name: '/users/[userId]', params: { userId: '123' } })

// ❌ 编译错误：参数名不匹配
router.push({ name: '/users/[userId]', params: { id: '123' } })
```

## 相关词条

- [[define-page]]
- [[naming-convention]]
- [[vite-config]]