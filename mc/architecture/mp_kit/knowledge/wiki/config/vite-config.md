---
name: vite.config.ts 配置
description: 插件注册顺序、VueRouterAutoImports 正确导入路径，以及历史踩坑记录
type: config
status: confirmed
updated: 2026-06-11
source: vite.config.ts
tags: [vite, vite-config, VueRouter, VueRouterAutoImports, plugin-order]
---

## 定义

`vite.config.ts` 是构建核心配置文件，其中插件顺序和导入路径有严格要求。

## 核心要点

### 完整配置结构

```typescript
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import VueRouter from 'unplugin-vue-router/vite'
import { VueRouterAutoImports } from 'unplugin-vue-router'  // ⭐ 主包，非 /vite
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import { resolve } from 'path'

export default defineConfig({
  plugins: [
    VueRouter({ ... }),   // ⚠️ 必须在 vue() 之前
    vue(),
    AutoImport({
      imports: ['vue', 'vue-router', 'pinia', VueRouterAutoImports],  // ⭐ 注册 definePage
      resolvers: [ElementPlusResolver()],
      dts: 'src/auto-imports.d.ts',
    }),
    Components({
      resolvers: [ElementPlusResolver()],
      dts: 'src/components.d.ts',
    }),
  ],
  resolve: {
    alias: { '@': resolve(__dirname, 'src') },
  },
})
```

### ⚠️ 关键约束（踩坑记录）

| 约束 | 错误写法 | 正确写法 |
|------|---------|---------|
| 插件顺序 | `vue()` 在 `VueRouter()` 前 | `VueRouter()` **必须**在 `vue()` 前 |
| VueRouterAutoImports 导入 | `from 'unplugin-vue-router/vite'` | `from 'unplugin-vue-router'`（主包）|
| definePage 注册 | 不加入 imports 数组 | `imports: [..., VueRouterAutoImports]` |

### VueRouter 插件配置

```typescript
VueRouter({
  routesFolder: 'src/pages',      // 页面目录
  dts: 'src/typed-router.d.ts',   // 类型文件输出路径
  importMode: 'async',            // 懒加载（默认，保持）
  extendRoute(route) {            // 批量扩展路由 meta
    if (!route.meta) (route as any).meta = {}
    if (route.path !== '/login' && route.path !== '/register') {
      (route.meta as Record<string, unknown>).requiresAuth = true
    }
  },
})
```

## 相关词条

- [[auto-import]]
- [[file-system-routing]]
- [[define-page]]