---
name: definePage 宏
description: 项目主推的路由元信息定义方式，为何选 definePage() 而非 <route> 块，以及正确用法
type: decision
status: confirmed
updated: 2026-06-11
source: readme.md#五、路由元信息定义
tags: [definePage, route-meta, unplugin-vue-router, best-practice]
---

## 定义

`definePage()` 是 `unplugin-vue-router` 提供的编译宏，用于在页面组件的 `<script setup>` 中声明路由元信息（meta、name、alias 等），**构建时提取，不产生运行时代码**。

## 核心要点

### 为什么用 definePage() 而不是 `<route>` 块？

| 对比项 | `<route lang="json5">` | `definePage()` |
|--------|----------------------|----------------|
| 官方定位 | 从 vite-plugin-pages 迁移的**兼容方式** | **主推方式**，新项目应使用 |
| TypeScript 支持 | ❌ 纯 JSON/YAML，无类型 | ✅ 完整 TypeScript 类型推导 |
| 编辑器支持 | 弱 | 强（代码补全、跳转定义） |
| 项目决策 | 已全部迁移，禁止新增 | 所有新页面使用此式 |

### 标准写法

```vue
<script setup lang="ts">
// ⭐ definePage 置于 script 顶部，构建时提取
definePage({
  meta: {
    title: '用户管理',
    icon: 'user',
    permission: 'user:list',
    requiresAuth: true,
    hidden: false,      // 是否在菜单中隐藏
    layout: 'default',  // 布局：'default' | 'blank'
  },
})

// 以下是正常的组件逻辑
import { ref } from 'vue'
const list = ref([])
</script>
```

### ⚠️ 重要约束

- `definePage()` 是**编译宏**，内部**不可使用变量**（如 `meta: { title: someVar }` 会报错）
- 必须置于 `<script setup>` 中，不能在普通 `<script>` 使用
- 需要在 `vite.config.ts` 中注册 `VueRouterAutoImports` 才能自动导入（见 [[vite-config]]）

### meta 字段约定

| 字段 | 类型 | 用途 |
|------|------|------|
| `title` | string | 菜单名称、页面标题 |
| `icon` | string | 菜单图标名 |
| `permission` | string | 权限标识，如 `user:list` |
| `requiresAuth` | boolean | 是否需要登录 |
| `hidden` | boolean | 是否在菜单中隐藏（默认 false） |
| `layout` | 'default' \| 'blank' | 使用哪个布局组件 |

## 相关条

- [[file-system-routing]]
- [[vite-config]]
- [[rbac-design]]