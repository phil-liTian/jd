---
name: 路由命名规范
description: pages/ 下文件命名规则，含动态参数、路由组、404 兜底的约定
type: concept
status: confirmed
updated: 2026-06-11
source: readme.md#四、文件系统路由命名规范
tags: [naming, convention, dynamic-route, route-group]
---

## 定义

`src/pages/` 下的文件命名直接决定路由路径，需严格遵守以下规范。

## 核心要点

| 规范项 | 规则 | 示例 |
|--------|------|------|
| 普通页面 | kebab-case | `user-profile.vue` → `/user-profile` |
| 目录索引 | 统一 `index.vue` | `users/index.vue` → `/users` |
| 动态参数 | `[paramName].vue`，用**有意义的名词** | `[userId].vue`，❌ 不用 `[id].vue` |
| 可选参数 | `[[paramName]].vue`（双括号） | `[[lang]]/about.vue` → `/:lang?/about` |
| 路由组 | `(groupName)/`（括号包裹，不出现在 URL） | `(auth)/login.vue` → `/login` |
| 404 兜底 | `[...all].vue` | `[...all].vue` → `/:all(.*)` |

## 路由组的用途

路由组 `(auth)/`、`(admin)/` 等：
- 仅用于**逻辑分组**，URL 中不可见
- 可在同组路由中统一设置 `meta`（通过 `vite.config.ts` 的 `extendRoute`）
- 项目中已有：`(auth)/`（login、register）

## ⚠️ 注意事项

- 动态参数命名必须有语义：`[userId]` ✅，`[id]` ❌
- 路由组括号内用 camelCase：`(userCenter)` ✅，`(user-center)` ❌
- 同一目录下 `[param].vue` 和 `create.vue` 可共存，静态路由优先匹配

## 相关词条

- [[file-system-routing]]
- [[define-page]]