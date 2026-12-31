---
name: 自动导入链路
description: unplugin-auto-import 和 unplugin-vue-components 的配置，definePage 如何被自动注入
type: config
status: confirmed
updated: 2026-06-11
source: vite.config.ts | src/auto-imports.d.ts
tags: [auto-import, unplugin-auto-import, VueRouterAutoImports, definePage]
---

## 定义

项目使用 `unplugin-auto-import` 自动注入 Vue/Pinia/VueRouter API，以及 `unplugin-vue-components` 自动注册 Element Plus 组件，无需手动 import。

## 核心要点

### 自动导入的 API 来源

| 来源 | 代表 API |
|------|---------|
| `'vue'` | ref、computed、watch、onMounted 等 |
| `'vue-router'` | useRouter、useRoute、onBeforeRouteLeave 等 |
| `'pinia'` | defineStore、storeToRefs 等 |
| `VueRouterAutoImports` | **definePage**（最关键）、useLink 等 |

### definePage 的自动导入原理

`VueRouterAutoImports` 是 `unplugin-vue-router` 主包导出的配置对象，注册后 `unplugin-auto-import` 会将 `definePage` 加入全局声明，在任何 `<script setup>` 中可直接使用，无需 import。

生成的声明在 `src/auto-imports.d.ts` 中：
```typescript
const definePage: typeof import('unplugin-vue-router/runtime')['definePage']
```

### 组件自动导入

```typescript
Components({
  resolvers: [ElementPlusResolver()],  // Element Plus 组件自动导入
  dts: 'src/components.d.ts',          // 生成组件类型声明
})
```

效果：`<el-button>`、`<el-table>` 等无需 import，直接使用。

### 自动生成文件

- `src/auto-imports.d.ts`：API 自动导入的全局类型声明（dev server 启动时生成，勿手动修改）
- `src/components.d.ts`：组件自动导入的类型明

## 相关词条

- [[vite-config]]
- [[define-page]]